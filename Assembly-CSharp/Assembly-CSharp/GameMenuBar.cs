using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020005D4 RID: 1492
public class GameMenuBar : MonoBehaviour
{
	// Token: 0x06002538 RID: 9528 RVA: 0x000DA12C File Offset: 0x000D832C
	public void OnEnable()
	{
		Session.MyPlayerData.FriendRequestReceived += this.OnFriendRequestReceived;
		Session.MyPlayerData.FriendRequestUpdated += this.OnFriendRequestUpdated;
		Session.MyPlayerData.StarterPackUpdated += this.OnStarterPackUpdated;
		Session.MyPlayerData.DataSynced += this.OnDataSynced;
		Session.MyPlayerData.DevModeToggled += this.OnDevModeToggled;
		Entities.Instance.me.LevelUpdated += this.OnLevelUpdated;
		LootBags.BagAdded += this.OnBagCountChanged;
		LootBags.BagRemoved += this.OnBagCountChanged;
		LootBags.Cleared += this.OnBagCountCleared;
		SettingsManager.DevBtnAlwaysShowUpdated += this.OnDevBtnAlwaysShowUpdated;
	}

	// Token: 0x06002539 RID: 9529 RVA: 0x000DA208 File Offset: 0x000D8408
	public void OnDisable()
	{
		Session.MyPlayerData.FriendRequestReceived -= this.OnFriendRequestReceived;
		Session.MyPlayerData.FriendRequestUpdated -= this.OnFriendRequestUpdated;
		Session.MyPlayerData.StarterPackUpdated -= this.OnStarterPackUpdated;
		Session.MyPlayerData.DataSynced -= this.OnDataSynced;
		Entities.Instance.me.LevelUpdated -= this.OnLevelUpdated;
		LootBags.BagAdded -= this.OnBagCountChanged;
		LootBags.BagRemoved -= this.OnBagCountChanged;
		LootBags.Cleared -= this.OnBagCountCleared;
		SettingsManager.DevBtnAlwaysShowUpdated -= this.OnDevBtnAlwaysShowUpdated;
	}

