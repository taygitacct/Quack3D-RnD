using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x02000631 RID: 1585
public class UIPublicHouseChooser : UIWindow
{
	// Token: 0x1700048D RID: 1165
	// (get) Token: 0x0600289C RID: 10396 RVA: 0x000EDDD2 File Offset: 0x000EBFD2
	// (set) Token: 0x0600289D RID: 10397 RVA: 0x000EDDD9 File Offset: 0x000EBFD9
	public static UIPublicHouseChooser Instance { get; protected set; }

	// Token: 0x0600289E RID: 10398 RVA: 0x000EDDE1 File Offset: 0x000EBFE1
	protected virtual void Awake()
	{
		UIPublicHouseChooser.Instance = this;
	}

	// Token: 0x0600289F RID: 10399 RVA: 0x000EDDE9 File Offset: 0x000EBFE9
	protected virtual void OnDestroy()
	{
		this.assetLoader.DisposeAll();
		UIPublicHouseChooser.Instance = null;
	}

	// Token: 0x060028A0 RID: 10400 RVA: 0x000EDDFC File Offset: 0x000EBFFC
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ButtonClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.ButtonClearSearch.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onClearSearchClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.ButtonShowLiked.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnShowLikedPressed));
		EventDelegate.Add(this.SearchInput.onSubmit, new EventDelegate.Callback(this.onSearchSubmitted));
		HousingManager.Instance.PublicHouseDataAdded += this.onHouseDataAdded;
		foreach (UIHouseDataSortButton uihouseDataSortButton in this.SortButtons)
		{
			uihouseDataSortButton.onResetAll = (Action)Delegate.Combine(uihouseDataSortButton.onResetAll, new Action(this.ResetSortButtons));
			uihouseDataSortButton.onClick = (Action<HouseDataCategory, bool>)Delegate.Combine(uihouseDataSortButton.onClick, new Action<HouseDataCategory, bool>(this.OnSortButtonClicked));
		}
	}

	// Token: 0x060028A1 RID: 10401 RVA: 0x000EDF50 File Offset: 0x000EC150
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ButtonClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.ButtonClearSearch.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onClearSearchClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.ButtonShowLiked.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnShowLikedPressed));
		EventDelegate.Remove(this.SearchInput.onSubmit, new EventDelegate.Callback(this.onSearchSubmitted));
		HousingManager.Instance.PublicHouseDataAdded -= this.onHouseDataAdded;
		foreach (UIHouseDataSortButton uihouseDataSortButton in this.SortButtons)
		{
			uihouseDataSortButton.onResetAll = (Action)Delegate.Remove(uihouseDataSortButton.onResetAll, new Action(this.ResetSortButtons));
			uihouseDataSortButton.onClick = (Action<HouseDataCategory, bool>)Delegate.Remove(uihouseDataSortButton.onClick, new Action<HouseDataCategory, bool>(this.OnSortButtonClicked));
		}
	}

	// Token: 0x060028A2 RID: 10402 RVA: 0x000EE0A4 File Offset: 0x000EC2A4
	protected void onCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x060028A3 RID: 10403 RVA: 0x000EE0AC File Offset: 0x000EC2AC
	private void onClearSearchClick(GameObject go)
	{
		this.ClearAndResetScroll();
		if (this.downloaderRoutine == null)
		{
			this.downloaderRoutine = base.StartCoroutine(this.DownloadHouseData());
		}
		AEC.getInstance().sendRequest(new RequestHouseData(0, null, HouseDataCategory.CurrentPlayers, HousingManager.Instance.ClientPublicHouseDataVersion, false, null, true));
		this.SearchInput.value = "";
	}

	// Token: 0x060028A4 RID: 10404 RVA: 0x000EE108 File Offset: 0x000EC308
	private void onSearchSubmitted()
	{
		this.ClearAndResetScroll();
		if (this.downloaderRoutine != null)
		{
			base.StopCoroutine(this.downloaderRoutine);
		}
		this.downloaderRoutine = null;
		AEC.getInstance().sendRequest(new RequestHouseData(0, null, HouseDataCategory.Query, HousingManager.Instance.ClientPublicHouseDataVersion, false, this.SearchInput.value, true));
	}

	// Token: 0x060028A5 RID: 10405 RVA: 0x000EE15F File Offset: 0x000EC35F
	private void ClearAndResetScroll()
	{
		HousingManager.Instance.PublicHouseData.Clear();
		HousingManager.Instance.PublicHouseDataCount = 0;
		this.pooledScrollView.ResetScrollview();
	}

	// Token: 0x060028A6 RID: 10406 RVA: 0x000EE186 File Offset: 0x000EC386
	private void OnShowLikedPressed(GameObject go)
	{
		this.ClearAndResetScroll();
		if (HousingManager.Instance.ClientPublicHouseDataCategory == HouseDataCategory.HouseIDs)
		{
			AEC.getInstance().sendRequest(new RequestHouseData(0, null, HouseDataCategory.CurrentPlayers, HousingManager.Instance.ClientPublicHouseDataVersion, false, null, true));
			return;
		}
		this.requestLikeList();
	}

	// Token: 0x060028A7 RID: 10407 RVA: 0x000EE1C1 File Offset: 0x000EC3C1
	private void requestLikeList()
	{
		AEC.getInstance().sendRequest(new RequestHouseData(0, null, HouseDataCategory.HouseIDs, HousingManager.Instance.ClientPublicHouseDataVersion, false, null, true));
	}

	// Token: 0x060028A8 RID: 10408 RVA: 0x000EE1E2 File Offset: 0x000EC3E2
	public void LikedHouse(int houseID)
	{
	}

	// Token: 0x060028A9 RID: 10409 RVA: 0x000EE1E4 File Offset: 0x000EC3E4
	public void UnlikedHouse(int houseID)
	{
	}

	// Token: 0x060028AA RID: 10410 RVA: 0x000EE1E6 File Offset: 0x000EC3E6
	public override void Close()
	{
		base.Close();
	}

	// Token: 0x060028AB RID: 10411 RVA: 0x000EE1EE File Offset: 0x000EC3EE
	public IEnumerator DownloadHouseData()
	{
		for (;;)
		{
			int centerIndex = this.pooledScrollView.GetCenterIndex();
			int num = Math.Max(0, centerIndex - 15);
			int num2 = Math.Min(HousingManager.Instance.PublicHouseDataCount - 1, centerIndex + 15);
			List<int> list = new List<int>();
			for (int i = num; i <= num2; i++)
			{
				if (!HousingManager.Instance.PublicHouseData.ContainsKey(i))
				{
					list.Add(i);
				}
			}
			if (list.Any<int>())
			{
				AEC.getInstance().sendRequest(new RequestHouseData(num, list, HousingManager.Instance.ClientPublicHouseDataCategory, HousingManager.Instance.ClientPublicHouseDataVersion, this.isListReversed, null, false));
				list.Clear();
			}
			yield return new WaitForSeconds(1f);
		}
		yield break;
	}

	// Token: 0x060028AC RID: 10412 RVA: 0x000EE200 File Offset: 0x000EC400
	private void OnSortButtonClicked(HouseDataCategory dCat, bool isReversed)
	{
		this.isListReversed = isReversed;
		if (this.downloaderRoutine == null)
		{
			this.downloaderRoutine = base.StartCoroutine(this.DownloadHouseData());
		}
		this.SearchInput.value = "";
		int lowerBoundIndex;
		if (dCat != HousingManager.Instance.ClientPublicHouseDataCategory)
		{
			lowerBoundIndex = 0;
		}
		else
		{
			int centerIndex = this.pooledScrollView.GetCenterIndex();
			lowerBoundIndex = Math.Max(0, centerIndex - 15);
		}
		AEC.getInstance().sendRequest(new RequestHouseData(lowerBoundIndex, null, dCat, HousingManager.Instance.ClientPublicHouseDataVersion, isReversed, null, true));
	}

	// Token: 0x060028AD RID: 10413 RVA: 0x000EE288 File Offset: 0x000EC488
	private void ResetSortButtons()
	{
		foreach (UIHouseDataSortButton uihouseDataSortButton in this.SortButtons)
		{
			uihouseDataSortButton.SetButtonState(0);
		}
	}

	// Token: 0x060028AE RID: 10414 RVA: 0x000EE2DC File Offset: 0x000EC4DC
	private void setSortButtonState(HouseDataCategory dCat, bool isReversed)
	{
		UIHouseDataSortButton uihouseDataSortButton = (from x in this.SortButtons
		where x.entries.First<UIHouseDataSortButton.SortButtonEntry>().SortType == dCat
		select x).FirstOrDefault<UIHouseDataSortButton>();
		if (uihouseDataSortButton == null)
		{
			return;
		}
		if (!isReversed)
		{
			uihouseDataSortButton.SetButtonState(1);
			return;
		}
		uihouseDataSortButton.SetButtonState(2);
	}

	// Token: 0x060028AF RID: 10415 RVA: 0x000EE330 File Offset: 0x000EC530
	private void onHouseDataAdded(ResponseHouseData hData)
	{
		if (hData.Category == HouseDataCategory.PersonalHouseList)
		{
			return;
		}
		if (hData.Category == HouseDataCategory.Query || hData.Category == HouseDataCategory.HouseIDs)
		{
			this.ResetSortButtons();
		}
		if (hData.Category == HouseDataCategory.HouseIDs)
		{
			this.ButtonShowLikedPressedSprite.gameObject.SetActive(true);
			this.ButtonShowLikedUnpressedSprite.gameObject.SetActive(false);
			this.ButtonShowLikedLabel.text = "Show All";
		}
		else
		{
			this.ButtonShowLikedPressedSprite.gameObject.SetActive(false);
			this.ButtonShowLikedUnpressedSprite.gameObject.SetActive(true);
			this.ButtonShowLikedLabel.text = "Show Liked";
		}
		this.setSortButtonState(hData.Category, hData.IsReversed);
		this.houseDataPool.SetDataCache(HousingManager.Instance.PublicHouseData, HousingManager.Instance.PublicHouseDataCount, 0);
		if (hData.ResetScroll)
		{
			this.pooledScrollView.ResetScrollview();
		}
	}

	// Token: 0x060028B0 RID: 10416 RVA: 0x000EE414 File Offset: 0x000EC614
	private void InitPublicHouseList()
	{
		AEC.getInstance().sendRequest(new RequestHouseData(0, null, HouseDataCategory.CurrentPlayers, HousingManager.Instance.ClientPublicHouseDataVersion, false, null, true));
		this.Init();
		this.houseDataPool = new ScrollviewPool<HouseData>();
		this.houseDataPool.Init(this.pooledScrollView, delegate(HouseData hData, int index, GameObject GO)
		{
			if (hData != null)
			{
				GO.GetComponent<UIPublicHouseSlot>().SetHouseDataAndRefresh(hData);
				GO.SetActive(true);
			}
		}, delegate(HouseData hData, GameObject GO)
		{
		}, 22);
		foreach (GameObject gameObject in this.houseDataPool.PoolObjects)
		{
			gameObject.GetComponent<UIDragScrollView>().scrollView = this.pooledScrollView.scrollView;
		}
		foreach (UIHouseDataSortButton uihouseDataSortButton in this.SortButtons)
		{
			uihouseDataSortButton.Init();
		}
		this.SortButtons.Last<UIHouseDataSortButton>().SetButtonState(1);
		this.pooledScrollView.ResetScrollview();
		this.downloaderRoutine = base.StartCoroutine(this.DownloadHouseData());
		this.assetLoader = new AssetLoader<Texture2D>();
	}

	// Token: 0x060028B1 RID: 10417 RVA: 0x000EE56C File Offset: 0x000EC76C
	public void ShowDetail(UIPublicHouseSlot uiPublicHouseSlot)
	{
		this.PublicHouseDetail.Init(uiPublicHouseSlot.HouseData, this);
		this.PublicHouseDetail.gameObject.SetActive(true);
		this.BackgroundImage.gameObject.SetActive(true);
		this.assetLoader.Get(uiPublicHouseSlot.HouseData.AssetName, uiPublicHouseSlot.HouseData.Bundle, delegate(Texture2D tex)
		{
			this.BackgroundTex.mainTexture = tex;
		}, true);
	}

	// Token: 0x060028B2 RID: 10418 RVA: 0x000EE5DB File Offset: 0x000EC7DB
	public void CloseDetail()
	{
		this.PublicHouseDetail.gameObject.SetActive(false);
		this.BackgroundImage.gameObject.SetActive(false);
	}

	// Token: 0x060028B3 RID: 10419 RVA: 0x000EE600 File Offset: 0x000EC800
	public static void Show()
	{
		if (UIPublicHouseChooser.Instance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Housing/PublicHouseList"), UIManager.Instance.transform);
			gameObject.name = "PublicHouseList";
			UIPublicHouseChooser.Instance = gameObject.GetComponent<UIPublicHouseChooser>();
			UIPublicHouseChooser.Instance.InitPublicHouseList();
		}
	}

	// Token: 0x04002678 RID: 9848
	public const int DOWNLOAD_WINDOW = 30;

	// Token: 0x04002679 RID: 9849
	public UIButton ButtonClose;

	// Token: 0x0400267A RID: 9850
	public UIButton ButtonClearSearch;

	// Token: 0x0400267B RID: 9851
	public UIPooledScrollview pooledScrollView;

	// Token: 0x0400267C RID: 9852
	public List<UIHouseDataSortButton> SortButtons;

	// Token: 0x0400267D RID: 9853
	public UIInput SearchInput;

	// Token: 0x0400267E RID: 9854
	public UIPublicHouseDetail PublicHouseDetail;

	// Token: 0x0400267F RID: 9855
	public GameObject BackgroundImage;

	// Token: 0x04002680 RID: 9856
	public UITexture BackgroundTex;

	// Token: 0x04002681 RID: 9857
	public AssetLoader<Texture2D> assetLoader;

	// Token: 0x04002682 RID: 9858
	public UIButton ButtonShowLiked;

	// Token: 0x04002683 RID: 9859
	public UILabel ButtonShowLikedLabel;

	// Token: 0x04002684 RID: 9860
	public UISprite ButtonShowLikedPressedSprite;

	// Token: 0x04002685 RID: 9861
	public UISprite ButtonShowLikedUnpressedSprite;

	// Token: 0x04002686 RID: 9862
	private ScrollviewPool<HouseData> houseDataPool;

	// Token: 0x04002687 RID: 9863
	private Coroutine downloaderRoutine;

	// Token: 0x04002688 RID: 9864
	private bool isListReversed;
}
