using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x0200037C RID: 892
public class HousingManager
{
	// Token: 0x06001E19 RID: 7705 RVA: 0x000BB49A File Offset: 0x000B969A
	public static HousingManager SetInstance(HousingManager mgr)
	{
		HousingManager._instance = mgr;
		return HousingManager._instance;
	}

	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x06001E1A RID: 7706 RVA: 0x000BB4A7 File Offset: 0x000B96A7
	public static HousingManager Instance
	{
		get
		{
			return HousingManager._instance;
		}
	}

	// Token: 0x06001E1B RID: 7707 RVA: 0x000BB4B0 File Offset: 0x000B96B0
	public void Init(ComHousingInit hInit)
	{
		this.PersonalHouseData = hInit.PersonalHouseData;
		this.HouseRoles = hInit.Roles;
		this.HouseLikes = hInit.Likes.ToHashSet<int>();
		this.HouseItemUpgradeLimit = hInit.HouseItemUpgradeLimit;
		this.HouseItemsPerUpgrade = hInit.HouseItemsPerUpgrade;
		this.HouseItemUpgradeGuardianBonus = hInit.HouseItemUpgradeGuardianBonus;
		this.HouseItemUpgradeCost = hInit.HouseItemUpgradeCost;
		this.HouseItemMaxPerSlot = hInit.HouseItemMaxPerSlot;
		this.HouseMaxPlayers = hInit.HouseMaxPlayers;
		this.HouseMaxRoles = hInit.HouseMaxRoles;
		Action<Dictionary<int, HouseData>> onHouseInit = this.OnHouseInit;
		if (onHouseInit == null)
		{
			return;
		}
		onHouseInit(this.PersonalHouseData);
	}

	// Token: 0x1400008F RID: 143
	// (add) Token: 0x06001E1C RID: 7708 RVA: 0x000BB550 File Offset: 0x000B9750
	// (remove) Token: 0x06001E1D RID: 7709 RVA: 0x000BB588 File Offset: 0x000B9788
	public event Action<ResponseHouseData> PublicHouseDataAdded;

	// Token: 0x14000090 RID: 144
	// (add) Token: 0x06001E1E RID: 7710 RVA: 0x000BB5C0 File Offset: 0x000B97C0
	// (remove) Token: 0x06001E1F RID: 7711 RVA: 0x000BB5F8 File Offset: 0x000B97F8
	public event Action<Dictionary<int, HouseData>> OnHouseInit;

	// Token: 0x14000091 RID: 145
	// (add) Token: 0x06001E20 RID: 7712 RVA: 0x000BB630 File Offset: 0x000B9830
	// (remove) Token: 0x06001E21 RID: 7713 RVA: 0x000BB668 File Offset: 0x000B9868
	public event Action<HouseData> PersonalHouseDataAdded;

	// Token: 0x14000092 RID: 146
	// (add) Token: 0x06001E22 RID: 7714 RVA: 0x000BB6A0 File Offset: 0x000B98A0
	// (remove) Token: 0x06001E23 RID: 7715 RVA: 0x000BB6D8 File Offset: 0x000B98D8
	public event Action<ComHouseItem> OnHouseItemAdded;

	// Token: 0x14000093 RID: 147
	// (add) Token: 0x06001E24 RID: 7716 RVA: 0x000BB710 File Offset: 0x000B9910
	// (remove) Token: 0x06001E25 RID: 7717 RVA: 0x000BB748 File Offset: 0x000B9948
	public event Action<int, int, int> OnHouseItemRemoved;

	// Token: 0x14000094 RID: 148
	// (add) Token: 0x06001E26 RID: 7718 RVA: 0x000BB780 File Offset: 0x000B9980
	// (remove) Token: 0x06001E27 RID: 7719 RVA: 0x000BB7B8 File Offset: 0x000B99B8
	public event Action OnHouseItemClearAll;

	// Token: 0x14000095 RID: 149
	// (add) Token: 0x06001E28 RID: 7720 RVA: 0x000BB7F0 File Offset: 0x000B99F0
	// (remove) Token: 0x06001E29 RID: 7721 RVA: 0x000BB828 File Offset: 0x000B9A28
	public event Action<HouseRole> OnHouseRoleUpdate;

