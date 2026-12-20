using System;
using System.Collections.Generic;

// Token: 0x0200033C RID: 828
public class CasterSequencedEvent : SequencedEvent
{
	// Token: 0x0400157C RID: 5500
	public string animLabel;

	// Token: 0x0400157D RID: 5501
	public float length;

	// Token: 0x0400157E RID: 5502
	public List<Entity> targets;

	// Token: 0x0400157F RID: 5503
	public float castSpeed = 1f;

	// Token: 0x04001580 RID: 5504
	public SpellTemplate spellT;
}
