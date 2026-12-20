using System;

// Token: 0x02000083 RID: 131
public class IAPlayerStateRequiredCore : IARequiredCore
{
	// Token: 0x060002C8 RID: 712 RVA: 0x00011294 File Offset: 0x0000F494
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

	// Token: 0x04000240 RID: 576
	public byte State;
}
