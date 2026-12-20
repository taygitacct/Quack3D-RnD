using System;

// Token: 0x02000112 RID: 274
public class IAPlayerStateRequired : InteractionRequirement
{
	// Token: 0x0600048F RID: 1167 RVA: 0x00016334 File Offset: 0x00014534
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		Player me = Entities.Instance.me;
		if (me == null)
		{
			return false;
		}
		bool flag = me.serverState == Entity.State.Dead;
		return (flag && this.State == 0) || (!flag && this.State > 0);
	}

	// Token: 0x0400037E RID: 894
	public byte State;
}
