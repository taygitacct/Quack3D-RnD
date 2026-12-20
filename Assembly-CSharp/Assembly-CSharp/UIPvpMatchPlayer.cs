using System;
using UnityEngine;

// Token: 0x0200076A RID: 1898
public class UIPvpMatchPlayer : MonoBehaviour
{
	// Token: 0x0600371C RID: 14108 RVA: 0x00181C84 File Offset: 0x0017FE84
	public void Init(string name, string icon, bool isMe)
	{
		if (!this.resourcesLoaded)
		{
			this.LoadResources();
		}
		this.playerName.text = name;
		if (string.IsNullOrEmpty(icon))
		{
			this.classIcon.gameObject.SetActive(false);
		}
		else
		{
			this.classIcon.gameObject.SetActive(true);
			this.classIcon.spriteName = icon;
		}
		this.background.color = (isMe ? this.backgroundMe : this.backgroundDefault);
	}

	// Token: 0x0600371D RID: 14109 RVA: 0x00181CFF File Offset: 0x0017FEFF
	private void LoadResources()
	{
		this.backgroundDefault = this.background.color;
		this.resourcesLoaded = true;
	}

	// Token: 0x040034FB RID: 13563
	private readonly Color backgroundMe = new Color(1f, 0.7f, 0.3f, 0.6f);

	// Token: 0x040034FC RID: 13564
	[SerializeField]
	private UILabel playerName;

	// Token: 0x040034FD RID: 13565
	[SerializeField]
	private UISprite background;

	// Token: 0x040034FE RID: 13566
	[SerializeField]
	private UISprite classIcon;

	// Token: 0x040034FF RID: 13567
	private Color backgroundDefault;

	// Token: 0x04003500 RID: 13568
	private bool resourcesLoaded;
}
