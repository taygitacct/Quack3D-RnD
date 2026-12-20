using System;
using UnityEngine;

// Token: 0x02000672 RID: 1650
public class UIGuildLeaderboardItem : UIItem
{
	// Token: 0x06002C6B RID: 11371 RVA: 0x0011A180 File Offset: 0x00118380
	public void Init(GuildLeaderboardEntry guildLeaderboardEntry, int rank)
	{
		this.ItemNameLabel.text = guildLeaderboardEntry.Name;
		this.XPLabel.text = "XP: " + guildLeaderboardEntry.XP.ToString("n0");
		if (this.RankLabel != null)
		{
			this.RankLabel.gameObject.SetActive(false);
			this.firstIcon.SetActive(false);
			this.secondIcon.SetActive(false);
			this.thirdIcon.SetActive(false);
		}
		if (rank == 0)
		{
			this.dotIcon.SetActive(true);
			return;
		}
		if (rank == 1)
		{
			this.firstIcon.SetActive(true);
			return;
		}
		if (rank == 2)
		{
			this.secondIcon.SetActive(true);
			return;
		}
		if (rank == 3)
		{
			this.thirdIcon.SetActive(true);
			return;
		}
		this.RankLabel.gameObject.SetActive(true);
		this.RankLabel.text = rank.ToString();
	}

	// Token: 0x04002A60 RID: 10848
	public UILabel ItemNameLabel;

	// Token: 0x04002A61 RID: 10849
	public UILabel XPLabel;

	// Token: 0x04002A62 RID: 10850
	public UILabel RankLabel;

	// Token: 0x04002A63 RID: 10851
	public GameObject firstIcon;

	// Token: 0x04002A64 RID: 10852
	public GameObject secondIcon;

	// Token: 0x04002A65 RID: 10853
	public GameObject thirdIcon;

	// Token: 0x04002A66 RID: 10854
	public GameObject dotIcon;
}
