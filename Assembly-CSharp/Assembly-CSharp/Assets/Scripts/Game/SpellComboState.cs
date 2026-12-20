using System;
using Newtonsoft.Json;

namespace Assets.Scripts.Game
{
	// Token: 0x02000806 RID: 2054
	public class SpellComboState
	{
		// Token: 0x060038D4 RID: 14548 RVA: 0x00186730 File Offset: 0x00184930
		public int Get(int spellID)
		{
			SpellTemplate baseSpell = SpellTemplates.GetBaseSpell(spellID);
			if (baseSpell == null)
			{
				return 0;
			}
			if (baseSpell.isAA)
			{
				return this.autoAttackCombo;
			}
			if (this.lastSpellID == spellID)
			{
				return this.spellCombo;
			}
			return 0;
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x00186769 File Offset: 0x00184969
		public void ResetCombos()
		{
			this.ResetAutoAttackCombo();
			this.ResetSpellCombo();
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x00186777 File Offset: 0x00184977
		private void ResetAutoAttackCombo()
		{
			this.autoAttackCombo = 0;
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x00186780 File Offset: 0x00184980
		private void ResetSpellCombo()
		{
			this.spellCombo = 0;
			this.lastSpellID = 0;
		}

		// Token: 0x0400376D RID: 14189
		[JsonProperty]
		private int autoAttackCombo;

		// Token: 0x0400376E RID: 14190
		[JsonProperty]
		private int spellCombo;

		// Token: 0x0400376F RID: 14191
		[JsonProperty]
		private int lastSpellID;
	}
}