	// Token: 0x14000096 RID: 150
	// (add) Token: 0x06001E2A RID: 7722 RVA: 0x000BB860 File Offset: 0x000B9A60
	// (remove) Token: 0x06001E2B RID: 7723 RVA: 0x000BB898 File Offset: 0x000B9A98
	public event Action<int, InventoryItem> OnHouseInventoryItemAdd;

	// Token: 0x14000097 RID: 151
	// (add) Token: 0x06001E2C RID: 7724 RVA: 0x000BB8D0 File Offset: 0x000B9AD0
	// (remove) Token: 0x06001E2D RID: 7725 RVA: 0x000BB908 File Offset: 0x000B9B08
	public event Action<int, long, int> OnHouseInventoryItemUpdate;

	// Token: 0x14000098 RID: 152
	// (add) Token: 0x06001E2E RID: 7726 RVA: 0x000BB940 File Offset: 0x000B9B40
	// (remove) Token: 0x06001E2F RID: 7727 RVA: 0x000BB978 File Offset: 0x000B9B78
	public event Action<int, long> OnHouseInventoryItemRemove;

	// Token: 0x14000099 RID: 153
	// (add) Token: 0x06001E30 RID: 7728 RVA: 0x000BB9B0 File Offset: 0x000B9BB0
	// (remove) Token: 0x06001E31 RID: 7729 RVA: 0x000BB9E8 File Offset: 0x000B9BE8
	public event Action<HouseData> OnHouseUpdate;

	// Token: 0x1400009A RID: 154
	// (add) Token: 0x06001E32 RID: 7730 RVA: 0x000BBA20 File Offset: 0x000B9C20
	// (remove) Token: 0x06001E33 RID: 7731 RVA: 0x000BBA58 File Offset: 0x000B9C58
	public event Action<ComHouseBuildData> OnHouseBuildDataRecieved;

	// Token: 0x1400009B RID: 155
	// (add) Token: 0x06001E34 RID: 7732 RVA: 0x000BBA90 File Offset: 0x000B9C90
	// (remove) Token: 0x06001E35 RID: 7733 RVA: 0x000BBAC8 File Offset: 0x000B9CC8
	public event Action<List<ComHouseItemListData>, int> OnHouseItemListRecieved;

	// Token: 0x1400009C RID: 156
	// (add) Token: 0x06001E36 RID: 7734 RVA: 0x000BBB00 File Offset: 0x000B9D00
	// (remove) Token: 0x06001E37 RID: 7735 RVA: 0x000BBB38 File Offset: 0x000B9D38
	public event Action<int, List<ComHouseBuilder>> onHouseBuildersListRecieved;

	// Token: 0x1400009D RID: 157
	// (add) Token: 0x06001E38 RID: 7736 RVA: 0x000BBB70 File Offset: 0x000B9D70
	// (remove) Token: 0x06001E39 RID: 7737 RVA: 0x000BBBA8 File Offset: 0x000B9DA8
	public event Action<bool> OnEditModeChanged;

	// Token: 0x1400009E RID: 158
	// (add) Token: 0x06001E3A RID: 7738 RVA: 0x000BBBE0 File Offset: 0x000B9DE0
	// (remove) Token: 0x06001E3B RID: 7739 RVA: 0x000BBC18 File Offset: 0x000B9E18
	public event Action<int> OnHouseLiked;

	// Token: 0x1400009F RID: 159
	// (add) Token: 0x06001E3C RID: 7740 RVA: 0x000BBC50 File Offset: 0x000B9E50
	// (remove) Token: 0x06001E3D RID: 7741 RVA: 0x000BBC88 File Offset: 0x000B9E88
	public event Action<int> OnHouseUnliked;

	// Token: 0x06001E3E RID: 7742 RVA: 0x000BBCBD File Offset: 0x000B9EBD
	public IEnumerator HandleHouseJoin(ComHouseData comHouseData)
	{
		SelectionManager.Instance.DeselectAll();
		this.Clear();
		GameObject gameObject = new GameObject("House");
		this.houseInstance = gameObject.AddComponent<House>();
		this.houseInstance.Show(comHouseData.hData, comHouseData.BuildData, comHouseData.Roles);
		if (comHouseData.hItems != null)
		{
			yield return this.houseInstance.AddItems(comHouseData.hItems, comHouseData.hItemInfos);
		}
		yield break;
	}

