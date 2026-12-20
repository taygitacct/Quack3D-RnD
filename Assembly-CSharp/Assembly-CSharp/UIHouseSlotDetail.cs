using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x0200067C RID: 1660
public class UIHouseSlotDetail : MonoBehaviour
{
	// Token: 0x170004B5 RID: 1205
	// (get) Token: 0x06002CF4 RID: 11508 RVA: 0x0011D2B9 File Offset: 0x0011B4B9
	// (set) Token: 0x06002CF5 RID: 11509 RVA: 0x0011D2C1 File Offset: 0x0011B4C1
	public UIHouseChooser houseChooser { get; private set; }

	// Token: 0x06002CF6 RID: 11510 RVA: 0x0011D2CC File Offset: 0x0011B4CC
	public void Show(HouseData hData, UIHouseSlot hSlot, UIHouseChooser hChooser, AssetLoader<Texture2D> imageDownloader)
	{
		if (this.houseData != null && this.IsModified())
		{
			Confirmation.Show("Unsaved Changes", "Would you like to save your changes before switching?", delegate(bool isYes)
			{
				this.SaveOrRevert(isYes);
				this.houseData = null;
				this.Show(hData, hSlot, hChooser, imageDownloader);
				this.gameObject.SetActive(true);
			}, false, true, false);
			return;
		}
		this.houseSlot = hSlot;
		this.houseChooser = hChooser;
		this.imageDownloader = imageDownloader;
		this.setHouseData(hData);
	}

	// Token: 0x06002CF7 RID: 11511 RVA: 0x0011D362 File Offset: 0x0011B562
	private void setHouseData(HouseData hData)
	{
		this.houseData = hData;
		this.dataRecord = new UIHouseSlotDetail.HouseDataRecord(hData);
		this.inputRecord = new UIHouseSlotDetail.HouseDataRecord(hData);
		this.refresh();
	}

	// Token: 0x06002CF8 RID: 11512 RVA: 0x0011D38C File Offset: 0x0011B58C
	private void refresh()
	{
		this.settingsList.Clear();
		UIHouseSlotDetail.HouseSetting item = new UIHouseSlotDetail.HouseSetting(this.inputRecord.Name, this.HouseTitleInput, delegate(string s)
		{
			UILabel windowTitle = this.WindowTitle;
			UILabel houseName = this.houseSlot.HouseName;
			this.inputRecord.Name = s;
			houseName.text = s;
			windowTitle.text = s;
		}, (string s) => s);
		this.settingsList.Add(item);
		UIHouseSlotDetail.HouseSetting item2 = new UIHouseSlotDetail.HouseSetting(this.inputRecord.MaxPlayers.ToString(), this.MaxPlayersInput, delegate(string s)
		{
			int maxPlayers = string.IsNullOrEmpty(s) ? 1 : int.Parse(s);
			this.inputRecord.MaxPlayers = maxPlayers;
		}, delegate(string s)
		{
			int num = string.IsNullOrEmpty(s) ? 0 : int.Parse(s);
			if (num < 1)
			{
				MessageBox.Show("Invalid Input", "Max Players must be greater than 0", null);
				num = 1;
			}
			if (num > HousingManager.Instance.HouseMaxPlayers)
			{
				MessageBox.Show("Max Player Limit", string.Format("Max Players cannot exceed {0}", HousingManager.Instance.HouseMaxPlayers), null);
				num = HousingManager.Instance.HouseMaxPlayers;
			}
			this.inputRecord.MaxPlayers = num;
			return num.ToString();
		});
		this.settingsList.Add(item2);
		this.SetupInputText(this.inputRecord);
		this.SetupUpgrade();
		this.SetupMapGrid();
		this.SetupBuildersGrid();
	}

