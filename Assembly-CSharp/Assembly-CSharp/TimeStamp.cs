using System;

// Token: 0x02000327 RID: 807
internal struct TimeStamp
{
	// Token: 0x06001BCB RID: 7115 RVA: 0x000AE47C File Offset: 0x000AC67C
	public TimeStamp(float timeSent, int ID)
	{
		this.timeSent = timeSent;
		this.ID = ID;
		this.timeArrived = -1f;
	}

	// Token: 0x06001BCC RID: 7116 RVA: 0x000AE497 File Offset: 0x000AC697
	public float GetPing()
	{
		return this.timeArrived - this.timeSent;
	}

	// Token: 0x040014AD RID: 5293
	public float timeSent;

	// Token: 0x040014AE RID: 5294
	public float timeArrived;

	// Token: 0x040014AF RID: 5295
	public int ID;
}