	// Token: 0x06001E3F RID: 7743 RVA: 0x000BBCD3 File Offset: 0x000B9ED3
	public void Clear()
	{
		if (this.houseInstance != null)
		{
			UnityEngine.Object.Destroy(this.houseInstance.gameObject);
			this.houseInstance = null;
		}
	}

	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x06001E40 RID: 7744 RVA: 0x000BBCFA File Offset: 0x000B9EFA
	// (set) Token: 0x06001E41 RID: 7745 RVA: 0x000BBD02 File Offset: 0x000B9F02
	public int ClientPublicHouseDataVersion { get; private set; } = -1;

	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x06001E42 RID: 7746 RVA: 0x000BBD0B File Offset: 0x000B9F0B
	// (set) Token: 0x06001E43 RID: 7747 RVA: 0x000BBD13 File Offset: 0x000B9F13
	public HouseDataCategory ClientPublicHouseDataCategory { get; set; }

	// Token: 0x06001E44 RID: 7748 RVA: 0x000BBD1C File Offset: 0x000B9F1C
	private void AddPersonalHouseData(HouseData hData)
	{
		this.PersonalHouseData.Add(hData.HouseID, hData);
	}

	// Token: 0x06001E45 RID: 7749 RVA: 0x000BBD30 File Offset: 0x000B9F30
	public void SetPersonalHouseData(Dictionary<int, HouseData> hDataDict)
	{
		this.PersonalHouseData = hDataDict;
		if (this.PersonalHouseData == null)
		{
			this.PersonalHouseData = new Dictionary<int, HouseData>();
		}
		if (this.houseInstance != null)
		{
			HouseData houseData;
			this.PersonalHouseData.TryGetValue(this.houseInstance.houseData.HouseID, out houseData);
			if (houseData != null)
			{
				this.houseInstance.HouseUpdate(houseData);
			}
		}
	}

	// Token: 0x06001E46 RID: 7750 RVA: 0x000BBD94 File Offset: 0x000B9F94
	public int MaxHouseItems(HouseData houseData)
	{
		int num = this.HouseItemMaxPerSlot;
		num += this.HouseItemsPerUpgrade * houseData.HouseItemUpgrades;
		if (houseData.IsGuardian)
		{
			num += this.HouseItemUpgradeGuardianBonus;
		}
		return num;
	}

	// Token: 0x06001E47 RID: 7751 RVA: 0x000BBDCC File Offset: 0x000B9FCC
	private void AddPublicHouseData(ResponseHouseData hData)
	{
		if (this.PublicHouseData == null || this.ClientPublicHouseDataVersion != hData.ListVersion || this.ClientPublicHouseDataCategory != hData.Category || hData.Category == HouseDataCategory.Query)
		{
			this.PublicHouseData = new Dictionary<int, HouseData>();
			this.ClientPublicHouseDataCategory = hData.Category;
			this.ClientPublicHouseDataVersion = hData.ListVersion;
		}
		this.PublicHouseDataCount = hData.ServerListCount;
		if (hData.HouseData != null)
		{
			foreach (KeyValuePair<int, HouseData> keyValuePair in hData.HouseData)
			{
				this.PublicHouseData[keyValuePair.Key] = keyValuePair.Value;
			}
		}
	}

	// Token: 0x06001E48 RID: 7752 RVA: 0x000BBE98 File Offset: 0x000BA098
	private void HouseRoleUpdate(HouseRole role)
	{
		if (this.PersonalHouseData.ContainsKey(role.HouseID))
		{
			Dictionary<int, HouseRole> dictionary;
			this.HouseRoles.TryGetValue(role.HouseID, out dictionary);
			if (dictionary != null)
			{
				HouseRole houseRole;
				dictionary.TryGetValue(role.CharID, out houseRole);
				if (houseRole == null)
				{
					dictionary.Add(role.CharID, role);
					return;
				}
				houseRole.RoleBitField = role.RoleBitField;
				if (houseRole.RoleBitField == 0)
				{
					dictionary.Remove(role.CharID);
					if (dictionary.Count == 0)
					{
						this.HouseRoles.Remove(role.HouseID);
						return;
					}
				}
			}
			else
			{
				Dictionary<int, HouseRole> dictionary2 = new Dictionary<int, HouseRole>();
				dictionary2.Add(role.CharID, role);
				this.HouseRoles.Add(role.HouseID, dictionary2);
			}
		}
	}

