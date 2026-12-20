using System;
using UnityEngine;

// Token: 0x020000EC RID: 236
[AddComponentMenu("Interactivity/Client Triggers/Time Synchronization Client Trigger")]
public class TimeSynchronizationClientTrigger : ClientTrigger
{
	// Token: 0x060003E7 RID: 999 RVA: 0x00014B38 File Offset: 0x00012D38
	public override void Awake()
	{
		base.Awake();
		float timeInCurrentCycle = this.GetTimeInCurrentCycle();
		float num = this.EventTime - timeInCurrentCycle;
		if (num < 0f)
		{
			num += this.CycleTime;
		}
		base.InvokeRepeating("TriggerEvent", num, this.CycleTime);
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x00014B7E File Offset: 0x00012D7E
	private void OnEnable()
	{
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x00014B80 File Offset: 0x00012D80
	public float GetTimeInCurrentCycle()
	{
		DateTime serverTime = GameTime.ServerTime;
		DateTime d = new DateTime(serverTime.Year, serverTime.Month, serverTime.Day);
		return (float)(serverTime - d).TotalSeconds % this.CycleTime;
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060003EA RID: 1002 RVA: 0x00014BC8 File Offset: 0x00012DC8
	public bool IsWithinEventDuration
	{
		get
		{
			float timeInCurrentCycle = this.GetTimeInCurrentCycle();
			return timeInCurrentCycle >= this.EventTime && timeInCurrentCycle <= this.EventTime + this.EventDuration;
		}
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x00014BFA File Offset: 0x00012DFA
	private void TriggerEvent()
	{
		this.Trigger(true);
	}

	// Token: 0x04000330 RID: 816
	public float CycleTime = 10f;

	// Token: 0x04000331 RID: 817
	public float EventTime;

	// Token: 0x04000332 RID: 818
	public float EventDuration;
}
