using System;
using UnityEngine;

// Token: 0x020001AE RID: 430
public abstract class TimeSynchronization : MonoBehaviour
{
	// Token: 0x0600072B RID: 1835 RVA: 0x0002326C File Offset: 0x0002146C
	protected virtual void Start()
	{
		DateTime serverTime = GameTime.ServerTime;
		DateTime d = new DateTime(serverTime.Year, serverTime.Month, serverTime.Day);
		float num = (float)(serverTime - d).TotalSeconds % this.CycleTime;
		float num2 = this.EventTime - num;
		if (num2 < 0f)
		{
			this.SetState(-num2);
			num2 += this.CycleTime;
		}
		base.InvokeRepeating("TriggerEvent", num2, this.CycleTime);
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x000232E8 File Offset: 0x000214E8
	private void TriggerEvent()
	{
		this.SetState(0f);
	}

	// Token: 0x0600072D RID: 1837
	protected abstract void SetState(float time);

	// Token: 0x040005F3 RID: 1523
	public float EventTime;

	// Token: 0x040005F4 RID: 1524
	public float CycleTime;
}
