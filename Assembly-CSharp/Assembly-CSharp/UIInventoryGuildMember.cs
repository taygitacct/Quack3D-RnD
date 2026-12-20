using System;
using UnityEngine;

// Token: 0x02000686 RID: 1670
public class UIInventoryGuildMember : UIItem
{
	// Token: 0x06002DB1 RID: 11697 RVA: 0x00122B08 File Offset: 0x00120D08
	public void Init(GuildMember guildMemberData)
	{
		this.guildMember = guildMemberData;
		this.GuildRole(guildMemberData.GuildRole);
		this.UpdateStatus();
		this.NameLabel.text = this.guildMember.Name;
		this.InfoLabel.text = this.guildMember.MapDisplayName;
		this.Level.text = "Level " + this.guildMember.Level.ToString();
	}

	// Token: 0x06002DB2 RID: 11698 RVA: 0x00122B80 File Offset: 0x00120D80
	private void GuildRole(GuildRole role)
	{
		this.Check.spriteName = "";
		this.Check.gameObject.SetActive(true);
		switch (role)
		{
		case global::GuildRole.Member:
			this.Check.spriteName = "icon_guild_badge_04";
			return;
		case global::GuildRole.Officer:
			this.Check.spriteName = "icon_guild_badge_02";
			return;
		case global::GuildRole.Leader:
			this.Check.spriteName = "icon_guild_badge_01";
			return;
		default:
			return;
		}
	}

	// Token: 0x06002DB3 RID: 11699 RVA: 0x00122BF4 File Offset: 0x00120DF4
	private void UpdateStatus()
	{
		this.Online.enabled = (this.guildMember.ID != Session.MyPlayerData.ID);
		this.OnlineRing.enabled = (this.guildMember.ID != Session.MyPlayerData.ID);
		if (this.guildMember.IsOnline)
		{
			this.Online.color = new Color32(10, 165, 62, byte.MaxValue);
			this.OnlineRing.color = new Color32(10, 165, 62, byte.MaxValue);
			this.NameLabel.color = this.Online_Text;
			this.Level.color = this.Online_Text;
			this.InfoLabel.color = this.Online_Text;
			this.lblLastOnline.gameObject.SetActive(false);
			return;
		}
		this.Online.color = new Color32(111, 111, 111, byte.MaxValue);
		this.OnlineRing.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.NameLabel.color = this.Offline_Text;
		this.Level.color = this.Offline_Text;
		this.InfoLabel.color = this.Offline_Text;
		this.lblLastOnline.text = "Last Online: ";
		TimeSpan timeSpan = DateTime.UtcNow - this.guildMember.LastOnlineDate;
		if (timeSpan.TotalDays >= 365.0)
		{
			UILabel uilabel = this.lblLastOnline;
			uilabel.text += "over a year ago";
			return;
		}
		if (timeSpan.TotalDays >= 2.0)
		{
			UILabel uilabel2 = this.lblLastOnline;
			uilabel2.text = uilabel2.text + ((int)Math.Floor(timeSpan.TotalDays)).ToString() + " days ago";
			return;
		}
		if (timeSpan.TotalHours >= 2.0)
		{
			UILabel uilabel3 = this.lblLastOnline;
			uilabel3.text = uilabel3.text + ((int)Math.Floor(timeSpan.TotalHours)).ToString() + " hours ago";
			return;
		}
		UILabel uilabel4 = this.lblLastOnline;
		uilabel4.text = uilabel4.text + ((int)Math.Floor(timeSpan.TotalMinutes)).ToString() + " minutes ago";
	}

	// Token: 0x04002B91 RID: 11153
	public UISprite Check;

	// Token: 0x04002B92 RID: 11154
	public UILabel Level;

	// Token: 0x04002B93 RID: 11155
	public UILabel lblLastOnline;

	// Token: 0x04002B94 RID: 11156
	public UISprite Online;

	// Token: 0x04002B95 RID: 11157
	public UISprite OnlineRing;

	// Token: 0x04002B96 RID: 11158
	public GuildMember guildMember;

	// Token: 0x04002B97 RID: 11159
	private readonly Color32 Online_Text = new Color32(0, 0, 0, byte.MaxValue);

	// Token: 0x04002B98 RID: 11160
	private readonly Color32 Offline_Text = new Color32(90, 90, 90, 155);
}
