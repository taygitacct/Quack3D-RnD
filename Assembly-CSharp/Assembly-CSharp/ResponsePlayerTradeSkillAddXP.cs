using System;
using StatCurves;

// Token: 0x02000543 RID: 1347
public class ResponsePlayerTradeSkillAddXP : Response
{
	// Token: 0x0600220B RID: 8715 RVA: 0x000CBB95 File Offset: 0x000C9D95
	public ResponsePlayerTradeSkillAddXP()
	{
		this.type = 17;
		this.cmd = 28;
	}

	// Token: 0x0600220C RID: 8716 RVA: 0x000CBBAD File Offset: 0x000C9DAD
	public ResponsePlayerTradeSkillAddXP(TradeSkillType tradeSkillType, int xpFinal, int xpGained)
	{
		this.type = 17;
		this.cmd = 28;
		this.tradeSkillType = tradeSkillType;
		this.xpFinal = xpFinal;
		this.xpGained = xpGained;
	}

	// Token: 0x04001F19 RID: 7961
	public TradeSkillType tradeSkillType;

	// Token: 0x04001F1A RID: 7962
	public int xpFinal;

	// Token: 0x04001F1B RID: 7963
	public int xpGained;
}
