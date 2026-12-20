using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200069E RID: 1694
public class UIMainMenu : UIMenuWindow
{
	// Token: 0x06002EF9 RID: 12025 RVA: 0x0012E510 File Offset: 0x0012C710
	public static void Load()
	{
		if (UIMainMenu.instance == null)
		{
			UIMainMenu.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/MainMenu"), UIManager.Instance.transform).GetComponent<UIMainMenu>();
			UIMainMenu.instance.Init();
		}
	}

	// Token: 0x06002EFA RID: 12026 RVA: 0x0012E54C File Offset: 0x0012C74C
	protected override void Init()
	{
		base.Init();
		this.inventory.Clicked += this.OnInventoryClick;
		this.classes.Clicked += this.OnClassesClick;
		this.merges.Clicked += this.OnMergesClick;
		this.questlog.Clicked += this.OnQuestLogClick;
		this.maps.Clicked += this.OnMapsClick;
		this.potionstore.Clicked += this.OnPotionStoreClick;
		this.btnFriends.Clicked += this.OnFriendsClick;
		this.btnGuild.Clicked += this.OnGuildClicked;
		this.btnCharStats.Clicked += this.OnCharStateClick;
		this.btnUpgrade.Clicked += this.OnUpgradeClick;
		this.createlogin.Clicked += this.OnLinkGuestClick;
		this.btnAddLoginAQ3D.Clicked += this.OnAddLoginAQ3DClick;
		this.btnSelfieCam.Clicked += this.OnSelfieCamClick;
		this.btnTreasureChest.Clicked += this.OnTreasureChestClicked;
		this.btnSupport.Clicked += this.OnSupportClick;
		this.btnAdventure.Clicked += this.OnAdventureClick;
		this.btnDailyTasks.Clicked += this.OnDailyTasksClick;
		this.btnPvp.Clicked += this.OnPvpClick;
		this.news.Clicked += this.OnNewsClick;
		this.settings.Clicked += this.OnSettingsClick;
		this.reportBug.Clicked += this.OnBugClick;
		this.logout.Clicked += this.OnLogoutClick;
		this.exit.Clicked += this.OnExitClick;
		this.btnHousing.Clicked += this.OnHousingClicked;
		this.btnMail.Clicked += this.OnMailClick;
		UIAccountCreate.ConvertGuestSuccess = (Action)Delegate.Combine(UIAccountCreate.ConvertGuestSuccess, new Action(this.OnConvertGuestSuccess));
		UIAccountCreate.AddLoginAQ3DSuccess = (Action)Delegate.Combine(UIAccountCreate.AddLoginAQ3DSuccess, new Action(this.OnAddLoginAQ3DSuccess));
		this.news.gameObject.SetActive(UINews.IsAvailable());
		this.createlogin.gameObject.SetActive(Session.IsGuest);
		if (Platform.IsIOS)
		{
			if (PlayerPrefs.HasKey("JWT"))
			{
				string @string = PlayerPrefs.GetString("JWT");
				this.btnAddLoginAQ3D.gameObject.SetActive(@string != null && !Session.AppleUserHasAQ3DLogin && !Session.IsGuest);
			}
			else
			{
				this.btnAddLoginAQ3D.gameObject.SetActive(false);
			}
		}
		else
		{
			this.btnAddLoginAQ3D.gameObject.SetActive(false);
		}
		this.grid.Reposition();
	}

	// Token: 0x06002EFB RID: 12027 RVA: 0x0012E87C File Offset: 0x0012CA7C
	private void Awake()
	{
		ApopDownloader.GetApops(this.ApopIDs, new Action<List<NPCIA>>(this.Instance_LoadEnd));
	}

	// Token: 0x06002EFC RID: 12028 RVA: 0x0012E895 File Offset: 0x0012CA95
	private void OnEnable()
	{
		this.CheckNotifs(this.btnFriends);
		this.CheckNotifs(this.btnDailyTasks);
		this.CheckNotifs(this.merges);
		this.CheckNotifs(this.btnCharStats);
		this.CheckNotifs(this.btnMail);
	}

	// Token: 0x06002EFD RID: 12029 RVA: 0x0012E8D3 File Offset: 0x0012CAD3
	private void OnTreasureChestClicked(UIItem item)
	{
		UIPreviewLoot.LoadShop(114);
	}

	// Token: 0x06002EFE RID: 12030 RVA: 0x0012E8DC File Offset: 0x0012CADC
	protected override void Destroy()
	{
		base.Destroy();
		UIAccountCreate.ConvertGuestSuccess = (Action)Delegate.Remove(UIAccountCreate.ConvertGuestSuccess, new Action(this.OnConvertGuestSuccess));
		UIAccountCreate.AddLoginAQ3DSuccess = (Action)Delegate.Remove(UIAccountCreate.AddLoginAQ3DSuccess, new Action(this.OnAddLoginAQ3DSuccess));
		UIMainMenu.instance = null;
	}