	// Token: 0x06001E49 RID: 7753 RVA: 0x000BBF53 File Offset: 0x000BA153
	public void HandleHouseItemAdd(ComHouseItem hItem)
	{
		Action<ComHouseItem> onHouseItemAdded = this.OnHouseItemAdded;
		if (onHouseItemAdded == null)
		{
			return;
		}
		onHouseItemAdded(hItem);
	}

	// Token: 0x06001E4A RID: 7754 RVA: 0x000BBF66 File Offset: 0x000BA166
	public void HandleHouseItemRemove(int itemID, int houseItemID, int houseID)
	{
		Action<int, int, int> onHouseItemRemoved = this.OnHouseItemRemoved;
		if (onHouseItemRemoved == null)
		{
			return;
		}
		onHouseItemRemoved(itemID, houseItemID, houseID);
	}

	// Token: 0x06001E4B RID: 7755 RVA: 0x000BBF7B File Offset: 0x000BA17B
	private void HouseUpdate(HouseData hData)
	{
		if (hData.OwnerID != Entities.Instance.me.ID)
		{
			return;
		}
		if (this.PersonalHouseData.ContainsKey(hData.HouseID))
		{
			this.PersonalHouseData[hData.HouseID] = hData;
		}
	}

	// Token: 0x06001E4C RID: 7756 RVA: 0x000BBFBA File Offset: 0x000BA1BA
	public void HandleHouseUpdate(HouseData hData)
	{
		this.HouseUpdate(hData);
		House house = this.houseInstance;
		if (house != null)
		{
			house.HouseUpdate(hData);
		}
		Action<HouseData> onHouseUpdate = this.OnHouseUpdate;
		if (onHouseUpdate == null)
		{
			return;
		}
		onHouseUpdate(hData);
	}

	// Token: 0x06001E4D RID: 7757 RVA: 0x000BBFE6 File Offset: 0x000BA1E6
	public void HandleHouseRoleUpdate(HouseRole hRole)
	{
		this.HouseRoleUpdate(hRole);
		House house = this.houseInstance;
		if (house != null)
		{
			house.HouseRoleUpdate(hRole);
		}
		Action<HouseRole> onHouseRoleUpdate = this.OnHouseRoleUpdate;
		if (onHouseRoleUpdate == null)
		{
			return;
		}
		onHouseRoleUpdate(hRole);
	}

	// Token: 0x06001E4E RID: 7758 RVA: 0x000BC012 File Offset: 0x000BA212
	public void HandleHouseBuildData(ComHouseBuildData buildData)
	{
		House house = this.houseInstance;
		if (house != null)
		{
			house.SetBuildData(buildData);
		}
		Action<ComHouseBuildData> onHouseBuildDataRecieved = this.OnHouseBuildDataRecieved;
		if (onHouseBuildDataRecieved == null)
		{
			return;
		}
		onHouseBuildDataRecieved(buildData);
	}

	// Token: 0x06001E4F RID: 7759 RVA: 0x000BC037 File Offset: 0x000BA237
	public void HandleEditModeChanged(bool isEditing)
	{
		if (isEditing)
		{
			House house = this.houseInstance;
			if (house != null)
			{
				house.EnterEditMode();
			}
		}
		else
		{
			House house2 = this.houseInstance;
			if (house2 != null)
			{
				house2.ExitEditMode();
			}
		}
		Action<bool> onEditModeChanged = this.OnEditModeChanged;
		if (onEditModeChanged == null)
		{
			return;
		}
		onEditModeChanged(isEditing);
	}