	// Token: 0x06002CF9 RID: 11513 RVA: 0x0011D450 File Offset: 0x0011B650
	private void SetupUpgrade()
	{
		this.HouseUpgradeBtnDCAmount.text = HousingManager.Instance.HouseItemUpgradeCost.ToString();
		this.HouseItemCountText.text = string.Format("{0} / {1}", this.houseData.HouseItemTotal, HousingManager.Instance.MaxHouseItems(this.houseData));
		this.HouseUpgradeBtnItemAmount.text = string.Format("+{0} Item Limit", HousingManager.Instance.HouseItemsPerUpgrade);
		if (Session.MyPlayerData.IsGuardian())
		{
			this.GuardianUpgradeText.text = string.Format("(+{0} Guardian Bonus)", HousingManager.Instance.HouseItemUpgradeGuardianBonus);
			this.GuardianUpgradeText.gameObject.SetActive(true);
		}
		else
		{
			this.GuardianUpgradeText.gameObject.SetActive(false);
		}
		if (this.houseData.HouseItemUpgrades == 1)
		{
			this.HouseUpgradeText.text = string.Format("(+{0} Item Limit Upgrade)", HousingManager.Instance.HouseItemsPerUpgrade);
			this.HouseUpgradeText.gameObject.SetActive(true);
		}
		else if (this.houseData.HouseItemUpgrades > 1)
		{
			this.HouseUpgradeText.text = string.Format("(+{0} Item Limit Upgrades)", this.houseData.HouseItemUpgrades * HousingManager.Instance.HouseItemUpgradeCost);
			this.HouseUpgradeText.gameObject.SetActive(true);
		}
		else
		{
			this.HouseUpgradeText.gameObject.SetActive(false);
		}
		if (this.houseData.HouseItemUpgrades >= HousingManager.Instance.HouseItemUpgradeLimit)
		{
			this.UpgradeButton.isEnabled = false;
		}
		else
		{
			this.UpgradeButton.isEnabled = true;
		}
		this.UpgradeGrid.Reposition();
	}

	// Token: 0x06002CFA RID: 11514 RVA: 0x0011D60C File Offset: 0x0011B80C
	public void SelectMap(UIMapItem uiMapItem, InventoryItem iItem)
	{
		if (this.selectedMap != null)
		{
			this.selectedMap.DisableCheckmark();
		}
		this.selectedMap = uiMapItem;
		this.inputRecord.MapID = iItem.MapID;
		this.inputRecord.MapItemID = iItem.ID;
		this.houseSlot.MapName.text = iItem.Name;
		this.houseSlot.SetImage(iItem);
	}

