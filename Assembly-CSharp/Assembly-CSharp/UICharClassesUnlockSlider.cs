using System;
using UnityEngine;

// Token: 0x0200064D RID: 1613
public class UICharClassesUnlockSlider : MonoBehaviour
{
	// Token: 0x060029D7 RID: 10711 RVA: 0x000F4394 File Offset: 0x000F2594
	public void Refresh(CharClass charClass)
	{
		CombatClass combatClass = charClass.ToCombatClass();
		int classTokenID = combatClass.ClassTokenID;
		int inventoryItemCount = Session.MyPlayerData.GetInventoryItemCount(classTokenID);
		int classTokenCost = combatClass.ClassTokenCost;
		float num = (float)inventoryItemCount / (float)classTokenCost;
		if (num > 1f)
		{
			num = 1f;
		}
		float num2 = (float)this.SliderBackground.width * num;
		this.SliderFill.width = (int)num2;
		this.TokenIcon.spriteName = combatClass.Icon;
		this.TokenLabel.text = charClass.ToCombatClass().Name + " Tokens";
		this.ProgressLabel.text = inventoryItemCount.ToString() + "/" + classTokenCost.ToString();
	}

	// Token: 0x04002778 RID: 10104
	public UISprite SliderFill;

	// Token: 0x04002779 RID: 10105
	public UISprite SliderBackground;

	// Token: 0x0400277A RID: 10106
	public UISprite TokenIcon;

	// Token: 0x0400277B RID: 10107
	public UILabel TokenLabel;

	// Token: 0x0400277C RID: 10108
	public UILabel ProgressLabel;
}
