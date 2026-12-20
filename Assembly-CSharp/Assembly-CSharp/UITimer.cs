using System;
using UnityEngine;

// Token: 0x020006D7 RID: 1751
public class UITimer : MonoBehaviour
{
	// Token: 0x140000E4 RID: 228
	// (add) Token: 0x06003303 RID: 13059 RVA: 0x00167D54 File Offset: 0x00165F54
	// (remove) Token: 0x06003304 RID: 13060 RVA: 0x00167D8C File Offset: 0x00165F8C
	public event UITimer.onCompleteDelegate OnTimerComplete;

	// Token: 0x140000E5 RID: 229
	// (add) Token: 0x06003305 RID: 13061 RVA: 0x00167DC4 File Offset: 0x00165FC4
	// (remove) Token: 0x06003306 RID: 13062 RVA: 0x00167DFC File Offset: 0x00165FFC
	public event UITimer.onUpdateDelegate OnTimerUpdate;

	// Token: 0x06003307 RID: 13063 RVA: 0x00167E31 File Offset: 0x00166031
	private void Start()
	{
	}

	// Token: 0x06003308 RID: 13064 RVA: 0x00167E34 File Offset: 0x00166034
	private void Update()
	{
		if (this.running)
		{
			this.remainingTime -= Time.deltaTime;
			if (this.remainingTime < 0f)
			{
				this.remainingTime = 0f;
			}
			if (this.OnTimerUpdate != null)
			{
				this.OnTimerUpdate(this.remainingTime);
			}
			if (this.remainingTime <= 0f)
			{
				this.running = false;
				if (this.OnTimerComplete != null)
				{
					this.OnTimerComplete(base.gameObject);
				}
			}
		}
	}

	// Token: 0x170004F8 RID: 1272
	// (get) Token: 0x06003309 RID: 13065 RVA: 0x00167EB9 File Offset: 0x001660B9
	public float TotalTime
	{
		get
		{
			return this.totalTime;
		}
	}

	// Token: 0x170004F9 RID: 1273
	// (get) Token: 0x0600330A RID: 13066 RVA: 0x00167EC1 File Offset: 0x001660C1
	public float RemainingTime
	{
		get
		{
			return this.remainingTime;
		}
	}

	// Token: 0x0600330B RID: 13067 RVA: 0x00167ECC File Offset: 0x001660CC
	public void Start(float time)
	{
		this.remainingTime = time;
		this.totalTime = time;
		this.running = true;
	}

	// Token: 0x0600330C RID: 13068 RVA: 0x00167EF0 File Offset: 0x001660F0
	public void StartTimer(float timeTotal, float timeElapsed = 0f)
	{
		if (timeTotal > timeElapsed)
		{
			this.totalTime = timeTotal;
			this.remainingTime = timeTotal - timeElapsed;
			this.running = true;
		}
	}

	// Token: 0x0600330D RID: 13069 RVA: 0x00167F0D File Offset: 0x0016610D
	public void Stop()
	{
		this.running = false;
	}

	// Token: 0x040030FE RID: 12542
	private float remainingTime;

	// Token: 0x040030FF RID: 12543
	private float totalTime;

	// Token: 0x04003100 RID: 12544
	private bool running;

	// Token: 0x02000DCB RID: 3531
	// (Invoke) Token: 0x06004CF4 RID: 19700
	public delegate void onCompleteDelegate(GameObject go);

	// Token: 0x02000DCC RID: 3532
	// (Invoke) Token: 0x06004CF8 RID: 19704
	public delegate void onUpdateDelegate(float remainingTime);
}