	// Token: 0x06002EFF RID: 12031 RVA: 0x0012E935 File Offset: 0x0012CB35
	private void OnConvertGuestSuccess()
	{
		this.Close();
	}

	// Token: 0x06002F00 RID: 12032 RVA: 0x0012E93D File Offset: 0x0012CB3D
	private void OnAddLoginAQ3DSuccess()
	{
		this.btnAddLoginAQ3D.gameObject.SetActive(false);
		this.Close();
	}

	// Token: 0x06002F01 RID: 12033 RVA: 0x0012E956 File Offset: 0x0012CB56
	private void OnNewsClick(UIItem item)
	{
		UINews.LoadCurrentNews();
	}

	// Token: 0x06002F02 RID: 12034 RVA: 0x0012E95D File Offset: 0x0012CB5D
	private void OnSelfieCamClick(UIItem item)
	{
		this.Close();
		UISelfieCam.Load();
	}

	// Token: 0x06002F03 RID: 12035 RVA: 0x0012E96A File Offset: 0x0012CB6A
	private void OnInventoryClick(UIItem item)
	{
		UIInventory.Load();
	}

	// Token: 0x06002F04 RID: 12036 RVA: 0x0012E971 File Offset: 0x0012CB71
	private void OnClassesClick(UIItem item)
	{
		UICharClasses.Load(Session.MyPlayerData.charClasses.FirstOrDefault((CharClass x) => x.bEquip));
	}

	// Token: 0x06002F05 RID: 12037 RVA: 0x0012E9A6 File Offset: 0x0012CBA6
	private void OnMergesClick(UIItem item)
	{
		UIMerge.LoadMergeInventory();
	}

	// Token: 0x06002F06 RID: 12038 RVA: 0x0012E9AD File Offset: 0x0012CBAD
	private void OnQuestLogClick(UIItem item)
	{
		UIQuest.ShowLog();
	}

	// Token: 0x06002F07 RID: 12039 RVA: 0x0012E9B4 File Offset: 0x0012CBB4
	private void OnPotionStoreClick(UIItem item)
	{
		UIMiniShop.LoadShop(12, ShopType.Shop, 0);
	}

	// Token: 0x06002F08 RID: 12040 RVA: 0x0012E9BF File Offset: 0x0012CBBF
	private void OnSettingsClick(UIItem item)
	{
		UISettings.Show(UISettings.Tab.General, 0.8f);
	}

	// Token: 0x06002F09 RID: 12041 RVA: 0x0012E9CC File Offset: 0x0012CBCC
	private void OnBugClick(UIItem item)
	{
		Confirmation.OpenUrl(Main.BugReportURL);
	}

	// Token: 0x06002F0A RID: 12042 RVA: 0x0012E9D8 File Offset: 0x0012CBD8
	private void OnSupportClick(UIItem item)
	{
		Confirmation.OpenUrl(Main.ContactSupportURL);
	}

	// Token: 0x06002F0B RID: 12043 RVA: 0x0012E9E4 File Offset: 0x0012CBE4
	private void OnLogoutClick(UIItem item)
	{
		Game.Instance.Logout();
	}

	// Token: 0x06002F0C RID: 12044 RVA: 0x0012E9F0 File Offset: 0x0012CBF0
	private void OnExitClick(UIItem item)
	{
		Confirmation.Show("Exit Game", "The application will close, are you sure?", delegate(bool b)
		{
			if (b)
			{
				Application.Quit();
			}
		}, false, true, false);
	}

	// Token: 0x06002F0D RID: 12045 RVA: 0x0012EA23 File Offset: 0x0012CC23
	private void OnMapsClick(UIItem item)
	{
		WorldMap.InitTravelMap();
	}

	// Token: 0x06002F0E RID: 12046 RVA: 0x0012EA2A File Offset: 0x0012CC2A
	private void OnFriendsClick(UIItem item)
	{
		UIFriendsList.Show();
	}

	// Token: 0x06002F0F RID: 12047 RVA: 0x0012EA31 File Offset: 0x0012CC31
	private void OnCharStateClick(UIItem item)
	{
		global::UICharInfo.Show(Entities.Instance.me);
	}

	// Token: 0x06002F10 RID: 12048 RVA: 0x0012EA42 File Offset: 0x0012CC42
	private void OnUpgradeClick(UIItem item)
	{
		UIIAPStore.Show(false);
	}

	// Token: 0x06002F11 RID: 12049 RVA: 0x0012EA4A File Offset: 0x0012CC4A
	private void OnLinkGuestClick(UIItem item)
	{
		UIAccountCreate.Instance.ShowConvertGuest("", "", false);
	}

	// Token: 0x06002F12 RID: 12050 RVA: 0x0012EA61 File Offset: 0x0012CC61
	private void OnAddLoginAQ3DClick(UIItem item)
	{
		UIAccountCreate.Instance.ShowAddLoginAQ3D();
	}

