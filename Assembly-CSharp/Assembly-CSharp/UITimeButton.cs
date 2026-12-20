using System;
using UnityEngine;

// Token: 0x02000787 RID: 1927
public class UITimeButton : MonoBehaviour
{
	// Token: 0x060037B3 RID: 14259 RVA: 0x0018418F File Offset: 0x0018238F
	public void OnClick()
	{
		this.ShowPanel();
		this.HideButton();
	}

	// Token: 0x060037B4 RID: 14260 RVA: 0x0018419D File Offset: 0x0018239D
	public void OnHover(bool isOver)
	{
		base.GetComponent<UIWidget>().alpha = (isOver ? 1f : 0.6f);
	}

	// Token: 0x060037B5 RID: 14261 RVA: 0x001841B9 File Offset: 0x001823B9
	public void ShowButton()
	{
		base.gameObject.SetActive(true);
	}

	// Token: 0x060037B6 RID: 14262 RVA: 0x001841C7 File Offset: 0x001823C7
	public void HideButton()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060037B7 RID: 14263 RVA: 0x001841D5 File Offset: 0x001823D5
	private void ShowPanel()
	{
		this.timePanel.TurnOn();
	}

	// Token: 0x040035D1 RID: 13777
	public UITimePanel timePanel;

	// Token: 0x040035D2 RID: 13778
	public UISprite timeRadial;
}
