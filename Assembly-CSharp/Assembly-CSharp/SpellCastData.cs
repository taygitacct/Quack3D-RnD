using System;
using System.Collections.Generic;
using Assets.Scripts.Game;
using Newtonsoft.Json;

// Token: 0x0200034C RID: 844
public class SpellCastData
{
	// Token: 0x06001CC2 RID: 7362 RVA: 0x000B2F71 File Offset: 0x000B1171
	public void Init(SpellTemplate spellT)
	{
		this.spellT = spellT;
		this.spellTemplateID = spellT.ID;
	}

	// Token: 0x040015DE RID: 5598
	[JsonIgnore]
	public SpellTemplate spellT;

	// Token: 0x040015DF RID: 5599
	public int spellTemplateID;

	// Token: 0x040015E0 RID: 5600
	public int npcSpellID;

	// Token: 0x040015E1 RID: 5601
	public float chargeTime;

	// Token: 0x040015E2 RID: 5602
	public float channelTime;

	// Token: 0x040015E3 RID: 5603
	public float ts;

	// Token: 0x040015E4 RID: 5604
	public SpellCastData.State state;

	// Token: 0x040015E5 RID: 5605
	public List<AoeLocation> aoeLocations = new List<AoeLocation>();

	// Token: 0x02000B20 RID: 2848
	public enum State
	{
		// Token: 0x040044B2 RID: 17586
		None,
		// Token: 0x040044B3 RID: 17587
		Charging,
		// Token: 0x040044B4 RID: 17588
		Channeling
	}
}
