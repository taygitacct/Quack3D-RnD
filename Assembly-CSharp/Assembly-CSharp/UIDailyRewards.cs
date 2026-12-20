using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using StatCurves;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000746 RID: 1862
public class UIDailyRewards : UIWindow
{
	// Token: 0x06003582 RID: 13698 RVA: 0x00176B8D File Offset: 0x00174D8D
	public static void Load(UIPreviewLoot UIPreviewLoot)
	{
		if (UIDailyRewards.instance == null)
		{
			UIDailyRewards.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/DailyRewards"), UIManager.Instance.transform).GetComponent<UIDailyRewards>();
			UIDailyRewards.instance.Init();
		}
	}

	// Token: 0x06003583 RID: 13699 RVA: 0x00176BC9 File Offset: 0x00174DC9
	protected override void Init()
	{
		base.Init();
		this.RewardWindow.SetActive(false);
		base.StartCoroutine(this.WaitForDailyLootInfo());
	}

	// Token: 0x06003584 RID: 13700 RVA: 0x00176BEA File Offset: 0x00174DEA
	protected void OnEnable()
	{
		Session.MyPlayerData.DailyRewardUpdated += this.OnDailyRewardUpdated;
	}

	// Token: 0x06003585 RID: 13701 RVA: 0x00176C02 File Offset: 0x00174E02
	protected void OnDisable()
	{
		Session.MyPlayerData.DailyRewardUpdated -= this.OnDailyRewardUpdated;
	}

	// Token: 0x06003586 RID: 13702 RVA: 0x00176C1A File Offset: 0x00174E1A
	private void OnDailyRewardUpdated(int day, DateTime date, int itemID)
	{
		this.Close();
		UIPreviewLoot.OpenChest(itemID);
	}

	// Token: 0x06003587 RID: 13703 RVA: 0x00176C28 File Offset: 0x00174E28
	private IEnumerator WaitForDailyLootInfo()
	{
		if (DailyRewards.IsEmpty)
		{
			using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Game/GetDailyRewards"))
			{
				string errorTitle = "Loading Error";
				string friendlyMsg = "Failed to load daily rewards.";
				string customContext = "URL: " + www.url;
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
					try
					{
						foreach (KeyValuePair<int, Item> keyValuePair in JsonConvert.DeserializeObject<Dictionary<int, Item>>(www.downloadHandler.text))
						{
							Item value = keyValuePair.Value;
							Items.Add(value);
							DailyRewards.Add(keyValuePair.Key, value);
						}
					}
					catch (Exception ex)
					{
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
					}
				}
				errorTitle = null;
				friendlyMsg = null;
				customContext = null;
			}
			UnityWebRequest www = null;
		}
		this.Refresh();
		yield break;
		yield break;
	}

	// Token: 0x06003588 RID: 13704 RVA: 0x00176C38 File Offset: 0x00174E38
	public void Refresh()
	{
		this.DailyProgressNumber = Session.MyPlayerData.RewardIndex;
		this.DailyProgressNumberLabel.text = this.DailyProgressNumber.ToString() + "/28";
		this.DailyRewardsScreenGrid.transform.DestroyChildren();
		for (int i = 1; i <= DailyRewards.map.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.DailyRewardPrefab, this.DailyRewardsScreenGrid.transform);
			gameObject.gameObject.SetActive(true);
			DailyRewardGridButton component = gameObject.GetComponent<DailyRewardGridButton>();
			component.SetDailyItem(i.ToString(), DailyRewards.GetChestIcon(i));
			if (i < this.DailyProgressNumber)
			{
				component.XSprite.gameObject.SetActive(true);
			}
			else if (i == this.DailyProgressNumber)
			{
				component.Glow.gameObject.SetActive(true);
				component.DayNumber.text = "";
				component.StartTimer();
			}
			if (DailyRewards.map[i].Rarity >= RarityType.Rare)
			{
				component.TweenChest.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
			}
		}
		this.DailyRewardsScreenGrid.Reposition();
	}

	// Token: 0x06003589 RID: 13705 RVA: 0x00176D69 File Offset: 0x00174F69
	public void RemoveRewardWindow()
	{
		this.RewardWindow.SetActive(false);
	}

	// Token: 0x0600358A RID: 13706 RVA: 0x00176D77 File Offset: 0x00174F77
	public void OpenChest()
	{
	}

	// Token: 0x04003351 RID: 13137
	private static UIDailyRewards instance;

	// Token: 0x04003352 RID: 13138
	private Transform container;

	// Token: 0x04003353 RID: 13139
	public UILabel DailyProgressNumberLabel;

	// Token: 0x04003354 RID: 13140
	public UIGrid DailyRewardsScreenGrid;

	// Token: 0x04003355 RID: 13141
	public GameObject DailyRewardPrefab;

	// Token: 0x04003356 RID: 13142
	public GameObject RewardWindow;

	// Token: 0x04003357 RID: 13143
	private int DailyProgressNumber;

	// Token: 0x04003358 RID: 13144
	public UISprite sprChest;
}
