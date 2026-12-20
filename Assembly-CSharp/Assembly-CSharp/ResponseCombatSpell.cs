using System;
using System.Collections.Generic;
using Assets.Scripts.Game;

// Token: 0x020004C6 RID: 1222
public class ResponseCombatSpell : Response
{
	// Token: 0x04001D4B RID: 7499
	public int ID;

	// Token: 0x04001D4C RID: 7500
	public int code;

	// Token: 0x04001D4D RID: 7501
	public ResponseCombatSpellType rcst;

	// Token: 0x04001D4E RID: 7502
	public Entity.Type casterType;

	// Token: 0x04001D4F RID: 7503
	public int casterID;

	// Token: 0x04001D50 RID: 7504
	public int spellTemplateID;

	// Token: 0x04001D51 RID: 7505
	public List<int> pulseActionIds = new List<int>();

	// Token: 0x04001D52 RID: 7506
	public float gcdLength;

	// Token: 0x04001D53 RID: 7507
	public float cooldown;

	// Token: 0x04001D54 RID: 7508
	public float timeStamp;

	// Token: 0x04001D55 RID: 7509
	public SpellComboState comboState;

	// Token: 0x04001D56 RID: 7510
	public SpellCastData spellCastData;

	// Token: 0x04001D57 RID: 7511
	public List<ComEntityUpdate> entityUpdates = new List<ComEntityUpdate>();

	// Token: 0x04001D58 RID: 7512
	public string messageWarning;
}
