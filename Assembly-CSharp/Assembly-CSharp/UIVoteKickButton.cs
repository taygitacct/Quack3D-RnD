using System;
using UnityEngine;

// Token: 0x02000788 RID: 1928
public class UIVoteKickButton : MonoBehaviour
{
	// Token: 0x060037B9 RID: 14265 RVA: 0x001841EA File Offset: 0x001823EA
	public void OnClick()
	{
		this.ShowPanel();
		this.HideButton();
	}

	// Token: 0x060037BA RID: 14266 RVA: 0x001841F8 File Offset: 0x001823F8
	public void OnHover(bool isOver)
	{
		base.GetComponent<UIWidget>().alpha = (isOver ? 1f : 0.6f);
	}

	// Token: 0x060037BB RID: 14267 RVA: 0x00184214 File Offset: 0x00182414
	public void ShowButton()
	{
		base.gameObject.SetActive(true);
	}

	// Token: 0x060037BC RID: 14268 RVA: 0x00184222 File Offset: 0x00182422
	public void HideButton()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060037BD RID: 14269 RVA: 0x00184230 File Offset: 0x00182430
	private void ShowPanel()
	{
		this.voteKick.Init(this.playerName, this);
	}

	// Token: 0x040035D3 RID: 13779
	public UIVoteKick voteKick;

	// Token: 0x040035D4 RID: 13780
	public UISprite timeRadial;

	// Token: 0x040035D5 RID: 13781
	[NonSerialized]
	public string playerName;
}
