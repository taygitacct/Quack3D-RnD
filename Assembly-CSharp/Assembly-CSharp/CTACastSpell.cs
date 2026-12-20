using System;
using UnityEngine;

// Token: 0x02000096 RID: 150
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Cast Spell")]
public class CTACastSpell : ClientTriggerAction
{
	// Token: 0x06000303 RID: 771 RVA: 0x00011DB8 File Offset: 0x0000FFB8
	protected override void OnExecute()
	{
		SpellTemplate spellT = SpellTemplates.Get(this.SpellID, Entities.Instance.me.effects, Entities.Instance.me.ScaledClassRank, Entities.Instance.me.EquippedClassID, Entities.Instance.me.comboState.Get(this.SpellID));
		Game.Instance.combat.TryCastSpell(spellT, true);
	}

	// Token: 0x04000269 RID: 617
	public int SpellID;
}