	// Token: 0x06001E50 RID: 7760 RVA: 0x000BC074 File Offset: 0x000BA274
	public void HandleHousingResponse(Response response)
	{
		switch (response.cmd)
		{
		case 2:
		{
			ResponseHouseItemMove responseHouseItemMove = response as ResponseHouseItemMove;
			House house = this.houseInstance;
			if (house == null)
			{
				return;
			}
			house.MoveItem(responseHouseItemMove.ComMove);
			return;
		}
		case 3:
		case 5:
		case 6:
		case 11:
		case 12:
		case 13:
		case 15:
		case 16:
		case 23:
		case 24:
			break;
		case 4:
		{
			ResponseHouseItemClearAll responseHouseItemClearAll = response as ResponseHouseItemClearAll;
			House house2 = this.houseInstance;
			if (house2 != null)
			{
				house2.Clear(responseHouseItemClearAll.HouseItemCounts);
			}
			Action onHouseItemClearAll = this.OnHouseItemClearAll;
			if (onHouseItemClearAll == null)
			{
				return;
			}
			onHouseItemClearAll();
			return;
		}
		case 7:
			Confirmation.Show("Save House?", "There are unsaved modifications, would you like to save your house before exiting?", delegate(bool isYes)
			{
				if (isYes)
				{
					AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseSaveExit, 0, 0, 0, 0));
					return;
				}
				AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseForceExit, 0, 0, 0, 0));
			}, true, true, false);
			return;
		case 8:
		{
			ResponseHouseData responseHouseData = response as ResponseHouseData;
			if (responseHouseData.Category == HouseDataCategory.PersonalHouseList)
			{
				Debug.LogError("Invalid housing data in response.");
				return;
			}
			this.AddPublicHouseData(responseHouseData);
			Action<ResponseHouseData> publicHouseDataAdded = this.PublicHouseDataAdded;
			if (publicHouseDataAdded == null)
			{
				return;
			}
			publicHouseDataAdded(responseHouseData);
			return;
		}
		case 9:
		{
			ResponseHouseAdd responseHouseAdd = response as ResponseHouseAdd;
			this.AddPersonalHouseData(responseHouseAdd.HouseData);
			Action<HouseData> personalHouseDataAdded = this.PersonalHouseDataAdded;
			if (personalHouseDataAdded == null)
			{
				return;
			}
			personalHouseDataAdded(responseHouseAdd.HouseData);
			return;
		}
		case 10:
		{
			ResponseHouseUpdate responseHouseUpdate = response as ResponseHouseUpdate;
			this.HandleHouseUpdate(responseHouseUpdate.HouseData);
			return;
		}
		case 14:
		{
			ResponseHouseItemList responseHouseItemList = response as ResponseHouseItemList;
			Action<List<ComHouseItemListData>, int> onHouseItemListRecieved = this.OnHouseItemListRecieved;
			if (onHouseItemListRecieved == null)
			{
				return;
			}
			onHouseItemListRecieved(responseHouseItemList.hItems, responseHouseItemList.ItemID);
			return;
		}
		case 17:
		{
			ResponseHouseItems respHouseItems = response as ResponseHouseItems;
			House house3 = this.houseInstance;
			if (house3 == null)
			{
				return;
			}
			house3.ProcessItems(respHouseItems);
			return;
		}
		case 18:
		{
			ResponseHouseBuild responseHouseBuild = response as ResponseHouseBuild;
			this.HandleHouseBuildData(responseHouseBuild.BuildData);
			return;
		}
		case 19:
		{
			ResponseHouseRoleUpdate responseHouseRoleUpdate = response as ResponseHouseRoleUpdate;
			this.HandleHouseRoleUpdate(responseHouseRoleUpdate.Role);
			break;
		}
		case 20:
		{
			ResponseHouseInventoryItemAdd responseHouseInventoryItemAdd = response as ResponseHouseInventoryItemAdd;
			House house4 = this.houseInstance;
			if (house4 != null)
			{
				house4.InventoryItemAdd(responseHouseInventoryItemAdd.HouseID, responseHouseInventoryItemAdd.Item);
			}
			Action<int, InventoryItem> onHouseInventoryItemAdd = this.OnHouseInventoryItemAdd;
			if (onHouseInventoryItemAdd == null)
			{
				return;
			}
			onHouseInventoryItemAdd(responseHouseInventoryItemAdd.HouseID, responseHouseInventoryItemAdd.Item);
			return;
		}
		case 21:
		{
			ResponseHouseInventoryItemUpdate responseHouseInventoryItemUpdate = response as ResponseHouseInventoryItemUpdate;
			House house5 = this.houseInstance;
			if (house5 != null)
			{
				house5.InventoryItemUpdate(responseHouseInventoryItemUpdate.HouseID, responseHouseInventoryItemUpdate.CharItemID, responseHouseInventoryItemUpdate.Quantity);
			}
			Action<int, long, int> onHouseInventoryItemUpdate = this.OnHouseInventoryItemUpdate;
			if (onHouseInventoryItemUpdate == null)
			{
				return;
			}
			onHouseInventoryItemUpdate(responseHouseInventoryItemUpdate.HouseID, responseHouseInventoryItemUpdate.CharItemID, responseHouseInventoryItemUpdate.Quantity);
			return;
		}
		case 22:
		{
			ResponseHouseInventoryItemRemove responseHouseInventoryItemRemove = response as ResponseHouseInventoryItemRemove;
			House house6 = this.houseInstance;
			if (house6 != null)
			{
				house6.InventoryItemRemove(responseHouseInventoryItemRemove.HouseID, responseHouseInventoryItemRemove.CharItemID);
			}
			Action<int, long> onHouseInventoryItemRemove = this.OnHouseInventoryItemRemove;
			if (onHouseInventoryItemRemove == null)
			{
				return;
			}
			onHouseInventoryItemRemove(responseHouseInventoryItemRemove.HouseID, responseHouseInventoryItemRemove.CharItemID);
			return;
		}
		case 25:
		{
			ResponseHouseCommand responseHouseCommand = response as ResponseHouseCommand;
			this.HouseLikes.Add(responseHouseCommand.HouseID);
			Action<int> onHouseLiked = this.OnHouseLiked;
			if (onHouseLiked == null)
			{
				return;
			}
			onHouseLiked(responseHouseCommand.HouseID);
			return;
		}
		case 26:
		{
			ResponseHouseCommand responseHouseCommand2 = response as ResponseHouseCommand;
			this.HouseLikes.Remove(responseHouseCommand2.HouseID);
			Action<int> onHouseUnliked = this.OnHouseUnliked;
			if (onHouseUnliked == null)
			{
				return;
			}
			onHouseUnliked(responseHouseCommand2.HouseID);
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x04001760 RID: 5984
	private static HousingManager _instance;

	// Token: 0x04001761 RID: 5985
	public Dictionary<int, HouseData> PersonalHouseData = new Dictionary<int, HouseData>();

	// Token: 0x04001762 RID: 5986
	public Dictionary<int, Dictionary<int, HouseRole>> HouseRoles = new Dictionary<int, Dictionary<int, HouseRole>>();

	// Token: 0x04001763 RID: 5987
	public HashSet<int> HouseLikes = new HashSet<int>();

	// Token: 0x04001764 RID: 5988
	public int HouseItemUpgradeLimit;

	// Token: 0x04001765 RID: 5989
	public int HouseItemsPerUpgrade;

	// Token: 0x04001766 RID: 5990
	public int HouseItemUpgradeGuardianBonus;

	// Token: 0x04001767 RID: 5991
	public int HouseItemUpgradeCost;

	// Token: 0x04001768 RID: 5992
	public int HouseItemMaxPerSlot;

	// Token: 0x04001769 RID: 5993
	public int HouseMaxPlayers;

	// Token: 0x0400176A RID: 5994
	public int HouseMaxRoles;

	// Token: 0x0400177C RID: 6012
	public House houseInstance;

	// Token: 0x0400177D RID: 6013
	public const int MAX_EDIT_DISTANCE = 100;

	// Token: 0x0400177E RID: 6014
	public Dictionary<int, HouseData> PublicHouseData = new Dictionary<int, HouseData>();

	// Token: 0x0400177F RID: 6015
	public int PublicHouseDataCount;
}
