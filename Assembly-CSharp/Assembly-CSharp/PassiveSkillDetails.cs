using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020005FD RID: 1533
public class PassiveSkillDetails : MonoBehaviour
{
	// Token: 0x060026CB RID: 9931 RVA: 0x000E501C File Offset: 0x000E321C
	public void Init(int effectID)
	{
		this.effectT = EffectTemplates.GetBaseEffect(effectID);
		this.Icon.spriteName = "Icon-Passive";
		this.PassiveName.text = this.effectT.name;
		this.PassiveDescription.text = this.effectT.desc;
	}

	// Token: 0x060026CC RID: 9932 RVA: 0x000E5071 File Offset: 0x000E3271
	public void OnTooltip(bool show)
	{
		if (show)
		{
			Tooltip.ShowAtPosition(this.effectT.ToolTipText, UIGame.Instance.FixedToolTipPosition, UIWidget.Pivot.BottomRight);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x040024AB RID: 9387
	public UISprite Icon;

	// Token: 0x040024AC RID: 9388
	public UILabel PassiveName;

	// Token: 0x040024AD RID: 9389
	public UILabel PassiveDescription;

	// Token: 0x040024AE RID: 9390
	private EffectTemplate effectT;
}