	// Token: 0x0600253A RID: 9530 RVA: 0x000DA2CC File Offset: 0x000D84CC
	public void Start()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnMenu.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnMenuClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnInventory.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnInventoryClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnFriendRequests.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnFriendsClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnTravel.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnBtnTravel));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnLoot.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnBtnLoot));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnStarterPack.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnStarterPackClick));
		UIEventListener uieventListener7 = UIEventListener.Get(this.btnAdventures.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnAdventureClick));
		UIEventListener uieventListener8 = UIEventListener.Get(this.btnShop.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.OnShopClick));
		if (this.btnDev != null)
		{
			UIEventListener uieventListener9 = UIEventListener.Get(this.btnDev.gameObject);
			uieventListener9.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener9.onClick, new UIEventListener.VoidDelegate(this.OnDevClick));
		}
		this.craftNotif = this.menuNotif.GetComponent<UICraftingNotification>();
		this.titleNotif = this.menuNotif.GetComponent<UITitleNotification>();
		this.inventoryNotif = this.menuNotif.GetComponent<UIInventoryNotification>();
		this.friendsNotif = this.menuNotif.GetComponent<UIFriendsListNotification>();
		this.dailyTaskNotif = this.menuNotif.GetComponent<UIDailyTaskNotification>();
		this.dailyChestNotif = this.menuNotif.GetComponent<DailyChestNotificationIcon>();
		this.btnFriendRequests.gameObject.SetActive(false);
		this.btnMenu.GetComponentInChildren<DailyChestNotificationIcon>(true).gameObject.SetActive(Entities.Instance.me.Level >= 3);
		this.btnTravel.gameObject.SetActive(Entities.Instance.me.Level >= 10);
		this.UpdateLootButton();
		this.UpdateStarterPackButton();
		this.UpdateDevButton();
		base.InvokeRepeating("CheckMenuNotif", 0f, 2f);
		ApopDownloader.GetApops(this.ApopIDs, null);
		ApopDownloader.GetApops(this.ApopIDs2, null);
	}

	// Token: 0x0600253B RID: 9531 RVA: 0x000DA5A7 File Offset: 0x000D87A7
	private void Awake()
	{
		ApopDownloader.GetApops(this.ApopIDs, null);
		ApopDownloader.GetApops(this.ApopIDs2, null);
	}

	// Token: 0x0600253C RID: 9532 RVA: 0x000DA5C1 File Offset: 0x000D87C1
	private void OnDevBtnAlwaysShowUpdated(bool alwaysShow)
	{
		this.UpdateDevButton();
	}

	// Token: 0x0600253D RID: 9533 RVA: 0x000DA5C9 File Offset: 0x000D87C9
	private void OnStarterPackUpdated()
	{
		this.UpdateStarterPackButton();
	}

	// Token: 0x0600253E RID: 9534 RVA: 0x000DA5D1 File Offset: 0x000D87D1
	private void OnDataSynced()
	{
		this.UpdateStarterPackButton();
	}

	// Token: 0x0600253F RID: 9535 RVA: 0x000DA5DC File Offset: 0x000D87DC
	private void UpdateStarterPackButton()
	{
		ProductOffer productOffer = null;
		if (Session.MyPlayerData.ProductOffers != null)
		{
			productOffer = Session.MyPlayerData.ProductOffers.Values.FirstOrDefault((ProductOffer p) => p.ProductID == ProductID.ADVENTURERS_PACK && p.ExpireUTC > GameTime.ServerTime && !Session.MyPlayerData.OwnsProduct(Products.ProductPackages[p.ProductID]));
		}
		this.btnStarterPack.gameObject.SetActive(productOffer != null);
		if (productOffer != null)
		{
			base.Invoke("UpdateStarterPackButton", (float)(productOffer.ExpireUTC - GameTime.ServerTime).TotalSeconds);
		}
	}

	// Token: 0x06002540 RID: 9536 RVA: 0x000DA668 File Offset: 0x000D8868
	private void OnLevelUpdated()
	{
		this.btnMenu.GetComponentInChildren<DailyChestNotificationIcon>(true).gameObject.SetActive(Entities.Instance.me.Level >= 3);
		this.btnTravel.gameObject.SetActive(Entities.Instance.me.Level >= 10);
	}

	// Token: 0x06002541 RID: 9537 RVA: 0x000DA6C6 File Offset: 0x000D88C6
	public void OnBagCountChanged(int lootID)
	{
		this.UpdateLootButton();
	}

	// Token: 0x06002542 RID: 9538 RVA: 0x000DA6CE File Offset: 0x000D88CE
	private void OnBagCountCleared()
	{
		this.UpdateLootButton();
	}

	// Token: 0x06002543 RID: 9539 RVA: 0x000DA6D6 File Offset: 0x000D88D6
	private void OnDevModeToggled()
	{
		this.UpdateDevButton();
	}

	// Token: 0x06002544 RID: 9540 RVA: 0x000DA6E0 File Offset: 0x000D88E0
	private void UpdateDevButton()
	{
		if (this.btnDev != null)
		{
			if ((Session.MyPlayerData.devMode || SettingsManager.DevBtnAlwaysShow) && Session.MyPlayerData.AccessLevel >= 100)
			{
				this.btnDev.gameObject.SetActive(true);
				return;
			}
			this.btnDev.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002545 RID: 9541 RVA: 0x000DA744 File Offset: 0x000D8944
	private void UpdateLootButton()
	{
		this.btnLoot.gameObject.SetActive(LootBags.Count() > 0);
	}

	// Token: 0x06002546 RID: 9542 RVA: 0x000DA760 File Offset: 0x000D8960
	private void OnDevClick(GameObject go)
	{
		if (UIWindow.CurrentWindow is UINPCDialog)
		{
			UIWindow.CurrentWindow.Close();
			return;
		}
		int apopID;
		if (Session.MyPlayerData.AccessLevel >= 100 && int.TryParse(SettingsManager.DevBtnApopID, out apopID))
		{
			ApopViewer.Show(apopID);
		}
	}

	// Token: 0x06002547 RID: 9543 RVA: 0x000DA7AB File Offset: 0x000D89AB
	protected void OnFriendsClicked(GameObject go)
	{
		UIFriendRequests.Show();
		this.btnFriendRequests.gameObject.SetActive(false);
	}

	// Token: 0x06002548 RID: 9544 RVA: 0x000DA7C3 File Offset: 0x000D89C3
	protected void OnBtnTravel(GameObject go)
	{
		WorldMap.InitTravelMap();
	}

	// Token: 0x06002549 RID: 9545 RVA: 0x000DA7CA File Offset: 0x000D89CA
	protected void OnBtnLoot(GameObject go)
	{
		UILoot.LoadAllNear();
	}

	// Token: 0x0600254A RID: 9546 RVA: 0x000DA7D1 File Offset: 0x000D89D1
	protected void OnInventoryClicked(GameObject go)
	{
		if (UIWindow.CurrentWindow is UIInventory)
		{
			UIWindow.CurrentWindow.Close();
			return;
		}
		UIWindow.ClearWindows();
		UIInventory.Load();
	}

	// Token: 0x0600254B RID: 9547 RVA: 0x000DA7F4 File Offset: 0x000D89F4
	protected void OnMenuClick(GameObject go)
	{
		if (UIWindow.CurrentWindow is UIMainMenu)
		{
			UIWindow.CurrentWindow.Close();
			return;
		}
		UIWindow.ClearWindows();
		UIMainMenu.Load();
	}

	// Token: 0x0600254C RID: 9548 RVA: 0x000DA817 File Offset: 0x000D8A17
	private void OnStarterPackClick(GameObject go)
	{
		UIIAPStore.Show(false);
	}

	// Token: 0x0600254D RID: 9549 RVA: 0x000DA81F File Offset: 0x000D8A1F
	public void ShowStarterPackOffer()
	{
		if (this.btnStarterPack.gameObject.activeSelf)
		{
			this.btnStarterPack.GetComponent<CTAImageWindow>().Execute();
		}
	}

	// Token: 0x0600254E RID: 9550 RVA: 0x000DA843 File Offset: 0x000D8A43
	private void OnAdventureClick(GameObject go)
	{
		ApopDownloader.GetApops(this.ApopIDs, new Action<List<NPCIA>>(this.LoadAdventureDialog));
		ApopDownloader.GetApops(this.ApopIDs2, null);
	}

	// Token: 0x0600254F RID: 9551 RVA: 0x000DA868 File Offset: 0x000D8A68
	private void LoadAdventureDialog(List<NPCIA> loadedApops)
	{
		if (UIWindow.CurrentWindow is UINPCDialog)
		{
			UIWindow.CurrentWindow.Close();
			return;
		}
		UIWindow.ClearWindows();
		NPCIA apop = ApopMap.GetApop(2872);
		if (apop == null)
		{
			Debug.LogError("Adventure apop not found in ApopMap!");
			return;
		}
		IALevelRequiredCore ialevelRequiredCore = (IALevelRequiredCore)(from p in apop.Requirements
		where p is IALevelRequiredCore
		select p).FirstOrDefault<IARequiredCore>();
		if (ialevelRequiredCore != null && !ialevelRequiredCore.IsRequirementMet(null))
		{
			MessageBox.Show("Adventures", "The book of adventures is available starting at Level " + ialevelRequiredCore.Level.ToString() + "!", null);
			return;
		}
		UINPCDialog.Load(new List<NPCIA>
		{
			apop
		}, apop.Title, null, null, false);
	}

	// Token: 0x06002550 RID: 9552 RVA: 0x000DA92E File Offset: 0x000D8B2E
	private void OnShopClick(GameObject go)
	{
		ApopDownloader.GetApops(this.ApopIDs, null);
		ApopDownloader.GetApops(this.ApopIDs2, new Action<List<NPCIA>>(this.LoadShopDialog));
	}

	// Token: 0x06002551 RID: 9553 RVA: 0x000DA954 File Offset: 0x000D8B54
	private void LoadShopDialog(List<NPCIA> loadedApops)
	{
		if (UIWindow.CurrentWindow is UINPCDialog)
		{
			UIWindow.CurrentWindow.Close();
			return;
		}
		UIWindow.ClearWindows();
		NPCIA apop = ApopMap.GetApop(5646);
		if (apop != null)
		{
			UINPCDialog.Load(new List<NPCIA>
			{
				apop
			}, apop.Title, null, null, false);
			return;
		}
		Debug.LogError("Shop NPCIA not found in apop map!");
	}

	// Token: 0x06002552 RID: 9554 RVA: 0x000DA9B0 File Offset: 0x000D8BB0
	public void Close()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06002553 RID: 9555 RVA: 0x000DA9BD File Offset: 0x000D8BBD
	protected void OnFriendRequestReceived()
	{
		this.btnFriendRequests.gameObject.SetActive(true);
	}

	// Token: 0x06002554 RID: 9556 RVA: 0x000DA9D0 File Offset: 0x000D8BD0
	protected void OnFriendRequestUpdated()
	{
		this.btnFriendRequests.gameObject.SetActive(false);
	}

	// Token: 0x06002555 RID: 9557 RVA: 0x000DA9E3 File Offset: 0x000D8BE3
	public void ShowDelayedStatsButton()
	{
		this.btnNewStats.gameObject.SetActive(true);
		this.btnNewStats.transform.GetChild(0).gameObject.SetActive(true);
	}

	// Token: 0x06002556 RID: 9558 RVA: 0x000DAA12 File Offset: 0x000D8C12
	public void ShowNewStats()
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/New Stats") as GameObject, UIManager.Instance.transform);
		this.btnNewStats.gameObject.SetActive(false);
		UIWindow.ClearWindows();
	}

	// Token: 0x06002557 RID: 9559 RVA: 0x000DAA49 File Offset: 0x000D8C49
	public void MakeNewStatsButtonVisible()
	{
		this.btnNewStats.GetComponent<UISprite>().enabled = true;
	}

	// Token: 0x06002558 RID: 9560 RVA: 0x000DAA5C File Offset: 0x000D8C5C
	public bool CheckIndividualNotif(GameObject g)
	{
		return g.GetComponent<UINotificationIcon>() != null && g.GetComponent<UINotificationIcon>().ShouldIBeOn();
	}

	// Token: 0x06002559 RID: 9561 RVA: 0x000DAA7C File Offset: 0x000D8C7C
	public void CheckMenuNotif()
	{
		this.anyNotifs = false;
		if (this.craftNotif.ShouldIBeOn() || this.titleNotif.ShouldIBeOn() || this.friendsNotif.ShouldIBeOn() || this.dailyTaskNotif.ShouldIBeOn() || this.dailyChestNotif.CheckDailyTimer())
		{
			this.anyNotifs = true;
		}
		this.menuNotif.SetActive(this.anyNotifs);
	}

	// Token: 0x0400233F RID: 9023
	public UIButton btnMenu;

	// Token: 0x04002340 RID: 9024
	public UIButton btnInventory;

	// Token: 0x04002341 RID: 9025
	public UIButton btnFriendRequests;

	// Token: 0x04002342 RID: 9026
	public UIButton btnTravel;

	// Token: 0x04002343 RID: 9027
	public UIButton btnLoot;

	// Token: 0x04002344 RID: 9028
	public UIButton btnStarterPack;

	// Token: 0x04002345 RID: 9029
	public UIButton btnNewStats;

	// Token: 0x04002346 RID: 9030
	public UIButton btnAdventures;

	// Token: 0x04002347 RID: 9031
	public UIButton btnShop;

	// Token: 0x04002348 RID: 9032
	public UIButton btnDev;

	// Token: 0x04002349 RID: 9033
	public GameObject menuNotif;

	// Token: 0x0400234A RID: 9034
	public bool anyNotifs;

	// Token: 0x0400234B RID: 9035
	private UICraftingNotification craftNotif;

	// Token: 0x0400234C RID: 9036
	private UITitleNotification titleNotif;

	// Token: 0x0400234D RID: 9037
	private UIInventoryNotification inventoryNotif;

	// Token: 0x0400234E RID: 9038
	private UIFriendsListNotification friendsNotif;

	// Token: 0x0400234F RID: 9039
	private UIDailyTaskNotification dailyTaskNotif;

	// Token: 0x04002350 RID: 9040
	private DailyChestNotificationIcon dailyChestNotif;

	// Token: 0x04002351 RID: 9041
	private const int shopApopId = 5646;

	// Token: 0x04002352 RID: 9042
	public List<NPCIA> Apops = new List<NPCIA>();

	// Token: 0x04002353 RID: 9043
	public List<int> ApopIDs = new List<int>
	{
		2872,
		2865
	};

	// Token: 0x04002354 RID: 9044
	public List<int> ApopIDs2 = new List<int>
	{
		5646
	};
}
