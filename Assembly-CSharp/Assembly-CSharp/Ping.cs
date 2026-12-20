using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000328 RID: 808
public class Ping : MonoBehaviour
{
	// Token: 0x06001BCD RID: 7117 RVA: 0x000AE4A8 File Offset: 0x000AC6A8
	private void Start()
	{
		float @float = PlayerPrefs.GetFloat("SessionPing", -1f);
		this.SendAvgPing(@float);
		base.InvokeRepeating("CalculateAndSendAvgPing", 300f, 300f);
	}

	// Token: 0x06001BCE RID: 7118 RVA: 0x000AE4E4 File Offset: 0x000AC6E4
	private void CalculateAndSendAvgPing()
	{
		float incomingPing = this.sessionPing / (float)this.sessionPingCount;
		this.SendAvgPing(incomingPing);
	}

	// Token: 0x06001BCF RID: 7119 RVA: 0x000AE507 File Offset: 0x000AC707
	private void SendAvgPing(float incomingPing)
	{
		if (incomingPing > 0f)
		{
			AEC.getInstance().sendRequest(new RequestPingSession(incomingPing));
		}
	}

	// Token: 0x06001BD0 RID: 7120 RVA: 0x000AE521 File Offset: 0x000AC721
	private void Update()
	{
		this.timeWhenFrameStarted = GameTime.realtimeSinceServerStartup;
	}

	// Token: 0x06001BD1 RID: 7121 RVA: 0x000AE530 File Offset: 0x000AC730
	public void SendPingRequest()
	{
		this.isResetting = false;
		AEC.getInstance().sendRequest(new RequestPing(this.IDs));
		TimeStamp[] array = this.timeStamps;
		int num = this.counter;
		float realtimeSinceServerStartup = GameTime.realtimeSinceServerStartup;
		int ids = this.IDs;
		this.IDs = ids + 1;
		array[num] = new TimeStamp(realtimeSinceServerStartup, ids);
		this.delayed = base.StartCoroutine(this.CheckForDelay());
		base.Invoke("SendPingRequest", 3f);
	}

	// Token: 0x06001BD2 RID: 7122 RVA: 0x000AE5A8 File Offset: 0x000AC7A8
	public void OnPingResponse(int ID)
	{
		if (this.isResetting)
		{
			this.isResetting = false;
		}
		else
		{
			List<TimeStamp> list = (from t in this.timeStamps
			where t.ID == ID
			select t).ToList<TimeStamp>();
			if (list.Count != 0)
			{
				this.temporary = list.FirstOrDefault<TimeStamp>();
				this.temporary.timeArrived = GameTime.realtimeSinceServerStartup - ((GameTime.realtimeSinceServerStartup - this.timeWhenFrameStarted > 0.1f) ? (GameTime.realtimeSinceServerStartup - this.timeWhenFrameStarted) : 0f);
				if (this.temporary.GetPing() > 0f)
				{
					this.AddToAverage();
					this.sessionPingCount++;
					this.sessionPing += this.temporary.GetPing();
				}
			}
		}
		base.StopAllCoroutines();
	}

	// Token: 0x06001BD3 RID: 7123 RVA: 0x000AE688 File Offset: 0x000AC888
	private void AddToAverage()
	{
		TimeStamp[] array = this.timeStamps;
		int num = this.counter;
		this.counter = num + 1;
		array[num] = this.temporary;
		this.counter %= this.timeStamps.Length;
		this.CalculatePing();
	}

	// Token: 0x06001BD4 RID: 7124 RVA: 0x000AE6D4 File Offset: 0x000AC8D4
	private void CalculatePing()
	{
		float num = 0f;
		foreach (TimeStamp timeStamp in this.timeStamps)
		{
			if (timeStamp.timeArrived != -1f)
			{
				num += timeStamp.GetPing();
			}
		}
		int num2 = Math.Min(this.timeStamps.Length, this.sessionPingCount).Clamp(1, this.timeStamps.Length);
		this.ping = num / (float)num2 * 1000f;
		if (this.ping > (float)Session.MyPlayerData.LatencyDisconnectThreshold)
		{
			Debug.LogWarning("Entropy is looking for this. Ping: " + this.ping.ToString());
		}
	}

	// Token: 0x06001BD5 RID: 7125 RVA: 0x000AE77C File Offset: 0x000AC97C
	public float GetPing()
	{
		return this.ping;
	}

	// Token: 0x06001BD6 RID: 7126 RVA: 0x000AE784 File Offset: 0x000AC984
	public void ResetPing()
	{
		this.isResetting = true;
		this.ping = 0f;
		for (int i = 0; i < this.timeStamps.Length; i++)
		{
			this.timeStamps[i].timeArrived = 0f;
			this.timeStamps[i].timeSent = 0f;
		}
		base.StopAllCoroutines();
	}

	// Token: 0x06001BD7 RID: 7127 RVA: 0x000AE7E8 File Offset: 0x000AC9E8
	private IEnumerator CheckForDelay()
	{
		yield return new WaitForSecondsRealtime((float)Session.MyPlayerData.LatencyNotifyThreshold * 2f / 1000f);
		this.ping = float.MaxValue;
		yield return new WaitForSecondsRealtime((float)Session.MyPlayerData.LatencyDisconnectThreshold / 1000f - (float)Session.MyPlayerData.LatencyNotifyThreshold * 2f / 1000f);
		Game.Instance.Logout("No Internet", "No Internet connection available. Please sure your device is connected to the Internet.");
		yield break;
	}

	// Token: 0x06001BD8 RID: 7128 RVA: 0x000AE7F7 File Offset: 0x000AC9F7
	private void OnDisable()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x06001BD9 RID: 7129 RVA: 0x000AE7FF File Offset: 0x000AC9FF
	private void OnDestroy()
	{
		PlayerPrefs.SetFloat("SessionPing", this.sessionPing / (float)this.sessionPingCount);
	}

	// Token: 0x040014B0 RID: 5296
	private const int Timestamps_To_Keep = 7;

	// Token: 0x040014B1 RID: 5297
	private TimeStamp[] timeStamps = new TimeStamp[7];

	// Token: 0x040014B2 RID: 5298
	private int counter;

	// Token: 0x040014B3 RID: 5299
	private int IDs = int.MinValue;

	// Token: 0x040014B4 RID: 5300
	private TimeStamp temporary;

	// Token: 0x040014B5 RID: 5301
	private bool isResetting;

	// Token: 0x040014B6 RID: 5302
	private float ping;

	// Token: 0x040014B7 RID: 5303
	private Coroutine delayed;

	// Token: 0x040014B8 RID: 5304
	private float timeWhenFrameStarted;

	// Token: 0x040014B9 RID: 5305
	private float sessionPing;

	// Token: 0x040014BA RID: 5306
	private int sessionPingCount;
}
