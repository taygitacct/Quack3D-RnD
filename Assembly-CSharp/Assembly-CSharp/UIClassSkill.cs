using System;
using UnityEngine;

// Token: 0x02000659 RID: 1625
public class UIClassSkill : MonoBehaviour
{
	// Token: 0x06002A4D RID: 10829 RVA: 0x000F810D File Offset: 0x000F630D
	public void Init(SpellTemplate spellT)
	{
		this.labelName.text = spellT.name;
		this.labelDescription.text = spellT.desc;
		this.sprite.spriteName = spellT.Icon;
		this.spellT = spellT;
	}

	// Token: 0x06002A4E RID: 10830 RVA: 0x000F8149 File Offset: 0x000F6349
	public void OnTooltip(bool show)
	{
		if (show)
		{
			Tooltip.ShowAtPosition(this.spellT.ToolTipText, UIGame.Instance.FixedToolTipPosition, UIWidget.Pivot.BottomRight);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x04002817 RID: 10263
	public UILabel labelName;

	// Token: 0x04002818 RID: 10264
	public UILabel labelDescription;

	// Token: 0x04002819 RID: 10265
	public UISprite sprite;

	// Token: 0x0400281A RID: 10266
	public SpellTemplate spellT;
}