	// Token: 0x06002CFB RID: 11515 RVA: 0x0011D680 File Offset: 0x0011B880
	private void OnEnable()
	{
		this.SaveButton.isEnabled = false;
		foreach (UIHouseSlotDetail.HouseSetting houseSetting in this.settingsList)
		{
			houseSetting.EnableInput();
		}
		UIEventListener uieventListener = UIEventListener.Get(this.CloseButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.SaveButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnSaveButtonClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.UpgradeButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnUpgradeButtonClicked));
		EventDelegate.Add(this.VisibilityDropdown.onChange, new EventDelegate.Callback(this.OnVisibilityChanged));
		UIEventListener uieventListener4 = UIEventListener.Get(this.SettingsTab.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnSettingsTabClicked));
		UIEventListener uieventListener5 = UIEventListener.Get(this.RolesTab.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnRolesTabClicked));
		HousingManager.Instance.OnHouseRoleUpdate += this.OnHouseRoleUpdate;
		HousingManager.Instance.OnHouseUpdate += this.OnHouseUpdate;
	}

	// Token: 0x06002CFC RID: 11516 RVA: 0x0011D81C File Offset: 0x0011BA1C
	private void OnDisable()
	{
		foreach (UIHouseSlotDetail.HouseSetting houseSetting in this.settingsList)
		{
			houseSetting.DisableInput();
		}
		UIEventListener uieventListener = UIEventListener.Get(this.CloseButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.SaveButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnSaveButtonClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.UpgradeButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnUpgradeButtonClicked));
		EventDelegate.Remove(this.VisibilityDropdown.onChange, new EventDelegate.Callback(this.OnVisibilityChanged));
		UIEventListener uieventListener4 = UIEventListener.Get(this.SettingsTab.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnSettingsTabClicked));
		UIEventListener uieventListener5 = UIEventListener.Get(this.RolesTab.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnRolesTabClicked));
		HousingManager.Instance.OnHouseRoleUpdate -= this.OnHouseRoleUpdate;
		HousingManager.Instance.OnHouseUpdate -= this.OnHouseUpdate;
	}

	// Token: 0x06002CFD RID: 11517 RVA: 0x0011D9AC File Offset: 0x0011BBAC
	private void OnHouseRoleUpdate(HouseRole role)
	{
		if (role.HouseID == this.houseData.HouseID)
		{
			this.refresh();
		}
	}

	// Token: 0x06002CFE RID: 11518 RVA: 0x0011D9C7 File Offset: 0x0011BBC7
	private void OnHouseUpdate(HouseData hData)
	{
		if (hData.HouseID == this.houseData.HouseID)
		{
			this.setHouseData(hData);
		}
	}

	// Token: 0x06002CFF RID: 11519 RVA: 0x0011D9E4 File Offset: 0x0011BBE4
	private void OnVisibilityChanged()
	{
		if (this.VisibilityDropdown.value == "Public")
		{
			if (this.dataRecord.Visibility != HouseVisibility.Public)
			{
				MessageBox.Show("Your House Will Be Public!", "Your house and your character's name will appear in the public house list, which is visible to everyone.", null);
				this.houseData.ServerID = AEC.getInstance().ServerID;
			}
			this.inputRecord.Visibility = HouseVisibility.Public;
			ServerInfo serverInfo = (from x in ServerInfo.Servers
			where x.ID == this.houseData.ServerID
			select x).First<ServerInfo>();
			this.houseSlot.PublicPrivate.text = "Public - Server: " + serverInfo.Name;
			return;
		}
		if (this.VisibilityDropdown.value == "Friends Only")
		{
			this.inputRecord.Visibility = HouseVisibility.FriendsOnly;
			this.houseSlot.PublicPrivate.text = "Friends Only";
			return;
		}
		if (this.VisibilityDropdown.value == "Guild Only")
		{
			this.inputRecord.Visibility = HouseVisibility.GuildOnly;
			this.houseSlot.PublicPrivate.text = "Guild Only";
			return;
		}
		this.inputRecord.Visibility = HouseVisibility.Private;
		this.houseSlot.PublicPrivate.text = "Private";
	}

	// Token: 0x06002D00 RID: 11520 RVA: 0x0011DB17 File Offset: 0x0011BD17
	private void OnSettingsTabClicked(GameObject go)
	{
		this.SettingsWindow.SetActive(true);
		this.BuildersWindow.SetActive(false);
	}

	// Token: 0x06002D01 RID: 11521 RVA: 0x0011DB31 File Offset: 0x0011BD31
	private void OnRolesTabClicked(GameObject go)
	{
		this.SettingsWindow.SetActive(false);
		this.BuildersWindow.SetActive(true);
	}

	// Token: 0x06002D02 RID: 11522 RVA: 0x0011DB4C File Offset: 0x0011BD4C
	private void SetupBuildersGrid()
	{
		this.RolesGrid.transform.DestroyChildren();
		Dictionary<int, HouseRole> dictionary;
		HousingManager.Instance.HouseRoles.TryGetValue(this.houseData.HouseID, out dictionary);
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, HouseRole> keyValuePair in dictionary)
		{
			UIRoles component = UnityEngine.Object.Instantiate<GameObject>(this.RoleUITemplate).GetComponent<UIRoles>();
			component.gameObject.transform.SetParent(this.RolesGrid.transform, false);
			component.Init(keyValuePair.Value);
			component.gameObject.SetActive(true);
		}
		this.RolesGrid.Reposition();
	}

	// Token: 0x06002D03 RID: 11523 RVA: 0x0011DC14 File Offset: 0x0011BE14
	private void SetupMapGrid()
	{
		this.MapItemGrid.transform.DestroyChildren();
		foreach (KeyValuePair<int, InventoryItem> keyValuePair in this.houseChooser.MyMaps)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.MapItemUITemplate);
			UIMapItem component = gameObject.GetComponent<UIMapItem>();
			component.Init(keyValuePair.Value, this, this.imageDownloader);
			component.gameObject.SetActive(true);
			gameObject.transform.SetParent(this.MapItemGrid.transform, false);
			if (component.MapInventoryItem.ID == this.inputRecord.MapItemID)
			{
				component.EnableCheckmark();
				this.selectedMap = component;
			}
		}
		this.MapItemGrid.Reposition();
	}

	// Token: 0x06002D04 RID: 11524 RVA: 0x0011DCF0 File Offset: 0x0011BEF0
	private void SetupInputText(UIHouseSlotDetail.HouseDataRecord hData)
	{
		this.WindowTitle.text = hData.Name;
		this.HouseTitleInput.value = hData.Name;
		this.MaxPlayersInput.value = hData.MaxPlayers.ToString();
		switch (hData.Visibility)
		{
		case HouseVisibility.Private:
			this.VisibilityDropdown.value = "Private";
			return;
		case HouseVisibility.Public:
			this.VisibilityDropdown.value = "Public";
			return;
		case HouseVisibility.FriendsOnly:
			this.VisibilityDropdown.value = "Friends Only";
			return;
		case HouseVisibility.GuildOnly:
			this.VisibilityDropdown.value = "Guild Only";
			return;
		default:
			return;
		}
	}

	// Token: 0x06002D05 RID: 11525 RVA: 0x0011DD98 File Offset: 0x0011BF98
	private void OnUpgradeButtonClicked(GameObject go)
	{
		if (!Session.MyPlayerData.IsGuardian())
		{
			ConfirmationSpend.Show("Upgrade House Item Limit", string.Format("Wait! If you become a guardian, your house item limit would be increased by {0} across all of your houses. If you still would like to purchase this upgrade, it will grant you an additional {1} house item slots for this house only. Purchase Upgrade?", HousingManager.Instance.HouseItemUpgradeGuardianBonus, HousingManager.Instance.HouseItemsPerUpgrade), "gems", HousingManager.Instance.HouseItemUpgradeCost, "Buy", delegate(bool isYes)
			{
				if (isYes)
				{
					AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseItemUpgrade, this.houseData.HouseID, 0, 0, 0));
				}
			}, false);
			return;
		}
		Confirmation.Show("Upgrade House Item Limit", string.Format("If you purchase this upgrade, it will grant you an additional {0} house item slots for this house. Purchase Upgrade?", HousingManager.Instance.HouseItemsPerUpgrade), delegate(bool isYes)
		{
			if (isYes)
			{
				AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseItemUpgrade, this.houseData.HouseID, 0, 0, 0));
			}
		}, false, true, false);
	}

	// Token: 0x06002D06 RID: 11526 RVA: 0x0011DE38 File Offset: 0x0011C038
	private void OnSaveButtonClicked(GameObject go)
	{
		if (new ChatFilter().ProfanityCheck(this.inputRecord.Name, false).code > 0)
		{
			MessageBox.Show("Invalid House Title", "House titles cannot contain profanity!", null);
			return;
		}
		if (this.inputRecord.MapItemID != this.dataRecord.MapItemID)
		{
			Confirmation.Show("Clear House", "Switching your house's map will kick all of the players and clear out all of the furniture. Save anyway?", delegate(bool isYes)
			{
				if (isYes)
				{
					this.Save();
				}
			}, false, true, false);
			return;
		}
		if (this.inputRecord.Visibility != HouseVisibility.Public && this.dataRecord.Visibility == HouseVisibility.Public)
		{
			Confirmation.Show("Kick Other Players", "Switching your house's visibility will kick all other players except you. Save anyway?", delegate(bool isYes)
			{
				if (isYes)
				{
					this.Save();
				}
			}, false, true, false);
			return;
		}
		this.Save();
	}

	// Token: 0x06002D07 RID: 11527 RVA: 0x0011DEEC File Offset: 0x0011C0EC
	private void Save()
	{
		this.dataRecord = this.inputRecord;
		this.dataRecord.ApplyToHouseData(this.houseData);
		AEC.getInstance().sendRequest(new RequestHouseUpdate(this.houseData));
		Debug.LogWarning("Saved!");
	}

	// Token: 0x06002D08 RID: 11528 RVA: 0x0011DF2A File Offset: 0x0011C12A
	private bool IsModified()
	{
		return !this.inputRecord.Equals(this.dataRecord);
	}

	// Token: 0x06002D09 RID: 11529 RVA: 0x0011DF4B File Offset: 0x0011C14B
	private void SaveOrRevert(bool shouldSave)
	{
		if (shouldSave)
		{
			this.Save();
		}
		else
		{
			this.houseSlot.RefreshFromHouseData();
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002D0A RID: 11530 RVA: 0x0011DF70 File Offset: 0x0011C170
	private void OnCloseClicked(GameObject go)
	{
		if (UIInput.selection != null)
		{
			UIInput.selection.isSelected = false;
		}
		if (this.IsModified())
		{
			Confirmation.Show("Unsaved Changes", "Would you like to save your changes before closing?", new Action<bool>(this.SaveOrRevert), false, true, false);
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002D0B RID: 11531 RVA: 0x0011DFC8 File Offset: 0x0011C1C8
	private void Update()
	{
		if (this.IsModified())
		{
			this.SaveButton.isEnabled = true;
			return;
		}
		this.SaveButton.isEnabled = false;
	}

	// Token: 0x04002AE5 RID: 10981
	public UIButton CloseButton;

	// Token: 0x04002AE6 RID: 10982
	public UIButton SaveButton;

	// Token: 0x04002AE7 RID: 10983
	public UILabel HouseItemCount;

	// Token: 0x04002AE8 RID: 10984
	public UIButton UpgradeButton;

	// Token: 0x04002AE9 RID: 10985
	public UILabel HouseUpgradeBtnItemAmount;

	// Token: 0x04002AEA RID: 10986
	public UILabel HouseUpgradeBtnDCAmount;

	// Token: 0x04002AEB RID: 10987
	public UILabel GuardianUpgradeText;

	// Token: 0x04002AEC RID: 10988
	public UILabel HouseUpgradeText;

	// Token: 0x04002AED RID: 10989
	public UILabel HouseItemCountText;

	// Token: 0x04002AEE RID: 10990
	public UIGrid UpgradeGrid;

	// Token: 0x04002AEF RID: 10991
	public UIButton SettingsTab;

	// Token: 0x04002AF0 RID: 10992
	public UIButton RolesTab;

	// Token: 0x04002AF1 RID: 10993
	public GameObject SettingsWindow;

	// Token: 0x04002AF2 RID: 10994
	public GameObject BuildersWindow;

	// Token: 0x04002AF3 RID: 10995
	public GameObject MapItemUITemplate;

	// Token: 0x04002AF4 RID: 10996
	public UIGrid MapItemGrid;

	// Token: 0x04002AF5 RID: 10997
	public UILabel WindowTitle;

	// Token: 0x04002AF6 RID: 10998
	public UIInput HouseTitleInput;

	// Token: 0x04002AF7 RID: 10999
	public UIInput MaxPlayersInput;

	// Token: 0x04002AF8 RID: 11000
	public UIPopupList VisibilityDropdown;

	// Token: 0x04002AFA RID: 11002
	public UIGrid RolesGrid;

	// Token: 0x04002AFB RID: 11003
	public GameObject RoleUITemplate;

	// Token: 0x04002AFC RID: 11004
	private UIHouseSlot houseSlot;

	// Token: 0x04002AFD RID: 11005
	private HouseData houseData;

	// Token: 0x04002AFE RID: 11006
	private List<UIHouseSlotDetail.HouseSetting> settingsList = new List<UIHouseSlotDetail.HouseSetting>();

	// Token: 0x04002AFF RID: 11007
	private AssetLoader<Texture2D> imageDownloader;

	// Token: 0x04002B00 RID: 11008
	private UIHouseSlotDetail.HouseDataRecord dataRecord;

	// Token: 0x04002B01 RID: 11009
	private UIHouseSlotDetail.HouseDataRecord inputRecord;

	// Token: 0x04002B02 RID: 11010
	private UIMapItem selectedMap;

	// Token: 0x02000D29 RID: 3369
	private struct HouseDataRecord
	{
		// Token: 0x06004ACE RID: 19150 RVA: 0x001C741E File Offset: 0x001C561E
		public HouseDataRecord(HouseData hData)
		{
			this.Name = hData.Name;
			this.MaxPlayers = hData.MaxPlayers;
			this.Visibility = hData.Visibility;
			this.MapID = hData.MapID;
			this.MapItemID = hData.MapItemID;
		}

		// Token: 0x06004ACF RID: 19151 RVA: 0x001C745C File Offset: 0x001C565C
		public void ApplyToHouseData(HouseData hData)
		{
			hData.Name = this.Name;
			hData.MaxPlayers = this.MaxPlayers;
			hData.Visibility = this.Visibility;
			hData.MapID = this.MapID;
			hData.MapItemID = this.MapItemID;
			hData.ServerID = AEC.getInstance().ServerID;
		}

		// Token: 0x04004D44 RID: 19780
		public string Name;

		// Token: 0x04004D45 RID: 19781
		public int MaxPlayers;

		// Token: 0x04004D46 RID: 19782
		public int MapID;

		// Token: 0x04004D47 RID: 19783
		public int MapItemID;

		// Token: 0x04004D48 RID: 19784
		public HouseVisibility Visibility;
	}

	// Token: 0x02000D2A RID: 3370
	public class HouseSetting
	{
		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06004AD0 RID: 19152 RVA: 0x001C74B5 File Offset: 0x001C56B5
		// (set) Token: 0x06004AD1 RID: 19153 RVA: 0x001C74BD File Offset: 0x001C56BD
		public UIInput inputField { get; private set; }

		// Token: 0x140000F3 RID: 243
		// (add) Token: 0x06004AD2 RID: 19154 RVA: 0x001C74C8 File Offset: 0x001C56C8
		// (remove) Token: 0x06004AD3 RID: 19155 RVA: 0x001C7500 File Offset: 0x001C5700
		private event Func<string, string> onSubmit;

		// Token: 0x140000F4 RID: 244
		// (add) Token: 0x06004AD4 RID: 19156 RVA: 0x001C7538 File Offset: 0x001C5738
		// (remove) Token: 0x06004AD5 RID: 19157 RVA: 0x001C7570 File Offset: 0x001C5770
		private event Action<string> onInputChanged;

		// Token: 0x06004AD6 RID: 19158 RVA: 0x001C75A5 File Offset: 0x001C57A5
		public HouseSetting(string value, UIInput inputField, Action<string> onInputChanged, Func<string, string> onSubmit)
		{
			this.defaultValue = value;
			this.inputField = inputField;
			this.onInputChanged = onInputChanged;
			this.onSubmit = onSubmit;
			this.inputField.submitOnUnselect = true;
		}

		// Token: 0x06004AD7 RID: 19159 RVA: 0x001C75D8 File Offset: 0x001C57D8
		public void EnableInput()
		{
			UIEventListener uieventListener = UIEventListener.Get(this.inputField.gameObject);
			uieventListener.onSelect = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onSelect, new UIEventListener.BoolDelegate(this.OnInputSelected));
			EventDelegate.Add(this.inputField.onChange, new EventDelegate.Callback(this.OnInputChanged));
			EventDelegate.Add(this.inputField.onSubmit, new EventDelegate.Callback(this.OnInputSubmitted));
		}

		// Token: 0x06004AD8 RID: 19160 RVA: 0x001C7650 File Offset: 0x001C5850
		public void DisableInput()
		{
			UIEventListener uieventListener = UIEventListener.Get(this.inputField.gameObject);
			uieventListener.onSelect = (UIEventListener.BoolDelegate)Delegate.Remove(uieventListener.onSelect, new UIEventListener.BoolDelegate(this.OnInputSelected));
			EventDelegate.Remove(this.inputField.onChange, new EventDelegate.Callback(this.OnInputChanged));
			EventDelegate.Remove(this.inputField.onSubmit, new EventDelegate.Callback(this.OnInputSubmitted));
		}

		// Token: 0x06004AD9 RID: 19161 RVA: 0x001C76C8 File Offset: 0x001C58C8
		private void OnInputSelected(GameObject go, bool isSelected)
		{
			if (!isSelected)
			{
				this.inputField.value = this.defaultValue;
			}
		}

		// Token: 0x06004ADA RID: 19162 RVA: 0x001C76DE File Offset: 0x001C58DE
		private void OnInputChanged()
		{
			this.onInputChanged(this.inputField.value);
		}

		// Token: 0x06004ADB RID: 19163 RVA: 0x001C76F6 File Offset: 0x001C58F6
		private void OnInputSubmitted()
		{
			this.defaultValue = this.onSubmit(this.inputField.value);
			this.inputField.value = this.defaultValue;
		}

		// Token: 0x04004D4A RID: 19786
		private string defaultValue;
	}
}
