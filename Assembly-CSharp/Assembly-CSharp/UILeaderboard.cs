using System;
using System.Linq;
using UnityEngine;

// Token: 0x020006E4 RID: 1764
public class UILeaderboard : UIMenuWindow
{
	// Token: 0x17000500 RID: 1280
	// (get) Token: 0x06003394 RID: 13204 RVA: 0x0016A95F File Offset: 0x00168B5F
	// (set) Token: 0x06003395 RID: 13205 RVA: 0x0016A966 File Offset: 0x00168B66
	public static UILeaderboard Instance { get; private set; }

	// Token: 0x06003396 RID: 13206 RVA: 0x0016A970 File Offset: 0x00168B70
	public static void Load(int leaderboardID)
	{
		if (UILeaderboard.Instance == null)
		{
			UILeaderboard.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Leaderboard"), UIManager.Instance.transform).GetComponent<UILeaderboard>();
			UILeaderboard.Instance.Init();
			Game.Instance.SendLeaderboardRefreshRequest(leaderboardID);
		}
	}

	// Token: 0x06003397 RID: 13207 RVA: 0x0016A9C2 File Offset: 0x00168BC2
	protected override void Init()
	{
		base.Init();
		this.Setup();
	}

	// Token: 0x06003398 RID: 13208 RVA: 0x0016A9D0 File Offset: 0x00168BD0
	protected virtual void Setup()
	{
		this.LeaderboardListRowTemplate.SetActive(false);
		this.LeaderboardListTable.Reposition();
		AudioManager.PlaySfx("UI_Bag_Open");
	}

	// Token: 0x06003399 RID: 13209 RVA: 0x0016A9F3 File Offset: 0x00168BF3
	public override void Close()
	{
		base.Close();
		AudioManager.PlaySfx("UI_Bag_Close");
	}

