using System;
using UnityEngine;

// Token: 0x02000771 RID: 1905
public class UIPvpMatchScreen : MonoBehaviour
{
	// Token: 0x1700051E RID: 1310
	// (get) Token: 0x06003742 RID: 14146 RVA: 0x00182481 File Offset: 0x00180681
	public static UIPvpMatchScreen Instance
	{
		get
		{
			return UIPvpMatchScreen.instance;
		}
	}

	// Token: 0x06003743 RID: 14147 RVA: 0x00182488 File Offset: 0x00180688
	public void Awake()
	{
		UIPvpMatchScreen.instance = this;
		UIPvpMatchTitle uipvpMatchTitle = this.title;
		uipvpMatchTitle.Displayed = (Action)Delegate.Combine(uipvpMatchTitle.Displayed, new Action(this.OnTitleDisplayed));
	}

	// Token: 0x06003744 RID: 14148 RVA: 0x001824B7 File Offset: 0x001806B7
	public void OnDestroy()
	{
		UIPvpMatchTitle uipvpMatchTitle = this.title;
		uipvpMatchTitle.Displayed = (Action)Delegate.Remove(uipvpMatchTitle.Displayed, new Action(this.OnTitleDisplayed));
	}

	// Token: 0x06003745 RID: 14149 RVA: 0x001824E0 File Offset: 0x001806E0
	public void Init(PvpMatchInfo matchInfo, PvpRewardInfo rewardInfo)
	{
		this.Hide();
		this.title.Show(matchInfo.isWinner);
		this.scoreboard.Init(matchInfo, rewardInfo);
	}

	// Token: 0x06003746 RID: 14150 RVA: 0x00182506 File Offset: 0x00180706
	public void Hide()
	{
		this.title.Hide();
		this.scoreboard.Hide();
	}

	// Token: 0x06003747 RID: 14151 RVA: 0x0018251E File Offset: 0x0018071E
	private void OnTitleDisplayed()
	{
		Game.Instance.DisableMovementController();
		this.scoreboard.Show();
	}

	// Token: 0x04003532 RID: 13618
	private static UIPvpMatchScreen instance;

	// Token: 0x04003533 RID: 13619
	[SerializeField]
	private UIPvpMatchTitle title;

	// Token: 0x04003534 RID: 13620
	[SerializeField]
	private UIPvpMatchScoreboard scoreboard;
}