	// Token: 0x06002F13 RID: 12051 RVA: 0x0012EA70 File Offset: 0x0012CC70
	private void OnAdventureClick(UIItem item)
	{
		NPCIA apop = ApopMap.GetApop(2872);
		if (apop != null)
		{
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
	}

	// Token: 0x06002F14 RID: 12052 RVA: 0x0012EB0F File Offset: 0x0012CD0F
	private void OnGuildClicked(UIItem item)
	{
		UIGuild.Show();
	}

	// Token: 0x06002F15 RID: 12053 RVA: 0x0012EB16 File Offset: 0x0012CD16
	private void OnDailyTasksClick(UIItem item)
	{
		UIDailyTasks.Show();
	}

	// Token: 0x06002F16 RID: 12054 RVA: 0x0012EB1D File Offset: 0x0012CD1D
	private void OnPvpClick(UIItem item)
	{
		UIPvPMainMenu.Show(Session.MyPlayerData.charClasses.FirstOrDefault((CharClass x) => x.bEquip));
	}

	// Token: 0x06002F17 RID: 12055 RVA: 0x0012EB52 File Offset: 0x0012CD52
	private void OnHousingClicked(UIItem item)
	{
		UIHouseChooser.Show();
	}

	// Token: 0x06002F18 RID: 12056 RVA: 0x0012EB5C File Offset: 0x0012CD5C
	private void Instance_LoadEnd(List<NPCIA> loadedApops)
	{
		if (loadedApops == null || loadedApops.Count == 0)
		{
			string str = string.Join(",", (from x in this.ApopIDs
			select x.ToString()).ToArray<string>());
			Debug.LogError("Fix in admin. Apops not found: " + str);
			return;
		}
	}

	// Token: 0x06002F19 RID: 12057 RVA: 0x0012EBBF File Offset: 0x0012CDBF
	private void OnMailClick(UIItem item)
	{
		UIMail.Show();
	}

	// Token: 0x06002F1A RID: 12058 RVA: 0x0012EBC8 File Offset: 0x0012CDC8
	private void CheckNotifs(UIItem notifBtn)
	{
		UINotificationIcon component = notifBtn.GetComponent<UINotificationIcon>();
		if (component != null)
		{
			component.ShouldIBeOn();
		}
	}

	// Token: 0x04002D03 RID: 11523
	private static UIMainMenu instance;

	// Token: 0x04002D04 RID: 11524
	public UIItem createlogin;

	// Token: 0x04002D05 RID: 11525
	public UIItem btnAddLoginAQ3D;

	// Token: 0x04002D06 RID: 11526
	public UIItem news;

	// Token: 0x04002D07 RID: 11527
	public UIItem inventory;

	// Token: 0x04002D08 RID: 11528
	public UIItem classes;

	// Token: 0x04002D09 RID: 11529
	public UIItem questlog;

	// Token: 0x04002D0A RID: 11530
	public UIItem maps;

	// Token: 0x04002D0B RID: 11531
	public UIItem merges;

	// Token: 0x04002D0C RID: 11532
	public UIItem potionstore;

	// Token: 0x04002D0D RID: 11533
	public UIItem btnFriends;

	// Token: 0x04002D0E RID: 11534
	public UIItem btnGuild;

	// Token: 0x04002D0F RID: 11535
	public UIItem btnCharStats;

	// Token: 0x04002D10 RID: 11536
	public UIItem btnUpgrade;

	// Token: 0x04002D11 RID: 11537
	public UIItem btnMail;

	// Token: 0x04002D12 RID: 11538
	public UIItem btnSelfieCam;

	// Token: 0x04002D13 RID: 11539
	public UIItem btnTreasureChest;

	// Token: 0x04002D14 RID: 11540
	public UIItem btnSupport;

	// Token: 0x04002D15 RID: 11541
	public UIItem btnAdventure;

	// Token: 0x04002D16 RID: 11542
	public UIItem btnDailyTasks;

	// Token: 0x04002D17 RID: 11543
	public UIItem btnPvp;

	// Token: 0x04002D18 RID: 11544
	public UIItem settings;

	// Token: 0x04002D19 RID: 11545
	public UIItem reportBug;

	// Token: 0x04002D1A RID: 11546
	public UIItem logout;

	// Token: 0x04002D1B RID: 11547
	public UIItem exit;

	// Token: 0x04002D1C RID: 11548
	public UIItem btnHousing;

	// Token: 0x04002D1D RID: 11549
	public UIGrid grid;

	// Token: 0x04002D1E RID: 11550
	public List<NPCIA> Apops = new List<NPCIA>();

	// Token: 0x04002D1F RID: 11551
	public List<int> ApopIDs = new List<int>
	{
		2872,
		2865
	};
}
