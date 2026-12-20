using System;
using StatCurves;
using UnityEngine;

namespace Assets.Scripts.UI
{
	// Token: 0x020007B4 RID: 1972
	public class UIClassGloryItem : UIItem
	{
		// Token: 0x0600382F RID: 14383 RVA: 0x00184F59 File Offset: 0x00183159
		public void Init(CombatClass combatClass)
		{
			this.combatClass = combatClass;
			this.Refresh();
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x00184F68 File Offset: 0x00183168
		public void Refresh()
		{
			this.Icon.spriteName = this.combatClass.Icon;
			CharClass charClass = this.combatClass.ToCharClass();
			if (Session.MyPlayerData.OwnsClass(this.combatClass.ID))
			{
				this.Icon.color = Color.white;
				float num;
				float num2;
				if (charClass.ClassGloryRank < 2)
				{
					num = (float)charClass.ClassGlory;
					num2 = (float)ClassRanks.GetGloryToRankUp(charClass.ClassGloryRank);
				}
				else
				{
					num = (float)(charClass.ClassGlory - ClassRanks.GetGloryToRankUp(charClass.ClassGloryRank - 1));
					num2 = (float)(ClassRanks.GetGloryToRankUp(charClass.ClassGloryRank) - ClassRanks.GetGloryToRankUp(charClass.ClassGloryRank - 1));
				}
				this.glorySlider.value = num / num2;
				this.gloryLabel.text = num.ToString() + " / " + num2.ToString();
				this.gloryRank.text = charClass.ClassGloryRank.ToString();
				return;
			}
			this.Icon.color = Color.gray;
			this.Background.color = Color.gray;
			this.IconForeground.color = Color.gray;
		}

		// Token: 0x04003661 RID: 13921
		public UISlider glorySlider;

		// Token: 0x04003662 RID: 13922
		public UILabel gloryLabel;

		// Token: 0x04003663 RID: 13923
		public UILabel gloryRank;

		// Token: 0x04003664 RID: 13924
		public UISprite gloryXpIcon;

		// Token: 0x04003665 RID: 13925
		public int ID;

		// Token: 0x04003666 RID: 13926
		public CombatClass combatClass;

		// Token: 0x04003667 RID: 13927
		public Color32 ColorOwned;
	}
}