	// Token: 0x0600339A RID: 13210 RVA: 0x0016AA08 File Offset: 0x00168C08
	public void Refresh(Leaderboard leaderboard, bool shouldReset = true)
	{
		if (leaderboard.type == Leaderboard.LeadboardType.Cr1tikalSpeedrun)
		{
			leaderboard.data = (from x in leaderboard.data
			orderby x.score
			select x).ToList<LeaderboardData>();
		}
		else
		{
			leaderboard.data = (from x in leaderboard.data
			orderby x.score descending
			select x).ToList<LeaderboardData>();
		}
		this.windowTitle.text = leaderboard.type.ToString();
		bool flag = false;
		for (int i = 0; i < leaderboard.data.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.LeaderboardListRowTemplate, this.LeaderboardListTable.transform);
			gameObject.SetActive(true);
			if (flag)
			{
				gameObject.GetComponent<UILeaderboardDetails>().backgrounds[0].GetComponent<UISprite>().color = gameObject.GetComponent<UILeaderboardDetails>().colors[2];
				gameObject.GetComponent<UILeaderboardDetails>().backgrounds[1].GetComponent<UISprite>().color = gameObject.GetComponent<UILeaderboardDetails>().colors[3];
				gameObject.GetComponent<UILeaderboardDetails>().backgrounds[2].GetComponent<UISprite>().color = gameObject.GetComponent<UILeaderboardDetails>().colors[3];
			}
			else
			{
				gameObject.GetComponent<UILeaderboardDetails>().backgrounds[0].GetComponent<UISprite>().color = gameObject.GetComponent<UILeaderboardDetails>().colors[0];
				gameObject.GetComponent<UILeaderboardDetails>().backgrounds[1].GetComponent<UISprite>().color = gameObject.GetComponent<UILeaderboardDetails>().colors[1];
				gameObject.GetComponent<UILeaderboardDetails>().backgrounds[2].GetComponent<UISprite>().color = gameObject.GetComponent<UILeaderboardDetails>().colors[1];
			}
			if (i < 3)
			{
				gameObject.GetComponent<UILeaderboardDetails>().sprites[i].SetActive(true);
				gameObject.GetComponent<UILeaderboardDetails>().rank.gameObject.SetActive(false);
			}
			else
			{
				gameObject.GetComponent<UILeaderboardDetails>().rank.text = (i + 1).ToString() + ".";
			}
			gameObject.GetComponent<UILeaderboardDetails>().name.text = leaderboard.data[i].charName;
			gameObject.GetComponent<UILeaderboardDetails>().score.text = (leaderboard.data[i].score.ToString() ?? "");
			if (leaderboard.data[i].charName == Entities.Instance.me.name)
			{
				gameObject.GetComponent<UILeaderboardDetails>().name.text = "[FFFFFF]" + gameObject.GetComponent<UILeaderboardDetails>().name.text;
				gameObject.GetComponent<UILeaderboardDetails>().rank.text = "[FFFFFF]" + gameObject.GetComponent<UILeaderboardDetails>().rank.text;
				gameObject.GetComponent<UILeaderboardDetails>().score.text = "[FFFFFF]" + gameObject.GetComponent<UILeaderboardDetails>().score.text;
				gameObject.GetComponent<UILeaderboardDetails>().backgrounds[0].GetComponent<UISprite>().color = gameObject.GetComponent<UILeaderboardDetails>().colors[4];
				gameObject.GetComponent<UILeaderboardDetails>().backgrounds[1].GetComponent<UISprite>().color = gameObject.GetComponent<UILeaderboardDetails>().colors[5];
				gameObject.GetComponent<UILeaderboardDetails>().backgrounds[2].GetComponent<UISprite>().color = gameObject.GetComponent<UILeaderboardDetails>().colors[5];
			}
			else
			{
				gameObject.GetComponent<UILeaderboardDetails>().name.text = "[2A1610]" + gameObject.GetComponent<UILeaderboardDetails>().name.text;
				gameObject.GetComponent<UILeaderboardDetails>().rank.text = "[2A1610]" + gameObject.GetComponent<UILeaderboardDetails>().rank.text;
				gameObject.GetComponent<UILeaderboardDetails>().score.text = "[2A1610]" + gameObject.GetComponent<UILeaderboardDetails>().score.text;
			}
			flag = !flag;
		}
		this.currentPlayer.name.text = Entities.Instance.me.name;
		this.LeaderboardListTable.Reposition();
		this.scrollView.ResetPosition();
		if (shouldReset)
		{
			this.LeaderboardListScroll.ResetPosition();
			return;
		}
		this.LeaderboardListScroll.InvalidateBounds();
	}

	// Token: 0x0600339B RID: 13211 RVA: 0x0016AE70 File Offset: 0x00169070
	public void updatePlayerScore(int playerPos, int score)
	{
		this.currentPlayer.score.text = (score.ToString() ?? "");
		if (playerPos < 3 && playerPos > 0)
		{
			this.currentPlayer.sprites[playerPos - 1].SetActive(true);
			this.currentPlayer.rank.gameObject.SetActive(false);
			return;
		}
		if (playerPos <= 0)
		{
			this.currentPlayer.rank.text = "N/A";
			return;
		}
		this.currentPlayer.rank.text = playerPos.ToString() + ".";
	}

	// Token: 0x0600339C RID: 13212 RVA: 0x0016AF0C File Offset: 0x0016910C
	protected override void Destroy()
	{
		base.Destroy();
		UILeaderboard.Instance = null;
	}

	// Token: 0x0400317F RID: 12671
	public GameObject LeaderboardListRowTemplate;

	// Token: 0x04003180 RID: 12672
	public UITable LeaderboardListTable;

	// Token: 0x04003181 RID: 12673
	public UIScrollView LeaderboardListScroll;

	// Token: 0x04003182 RID: 12674
	public UILabel windowTitle;

	// Token: 0x04003183 RID: 12675
	public UIScrollView scrollView;

	// Token: 0x04003184 RID: 12676
	public UILeaderboardDetails currentPlayer;
}
