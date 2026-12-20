using System;

// Token: 0x02000567 RID: 1383
public class SpellCooldown
{
	// Token: 0x06002233 RID: 8755 RVA: 0x000CBF1A File Offset: 0x000CA11A
	public SpellCooldown()
	{
	}

	// Token: 0x06002234 RID: 8756 RVA: 0x000CBF22 File Offset: 0x000CA122
	public SpellCooldown(int spellID, float timeStamp, float cooldown)
	{
		this.spellID = spellID;
		this.timeStamp = timeStamp;
		this.cooldown = cooldown;
	}

	// Token: 0x04001F7E RID: 8062
	public int spellID;

	// Token: 0x04001F7F RID: 8063
	public float timeStamp;

	// Token: 0x04001F80 RID: 8064
	public float cooldown;
}
