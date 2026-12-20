using System;
using UnityEngine;

// Token: 0x02000685 RID: 1669
public class UIInventoryFriend : UIItem
{
	// Token: 0x06002DAE RID: 11694 RVA: 0x00122980 File Offset: 0x00120B80
	public void Init(FriendData friend)
	{
		this.Friend = friend;
		this.UpdateStatus();
		this.Check.gameObject.SetActive(false);
		this.NameLabel.text = this.Friend.strName;
		this.InfoLabel.text = this.Friend.MapDisplayName;
		this.Level.text = "Level " + this.Friend.Level.ToString();
	}

	// Token: 0x06002DAF RID: 11695 RVA: 0x001229FC File Offset: 0x00120BFC
	private void UpdateStatus()
	{
		if (!this.Friend.IsOnline)
		{
			this.Online.color = new Color32(111, 111, 111, byte.MaxValue);
			this.OnlineRing.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			this.NameLabel.color = this.Offline_Color;
			this.Level.color = this.Offline_Color;
			this.InfoLabel.color = this.Offline_Color;
		}
		if (!this.Friend.OnSameServer)
		{
			this.Online.width = (this.Online.height = 15);
			this.OnlineRing.width = (this.OnlineRing.height = 16);
		}
	}

	// Token: 0x04002B8B RID: 11147
	public UISprite Check;

	// Token: 0x04002B8C RID: 11148
	public FriendData Friend;

	// Token: 0x04002B8D RID: 11149
	public UILabel Level;

	// Token: 0x04002B8E RID: 11150
	public UISprite Online;

	// Token: 0x04002B8F RID: 11151
	public UISprite OnlineRing;

	// Token: 0x04002B90 RID: 11152
	private readonly Color32 Offline_Color = new Color32(90, 90, 90, 155);
}
