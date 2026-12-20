using System;

// Token: 0x02000651 RID: 1617
public class UICharInfoEffectItem : UIEffectItem
{
	// Token: 0x06002A1D RID: 10781 RVA: 0x000F70F8 File Offset: 0x000F52F8
	public override void SetItem(Effect newEffect, bool forceLarge = false)
	{
		base.SetItem(newEffect, forceLarge);
		string text = newEffect.template.isHarmful ? "[FF0707]" : "[077007]";
		this.lblDesc.text = string.Concat(new string[]
		{
			text,
			newEffect.template.name,
			":[-] [000000]",
			newEffect.template.desc,
			"[-]"
		});
	}

	// Token: 0x06002A1E RID: 10782 RVA: 0x000F716D File Offset: 0x000F536D
	public new void OnTooltip(bool show)
	{
		if (show)
		{
			Tooltip.ShowAtPosition(this.effect.template.ToolTipText, UIGame.Instance.MouseToolTipPosition, UIWidget.Pivot.TopRight);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x040027E0 RID: 10208
	public UILabel lblDesc;
}
