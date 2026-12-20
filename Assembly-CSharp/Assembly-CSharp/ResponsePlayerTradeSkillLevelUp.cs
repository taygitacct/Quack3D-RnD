using System;
using StatCurves;

// Token: 0x02000544 RID: 1348
public class ResponsePlayerTradeSkillLevelUp : Response
{
	// Token: 0x0600220D RID: 8717 RVA: 0x000CBBDA File Offset: 0x000C9DDA
	public ResponsePlayerTradeSkillLevelUp()
	{
		this.type = 17;
		this.cmd = 29;
	}

	// Token: 0x04001F1C RID: 7964
	public int playerID;

	// Token: 0x04001F1D RID: 7965
	public TradeSkillType tradeSkillType;

	// Token: 0x04001F1E RID: 7966
	public int level;

	// Token: 0x04001F1F RID: 7967
	public int xp;

	// Token: 0x04001F20 RID: 7968
	public int xpToLevel;
}
