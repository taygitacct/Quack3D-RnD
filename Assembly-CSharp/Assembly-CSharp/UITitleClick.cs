using System;
using UnityEngine;

// Token: 0x02000617 RID: 1559
public class UITitleClick : MonoBehaviour
{
	// Token: 0x060027A9 RID: 10153 RVA: 0x000E9D12 File Offset: 0x000E7F12
	private void OnClick()
	{
		this.badge.isNew = false;
		this.ShowNotif();
		this.UITitles.SetTitle(this);
	}

	// Token: 0x060027AA RID: 10154 RVA: 0x000E9D34 File Offset: 0x000E7F34
	public void OnTooltip(bool show)
	{
		if (this.badge == null)
		{
			return;
		}
		if (show)
		{
			Tooltip.ShowAtMousePosition(this.badge.ToolTipText, UIWidget.Pivot.BottomRight, null);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x060027AB RID: 10155 RVA: 0x000E9D6D File Offset: 0x000E7F6D
	public void ShowNotif()
	{
		if (this.IconNew != null)
		{
			this.IconNew.gameObject.SetActive(this.badge.isNew);
		}
	}

	// Token: 0x0400258A RID: 9610
	public Badge badge;

	// Token: 0x0400258B RID: 9611
	public UITitles UITitles;

	// Token: 0x0400258C RID: 9612
	public GameObject Lock;

	// Token: 0x0400258D RID: 9613
	public GameObject CheckMark;

	// Token: 0x0400258E RID: 9614
	public UISprite BG;

	// Token: 0x0400258F RID: 9615
	public UILabel Title;

	// Token: 0x04002590 RID: 9616
	public UISprite IconNew;
}
