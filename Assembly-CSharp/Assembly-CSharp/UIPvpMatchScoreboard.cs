using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x0200076E RID: 1902
public class UIPvpMatchScoreboard : MonoBehaviour
{
	// Token: 0x06003734 RID: 14132 RVA: 0x00182214 File Offset: 0x00180414
	public void Awake()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.leaveMatch.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnLeaveMatchClicked));
		this.defaultBG = this.background.mainTexture;
	}

	// Token: 0x06003735 RID: 14133 RVA: 0x00182263 File Offset: 0x00180463
	public void OnDestroy()
	{
		base.StopAllCoroutines();
		UIEventListener uieventListener = UIEventListener.Get(this.leaveMatch.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnLeaveMatchClicked));
	}

	// Token: 0x06003736 RID: 14134 RVA: 0x0018229C File Offset: 0x0018049C
	public void Init(PvpMatchInfo matchInfo, PvpRewardInfo rewardInfo)
	{
		this.title.Init(matchInfo.isWinner);
		this.description.Init(matchInfo.areaName, Game.Instance.AreaData.PvpType.ToString());
		this.rewards.Init(rewardInfo.rewards);
		this.blueDragons.Init(matchInfo.yourTeam, matchInfo.yourScore, matchInfo.isWinner);
		this.redDragons.Init(matchInfo.enemyTeam, matchInfo.enemyScore, !matchInfo.isWinner);
		this.areaClose.Init(matchInfo.timeStampServer);
		this.time.Init(matchInfo.matchSeconds);
		this.background.mainTexture = this.defaultBG;
		base.StartCoroutine(this.LoadMapBackground(matchInfo.mapImage));
	}

	// Token: 0x06003737 RID: 14135 RVA: 0x00182379 File Offset: 0x00180579
	public void Show()
	{
		this.root.SetActive(true);
		this.blueDragons.Show();
		this.redDragons.Show();
		this.rewards.Show();
	}

	// Token: 0x06003738 RID: 14136 RVA: 0x001823A8 File Offset: 0x001805A8
	public void Hide()
	{
		this.rewards.Hide();
		this.blueDragons.Hide();
		this.redDragons.Hide();
		this.root.SetActive(false);
	}

	// Token: 0x06003739 RID: 14137 RVA: 0x001823D7 File Offset: 0x001805D7
	private void OnLeaveMatchClicked(GameObject go)
	{
		Game.Instance.SendPvPMatchLeaveRequest();
	}

	// Token: 0x0600373A RID: 14138 RVA: 0x001823E3 File Offset: 0x001805E3
	private IEnumerator LoadMapBackground(string mapImage)
	{
		using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(Main.APPLICATION_PATH + "/gamefiles/images/maps/" + mapImage))
		{
			string errorTitle = "Loading Error";
			string friendlyMsg = "Failed to load map background.";
			string customContext = "URL: " + mapImage;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				this.background.mainTexture = DownloadHandlerTexture.GetContent(www);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x04003521 RID: 13601
	[SerializeField]
	private GameObject root;

	// Token: 0x04003522 RID: 13602
	[SerializeField]
	private UIPvpMatchScoreboardDescription description;

	// Token: 0x04003523 RID: 13603
	[SerializeField]
	private UIPvpMatchScoreboardTitle title;

	// Token: 0x04003524 RID: 13604
	[SerializeField]
	private UIPvpMatchRewards rewards;

	// Token: 0x04003525 RID: 13605
	[SerializeField]
	private UIPvpMatchTeam blueDragons;

	// Token: 0x04003526 RID: 13606
	[SerializeField]
	private UIPvpMatchTeam redDragons;

	// Token: 0x04003527 RID: 13607
	[SerializeField]
	private UIButton leaveMatch;

	// Token: 0x04003528 RID: 13608
	[SerializeField]
	private UIPvpMatchAreaClose areaClose;

	// Token: 0x04003529 RID: 13609
	[SerializeField]
	private UIPvpMatchTime time;

	// Token: 0x0400352A RID: 13610
	[SerializeField]
	private UITexture background;

	// Token: 0x0400352B RID: 13611
	private Texture defaultBG;
}
