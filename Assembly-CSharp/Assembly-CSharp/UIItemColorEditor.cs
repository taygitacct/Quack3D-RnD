using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using StatCurves;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000691 RID: 1681
public class UIItemColorEditor : MonoBehaviour
{
	// Token: 0x170004C2 RID: 1218
	// (get) Token: 0x06002E0A RID: 11786 RVA: 0x0012502E File Offset: 0x0012322E
	// (set) Token: 0x06002E0B RID: 11787 RVA: 0x00125035 File Offset: 0x00123235
	public static UIItemColorEditor Instance { get; private set; }

	// Token: 0x06002E0C RID: 11788 RVA: 0x00125040 File Offset: 0x00123240
	public static void Toggle(string slotArg = null)
	{
		if (UIItemColorEditor.Instance == null)
		{
			GameObject gameObject = new GameObject("UIItemColorEditor");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			UIItemColorEditor.Instance = gameObject.AddComponent<UIItemColorEditor>();
		}
		else if (string.IsNullOrEmpty(slotArg))
		{
			UIItemColorEditor.Instance.requestClose = true;
			return;
		}
		if (!string.IsNullOrEmpty(slotArg))
		{
			UIItemColorEditor.Instance.SelectSlotByName(slotArg);
		}
	}

	// Token: 0x06002E0D RID: 11789 RVA: 0x001250A0 File Offset: 0x001232A0
	private void OnDestroy()
	{
		UICamera.externalUIBlock = false;
		UICamera.externalInputFocus = false;
		if (UIItemColorEditor.Me != null && UIItemColorEditor.Me.playerAssetController != null)
		{
			UIItemColorEditor.Me.playerAssetController.SuppressCheckEmotes = false;
		}
		if (this.panelBg != null)
		{
			UnityEngine.Object.Destroy(this.panelBg);
			this.panelBg = null;
		}
		this.orbit.End();
		this.lighting.Release();
		this.ShowWeaponRenderers();
		this.bounds.Release();
		this.picker.Dispose();
		this.assets.Dispose();
		if (UINPCColorEditor.Instance == null)
		{
			UIItemPreviewWindow.Close();
		}
		if (UIItemColorEditor.Instance == this)
		{
			UIItemColorEditor.Instance = null;
		}
	}

	// Token: 0x170004C3 RID: 1219
	// (get) Token: 0x06002E0E RID: 11790 RVA: 0x00125164 File Offset: 0x00123364
	private static Player Me
	{
		get
		{
			if (Entities.Instance == null)
			{
				return null;
			}
			return Entities.Instance.me;
		}
	}

	// Token: 0x06002E0F RID: 11791 RVA: 0x00125179 File Offset: 0x00123379
	private static bool IsPreviewableSlot(EquipItemSlot slot)
	{
		return Array.IndexOf<EquipItemSlot>(PlayerAssetController.AttachOnlyEquipSlots, slot) >= 0 || Array.IndexOf<EquipItemSlot>(UIItemColorEditor.BodySlots, slot) >= 0 || ItemSlots.IsWeaponSlot(slot);
	}

	// Token: 0x06002E10 RID: 11792 RVA: 0x0012519F File Offset: 0x0012339F
	private static string ItemName(int itemID)
	{
		return ItemNameCache.Name(itemID);
	}

	// Token: 0x06002E11 RID: 11793 RVA: 0x001251A8 File Offset: 0x001233A8
	private EquipItem CurrentEquip(EquipItemSlot slot)
	{
		Player me = UIItemColorEditor.Me;
		if (me == null || me.baseAsset == null)
		{
			return null;
		}
		EquipItem result;
		if (this.hiddenItems.TryGetValue(slot, out result))
		{
			return result;
		}
		EquipItem result2;
		me.baseAsset.equips.TryGetValue(slot, out result2);
		return result2;
	}

	// Token: 0x06002E12 RID: 11794 RVA: 0x001251EF File Offset: 0x001233EF
	private static bool IsWeaponKey(EquipItemSlot slot)
	{
		return slot == EquipItemSlot.Weapon || ItemSlots.IsWeaponSlot(slot);
	}

	// Token: 0x06002E13 RID: 11795 RVA: 0x001251FE File Offset: 0x001233FE
	private bool IsHidden(EquipItemSlot slot)
	{
		if (!UIItemColorEditor.IsWeaponKey(slot))
		{
			return this.hiddenItems.ContainsKey(slot);
		}
		return this.weaponHidden;
	}

	// Token: 0x06002E14 RID: 11796 RVA: 0x0012521C File Offset: 0x0012341C
	private void ToggleHidden(EquipItemSlot slot)
	{
		if (UIItemColorEditor.IsWeaponKey(slot))
		{
			this.weaponHidden = !this.weaponHidden;
			if (!this.weaponHidden)
			{
				this.ShowWeaponRenderers();
			}
			return;
		}
		Player me = UIItemColorEditor.Me;
		PlayerAssetController playerAssetController = (me != null) ? me.playerAssetController : null;
		if (playerAssetController == null || !playerAssetController.IsAssetLoadComplete || me.overrideAsset != null)
		{
			this.status = ((me != null && me.overrideAsset != null) ? "Can't hide items while mounted / in a travel form." : "Busy rebuilding; try again in a moment.");
			return;
		}
		if (this.pendingSlowApply)
		{
			EquipItemSlot? equipItemSlot = this.selectedSlot;
			if (equipItemSlot.GetValueOrDefault() == slot & equipItemSlot != null)
			{
				this.ApplyNow();
				if (this.pendingSlowApply)
				{
					this.status = "Busy rebuilding; try again in a moment.";
					return;
				}
			}
		}
		EntityAsset entityAsset = new EntityAsset(me.baseAsset);
		EquipItem value;
		if (this.hiddenItems.TryGetValue(slot, out value))
		{
			this.hiddenItems.Remove(slot);
			entityAsset.equips[slot] = value;
		}
		else
		{
			EquipItem equipItem = this.CurrentEquip(slot);
			if (equipItem == null)
			{
				return;
			}
			if (!this.originals.ContainsKey(slot))
			{
				this.originals[slot] = equipItem;
			}
			this.hiddenItems[slot] = equipItem;
			entityAsset.equips.Remove(slot);
		}
		me.UpdateAsset(entityAsset);
		this.lastApplied = me.baseAsset;
	}

	// Token: 0x06002E15 RID: 11797 RVA: 0x0012536C File Offset: 0x0012356C
	private void HideWeaponRenderers(PlayerAssetController pac)
	{
		if (!this.weaponHidden || pac == null || pac.WeaponGameobjects == null)
		{
			return;
		}
		pac.ShowGauntletGloves(true);
		foreach (GameObject gameObject in pac.WeaponGameobjects)
		{
			if (!(gameObject == null))
			{
				foreach (Renderer renderer in gameObject.GetComponentsInChildren<Renderer>(true))
				{
					if (renderer.enabled)
					{
						renderer.enabled = false;
						this.weaponRenderersOff.Add(renderer);
					}
				}
			}
		}
	}

	// Token: 0x06002E16 RID: 11798 RVA: 0x0012541C File Offset: 0x0012361C
	private void ShowWeaponRenderers()
	{
		bool flag = this.weaponRenderersOff.Count > 0;
		foreach (Renderer renderer in this.weaponRenderersOff)
		{
			if (renderer != null)
			{
				renderer.enabled = true;
			}
		}
		this.weaponRenderersOff.Clear();
		if (flag && UIItemColorEditor.Me != null && UIItemColorEditor.Me.playerAssetController != null)
		{
			UIItemColorEditor.Me.playerAssetController.ShowGauntletGloves(false);
		}
	}

	// Token: 0x170004C4 RID: 1220
	// (get) Token: 0x06002E17 RID: 11799 RVA: 0x001254C0 File Offset: 0x001236C0
	private bool HasTarget
	{
		get
		{
			return this.selectedSlot != null || this.windowItem != null;
		}
	}

	// Token: 0x170004C5 RID: 1221
	// (get) Token: 0x06002E18 RID: 11800 RVA: 0x001254DC File Offset: 0x001236DC
	private EquipItemSlot EditSlot
	{
		get
		{
			EquipItemSlot? equipItemSlot = this.selectedSlot;
			if (equipItemSlot != null)
			{
				return equipItemSlot.GetValueOrDefault();
			}
			if (this.windowItem == null)
			{
				return EquipItemSlot.None;
			}
			return this.windowItem.EquipSlot;
		}
	}

	// Token: 0x06002E19 RID: 11801 RVA: 0x00125516 File Offset: 0x00123716
	private EquipItem EditedItem()
	{
		if (this.selectedSlot == null)
		{
			return this.windowItem;
		}
		return this.CurrentEquip(this.selectedSlot.Value);
	}

	// Token: 0x06002E1A RID: 11802 RVA: 0x00125540 File Offset: 0x00123740
	private EquipItem ServerItem()
	{
		if (this.selectedSlot == null)
		{
			return this.windowItem;
		}
		EquipItemSlot value = this.selectedSlot.Value;
		EquipItem result;
		if (this.tryOnBase.TryGetValue(value, out result))
		{
			return result;
		}
		EquipItem equipItem;
		if (!this.originals.TryGetValue(value, out equipItem) || equipItem == null)
		{
			return this.CurrentEquip(value);
		}
		return equipItem;
	}

	// Token: 0x170004C6 RID: 1222
	// (get) Token: 0x06002E1B RID: 11803 RVA: 0x0012559C File Offset: 0x0012379C
	private bool TargetEdited
	{
		get
		{
			if (this.selectedSlot == null)
			{
				return this.windowEdited;
			}
			return (this.originals.ContainsKey(this.selectedSlot.Value) && !this.tryOnBase.ContainsKey(this.selectedSlot.Value)) || this.TriedOnEdited(this.selectedSlot.Value);
		}
	}

	// Token: 0x06002E1C RID: 11804 RVA: 0x00125600 File Offset: 0x00123800
	private bool TriedOnEdited(EquipItemSlot slot)
	{
		EquipItem a;
		return this.tryOnBase.TryGetValue(slot, out a) && !PlayerAssetController.EquipItemsEqual(a, this.CurrentEquip(slot));
	}

	// Token: 0x06002E1D RID: 11805 RVA: 0x0012562F File Offset: 0x0012382F
	private static bool IsPet(Item item)
	{
		return item.Type == ItemType.Pet || item.EquipSlot == EquipItemSlot.Pet;
	}

	// Token: 0x06002E1E RID: 11806 RVA: 0x00125648 File Offset: 0x00123848
	private static int TravelNpcID(Item item)
	{
		if (item.TravelParams == null)
		{
			return 0;
		}
		List<int> npcIDPool = item.TravelParams.NpcIDPool;
		int num;
		if (npcIDPool == null)
		{
			num = 0;
		}
		else
		{
			num = npcIDPool.FirstOrDefault((int id) => id > 0);
		}
		int num2 = num;
		if (num2 > 0)
		{
			return num2;
		}
		if (UIItemColorEditor.Me != null && UIItemColorEditor.Me.baseAsset != null && !(UIItemColorEditor.Me.baseAsset.gender != "F"))
		{
			return item.TravelParams.fNpcID;
		}
		return item.TravelParams.mNpcID;
	}

	// Token: 0x06002E1F RID: 11807 RVA: 0x001256E4 File Offset: 0x001238E4
	private static bool IsMountLike(Item item)
	{
		return !UIItemColorEditor.IsPet(item) && UIItemColorEditor.TravelNpcID(item) > 0;
	}

	// Token: 0x06002E20 RID: 11808 RVA: 0x001256F9 File Offset: 0x001238F9
	private static bool IsNpcBody(Item item)
	{
		return item != null && (UIItemColorEditor.IsPet(item) || UIItemColorEditor.IsMountLike(item) || UIItemColorEditor.IsStandalone(item) || UIItemColorEditor.IsHouseItem(item));
	}

	// Token: 0x06002E21 RID: 11809 RVA: 0x00125720 File Offset: 0x00123920
	private static bool IsHouseItem(Item item)
	{
		return item != null && item.Type == ItemType.HouseItem;
	}

	// Token: 0x06002E22 RID: 11810 RVA: 0x00125731 File Offset: 0x00123931
	private static bool IsNeverWorn(Item item)
	{
		return item != null && (UIItemColorEditor.IsMountLike(item) || UIItemColorEditor.IsHouseItem(item));
	}

	// Token: 0x06002E23 RID: 11811 RVA: 0x00125748 File Offset: 0x00123948
	private static bool IsStandalone(Item item)
	{
		return item != null && (ItemSlots.IsToolSlot(item.EquipSlot) || item.EquipSlot == EquipItemSlot.Bobber || item.Type == ItemType.FishingRod || item.Type == ItemType.Bobber);
	}

	// Token: 0x06002E24 RID: 11812 RVA: 0x0012577C File Offset: 0x0012397C
	private static bool IsBobber(Item item)
	{
		return item.EquipSlot == EquipItemSlot.Bobber || item.Type == ItemType.Bobber;
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x00125794 File Offset: 0x00123994
	private static bool IsEditableInventoryItem(InventoryItem item)
	{
		return UIItemColorEditor.IsPet(item) || UIItemColorEditor.IsMountLike(item) || UIItemColorEditor.IsStandalone(item) || (item.IsEquipType && item.EquipSlot != EquipItemSlot.Class && UIItemColorEditor.IsPreviewableSlot(item.EquipSlot));
	}

	// Token: 0x06002E26 RID: 11814 RVA: 0x001257D0 File Offset: 0x001239D0
	private static bool CanTryOn(Player me, Item item)
	{
		return me != null && me.baseAsset != null && !UIItemColorEditor.IsNpcBody(item) && item.IsEquipType && item.EquipSlot != EquipItemSlot.Class && UIItemColorEditor.IsPreviewableSlot(item.EquipSlot) && (!ItemSlots.IsWeaponSlot(item.EquipSlot) || me.baseAsset.equips.ContainsKey(item.EquipSlot));
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x00125838 File Offset: 0x00123A38
	private static bool IsMyEquippedPet(Item item)
	{
		if (UIItemColorEditor.IsPet(item))
		{
			MyPlayerData myPlayerData = Session.MyPlayerData;
			if (((myPlayerData != null) ? myPlayerData.items : null) != null)
			{
				return Session.MyPlayerData.items.Any((InventoryItem i) => i.ID == item.ID && i.IsEquipped && UIItemColorEditor.IsPet(i));
			}
		}
		return false;
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x00125890 File Offset: 0x00123A90
	private bool TargetIsEquipped()
	{
		if (this.selectedSlot != null)
		{
			return !this.tryOnBase.ContainsKey(this.selectedSlot.Value);
		}
		InventoryItem inventoryItem = this.windowItem as InventoryItem;
		return inventoryItem != null && inventoryItem.IsEquipped;
	}

	// Token: 0x06002E29 RID: 11817 RVA: 0x001258DC File Offset: 0x00123ADC
	private void SelectSlotByName(string slotName)
	{
		EquipItemSlot slot;
		if (!Enum.TryParse<EquipItemSlot>(slotName, true, out slot) || !UIItemColorEditor.IsPreviewableSlot(slot))
		{
			Chat.Notify("Item Color Editor: '" + slotName + "' is not a previewable slot.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		if (this.CurrentEquip(slot) == null)
		{
			Chat.Notify("Item Color Editor: nothing equipped in " + slot.ToString() + ".", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		this.SelectSlot(slot);
	}

	// Token: 0x06002E2A RID: 11818 RVA: 0x00125950 File Offset: 0x00123B50
	private void SelectSlot(EquipItemSlot slot)
	{
		this.LeaveTarget();
		this.selectedSlot = new EquipItemSlot?(slot);
		EquipItem equipItem = this.CurrentEquip(slot);
		if (equipItem == null)
		{
			return;
		}
		this.editCharItemID = 0L;
		this.SeedFrom(equipItem);
		this.status = "";
	}

	// Token: 0x06002E2B RID: 11819 RVA: 0x00125995 File Offset: 0x00123B95
	private void LeaveTarget()
	{
		if (this.pendingSlowApply && this.selectedSlot != null)
		{
			this.ApplyNow();
		}
		this.RestoreLivePet();
		this.windowItem = null;
		this.windowEdited = false;
		this.saveMode = UIItemColorEditor.SaveMode.None;
	}

	// Token: 0x06002E2C RID: 11820 RVA: 0x001259D0 File Offset: 0x00123BD0
	private void RestoreLivePet()
	{
		if (this.livePetChanged && UIItemColorEditor.Me != null)
		{
			MyPlayerData myPlayerData = Session.MyPlayerData;
			Item item;
			if (myPlayerData == null)
			{
				item = null;
			}
			else
			{
				List<InventoryItem> items = myPlayerData.items;
				if (items == null)
				{
					item = null;
				}
				else
				{
					item = items.FirstOrDefault((InventoryItem i) => i.IsEquipped && UIItemColorEditor.IsPet(i));
				}
			}
			Item item2 = item;
			if (item2 != null)
			{
				UIItemColorEditor.Me.EquipPet(item2);
			}
		}
		this.livePetChanged = false;
	}

	// Token: 0x06002E2D RID: 11821 RVA: 0x00125A40 File Offset: 0x00123C40
	private void SelectItem(Item item)
	{
		Player me = UIItemColorEditor.Me;
		if (!(item is InventoryItem))
		{
			MyPlayerData myPlayerData = Session.MyPlayerData;
			InventoryItem inventoryItem;
			if (myPlayerData == null)
			{
				inventoryItem = null;
			}
			else
			{
				List<InventoryItem> items = myPlayerData.items;
				inventoryItem = ((items != null) ? items.FirstOrDefault((InventoryItem i) => i.ID == item.ID) : null);
			}
			InventoryItem inventoryItem2 = inventoryItem;
			if (inventoryItem2 != null)
			{
				item = inventoryItem2;
			}
		}
		EquipItem equipItem;
		if (item.IsEquipType && ((me != null) ? me.baseAsset : null) != null && me.baseAsset.equips.TryGetValue(item.EquipSlot, out equipItem) && equipItem != null && equipItem.ID == item.ID && !this.tryOnBase.ContainsKey(item.EquipSlot))
		{
			this.SelectSlot(item.EquipSlot);
			return;
		}
		if (!UIItemColorEditor.CanTryOn(me, item))
		{
			this.SelectWindowItem(item);
			return;
		}
		if (me.overrideAsset != null)
		{
			this.status = "Can't try items on while mounted / in a travel form; showing it in the preview window.";
			this.SelectWindowItem(item);
			return;
		}
		if (this.pendingSlowApply && this.selectedSlot != null)
		{
			this.ApplyNow();
		}
		PlayerAssetController playerAssetController = me.playerAssetController;
		if (playerAssetController == null || !playerAssetController.IsAssetLoadComplete || (this.pendingSlowApply && this.selectedSlot != null))
		{
			this.requestedTryOn = item;
			return;
		}
		this.LeaveTarget();
		EquipItemSlot equipSlot = item.EquipSlot;
		if (!this.originals.ContainsKey(equipSlot))
		{
			this.originals[equipSlot] = this.CurrentEquip(equipSlot);
		}
		this.tryOnBase[equipSlot] = item;
		this.hiddenItems.Remove(equipSlot);
		EntityAsset entityAsset = new EntityAsset(me.baseAsset);
		entityAsset.equips[equipSlot] = new EquipItem(item);
		me.UpdateAsset(entityAsset);
		this.lastApplied = me.baseAsset;
		this.selectedSlot = new EquipItemSlot?(equipSlot);
		InventoryItem inventoryItem3 = item as InventoryItem;
		this.editCharItemID = ((inventoryItem3 != null) ? inventoryItem3.CharItemID : 0L);
		this.SeedFrom(item);
		this.status = string.Concat(new string[]
		{
			"Trying on ",
			item.Name,
			" (preview only",
			(this.editCharItemID == 0L) ? "; you don't own it" : "",
			")."
		});
	}

	// Token: 0x06002E2E RID: 11822 RVA: 0x00125CCC File Offset: 0x00123ECC
	private void SelectWindowItem(Item item)
	{
		this.LeaveTarget();
		this.selectedSlot = null;
		this.windowItem = item;
		InventoryItem inventoryItem = item as InventoryItem;
		this.editCharItemID = ((inventoryItem != null) ? inventoryItem.CharItemID : 0L);
		this.SeedFrom(item);
		if (!this.status.StartsWith("Can't try"))
		{
			this.status = (UIItemColorEditor.IsMountLike(item) ? "A mount's colors come from its NPC; only its blend modes are the item's." : (UIItemColorEditor.IsPet(item) ? "" : ((UIItemColorEditor.IsStandalone(item) || UIItemColorEditor.IsHouseItem(item)) ? "Shown on its own in the preview window." : "Can't be tried on (your class holds another weapon type); edit it in the preview window.")));
		}
		this.ShowInWindow(item, false);
	}

	// Token: 0x06002E2F RID: 11823 RVA: 0x00125D70 File Offset: 0x00123F70
	private bool TakeOff(EquipItemSlot slot)
	{
		Player me = UIItemColorEditor.Me;
		PlayerAssetController playerAssetController = (me != null) ? me.playerAssetController : null;
		if (playerAssetController == null || !playerAssetController.IsAssetLoadComplete)
		{
			return false;
		}
		EntityAsset entityAsset = new EntityAsset(me.baseAsset);
		EquipItem equipItem;
		this.originals.TryGetValue(slot, out equipItem);
		if (equipItem != null)
		{
			entityAsset.equips[slot] = equipItem;
		}
		else
		{
			entityAsset.equips.Remove(slot);
		}
		this.originals.Remove(slot);
		this.tryOnBase.Remove(slot);
		this.hiddenItems.Remove(slot);
		this.pendingSlowApply = false;
		me.UpdateAsset(entityAsset);
		this.lastApplied = me.baseAsset;
		if (equipItem != null)
		{
			this.SeedFrom(equipItem);
			this.editCharItemID = 0L;
		}
		else
		{
			this.selectedSlot = null;
		}
		this.status = "Took it off.";
		return true;
	}

	// Token: 0x06002E30 RID: 11824 RVA: 0x00125E4C File Offset: 0x0012404C
	private void SeedFrom(EquipItem item)
	{
		this.hex[0] = IMGUIColorPicker.NormalizeHex(item.ColorR);
		this.hex[1] = IMGUIColorPicker.NormalizeHex(item.ColorG);
		this.hex[2] = IMGUIColorPicker.NormalizeHex(item.ColorB);
		for (int i = 0; i < 3; i++)
		{
			this.hsv[i] = IMGUIColorPicker.HexToHsv(this.hex[i]);
		}
		this.colorType = item.ColorType;
		this.blendModes[0] = item.BlendModeR;
		this.blendModes[1] = item.BlendModeG;
		this.blendModes[2] = item.BlendModeB;
		this.meshes[0] = item.Mesh0;
		this.meshes[1] = item.Mesh1;
		this.meshes[2] = item.MeshF0;
		this.meshes[3] = item.MeshF1;
		this.femaleMeshOverride = (item.MeshF0 != item.Mesh0 || item.MeshF1 != item.Mesh1);
		this.regionType = item.RegionType;
		this.isRaw = item.IsRaw;
		this.bundle = item.bundle;
		this.pickedBundleID = null;
		this.assetName = item.AssetName;
		this.fileCM = item.FileCM;
		this.fileD = item.FileD;
		this.fileC = item.FileC;
		this.assets.SetCurrent(item.bundle);
		this.pendingSlowApply = false;
	}

	// Token: 0x06002E31 RID: 11825 RVA: 0x00125FC8 File Offset: 0x001241C8
	private void LateUpdate()
	{
		Player me = UIItemColorEditor.Me;
		if (me != null && this.orbitEnabled && !this.requestClose && me.overrideAsset == null)
		{
			this.orbit.Begin();
		}
		else
		{
			this.orbit.End();
		}
		Vector2 vector = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
		this.orbit.Tick(me, this.windowRect.Contains(vector) || this.picker.PopupContains(vector) || UIItemPreviewWindow.ContainsScreenPoint(vector));
		this.lighting.Tick((me != null && me.playerAssetController != null) ? me.playerAssetController.currentAsset : null);
		this.HideWeaponRenderers((me != null) ? me.playerAssetController : null);
		this.bounds.Tick((me != null && me.playerAssetController != null) ? me.playerAssetController.currentAsset : null);
	}

	// Token: 0x06002E32 RID: 11826 RVA: 0x001260C8 File Offset: 0x001242C8
	private void Update()
	{
		Player me = UIItemColorEditor.Me;
		if (me == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (this.lastApplied != null && me.baseAsset != this.lastApplied)
		{
			this.originals.Clear();
			this.tryOnBase.Clear();
			this.hiddenItems.Clear();
			this.requestedTryOn = null;
			this.lastApplied = null;
			this.pendingSlowApply = (this.pendingSlowApply && this.windowItem != null);
			this.pendingRevertAll = false;
			if (this.windowItem == null)
			{
				if (this.selectedSlot != null && this.CurrentEquip(this.selectedSlot.Value) != null)
				{
					this.SeedFrom(this.CurrentEquip(this.selectedSlot.Value));
				}
				else
				{
					this.selectedSlot = null;
				}
			}
			this.status = "Server asset update replaced the preview.";
		}
		PlayerAssetController playerAssetController = me.playerAssetController;
		if (playerAssetController != null)
		{
			playerAssetController.SuppressCheckEmotes = true;
		}
		if (this.requestClose)
		{
			this.RestoreLivePet();
			if (this.originals.Count > 0)
			{
				this.pendingRevertAll = true;
			}
			if (this.pendingRevertAll && !this.TryRevertAll())
			{
				return;
			}
			if (this.closeWaitFrames < 1 || (playerAssetController != null && !playerAssetController.IsAssetLoadComplete))
			{
				this.closeWaitFrames++;
				return;
			}
			if (playerAssetController != null)
			{
				playerAssetController.SuppressCheckEmotes = false;
			}
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		else
		{
			if (this.pendingUiAction != null)
			{
				Action action = this.pendingUiAction;
				this.pendingUiAction = null;
				action();
			}
			this.assets.Tick();
			ItemNameCache.Tick();
			this.RefreshInventoryRows(me);
			this.RefreshHouseRows();
			if (this.saving && Time.unscaledTime - this.saveSentTime > 15f)
			{
				this.saving = false;
				this.status = "No response from the server. It may be running a build without item saving, or rejected the request (dev server + admin + iu1/30 flag required). Most likely nothing was saved.";
			}
			if (this.requestedSlot != null)
			{
				this.SelectSlot(this.requestedSlot.Value);
				this.requestedSlot = null;
			}
			if (this.requestedTryOn != null && !this.pendingRevertAll)
			{
				Item item = this.requestedTryOn;
				this.requestedTryOn = null;
				this.SelectItem(item);
			}
			if (this.pendingSelectItemID != 0)
			{
				MyPlayerData myPlayerData = Session.MyPlayerData;
				InventoryItem inventoryItem;
				if (myPlayerData == null)
				{
					inventoryItem = null;
				}
				else
				{
					List<InventoryItem> items = myPlayerData.items;
					inventoryItem = ((items != null) ? items.FirstOrDefault((InventoryItem i) => i.ID == this.pendingSelectItemID) : null);
				}
				InventoryItem inventoryItem2 = inventoryItem;
				if (inventoryItem2 != null)
				{
					this.pendingSelectItemID = 0;
					this.SelectItem(inventoryItem2);
				}
				else if (Time.unscaledTime > this.pendingSelectUntil)
				{
					this.pendingSelectItemID = 0;
				}
			}
			if (this.isolatedRefreshAt >= 0f && Time.unscaledTime >= this.isolatedRefreshAt)
			{
				this.RefreshIsolated();
			}
			if (this.pendingRevertAll)
			{
				this.TryRevertAll();
				return;
			}
			if (this.pendingSlowApply && Time.unscaledTime - this.lastEditTime >= ((this.windowItem != null) ? 0.35f : 0.15f))
			{
				this.ApplyNow();
			}
			return;
		}
	}

	// Token: 0x06002E33 RID: 11827 RVA: 0x001263AC File Offset: 0x001245AC
	private void OnEdited()
	{
		if (!this.HasTarget)
		{
			return;
		}
		this.lastEditTime = Time.unscaledTime;
		if (this.windowItem != null)
		{
			this.windowEdited = true;
			this.pendingSlowApply = true;
			return;
		}
		this.QueueIsolatedRefresh();
		if (this.selectedSlot != null && this.hiddenItems.ContainsKey(this.selectedSlot.Value))
		{
			this.hiddenItems[this.selectedSlot.Value] = this.BuildPreviewItem(this.selectedSlot.Value);
			this.pendingSlowApply = false;
			return;
		}
		if (!this.ApplyFast())
		{
			this.pendingSlowApply = true;
		}
	}

	// Token: 0x06002E34 RID: 11828 RVA: 0x00126450 File Offset: 0x00124650
	private void ToggleInPreview(EquipItem item)
	{
		Item item2 = item as Item;
		if (item2 != null && UIItemColorEditor.IsNpcBody(item2))
		{
			this.ShowInWindow(item2, false);
			return;
		}
		bool flag = !UIItemPreviewWindow.IsOpen || this.windowShowsNpc || UIItemPreviewWindow.Owner != this;
		if (flag)
		{
			this.outfit.Clear();
		}
		EquipItem equipItem;
		if (this.outfit.TryGetValue(item.EquipSlot, out equipItem) && equipItem.ID == item.ID)
		{
			this.outfit.Remove(item.EquipSlot);
		}
		else
		{
			this.PutOn(item);
		}
		this.ShowOutfit(!flag);
	}

	// Token: 0x06002E35 RID: 11829 RVA: 0x001264EC File Offset: 0x001246EC
	private void PutOn(EquipItem item)
	{
		if (UIItemColorEditor.IsWeaponKey(item.EquipSlot))
		{
			foreach (EquipItemSlot key in this.outfit.Keys.Where(new Func<EquipItemSlot, bool>(UIItemColorEditor.IsWeaponKey)).ToList<EquipItemSlot>())
			{
				this.outfit.Remove(key);
			}
		}
		this.outfit[item.EquipSlot] = item;
	}

	// Token: 0x06002E36 RID: 11830 RVA: 0x00126580 File Offset: 0x00124780
	private EquipItem WithEdits(EquipItem item)
	{
		bool flag;
		if (this.windowItem == null)
		{
			if (this.selectedSlot != null)
			{
				EquipItem equipItem = this.CurrentEquip(this.selectedSlot.Value);
				int? num = (equipItem != null) ? new int?(equipItem.ID) : null;
				int id = item.ID;
				flag = (num.GetValueOrDefault() == id & num != null);
			}
			else
			{
				flag = false;
			}
		}
		else
		{
			flag = (!UIItemColorEditor.IsNpcBody(this.windowItem) && this.windowItem.ID == item.ID);
		}
		if (!flag || !this.AllHexValid())
		{
			return item;
		}
		EquipItem equipItem2 = new EquipItem(item);
		this.ApplyEdits(equipItem2);
		return equipItem2;
	}

	// Token: 0x06002E37 RID: 11831 RVA: 0x0012662C File Offset: 0x0012482C
	private void ShowOutfit(bool keepView)
	{
		Player me = UIItemColorEditor.Me;
		if (me == null || me.baseAsset == null)
		{
			return;
		}
		this.windowShowsNpc = false;
		EntityAsset entityAsset = new EntityAsset(me.baseAsset);
		entityAsset.equips = new Dictionary<EquipItemSlot, EquipItem>();
		EquipItem equipItem;
		if (me.baseAsset.equips.TryGetValue(EquipItemSlot.Class, out equipItem) && equipItem != null)
		{
			entityAsset.equips[EquipItemSlot.Class] = equipItem;
		}
		EquipItemSlot weaponRequired = EquipItemSlot.Weapon;
		foreach (KeyValuePair<EquipItemSlot, EquipItem> keyValuePair in this.outfit)
		{
			entityAsset.equips[keyValuePair.Key] = this.WithEdits(keyValuePair.Value);
			if (ItemSlots.IsWeaponSlot(keyValuePair.Key))
			{
				weaponRequired = keyValuePair.Key;
			}
		}
		entityAsset.npcEquips = new List<EquipItem>();
		entityAsset.WeaponRequired = weaponRequired;
		entityAsset.Current = EquipItemSlot.Weapon;
		entityAsset.CastItem = null;
		EquipItem equipItem2 = (this.outfit.Count == 1) ? this.outfit.Values.First<EquipItem>() : null;
		string title = (this.outfit.Count == 0) ? "Class only" : ((equipItem2 != null) ? (UIItemColorEditor.ItemName(equipItem2.ID) + " (" + equipItem2.ID.ToString() + ")") : (this.outfit.Count.ToString() + " items"));
		UIItemPreviewWindow.Show(entityAsset, title, this.windowRect, null, keepView, this);
	}

	// Token: 0x06002E38 RID: 11832 RVA: 0x001267C4 File Offset: 0x001249C4
	private void QueueIsolatedRefresh()
	{
		UIItemColorEditor.<>c__DisplayClass127_0 CS$<>8__locals1 = new UIItemColorEditor.<>c__DisplayClass127_0();
		if (!UIItemPreviewWindow.IsOpen || this.windowShowsNpc || UIItemPreviewWindow.Owner != this)
		{
			return;
		}
		UIItemColorEditor.<>c__DisplayClass127_0 CS$<>8__locals2 = CS$<>8__locals1;
		int editedID;
		if (this.windowItem == null)
		{
			if (this.selectedSlot == null)
			{
				editedID = 0;
			}
			else
			{
				EquipItem equipItem = this.CurrentEquip(this.selectedSlot.Value);
				editedID = ((equipItem != null) ? equipItem.ID : 0);
			}
		}
		else
		{
			editedID = this.windowItem.ID;
		}
		CS$<>8__locals2.editedID = editedID;
		if (CS$<>8__locals1.editedID != 0 && this.outfit.Values.Any((EquipItem i) => i.ID == CS$<>8__locals1.editedID))
		{
			this.isolatedRefreshAt = Time.unscaledTime + 0.35f;
		}
	}

	// Token: 0x06002E39 RID: 11833 RVA: 0x0012686E File Offset: 0x00124A6E
	private void RefreshIsolated()
	{
		this.isolatedRefreshAt = -1f;
		if (UIItemPreviewWindow.IsOpen && !this.windowShowsNpc && UIItemPreviewWindow.Owner == this)
		{
			this.ShowOutfit(true);
		}
	}

	// Token: 0x06002E3A RID: 11834 RVA: 0x0012689C File Offset: 0x00124A9C
	private EquipItem BuildPreviewItem(EquipItemSlot slot)
	{
		EquipItem equipItem = this.CurrentEquip(slot);
		if (equipItem == null)
		{
			return null;
		}
		if (!this.originals.ContainsKey(slot))
		{
			this.originals[slot] = equipItem;
		}
		EquipItem equipItem2 = new EquipItem(equipItem);
		this.ApplyEdits(equipItem2);
		return equipItem2;
	}

	// Token: 0x06002E3B RID: 11835 RVA: 0x001268E0 File Offset: 0x00124AE0
	private void ApplyEdits(EquipItem preview)
	{
		preview.ColorR = this.ChannelValue(0);
		preview.ColorG = this.ChannelValue(1);
		preview.ColorB = this.ChannelValue(2);
		preview.ColorType = this.colorType;
		preview.BlendModeR = this.blendModes[0];
		preview.BlendModeG = this.blendModes[1];
		preview.BlendModeB = this.blendModes[2];
		preview.Mesh0 = this.meshes[0];
		preview.Mesh1 = this.meshes[1];
		preview.MeshF0 = this.MeshValue(2);
		preview.MeshF1 = this.MeshValue(3);
		preview.RegionType = this.regionType;
		preview.IsRaw = this.isRaw;
		preview.bundle = this.bundle;
		preview.AssetName = this.assetName;
		preview.FileCM = this.fileCM;
		preview.FileD = this.fileD;
		preview.FileC = this.fileC;
	}

	// Token: 0x06002E3C RID: 11836 RVA: 0x001269D4 File Offset: 0x00124BD4
	private void RefreshWindow()
	{
		if (this.windowItem == null)
		{
			return;
		}
		Item item = new Item(this.windowItem, this.windowItem.Qty);
		this.ApplyEdits(item);
		this.ShowInWindow(item, true);
		if (UIItemColorEditor.IsMyEquippedPet(this.windowItem) && UIItemColorEditor.Me != null && UIItemColorEditor.Me.petGO != null)
		{
			UIItemColorEditor.Me.EquipPet(item);
			this.livePetChanged = true;
		}
	}

	// Token: 0x06002E3D RID: 11837 RVA: 0x00126A48 File Offset: 0x00124C48
	private void ShowInWindow(Item item, bool keepView)
	{
		Player me = UIItemColorEditor.Me;
		string title = UIItemColorEditor.ItemName(item.ID) + " (" + item.ID.ToString() + ")";
		if (UIItemColorEditor.IsNpcBody(item))
		{
			this.outfit.Clear();
			this.windowShowsNpc = true;
		}
		if (UIItemColorEditor.IsPet(item))
		{
			UIItemPreviewWindow.Show(new EntityAsset
			{
				prefab = item.AssetName,
				bundle = item.bundle,
				gender = "N",
				ColorR = item.ColorR,
				ColorG = item.ColorG,
				ColorB = item.ColorB
			}, title, this.windowRect, item, keepView, this);
			return;
		}
		if (UIItemColorEditor.IsStandalone(item) || UIItemColorEditor.IsHouseItem(item))
		{
			bool flag = item.GenderBased == ItemGenderBasedType.Both || item.GenderBased == ItemGenderBasedType.Asset;
			string str = (me != null && me.baseAsset != null) ? me.baseAsset.gender : "M";
			UIItemPreviewWindow.Show(new EntityAsset
			{
				prefab = (flag ? (str + "_") : "") + item.AssetName,
				bundle = item.bundle,
				gender = "N",
				ColorR = item.ColorR,
				ColorG = item.ColorG,
				ColorB = item.ColorB
			}, title, this.windowRect, item, keepView, this);
			return;
		}
		int num = UIItemColorEditor.TravelNpcID(item);
		if (num <= 0)
		{
			if (!keepView || this.windowShowsNpc || !UIItemPreviewWindow.IsOpen || UIItemPreviewWindow.Owner != this)
			{
				this.outfit.Clear();
			}
			this.PutOn(item);
			this.ShowOutfit(keepView && UIItemPreviewWindow.IsOpen);
			return;
		}
		EntityAsset target;
		if (this.npcAssets.TryGetValue(num, out target))
		{
			UIItemPreviewWindow.Show(new EntityAsset(target), title, this.windowRect, item, keepView, this);
			return;
		}
		UIItemPreviewWindow.ShowStatus(title, "loading NPC " + num.ToString() + "…", this.windowRect);
		if (this.npcAssetsLoading.Add(num))
		{
			base.StartCoroutine(this.LoadNpcAsset(num));
		}
	}

	// Token: 0x06002E3E RID: 11838 RVA: 0x00126C71 File Offset: 0x00124E71
	private IEnumerator LoadNpcAsset(int npcID)
	{
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetAllNPCAssetData?idtosplit=" + npcID.ToString()))
		{
			yield return www.SendWebRequest();
			this.npcAssetsLoading.Remove(npcID);
			string text = www.error;
			if (text == null)
			{
				try
				{
					Dictionary<int, EntityAsset> dictionary = JsonConvert.DeserializeObject<Dictionary<int, EntityAsset>>(www.downloadHandler.text);
					EntityAsset entityAsset;
					if (dictionary != null && dictionary.TryGetValue(npcID, out entityAsset) && entityAsset != null)
					{
						this.npcAssets[npcID] = entityAsset;
					}
					else
					{
						text = "no data for NPC " + npcID.ToString();
					}
				}
				catch (Exception ex)
				{
					text = ex.Message;
				}
			}
			if (this.windowItem == null || UIItemColorEditor.TravelNpcID(this.windowItem) != npcID)
			{
				yield break;
			}
			if (text != null)
			{
				UIItemPreviewWindow.ShowStatus(UIItemColorEditor.ItemName(this.windowItem.ID) + " (" + this.windowItem.ID.ToString() + ")", "NPC didn't load: " + text, this.windowRect);
				yield break;
			}
			if (this.windowEdited)
			{
				this.RefreshWindow();
			}
			else
			{
				this.ShowInWindow(this.windowItem, false);
			}
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002E3F RID: 11839 RVA: 0x00126C88 File Offset: 0x00124E88
	private bool ApplyFast()
	{
		Player me = UIItemColorEditor.Me;
		PlayerAssetController playerAssetController = (me != null) ? me.playerAssetController : null;
		if (playerAssetController == null || me.overrideAsset != null || this.selectedSlot == null || !this.AllHexValid())
		{
			return false;
		}
		EquipItemSlot value = this.selectedSlot.Value;
		EquipItem equipItem = this.BuildPreviewItem(value);
		if (equipItem == null || !playerAssetController.TryPreviewAttachedEquipColors(value, equipItem))
		{
			return false;
		}
		EntityAsset entityAsset = new EntityAsset(me.baseAsset);
		entityAsset.equips[value] = equipItem;
		me.baseAsset = entityAsset;
		playerAssetController.Init(entityAsset, me);
		this.lastApplied = entityAsset;
		this.pendingSlowApply = false;
		return true;
	}

	// Token: 0x06002E40 RID: 11840 RVA: 0x00126D30 File Offset: 0x00124F30
	private void ApplyNow()
	{
		if (this.windowItem != null)
		{
			this.pendingSlowApply = false;
			if (!this.AllHexValid())
			{
				this.status = "Fix the invalid hex value(s) first.";
				return;
			}
			this.RefreshWindow();
			return;
		}
		else
		{
			Player me = UIItemColorEditor.Me;
			PlayerAssetController playerAssetController = (me != null) ? me.playerAssetController : null;
			if (playerAssetController == null || this.selectedSlot == null)
			{
				this.pendingSlowApply = false;
				return;
			}
			if (me.overrideAsset != null)
			{
				this.status = "Can't preview while mounted / in a travel form.";
				this.pendingSlowApply = false;
				return;
			}
			if (!this.AllHexValid())
			{
				this.status = "Fix the invalid hex value(s) first.";
				this.pendingSlowApply = false;
				return;
			}
			if (!playerAssetController.IsAssetLoadComplete)
			{
				return;
			}
			EquipItemSlot value = this.selectedSlot.Value;
			EquipItem equipItem = this.BuildPreviewItem(value);
			if (equipItem == null)
			{
				this.pendingSlowApply = false;
				return;
			}
			EntityAsset entityAsset = new EntityAsset(me.baseAsset);
			entityAsset.equips[value] = equipItem;
			me.UpdateAsset(entityAsset);
			this.lastApplied = me.baseAsset;
			this.pendingSlowApply = false;
			return;
		}
	}

	// Token: 0x06002E41 RID: 11841 RVA: 0x00126E2C File Offset: 0x0012502C
	private bool TryRevertAll()
	{
		if (this.windowItem != null && this.windowEdited)
		{
			this.SeedFrom(this.windowItem);
			this.windowEdited = false;
			this.pendingSlowApply = false;
			this.RestoreLivePet();
			if (!this.requestClose && UIItemPreviewWindow.IsOpen)
			{
				this.ShowInWindow(this.windowItem, true);
			}
		}
		Player me = UIItemColorEditor.Me;
		PlayerAssetController playerAssetController = (me != null) ? me.playerAssetController : null;
		if (playerAssetController == null || this.originals.Count == 0 || this.lastApplied == null)
		{
			this.originals.Clear();
			this.tryOnBase.Clear();
			this.hiddenItems.Clear();
			this.pendingRevertAll = false;
			this.status = "Reverted.";
			return true;
		}
		if (!playerAssetController.IsAssetLoadComplete)
		{
			return false;
		}
		EntityAsset entityAsset = new EntityAsset(me.baseAsset);
		foreach (KeyValuePair<EquipItemSlot, EquipItem> keyValuePair in this.originals)
		{
			if (keyValuePair.Value != null)
			{
				entityAsset.equips[keyValuePair.Key] = keyValuePair.Value;
			}
			else
			{
				entityAsset.equips.Remove(keyValuePair.Key);
			}
		}
		this.originals.Clear();
		this.tryOnBase.Clear();
		this.hiddenItems.Clear();
		this.weaponHidden = false;
		this.ShowWeaponRenderers();
		this.requestedTryOn = null;
		this.pendingRevertAll = false;
		this.pendingSlowApply = false;
		me.UpdateAsset(entityAsset);
		this.lastApplied = me.baseAsset;
		if (this.selectedSlot != null && this.CurrentEquip(this.selectedSlot.Value) != null)
		{
			this.SeedFrom(this.CurrentEquip(this.selectedSlot.Value));
			this.editCharItemID = 0L;
			this.QueueIsolatedRefresh();
		}
		else if (this.selectedSlot != null)
		{
			this.selectedSlot = null;
		}
		this.status = "Reverted.";
		return true;
	}

	// Token: 0x06002E42 RID: 11842 RVA: 0x0012703C File Offset: 0x0012523C
	private byte MeshValue(int index)
	{
		if (index < 2 || this.femaleMeshOverride)
		{
			return this.meshes[index];
		}
		return this.meshes[index - 2];
	}

	// Token: 0x06002E43 RID: 11843 RVA: 0x0012705D File Offset: 0x0012525D
	private static bool IsArmorLike(EquipItemSlot slot)
	{
		return slot == EquipItemSlot.Armor || slot == EquipItemSlot.Class;
	}

	// Token: 0x06002E44 RID: 11844 RVA: 0x00127069 File Offset: 0x00125269
	private static bool UsesAssetMeshes(EquipItemSlot slot, EquipItem item)
	{
		return UIItemColorEditor.IsArmorLike(slot) && !string.IsNullOrEmpty(item.AssetName);
	}

	// Token: 0x06002E45 RID: 11845 RVA: 0x00127084 File Offset: 0x00125284
	private static string[] MeshNames(EquipItemSlot slot, EquipItem item, int index)
	{
		if (UIItemColorEditor.IsArmorLike(slot))
		{
			if (UIItemColorEditor.UsesAssetMeshes(slot, item))
			{
				if (index != 0)
				{
					return UIItemColorEditor.ArmorAssetMesh1;
				}
				return UIItemColorEditor.ArmorAssetMesh0;
			}
			else
			{
				if (index != 0)
				{
					return UIItemColorEditor.LegsMesh1;
				}
				return UIItemColorEditor.ShirtMesh0;
			}
		}
		else if (ItemSlots.IsWeaponSlot(slot) || slot == EquipItemSlot.FishingRod)
		{
			if (index != 0)
			{
				return UIItemColorEditor.WeaponMesh1;
			}
			return UIItemColorEditor.WeaponMesh0;
		}
		else
		{
			switch (slot)
			{
			case EquipItemSlot.Gloves:
				if (index != 0 || !string.IsNullOrEmpty(item.AssetName))
				{
					return null;
				}
				return UIItemColorEditor.GlovesMesh0;
			case EquipItemSlot.Boots:
				if (index != 0 || !string.IsNullOrEmpty(item.AssetName))
				{
					return null;
				}
				return UIItemColorEditor.BootsMesh0;
			case EquipItemSlot.Shoulders:
				if (index != 0)
				{
					return null;
				}
				return UIItemColorEditor.ShoulderMesh0;
			case EquipItemSlot.Back:
				break;
			case EquipItemSlot.Helm:
				if (index != 0)
				{
					return UIItemColorEditor.HelmMesh1;
				}
				return UIItemColorEditor.HelmMesh0;
			default:
				if (slot != EquipItemSlot.BackAccessory)
				{
					return null;
				}
				break;
			}
			if (index != 0)
			{
				return null;
			}
			return UIItemColorEditor.BackMesh0;
		}
	}

	// Token: 0x06002E46 RID: 11846 RVA: 0x00127155 File Offset: 0x00125355
	private static string[] RegionNames(EquipItemSlot slot)
	{
		if (UIItemColorEditor.IsArmorLike(slot))
		{
			return UIItemColorEditor.ArmorRegion;
		}
		if (slot != EquipItemSlot.SkinDecal)
		{
			return null;
		}
		return UIItemColorEditor.DecalRegion;
	}

	// Token: 0x06002E47 RID: 11847 RVA: 0x00127174 File Offset: 0x00125374
	private void DrawShapeFields(EquipItemSlot slot, EquipItem item)
	{
		UIItemColorEditor.<>c__DisplayClass157_0 CS$<>8__locals1 = new UIItemColorEditor.<>c__DisplayClass157_0();
		CS$<>8__locals1.<>4__this = this;
		CS$<>8__locals1.slot = slot;
		CS$<>8__locals1.item = item;
		string[] array = UIItemColorEditor.MeshNames(CS$<>8__locals1.slot, CS$<>8__locals1.item, 0);
		string[] array2 = UIItemColorEditor.MeshNames(CS$<>8__locals1.slot, CS$<>8__locals1.item, 1);
		GUILayout.Space(4f);
		if (array != null || array2 != null)
		{
			bool flag = !UIItemColorEditor.UsesAssetMeshes(CS$<>8__locals1.slot, CS$<>8__locals1.item);
			if (flag)
			{
				bool overrideFemale = GUILayout.Toggle(this.femaleMeshOverride, IMGUIColorPicker.Tip(" Separate female meshes (MeshF0 / MeshF1)", "Off: female characters use Mesh0 / Mesh1. On: set MeshF0 / MeshF1 separately. Editor only; the checkbox itself isn't saved"), Array.Empty<GUILayoutOption>());
				if (overrideFemale != this.femaleMeshOverride)
				{
					this.pendingUiAction = delegate()
					{
						CS$<>8__locals1.<>4__this.femaleMeshOverride = overrideFemale;
						if (overrideFemale)
						{
							CS$<>8__locals1.<>4__this.meshes[2] = CS$<>8__locals1.<>4__this.meshes[0];
							CS$<>8__locals1.<>4__this.meshes[3] = CS$<>8__locals1.<>4__this.meshes[1];
						}
						CS$<>8__locals1.<>4__this.OnEdited();
					};
				}
			}
			for (int i = 0; i < ((this.femaleMeshOverride && flag) ? this.meshes.Length : 2); i++)
			{
				UIItemColorEditor.<>c__DisplayClass157_2 CS$<>8__locals3 = new UIItemColorEditor.<>c__DisplayClass157_2();
				CS$<>8__locals3.CS$<>8__locals2 = CS$<>8__locals1;
				string[] array3 = (i % 2 == 0) ? array : array2;
				if (array3 != null)
				{
					CS$<>8__locals3.field = i % 2;
					UIItemColorEditor.<>c__DisplayClass157_2 CS$<>8__locals4 = CS$<>8__locals3;
					int[] genders;
					if (!this.femaleMeshOverride || !flag)
					{
						(genders = new int[2])[1] = 1;
					}
					else
					{
						(genders = new int[1])[0] = ((i < 2) ? 0 : 1);
					}
					CS$<>8__locals4.genders = genders;
					int num = UIItemColorEditor.NamedStepper(UIItemColorEditor.MeshLabels[i], (int)this.meshes[i], array3, (int index) => CS$<>8__locals3.CS$<>8__locals2.<>4__this.MissingMeshNote(CS$<>8__locals3.CS$<>8__locals2.slot, CS$<>8__locals3.CS$<>8__locals2.item, CS$<>8__locals3.field, index, CS$<>8__locals3.genders));
					if (num != (int)this.meshes[i])
					{
						this.meshes[i] = (byte)num;
						this.OnEdited();
					}
				}
			}
		}
		string[] array4 = UIItemColorEditor.RegionNames(CS$<>8__locals1.slot);
		if (array4 != null)
		{
			int num2 = UIItemColorEditor.NamedStepper("Region", (int)this.regionType, array4, null);
			if (num2 != (int)this.regionType)
			{
				this.regionType = (byte)num2;
				this.OnEdited();
			}
		}
		bool flag2 = GUILayout.Toggle(this.isRaw, IMGUIColorPicker.Tip(" Raw (grayscale)", "Show this item's texture in grayscale"), Array.Empty<GUILayoutOption>());
		if (flag2 != this.isRaw)
		{
			this.isRaw = flag2;
			this.OnEdited();
		}
	}

	// Token: 0x06002E48 RID: 11848 RVA: 0x0012738C File Offset: 0x0012558C
	private string MissingMeshNote(EquipItemSlot slot, EquipItem item, int field, int index, int[] genders)
	{
		PlayerAssetController playerAssetController = (UIItemColorEditor.Me != null) ? UIItemColorEditor.Me.playerAssetController : null;
		if (playerAssetController == null || UIItemColorEditor.UsesAssetMeshes(slot, item))
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (int num in genders)
		{
			string text = PlayerAssetController.DefaultMeshPrefab(slot, field, index, num == 1);
			if (text != null)
			{
				bool? flag = playerAssetController.HasCharacterPrefab(text);
				bool flag2 = false;
				if (flag.GetValueOrDefault() == flag2 & flag != null)
				{
					list.Add((num == 1) ? "female" : "male");
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		if (list.Count != genders.Length || genders.Length <= 1)
		{
			return "  (no " + string.Join("/", list) + " mesh, shows skin)";
		}
		return "  (no mesh in the bundle, shows skin)";
	}

	// Token: 0x06002E49 RID: 11849 RVA: 0x00127468 File Offset: 0x00125668
	private static int NamedStepper(string label, int value, string[] names, Func<int, string> note = null)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(IMGUIColorPicker.Tip(label, label + " = " + value.ToString() + " (stored value)"), new GUILayoutOption[]
		{
			GUILayout.Width(60f)
		});
		if (GUILayout.Button("-", new GUILayoutOption[]
		{
			GUILayout.Width(22f)
		}))
		{
			value = Mathf.Clamp(value - 1, 0, names.Length - 1);
		}
		GUILayout.Label((value < names.Length) ? (names[value] + ((note != null) ? note(value) : null)) : ("#" + value.ToString() + " (not in list)"), Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("+", new GUILayoutOption[]
		{
			GUILayout.Width(22f)
		}))
		{
			value = Mathf.Clamp(value + 1, 0, names.Length - 1);
		}
		GUILayout.EndHorizontal();
		return value;
	}

	// Token: 0x06002E4A RID: 11850 RVA: 0x00127558 File Offset: 0x00125758
	private void PasteValues()
	{
		if (!this.HasTarget)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<int> list = IMGUIColorPicker.ParsePaste(GUIUtility.systemCopyBuffer, UIItemColorEditor.Channels, this.hex, dictionary);
		bool flag = false;
		string s;
		byte b;
		if (dictionary.TryGetValue("type", out s) && byte.TryParse(s, out b) && Array.IndexOf<byte>(UIItemColorEditor.ColorTypeValues, b) >= 0 && Array.IndexOf<EquipItemSlot>(IMGUIColorPicker.ColorTypeSlots, this.EditSlot) >= 0 && this.ColorTypeMissing(b) == null)
		{
			this.colorType = b;
			flag = true;
		}
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			string s2;
			byte b2;
			if (dictionary.TryGetValue("blendmode" + UIItemColorEditor.Channels[i].ToLowerInvariant(), out s2) && byte.TryParse(s2, out b2) && (int)b2 < IMGUIColorPicker.BlendModeContents.Length)
			{
				this.blendModes[i] = b2;
				num++;
			}
		}
		if (list.Count == 0 && !flag && num == 0)
		{
			this.status = "Nothing to paste: the clipboard has no hex colors (e.g. 1EB5C4 or ColorR=1EB5C4).";
			return;
		}
		foreach (int num2 in list)
		{
			this.hsv[num2] = IMGUIColorPicker.HexToHsv(this.hex[num2]);
		}
		GUIUtility.keyboardControl = 0;
		this.status = string.Concat(new string[]
		{
			"Pasted ",
			list.Count.ToString(),
			" color(s)",
			flag ? (", ColorType " + this.colorType.ToString()) : "",
			(num > 0) ? (", " + num.ToString() + " blend mode(s)") : "",
			"."
		});
		this.OnEdited();
	}

	// Token: 0x06002E4B RID: 11851 RVA: 0x00127738 File Offset: 0x00125938
	private void RevertSelected()
	{
		if (this.windowItem != null)
		{
			this.SeedFrom(this.windowItem);
			this.windowEdited = false;
			this.pendingSlowApply = false;
			this.RestoreLivePet();
			this.ShowInWindow(this.windowItem, true);
			return;
		}
		EquipItem equipItem;
		if (this.selectedSlot == null || !this.originals.TryGetValue(this.selectedSlot.Value, out equipItem))
		{
			return;
		}
		EquipItem equipItem2;
		this.SeedFrom(this.tryOnBase.TryGetValue(this.selectedSlot.Value, out equipItem2) ? equipItem2 : equipItem);
		this.OnEdited();
	}

	// Token: 0x170004C7 RID: 1223
	// (get) Token: 0x06002E4C RID: 11852 RVA: 0x001277CD File Offset: 0x001259CD
	private static bool CanSave
	{
		get
		{
			return Main.Environment == global::Environment.Content && Session.MyPlayerData != null && Session.MyPlayerData.CheckBitFlag("iu1", 30);
		}
	}

	// Token: 0x06002E4D RID: 11853 RVA: 0x001277F4 File Offset: 0x001259F4
	private void SendSave(bool asNew)
	{
		this.saveMode = UIItemColorEditor.SaveMode.None;
		EquipItem equipItem = this.EditedItem();
		EquipItem equipItem2 = this.ServerItem();
		if (equipItem == null || equipItem2 == null || this.saving)
		{
			return;
		}
		if (!this.AllHexValid())
		{
			this.status = "Fix the invalid hex value(s) first (6 digits, or leave blank).";
			return;
		}
		string text = this.newItemName.Trim();
		if (asNew && (text.Length == 0 || text.Length > 50))
		{
			this.status = "New item name must be 1-" + 50.ToString() + " characters.";
			return;
		}
		string text2 = this.renameText.Trim();
		if (!asNew && (text2.Length == 0 || text2.Length > 50))
		{
			this.status = "Item name must be 1-" + 50.ToString() + " characters.";
			return;
		}
		bool flag = this.windowItem != null && UIItemColorEditor.IsMountLike(this.windowItem);
		RequestSaveItemColors requestSaveItemColors = new RequestSaveItemColors
		{
			ItemID = equipItem.ID,
			ColorR = (flag ? equipItem2.ColorR : this.ChannelValue(0)),
			ColorG = (flag ? equipItem2.ColorG : this.ChannelValue(1)),
			ColorB = (flag ? equipItem2.ColorB : this.ChannelValue(2)),
			ColorType = this.colorType,
			AsNew = asNew,
			NewName = (asNew ? text : null),
			Rename = ((!asNew && text2 != UIItemColorEditor.ItemName(equipItem.ID)) ? text2 : null),
			NoEquip = (asNew && (!this.equipAfterSave || UIItemColorEditor.IsNeverWorn(this.windowItem) || UIItemColorEditor.BagFull)),
			Mesh0 = new byte?(this.meshes[0]),
			Mesh1 = new byte?(this.meshes[1]),
			MeshF0 = new byte?(this.MeshValue(2)),
			MeshF1 = new byte?(this.MeshValue(3)),
			RegionType = new byte?(this.regionType),
			IsRaw = new bool?(this.isRaw)
		};
		requestSaveItemColors.BlendModeR = ((this.blendModes[0] != equipItem2.BlendModeR) ? new byte?(this.blendModes[0]) : null);
		requestSaveItemColors.BlendModeG = ((this.blendModes[1] != equipItem2.BlendModeG) ? new byte?(this.blendModes[1]) : null);
		requestSaveItemColors.BlendModeB = ((this.blendModes[2] != equipItem2.BlendModeB) ? new byte?(this.blendModes[2]) : null);
		if (this.pickedBundleID != null)
		{
			BundleInfo bundleInfo = this.bundle;
			string a = (bundleInfo != null) ? bundleInfo.FileName : null;
			BundleInfo bundleInfo2 = equipItem2.bundle;
			if (a != ((bundleInfo2 != null) ? bundleInfo2.FileName : null))
			{
				requestSaveItemColors.AssetBundleID = this.pickedBundleID;
			}
		}
		requestSaveItemColors.AssetName = (UIItemColorEditor.Changed(this.assetName, equipItem2.AssetName) ? (this.assetName ?? "") : null);
		string text3 = this.SavedTexture(this.fileCM, UIItemColorEditor.UsesColorMask(this.colorType));
		string text4 = this.SavedTexture(this.fileC, UIItemColorEditor.UsesDiffuse(this.colorType));
		requestSaveItemColors.FileCM = (UIItemColorEditor.Changed(text3, equipItem2.FileCM) ? (text3 ?? "") : null);
		requestSaveItemColors.FileD = (UIItemColorEditor.Changed(this.fileD, equipItem2.FileD) ? (this.fileD ?? "") : null);
		requestSaveItemColors.FileC = (UIItemColorEditor.Changed(text4, equipItem2.FileC) ? (text4 ?? "") : null);
		Game.Instance.aec.sendRequest(requestSaveItemColors);
		this.lastSaveNoEquip = requestSaveItemColors.NoEquip;
		this.lastSaveEquip = (!asNew && this.CanEquipAfterSave(false));
		this.saving = true;
		this.saveSentTime = Time.unscaledTime;
		this.status = (asNew ? "Saving as new item..." : ("Saving item " + equipItem.ID.ToString() + "..."));
	}

	// Token: 0x06002E4E RID: 11854 RVA: 0x00127C20 File Offset: 0x00125E20
	private static bool Changed(string value, string original)
	{
		return (value ?? "") != (original ?? "");
	}

	// Token: 0x06002E4F RID: 11855 RVA: 0x00127C3B File Offset: 0x00125E3B
	public static void OnSaveResponse(ResponseSaveItemColors response)
	{
		if (UIItemColorEditor.Instance == null)
		{
			Chat.Notify(response.Message, "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		UIItemColorEditor.Instance.HandleSaveResponse(response);
	}

	// Token: 0x06002E50 RID: 11856 RVA: 0x00127C68 File Offset: 0x00125E68
	private void HandleSaveResponse(ResponseSaveItemColors response)
	{
		this.saving = false;
		this.status = response.Message;
		if (!response.Success)
		{
			return;
		}
		if (response.NewItemID != 0)
		{
			if (this.lastSaveNoEquip || this.windowItem != null)
			{
				this.pendingSelectItemID = response.NewItemID;
				this.pendingSelectUntil = Time.unscaledTime + 15f;
			}
			return;
		}
		this.ApplySavedColors(Items.Get(response.ItemID), response.Name);
		MyPlayerData myPlayerData = Session.MyPlayerData;
		if (((myPlayerData != null) ? myPlayerData.allItems : null) != null)
		{
			IEnumerable<InventoryItem> source = Session.MyPlayerData.allItems.Values.SelectMany((List<InventoryItem> bank) => bank);
			Func<InventoryItem, bool> <>9__1;
			Func<InventoryItem, bool> predicate;
			if ((predicate = <>9__1) == null)
			{
				predicate = (<>9__1 = ((InventoryItem i) => i.ID == response.ItemID));
			}
			foreach (InventoryItem item in source.Where(predicate))
			{
				this.ApplySavedColors(item, response.Name);
			}
		}
		if (this.windowItem != null && this.windowItem.ID == response.ItemID)
		{
			this.ApplySavedColors(this.windowItem, response.Name);
			this.windowEdited = false;
		}
		IEnumerable<EquipItem> source2 = this.tryOnBase.Values.Concat(this.searchResults);
		Func<EquipItem, bool> <>9__2;
		Func<EquipItem, bool> predicate2;
		if ((predicate2 = <>9__2) == null)
		{
			predicate2 = (<>9__2 = ((EquipItem i) => i.ID == response.ItemID));
		}
		foreach (EquipItem item2 in source2.Where(predicate2).ToList<EquipItem>())
		{
			this.ApplySavedColors(item2, response.Name);
		}
		this.inventoryRowsDirty = true;
		this.houseRowsTime = -1f;
		Item item3 = Items.Get(response.ItemID) ?? ((this.windowItem != null && this.windowItem.ID == response.ItemID) ? this.windowItem : null);
		House house = (HousingManager.Instance != null) ? HousingManager.Instance.houseInstance : null;
		if (house != null && UIItemColorEditor.IsHouseItem(item3))
		{
			house.RetintItems(item3.ID, item3);
		}
		this.fileCM = this.SavedTexture(this.fileCM, UIItemColorEditor.UsesColorMask(this.colorType));
		this.fileC = this.SavedTexture(this.fileC, UIItemColorEditor.UsesDiffuse(this.colorType));
		if (this.lastSaveEquip && this.editCharItemID > 0L)
		{
			Game.Instance.SendEquipRequest(this.editCharItemID, InventoryItem.Equip.Stat);
			this.status += " Equipping it…";
		}
	}

	// Token: 0x06002E51 RID: 11857 RVA: 0x00127F80 File Offset: 0x00126180
	private void ApplySavedColors(EquipItem item, string savedName = null)
	{
		if (item == null)
		{
			return;
		}
		if (savedName != null)
		{
			Item item2 = item as Item;
			if (item2 != null)
			{
				item2.Name = savedName;
			}
		}
		if (savedName != null)
		{
			ItemNameCache.Rename(item.ID, savedName);
		}
		bool flag = Array.IndexOf<EquipItemSlot>(IMGUIColorPicker.ColorTypeSlots, this.EditSlot) >= 0;
		bool flag2 = flag && this.colorType == 0;
		if (this.windowItem == null || !UIItemColorEditor.IsMountLike(this.windowItem))
		{
			item.ColorR = (flag2 ? null : this.ChannelValue(0));
			item.ColorG = (flag2 ? null : this.ChannelValue(1));
			item.ColorB = (flag2 ? null : this.ChannelValue(2));
		}
		if (flag)
		{
			item.ColorType = this.colorType;
		}
		item.BlendModeR = this.blendModes[0];
		item.BlendModeG = this.blendModes[1];
		item.BlendModeB = this.blendModes[2];
		item.Mesh0 = this.meshes[0];
		item.Mesh1 = this.meshes[1];
		item.MeshF0 = this.MeshValue(2);
		item.MeshF1 = this.MeshValue(3);
		item.RegionType = this.regionType;
		item.IsRaw = this.isRaw;
		if (this.bundle != null)
		{
			item.bundle = this.bundle;
		}
		item.AssetName = this.assetName;
		item.FileCM = this.SavedTexture(this.fileCM, UIItemColorEditor.UsesColorMask(this.colorType));
		item.FileD = this.fileD;
		item.FileC = this.SavedTexture(this.fileC, UIItemColorEditor.UsesDiffuse(this.colorType));
	}

	// Token: 0x06002E52 RID: 11858 RVA: 0x00128114 File Offset: 0x00126314
	private bool CanEquipAfterSave(bool asNew)
	{
		if (UIItemColorEditor.IsNeverWorn(this.windowItem))
		{
			return false;
		}
		if (!asNew)
		{
			return this.equipAfterSave && this.editCharItemID > 0L && !this.TargetIsEquipped();
		}
		return this.equipAfterSave && !UIItemColorEditor.BagFull;
	}

	// Token: 0x170004C8 RID: 1224
	// (get) Token: 0x06002E53 RID: 11859 RVA: 0x00128163 File Offset: 0x00126363
	private static bool BagFull
	{
		get
		{
			return Session.MyPlayerData != null && !Session.MyPlayerData.HasSlotsAvailableInInventory(1);
		}
	}

	// Token: 0x06002E54 RID: 11860 RVA: 0x0012817C File Offset: 0x0012637C
	private void DrawEquipAfterSave(bool asNew)
	{
		if (UIItemColorEditor.IsNeverWorn(this.windowItem) || (!asNew && (this.editCharItemID <= 0L || this.TargetIsEquipped())))
		{
			return;
		}
		if (asNew && UIItemColorEditor.BagFull)
		{
			GUILayout.Label("Backpack full: the new item is created but can't be added to your inventory (or equipped). Make room first to get it.", this.warnStyle, Array.Empty<GUILayoutOption>());
			return;
		}
		this.equipAfterSave = GUILayout.Toggle(this.equipAfterSave, IMGUIColorPicker.Tip(" Equip after saving", asNew ? "On: the new item is added and equipped. Off: it's only added to your inventory (and opened here)" : "Equip this item once it's saved"), Array.Empty<GUILayoutOption>());
	}

	// Token: 0x06002E55 RID: 11861 RVA: 0x001281FC File Offset: 0x001263FC
	private void DrawSaveSection(EquipItem item)
	{
		GUILayout.Space(6f);
		GUILayout.Label("Save to database", Array.Empty<GUILayoutOption>());
		GUI.enabled = !this.saving;
		UIItemColorEditor.SaveMode saveMode = this.saveMode;
		if (saveMode != UIItemColorEditor.SaveMode.ConfirmOverwrite)
		{
			if (saveMode != UIItemColorEditor.SaveMode.SaveAsNew)
			{
				GUILayout.Label("Save as New copies the whole item (stats, rarity, flags) with the new name and colors.", this.warnStyle, Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				if (GUILayout.Button(IMGUIColorPicker.Tip("Save / Rename", "Overwrite this item in the database (and optionally rename it); changes it for everyone who has it"), Array.Empty<GUILayoutOption>()))
				{
					this.pendingUiAction = delegate()
					{
						this.renameText = UIItemColorEditor.ItemName(item.ID);
						this.saveMode = UIItemColorEditor.SaveMode.ConfirmOverwrite;
					};
				}
				if (GUILayout.Button(IMGUIColorPicker.Tip("Save as New", "Create a new item: a full copy of this one with a new name and these colors / meshes"), Array.Empty<GUILayoutOption>()))
				{
					this.pendingUiAction = delegate()
					{
						string text = UIItemColorEditor.ItemName(item.ID);
						this.newItemName = ((text.Length + 7 <= 50) ? (text + " (Copy)") : text.Substring(0, Math.Min(text.Length, 50)));
						this.saveMode = UIItemColorEditor.SaveMode.SaveAsNew;
					};
				}
				GUILayout.EndHorizontal();
			}
			else
			{
				this.newItemName = GUILayout.TextField(this.newItemName, 50, Array.Empty<GUILayoutOption>());
				this.DrawEquipAfterSave(true);
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				if (GUILayout.Button("Create item", Array.Empty<GUILayoutOption>()))
				{
					this.pendingUiAction = delegate()
					{
						this.SendSave(true);
					};
				}
				if (GUILayout.Button("Cancel", Array.Empty<GUILayoutOption>()))
				{
					this.pendingUiAction = delegate()
					{
						this.saveMode = UIItemColorEditor.SaveMode.None;
					};
				}
				GUILayout.EndHorizontal();
			}
		}
		else
		{
			GUILayout.Label(string.Concat(new string[]
			{
				"Overwrite item ",
				item.ID.ToString(),
				" (",
				UIItemColorEditor.ItemName(item.ID),
				") for everyone?"
			}), this.warnStyle, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(IMGUIColorPicker.Tip("Name", "Change it to rename the item"), new GUILayoutOption[]
			{
				GUILayout.Width(40f)
			});
			this.renameText = GUILayout.TextField(this.renameText, 50, Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			this.DrawEquipAfterSave(false);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button((this.renameText.Trim() != UIItemColorEditor.ItemName(item.ID)) ? "Yes, overwrite + rename" : "Yes, overwrite", Array.Empty<GUILayoutOption>()))
			{
				this.pendingUiAction = delegate()
				{
					this.SendSave(false);
				};
			}
			if (GUILayout.Button("Cancel", Array.Empty<GUILayoutOption>()))
			{
				this.pendingUiAction = delegate()
				{
					this.saveMode = UIItemColorEditor.SaveMode.None;
				};
			}
			GUILayout.EndHorizontal();
		}
		GUI.enabled = true;
	}

	// Token: 0x06002E56 RID: 11862 RVA: 0x00128489 File Offset: 0x00126689
	private bool AllHexValid()
	{
		return this.hex.All((string h) => h.Length == 0 || IMGUIColorPicker.IsValidHex(h));
	}

	// Token: 0x06002E57 RID: 11863 RVA: 0x001284B5 File Offset: 0x001266B5
	private string ChannelValue(int channel)
	{
		if (this.hex[channel].Length > 0)
		{
			return this.hex[channel];
		}
		if (this.colorType != 0)
		{
			return "000000";
		}
		return null;
	}

	// Token: 0x06002E58 RID: 11864 RVA: 0x001284DF File Offset: 0x001266DF
	private int ListRowClick(string label, bool isSelected, bool edited, Rect? rect = null)
	{
		if (!this.ListRow(label, isSelected, edited, rect))
		{
			return 0;
		}
		if (this.lastDownButton == 1)
		{
			return 2;
		}
		if (this.lastDownButton != 0)
		{
			return 0;
		}
		return 1;
	}

	// Token: 0x06002E59 RID: 11865 RVA: 0x00128508 File Offset: 0x00126708
	private bool EyeButton(bool shown, string tooltip)
	{
		if (this.eyeStyle == null)
		{
			this.eyeStyle = new GUIStyle(GUI.skin.label)
			{
				padding = new RectOffset(2, 2, 3, 3),
				margin = new RectOffset(2, 2, 2, 2)
			};
		}
		Rect rect = GUILayoutUtility.GetRect(22f, 22f, this.eyeStyle, new GUILayoutOption[]
		{
			GUILayout.Width(22f),
			GUILayout.Height(22f)
		});
		Color color = GUI.color;
		GUI.color = (shown ? new Color(0.85f, 0.85f, 0.85f) : new Color(0.55f, 0.55f, 0.55f));
		bool flag = GUI.Button(rect, new GUIContent(IMGUIColorPicker.EyeIcon(shown), tooltip), this.eyeStyle);
		GUI.color = color;
		return flag && this.lastDownButton == 0;
	}

	// Token: 0x06002E5A RID: 11866 RVA: 0x001285E8 File Offset: 0x001267E8
	private bool ListRow(string label, bool isSelected, bool edited, Rect? rect = null)
	{
		Color backgroundColor = GUI.backgroundColor;
		if (edited)
		{
			GUI.backgroundColor = UIItemColorEditor.EditedTint;
		}
		string text = label + (edited ? " *" : "");
		GUIStyle style = isSelected ? this.rowSelStyle : (edited ? this.rowEditedStyle : this.rowStyle);
		bool result = (rect != null) ? GUI.Button(rect.Value, text, style) : GUILayout.Button(text, style, Array.Empty<GUILayoutOption>());
		GUI.backgroundColor = backgroundColor;
		return result;
	}

	// Token: 0x06002E5B RID: 11867 RVA: 0x00128668 File Offset: 0x00126868
	private void EnsureStyles()
	{
		GUI.skin.settings.cursorColor = Color.white;
		if (this.windowStyle != null)
		{
			return;
		}
		this.panelBg = new Texture2D(1, 1, TextureFormat.RGBA32, false)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		this.panelBg.SetPixel(0, 0, new Color(0.1f, 0.1f, 0.12f, 0.95f));
		this.panelBg.Apply();
		this.windowStyle = new GUIStyle(GUI.skin.window)
		{
			border = new RectOffset(0, 0, 0, 0)
		};
		this.windowStyle.normal.background = this.panelBg;
		this.windowStyle.onNormal.background = this.panelBg;
		this.rowStyle = new GUIStyle(GUI.skin.button)
		{
			alignment = TextAnchor.MiddleLeft,
			clipping = TextClipping.Clip
		};
		this.rowSelStyle = new GUIStyle(GUI.skin.button)
		{
			alignment = TextAnchor.MiddleLeft,
			fontStyle = FontStyle.Bold,
			clipping = TextClipping.Clip
		};
		this.rowSelStyle.normal.textColor = Color.yellow;
		this.rowEditedStyle = new GUIStyle(this.rowStyle);
		this.rowEditedStyle.normal.textColor = (this.rowEditedStyle.hover.textColor = (this.rowEditedStyle.active.textColor = UIItemColorEditor.EditedTextColor));
		this.warnStyle = new GUIStyle(GUI.skin.label)
		{
			wordWrap = true
		};
		this.warnStyle.normal.textColor = new Color(1f, 0.75f, 0.3f);
		this.warnInlineStyle = new GUIStyle(this.warnStyle)
		{
			wordWrap = false
		};
	}

	// Token: 0x06002E5C RID: 11868 RVA: 0x00128830 File Offset: 0x00126A30
	private void OnGUI()
	{
		this.EnsureStyles();
		this.windowRect.height = Mathf.Clamp((float)Screen.height - this.windowRect.y - 10f, 260f, 820f);
		this.windowRect = GUI.Window(1835266, this.windowRect, new GUI.WindowFunction(this.DrawWindow), "Item Color Editor", this.windowStyle);
		this.picker.DrawPopup(1835282, this.windowRect, this.windowStyle);
		UICamera.externalUIBlock = (this.windowRect.Contains(Event.current.mousePosition) || this.picker.PopupContains(Event.current.mousePosition) || UIItemPreviewWindow.ContainsScreenPoint(Event.current.mousePosition));
		UICamera.externalInputFocus = (GUIUtility.keyboardControl != 0);
	}

	// Token: 0x06002E5D RID: 11869 RVA: 0x00128910 File Offset: 0x00126B10
	private void DrawWindow(int id)
	{
		if (Event.current.type == EventType.MouseDown)
		{
			this.lastDownButton = Event.current.button;
		}
		Player me = UIItemColorEditor.Me;
		if (me == null || me.baseAsset == null)
		{
			GUILayout.Label("No player.", Array.Empty<GUILayoutOption>());
			GUI.DragWindow();
			return;
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.enabled = (this.originals.Count > 0 || this.windowEdited);
		if (GUILayout.Button(IMGUIColorPicker.Tip("Revert All", "Undo every unsaved change on all items, and take off tried-on items"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingRevertAll = true;
		}
		GUI.enabled = true;
		if (GUILayout.Button(IMGUIColorPicker.Tip("Close (reverts)", "Close the editor and undo unsaved preview changes"), Array.Empty<GUILayoutOption>()))
		{
			this.requestClose = true;
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.orbitEnabled = GUILayout.Toggle(this.orbitEnabled, IMGUIColorPicker.Tip(" Orbit cam", "Take over the camera to orbit the preview (press ? for the controls)"), Array.Empty<GUILayoutOption>());
		this.orbit.AutoSpin = GUILayout.Toggle(this.orbit.AutoSpin, IMGUIColorPicker.Tip(" Auto-spin", "Slowly orbit the camera on its own"), Array.Empty<GUILayoutOption>());
		if (GUILayout.Button(IMGUIColorPicker.Tip("Reset view", "Re-center the camera and reset the spin"), Array.Empty<GUILayoutOption>()))
		{
			this.orbit.Reframe(false);
			this.orbit.ModelSpin = 0f;
		}
		if (GUILayout.Button(IMGUIColorPicker.Tip("?", this.showOrbitHelp ? "Hide the camera controls" : "Show the camera controls"), new GUILayoutOption[]
		{
			GUILayout.Width(24f)
		}))
		{
			this.pendingUiAction = delegate()
			{
				this.showOrbitHelp = !this.showOrbitHelp;
			};
		}
		GUILayout.EndHorizontal();
		if (this.showOrbitHelp)
		{
			GUILayout.Label("<b>Orbit cam</b> (mouse outside the editor window)\nLeft-drag: turn around the character\nRight-drag: orbit all the way around (over the top and underneath)\nScroll: zoom in / out\nMiddle-drag: move the view up / down\nAuto-spin: orbit slowly on its own\nSpin slider: turn the character itself (preview only)\nReset view: re-center the camera and spin\nUntick Orbit cam to get the normal game camera back.", IMGUIColorPicker.HelpBoxStyle, Array.Empty<GUILayoutOption>());
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(IMGUIColorPicker.Tip("Spin", "Turn the character itself (preview only, not saved)"), new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		});
		this.orbit.ModelSpin = GUILayout.HorizontalSlider(this.orbit.ModelSpin, -180f, 180f, Array.Empty<GUILayoutOption>());
		GUILayout.Label(Mathf.RoundToInt(this.orbit.ModelSpin).ToString() + "°", new GUILayoutOption[]
		{
			GUILayout.Width(40f)
		});
		GUILayout.EndHorizontal();
		this.lighting.Unlit = GUILayout.Toggle(this.lighting.Unlit, IMGUIColorPicker.Tip(" No lighting", "Render the character without scene lighting"), Array.Empty<GUILayoutOption>());
		GUILayout.Label(this.status, this.warnStyle, Array.Empty<GUILayoutOption>());
		this.contentScroll = GUILayout.BeginScrollView(this.contentScroll, Array.Empty<GUILayoutOption>());
		this.DrawSlotList(me);
		GUILayout.Space(6f);
		this.DrawInventoryList(me);
		GUILayout.Space(4f);
		this.DrawHouseItemList();
		GUILayout.Space(4f);
		this.DrawItemSearch();
		GUILayout.Space(6f);
		EquipItem equipItem = this.EditedItem();
		if (equipItem != null)
		{
			this.DrawColorEditor(equipItem);
		}
		else
		{
			GUILayout.Label("Select an item above.", Array.Empty<GUILayoutOption>());
		}
		GUILayout.EndScrollView();
		IMGUIColorPicker.DrawTooltip(this.windowRect);
		GUI.DragWindow(new Rect(0f, 0f, 10000f, 20f));
		IMGUIColorPicker.DropFocusOnLayoutChange(ref this.lastControlCount);
	}

	// Token: 0x06002E5E RID: 11870 RVA: 0x00128C68 File Offset: 0x00126E68
	private void DrawSlotList(Player me)
	{
		GUILayout.Label("Equipped", Array.Empty<GUILayoutOption>());
		this.slotScroll = GUILayout.BeginScrollView(this.slotScroll, new GUILayoutOption[]
		{
			GUILayout.Height(150f)
		});
		foreach (KeyValuePair<EquipItemSlot, EquipItem> keyValuePair in from e in (from e in me.baseAsset.equips
		where !this.hiddenItems.ContainsKey(e.Key)
		select e).Concat(this.hiddenItems)
		orderby e.Key.ToString()
		select e)
		{
			if (keyValuePair.Value != null && UIItemColorEditor.IsPreviewableSlot(keyValuePair.Key))
			{
				EquipItemSlot? equipItemSlot = this.selectedSlot;
				EquipItemSlot key = keyValuePair.Key;
				bool isSelected = equipItemSlot.GetValueOrDefault() == key & equipItemSlot != null;
				bool flag = this.tryOnBase.ContainsKey(keyValuePair.Key);
				bool flag2 = this.IsHidden(keyValuePair.Key);
				string label = string.Concat(new string[]
				{
					keyValuePair.Key.ToString(),
					": ",
					UIItemColorEditor.ItemName(keyValuePair.Value.ID),
					" (",
					keyValuePair.Value.ID.ToString(),
					")",
					flag ? " [trying on]" : ""
				});
				EquipItem a;
				EquipItem equipItem;
				bool edited = flag ? this.TriedOnEdited(keyValuePair.Key) : (this.hiddenItems.TryGetValue(keyValuePair.Key, out a) ? (!PlayerAssetController.EquipItemsEqual(a, this.originals.TryGetValue(keyValuePair.Key, out equipItem) ? equipItem : null)) : this.originals.ContainsKey(keyValuePair.Key));
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				if (keyValuePair.Key != EquipItemSlot.Class)
				{
					if (this.EyeButton(!flag2, flag2 ? "Show it on your character again" : "Hide it from your character (preview only)"))
					{
						EquipItemSlot slot = keyValuePair.Key;
						this.pendingUiAction = delegate()
						{
							this.ToggleHidden(slot);
						};
					}
				}
				else
				{
					GUILayout.Space(26f);
				}
				Color contentColor = GUI.contentColor;
				if (flag2)
				{
					GUI.contentColor = new Color(1f, 1f, 1f, 0.45f);
				}
				int num = this.ListRowClick(label, isSelected, edited, null);
				GUI.contentColor = contentColor;
				GUILayout.EndHorizontal();
				if (num == 2)
				{
					this.ToggleInPreview(keyValuePair.Value);
				}
				else if (num == 1)
				{
					this.requestedSlot = new EquipItemSlot?(keyValuePair.Key);
				}
			}
		}
		GUILayout.EndScrollView();
	}

	// Token: 0x06002E5F RID: 11871 RVA: 0x00128F64 File Offset: 0x00127164
	private int InventoryKey(Player me, List<InventoryItem> items)
	{
		int num = items.Count;
		for (int i = 0; i < items.Count; i++)
		{
			InventoryItem inventoryItem = items[i];
			num = num * 31 + ((inventoryItem == null) ? 0 : (inventoryItem.CharItemID.GetHashCode() ^ inventoryItem.ID << 16));
		}
		foreach (EquipItem equipItem in me.baseAsset.equips.Values)
		{
			num = num * 31 + ((equipItem == null) ? 0 : equipItem.ID);
		}
		foreach (EquipItem equipItem2 in this.tryOnBase.Values)
		{
			num = num * 31 + equipItem2.ID;
		}
		return num;
	}

	// Token: 0x06002E60 RID: 11872 RVA: 0x00129064 File Offset: 0x00127264
	private void RefreshInventoryRows(Player me)
	{
		MyPlayerData myPlayerData = Session.MyPlayerData;
		List<InventoryItem> list = (myPlayerData != null) ? myPlayerData.items : null;
		if (list == null || me == null || me.baseAsset == null)
		{
			if (this.inventoryRows.Count > 0 || this.ownedItemIDs.Count > 0)
			{
				this.inventoryRows.Clear();
				this.inventoryLabels.Clear();
				this.ownedItemIDs.Clear();
			}
			this.inventoryRowsDirty = true;
			return;
		}
		bool flag = this.inventoryRowsSearch != this.inventorySearch;
		if (!flag && !this.inventoryRowsDirty && Time.unscaledTime - this.inventoryCheckTime < 0.25f)
		{
			return;
		}
		this.inventoryCheckTime = Time.unscaledTime;
		int num = this.InventoryKey(me, list);
		if (!flag && !this.inventoryRowsDirty && num == this.inventoryRowsKey)
		{
			return;
		}
		this.inventoryRowsKey = num;
		this.inventoryRowsSearch = this.inventorySearch;
		this.inventoryRowsDirty = false;
		this.inventoryRows.Clear();
		this.inventoryLabels.Clear();
		this.ownedItemIDs.Clear();
		HashSet<int> hashSet = new HashSet<int>(from e in me.baseAsset.equips.Values
		where e != null
		select e.ID);
		foreach (EquipItem equipItem in this.tryOnBase.Values)
		{
			hashSet.Remove(equipItem.ID);
		}
		string text = this.inventorySearch.Trim();
		List<KeyValuePair<string, InventoryItem>> list2 = new List<KeyValuePair<string, InventoryItem>>();
		foreach (InventoryItem inventoryItem in list)
		{
			if (inventoryItem != null && this.ownedItemIDs.Add(inventoryItem.ID) && UIItemColorEditor.IsEditableInventoryItem(inventoryItem) && (UIItemColorEditor.IsNpcBody(inventoryItem) || !hashSet.Contains(inventoryItem.ID)) && (text.Length <= 0 || UIItemColorEditor.MatchesSearch(inventoryItem, text)))
			{
				list2.Add(new KeyValuePair<string, InventoryItem>(UIItemColorEditor.InventoryGroup(inventoryItem), inventoryItem));
			}
		}
		list2.Sort(delegate(KeyValuePair<string, InventoryItem> a, KeyValuePair<string, InventoryItem> b)
		{
			int num2 = string.CompareOrdinal(a.Key, b.Key);
			if (num2 == 0)
			{
				return string.Compare(a.Value.Name, b.Value.Name, StringComparison.OrdinalIgnoreCase);
			}
			return num2;
		});
		foreach (KeyValuePair<string, InventoryItem> keyValuePair in list2)
		{
			this.inventoryRows.Add(keyValuePair.Value);
			this.inventoryLabels.Add(string.Concat(new string[]
			{
				keyValuePair.Key,
				": ",
				keyValuePair.Value.Name,
				" (",
				keyValuePair.Value.ID.ToString(),
				")"
			}));
		}
	}

	// Token: 0x06002E61 RID: 11873 RVA: 0x001293A0 File Offset: 0x001275A0
	private static bool MatchesSearch(Item item, string search)
	{
		if (item.ID.ToString() == search)
		{
			return true;
		}
		string text = item.Name ?? "";
		string[] source = search.Split(new char[]
		{
			' '
		}, StringSplitOptions.RemoveEmptyEntries);
		if (!source.Any((string w) => w.Equals("cc", StringComparison.OrdinalIgnoreCase)))
		{
			return text.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		string text2 = string.Join(" ", from w in source
		where !w.Equals("cc", StringComparison.OrdinalIgnoreCase)
		select w);
		return (text2.Length == 0 || text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0) && (item.ColorType > 0 || text.IndexOf("cc", StringComparison.OrdinalIgnoreCase) >= 0);
	}

	// Token: 0x06002E62 RID: 11874 RVA: 0x00129480 File Offset: 0x00127680
	private static string InventoryGroup(Item item)
	{
		if (UIItemColorEditor.IsPet(item))
		{
			return "Pet";
		}
		if (UIItemColorEditor.IsHouseItem(item))
		{
			return "House item";
		}
		if (!UIItemColorEditor.IsMountLike(item))
		{
			if (UIItemColorEditor.IsBobber(item))
			{
				return "Bobber";
			}
			if (item.EquipSlot != EquipItemSlot.FishingRod && item.Type != ItemType.FishingRod)
			{
				return item.EquipSlot.ToString();
			}
			return "Fishing rod";
		}
		else
		{
			if (item.Type != ItemType.Mount)
			{
				return "Travel form";
			}
			return "Mount";
		}
	}

	// Token: 0x170004C9 RID: 1225
	// (get) Token: 0x06002E63 RID: 11875 RVA: 0x00129503 File Offset: 0x00127703
	public bool AwaitingItemSearch
	{
		get
		{
			return this.itemSearchSentTime >= 0f && Time.unscaledTime - this.itemSearchSentTime < 10f;
		}
	}

	// Token: 0x06002E64 RID: 11876 RVA: 0x00129528 File Offset: 0x00127728
	private void SendItemSearch()
	{
		int num = UIItemColorEditor.SearchFilters[Mathf.Clamp(this.searchFilter, 0, UIItemColorEditor.SearchFilters.Length - 1)];
		Game.Instance.aec.sendRequest(new RequestGetItemVisuals
		{
			Search = this.itemSearch.Trim(),
			Slot = num,
			IncludeTravel = (num == -1 || num == -2),
			IncludeHouse = (num == -1 || num == -3)
		});
		this.itemSearchSentTime = Time.unscaledTime;
		this.searchMessage = "Searching...";
	}

	// Token: 0x06002E65 RID: 11877 RVA: 0x001295B8 File Offset: 0x001277B8
	public void OnItemSearchResults(ResponseGetItemVisuals response)
	{
		this.itemSearchSentTime = -1f;
		this.searchResults = (from i in response.Items ?? new List<Item>()
		where i != null && (UIItemColorEditor.IsNpcBody(i) || (i.IsEquipType && UIItemColorEditor.IsPreviewableSlot(i.EquipSlot)))
		group i by i.ID into g
		select g.First<Item>()).ToList<Item>();
		ItemNameCache.Remember(this.searchResults);
		this.searchScroll = Vector2.zero;
		List<Item> items = response.Items;
		int num = ((items != null) ? items.Count : 0) - this.searchResults.Count;
		string text;
		if ((text = response.Message) == null)
		{
			text = this.searchResults.Count.ToString() + " item(s)" + ((num > 0) ? (" (" + num.ToString() + " in slots this editor can't preview left out)") : "") + ". Click one to edit it.";
		}
		this.searchMessage = text;
	}

	// Token: 0x06002E66 RID: 11878 RVA: 0x001296E0 File Offset: 0x001278E0
	private void DrawItemSearch()
	{
		UIItemColorEditor.<>c__DisplayClass227_0 CS$<>8__locals1 = new UIItemColorEditor.<>c__DisplayClass227_0();
		CS$<>8__locals1.<>4__this = this;
		if (GUILayout.Button(IMGUIColorPicker.Tip((this.showSearch ? "▼" : "►") + " All items (search)", "Find any item by name or ID, including ones you don't have"), GUI.skin.label, Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = delegate()
			{
				CS$<>8__locals1.<>4__this.showSearch = !CS$<>8__locals1.<>4__this.showSearch;
			};
		}
		if (!this.showSearch)
		{
			return;
		}
		CS$<>8__locals1.filter = GUILayout.SelectionGrid(this.searchFilter, UIItemColorEditor.SearchFilterNames, 4, Array.Empty<GUILayoutOption>());
		if (CS$<>8__locals1.filter != this.searchFilter)
		{
			this.pendingUiAction = delegate()
			{
				CS$<>8__locals1.<>4__this.searchFilter = CS$<>8__locals1.filter;
			};
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.SetNextControlName("UIItemColorEditor.Search");
		this.itemSearch = GUILayout.TextField(this.itemSearch, 50, Array.Empty<GUILayoutOption>());
		bool flag = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter) && GUI.GetNameOfFocusedControl() == "UIItemColorEditor.Search";
		GUI.enabled = !this.AwaitingItemSearch;
		if (GUILayout.Button("Search", new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		}) || (flag && !this.AwaitingItemSearch))
		{
			this.pendingUiAction = new Action(this.SendItemSearch);
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		GUILayout.Label((this.searchMessage.Length > 0) ? this.searchMessage : "Item ID or at least 2 characters of a name. Add the word cc for dyeable items (ColorType above 0).", this.warnStyle, Array.Empty<GUILayoutOption>());
		CS$<>8__locals1.windowID = ((this.windowItem != null) ? this.windowItem.ID : 0);
		UIItemColorEditor.<>c__DisplayClass227_0 CS$<>8__locals2 = CS$<>8__locals1;
		int equipID;
		if (this.selectedSlot == null)
		{
			equipID = 0;
		}
		else
		{
			EquipItem equipItem = this.CurrentEquip(this.selectedSlot.Value);
			equipID = ((equipItem != null) ? equipItem.ID : 0);
		}
		CS$<>8__locals2.equipID = equipID;
		this.DrawRowList(ref this.searchScroll, 140f, this.searchResults.Count, "", delegate(int i, Rect rect)
		{
			Item item = CS$<>8__locals1.<>4__this.searchResults[i];
			bool isSelected = (CS$<>8__locals1.windowID != 0 && item.ID == CS$<>8__locals1.windowID) || (CS$<>8__locals1.equipID != 0 && item.ID == CS$<>8__locals1.equipID);
			string label = string.Concat(new string[]
			{
				UIItemColorEditor.InventoryGroup(item),
				": ",
				item.Name,
				" (",
				item.ID.ToString(),
				")",
				CS$<>8__locals1.<>4__this.ownedItemIDs.Contains(item.ID) ? " [owned]" : ""
			});
			int num = CS$<>8__locals1.<>4__this.ListRowClick(label, isSelected, false, new Rect?(rect));
			if (num == 2)
			{
				CS$<>8__locals1.<>4__this.ToggleInPreview(item);
				return;
			}
			if (num == 1)
			{
				CS$<>8__locals1.<>4__this.pendingUiAction = delegate()
				{
					CS$<>8__locals1.<>4__this.SelectItem(item);
				};
			}
		});
	}

	// Token: 0x06002E67 RID: 11879 RVA: 0x001298F8 File Offset: 0x00127AF8
	private void DrawInventoryList(Player me)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(IMGUIColorPicker.Tip("Inventory", "Items you aren't wearing, pets and mounts. Left-click: try it on (or edit it in the preview window). Right-click: preview it as is. The word cc in the search also matches dyeable items"), new GUILayoutOption[]
		{
			GUILayout.Width(70f)
		});
		this.inventorySearch = GUILayout.TextField(this.inventorySearch, 50, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		string emptyText = (this.inventorySearch.Trim().Length > 0) ? "No match." : "Nothing editable in your inventory.";
		this.DrawRowList(ref this.inventoryScroll, 150f, this.inventoryRows.Count, emptyText, delegate(int i, Rect rect)
		{
			InventoryItem item = this.inventoryRows[i];
			bool flag = this.windowItem != null && this.windowItem.ID == item.ID;
			EquipItem equipItem;
			bool flag2 = this.selectedSlot != null && this.tryOnBase.TryGetValue(this.selectedSlot.Value, out equipItem) && equipItem.ID == item.ID;
			string label = (UIItemColorEditor.IsNpcBody(item) && item.IsEquipped) ? (this.inventoryLabels[i] + " [equipped]") : this.inventoryLabels[i];
			int num = this.ListRowClick(label, flag || flag2, flag && this.windowEdited, new Rect?(rect));
			if (num == 2)
			{
				this.ToggleInPreview(item);
				return;
			}
			if (num == 1)
			{
				this.pendingUiAction = delegate()
				{
					this.SelectItem(item);
				};
			}
		});
	}

	// Token: 0x06002E68 RID: 11880 RVA: 0x0012999C File Offset: 0x00127B9C
	private void DrawRowList(ref Vector2 scroll, float height, int total, string emptyText, Action<int, Rect> drawRow)
	{
		if (this.rowPitch <= 0f)
		{
			this.rowPitch = Mathf.Ceil(this.rowStyle.CalcHeight(new GUIContent("Ag"), 200f)) + 2f;
		}
		scroll = GUILayout.BeginScrollView(scroll, new GUILayoutOption[]
		{
			GUILayout.Height(height)
		});
		if (total == 0)
		{
			if (emptyText.Length > 0)
			{
				GUILayout.Label(emptyText, Array.Empty<GUILayoutOption>());
			}
		}
		else
		{
			Rect rect = GUILayoutUtility.GetRect(0f, (float)total * this.rowPitch, new GUILayoutOption[]
			{
				GUILayout.ExpandWidth(true)
			});
			int num = Mathf.Min(total, Mathf.CeilToInt(height / this.rowPitch) + 1);
			int num2 = Mathf.Clamp(Mathf.FloorToInt(scroll.y / this.rowPitch), 0, total - num);
			for (int i = num2; i < num2 + num; i++)
			{
				drawRow(i, new Rect(rect.x, rect.y + (float)i * this.rowPitch, rect.width, this.rowPitch - 2f));
			}
		}
		GUILayout.EndScrollView();
	}

	// Token: 0x06002E69 RID: 11881 RVA: 0x00129AC4 File Offset: 0x00127CC4
	private void RefreshHouseRows()
	{
		if (!this.showHouseItems || (this.houseRowsSearch == this.houseSearch && Time.unscaledTime - this.houseRowsTime < 1f))
		{
			return;
		}
		this.houseRowsTime = Time.unscaledTime;
		this.houseRowsSearch = this.houseSearch;
		this.houseRows.Clear();
		this.housePlacedUnknown.Clear();
		string text = this.houseSearch.Trim();
		HashSet<int> hashSet = new HashSet<int>();
		MyPlayerData myPlayerData = Session.MyPlayerData;
		foreach (InventoryItem inventoryItem in (((myPlayerData != null) ? myPlayerData.items : null) ?? new List<InventoryItem>()))
		{
			if (UIItemColorEditor.IsHouseItem(inventoryItem) && hashSet.Add(inventoryItem.ID) && (text.Length == 0 || UIItemColorEditor.MatchesSearch(inventoryItem, text)))
			{
				this.houseRows.Add(inventoryItem);
			}
		}
		House house = (HousingManager.Instance != null) ? HousingManager.Instance.houseInstance : null;
		if (house != null)
		{
			foreach (int num in house.PlacedItemIDs)
			{
				if (hashSet.Add(num))
				{
					Item item = Items.Get(num);
					if (item == null)
					{
						if (text.Length == 0 || num.ToString() == text)
						{
							this.housePlacedUnknown.Add(num);
						}
					}
					else if (UIItemColorEditor.IsHouseItem(item) && (text.Length == 0 || UIItemColorEditor.MatchesSearch(item, text)))
					{
						this.houseRows.Add(item);
					}
				}
			}
		}
		this.houseRows.Sort((Item a, Item b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
		this.housePlacedUnknown.Sort();
	}

	// Token: 0x06002E6A RID: 11882 RVA: 0x00129CC0 File Offset: 0x00127EC0
	private void DrawHouseItemList()
	{
		if (GUILayout.Button(IMGUIColorPicker.Tip((this.showHouseItems ? "▼" : "►") + " House items", "House furniture you own, and what's placed in the house you're in. Left-click: edit it in the preview window. Right-click: preview it as is"), GUI.skin.label, Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = delegate()
			{
				this.showHouseItems = !this.showHouseItems;
				this.houseRowsTime = -1f;
				this.RefreshHouseRows();
			};
		}
		if (!this.showHouseItems)
		{
			return;
		}
		this.houseSearch = GUILayout.TextField(this.houseSearch, 50, Array.Empty<GUILayoutOption>());
		string emptyText = (this.houseSearch.Trim().Length > 0) ? "No match." : "No house items (search All items with the House filter for others).";
		this.DrawRowList(ref this.houseScroll, 150f, this.houseRows.Count + this.housePlacedUnknown.Count, emptyText, delegate(int i, Rect rect)
		{
			UIItemColorEditor.<>c__DisplayClass237_0 CS$<>8__locals1 = new UIItemColorEditor.<>c__DisplayClass237_0();
			CS$<>8__locals1.<>4__this = this;
			if (i >= this.houseRows.Count)
			{
				CS$<>8__locals1.lookup = this.housePlacedUnknown[i - this.houseRows.Count];
				if (this.ListRowClick("Placed item " + CS$<>8__locals1.lookup.ToString() + " (look up)", false, false, new Rect?(rect)) != 0)
				{
					this.pendingUiAction = delegate()
					{
						CS$<>8__locals1.<>4__this.showSearch = true;
						CS$<>8__locals1.<>4__this.searchFilter = Array.IndexOf<int>(UIItemColorEditor.SearchFilters, -3);
						CS$<>8__locals1.<>4__this.itemSearch = CS$<>8__locals1.lookup.ToString();
						CS$<>8__locals1.<>4__this.SendItemSearch();
					};
				}
				return;
			}
			Item item = this.houseRows[i];
			bool flag = this.windowItem != null && this.windowItem.ID == item.ID;
			int num = this.ListRowClick(item.Name + " (" + item.ID.ToString() + ")", flag, flag && this.windowEdited, new Rect?(rect));
			if (num == 2)
			{
				this.ToggleInPreview(item);
				return;
			}
			if (num == 1)
			{
				this.pendingUiAction = delegate()
				{
					CS$<>8__locals1.<>4__this.SelectItem(item);
				};
			}
		});
	}

	// Token: 0x06002E6B RID: 11883 RVA: 0x00129D94 File Offset: 0x00127F94
	private void DrawAdvanced(EquipItemSlot slot, EquipItem item)
	{
		GUILayout.Space(4f);
		if (GUILayout.Button(IMGUIColorPicker.Tip((this.showAdvanced ? "▼" : "►") + " Advanced: bundle, asset, textures", "Change which bundle, prefab and textures this item uses"), GUI.skin.label, Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = delegate()
			{
				this.showAdvanced = !this.showAdvanced;
			};
		}
		if (!this.showAdvanced)
		{
			return;
		}
		this.assets.DrawBundleField(delegate(Action action)
		{
			this.pendingUiAction = action;
		}, delegate(ComBundleSummary picked)
		{
			this.bundle = picked.Bundle;
			this.pickedBundleID = new int?(picked.ID);
			if (this.windowItem != null)
			{
				this.windowEdited = true;
			}
			else
			{
				this.originals.TryAdd(slot, this.CurrentEquip(slot));
			}
			this.status = "Bundle set to " + picked.Bundle.FileName + ". Pick the asset / textures from it to preview (Save keeps the bundle either way).";
		});
		bool flag = item.GenderBased == ItemGenderBasedType.Both || item.GenderBased == ItemGenderBasedType.Asset;
		bool flag2 = item.GenderBased == ItemGenderBasedType.Both || item.GenderBased == ItemGenderBasedType.Texture;
		Action<Action> defer = delegate(Action action)
		{
			this.pendingUiAction = action;
		};
		ContentAssetPicker.Naming? naming = null;
		string blankLabel = null;
		if (UIItemColorEditor.IsArmorLike(slot))
		{
			naming = new ContentAssetPicker.Naming?(ContentAssetPicker.Naming.GenderPrefixed);
			blankLabel = "None (use shirt / legs meshes)";
		}
		else if (slot == EquipItemSlot.Boots)
		{
			naming = new ContentAssetPicker.Naming?(ContentAssetPicker.Naming.GenderPrefixed);
			blankLabel = "None (use the boots mesh list)";
		}
		else if (slot == EquipItemSlot.Gloves)
		{
			naming = new ContentAssetPicker.Naming?(ContentAssetPicker.Naming.Gloves);
			blankLabel = "None (use the gloves mesh list)";
		}
		else if (Array.IndexOf<EquipItemSlot>(IMGUIColorPicker.CompositedSlots, slot) < 0)
		{
			naming = new ContentAssetPicker.Naming?(ContentAssetPicker.Naming.OptionalGender);
		}
		if (naming != null)
		{
			ContentAssetPicker.Naming value2 = naming.Value;
			string tooltip = (value2 == ContentAssetPicker.Naming.Gloves) ? "Prefab pair (M_/F_ name _L / _R) from the bundle" : ((value2 == ContentAssetPicker.Naming.GenderPrefixed || flag) ? "Prefab from the bundle (stored without the M_ / F_ prefix)" : "Prefab from the bundle");
			this.assets.DrawNameField("Asset", tooltip, this.assetName, this.assets.PrefabOptions(value2, flag), blankLabel, value2, flag, false, defer, delegate(string value)
			{
				this.assetName = value;
				this.OnEdited();
			});
		}
		if (Array.IndexOf<EquipItemSlot>(IMGUIColorPicker.CompositedSlots, slot) >= 0)
		{
			List<string> options = this.assets.TextureOptions(flag2);
			string str = flag2 ? " (stored without the M_ / F_ prefix)" : "";
			this.assets.DrawNameField("Base", "Base texture (FileD)" + str, this.fileD, options, null, ContentAssetPicker.Naming.Plain, flag2, true, defer, delegate(string value)
			{
				this.fileD = value;
				this.OnEdited();
			});
			this.assets.DrawNameField("Color mask", "Color mask texture (FileCM, the Items.FileC column)" + str, this.fileCM, options, null, ContentAssetPicker.Naming.Plain, flag2, true, defer, delegate(string value)
			{
				this.fileCM = value;
				this.OnEdited();
			});
			GUILayout.Label(UIItemColorEditor.UsesColorMask(this.colorType) ? "" : UIItemColorEditor.UnusedTextureNote(slot), this.warnStyle, Array.Empty<GUILayoutOption>());
			this.assets.DrawNameField("Diffuse", "Diffuse texture (FileC, the Items.FileDiffuse column)" + str, this.fileC, options, null, ContentAssetPicker.Naming.Plain, flag2, true, defer, delegate(string value)
			{
				this.fileC = value;
				this.OnEdited();
			});
			GUILayout.Label(UIItemColorEditor.UsesDiffuse(this.colorType) ? "" : UIItemColorEditor.UnusedTextureNote(slot), this.warnStyle, Array.Empty<GUILayoutOption>());
		}
		if (!string.IsNullOrEmpty(this.assets.Status))
		{
			GUILayout.Label(this.assets.Status, this.warnStyle, Array.Empty<GUILayoutOption>());
		}
	}

	// Token: 0x06002E6C RID: 11884 RVA: 0x0012A0B9 File Offset: 0x001282B9
	private static bool UsesColorMask(byte type)
	{
		return type == 1 || type == 2 || type == 3 || type == 4 || type == 5;
	}

	// Token: 0x06002E6D RID: 11885 RVA: 0x0012A0D1 File Offset: 0x001282D1
	private static bool UsesDiffuse(byte type)
	{
		return type == 0 || type == 2 || type == 4 || type == 5;
	}

	// Token: 0x06002E6E RID: 11886 RVA: 0x0012A0E4 File Offset: 0x001282E4
	private static string UnusedTextureNote(EquipItemSlot slot)
	{
		if (Array.IndexOf<EquipItemSlot>(IMGUIColorPicker.ColorTypeSlots, slot) < 0)
		{
			return "Not used by this ColorType.";
		}
		return "Not used by this ColorType; cleared if you save with it.";
	}

	// Token: 0x06002E6F RID: 11887 RVA: 0x0012A0FF File Offset: 0x001282FF
	private string SavedTexture(string value, bool used)
	{
		if (!this.HasTarget || Array.IndexOf<EquipItemSlot>(IMGUIColorPicker.ColorTypeSlots, this.EditSlot) < 0 || used)
		{
			return value;
		}
		return "";
	}

	// Token: 0x06002E70 RID: 11888 RVA: 0x0012A12C File Offset: 0x0012832C
	private string ColorTypeMissing(byte type)
	{
		bool flag = UIItemColorEditor.UsesColorMask(type) && string.IsNullOrWhiteSpace(this.fileCM);
		bool flag2 = UIItemColorEditor.UsesDiffuse(type) && string.IsNullOrWhiteSpace(this.fileC);
		if (flag && flag2)
		{
			return "a color mask and a diffuse texture";
		}
		if (flag)
		{
			return "a color mask texture";
		}
		if (!flag2)
		{
			return null;
		}
		return "a diffuse texture";
	}

	// Token: 0x06002E71 RID: 11889 RVA: 0x0012A188 File Offset: 0x00128388
	private void DrawColorEditor(EquipItem item)
	{
		EquipItemSlot slot = this.EditSlot;
		bool flag = this.windowItem != null && UIItemColorEditor.IsNpcBody(this.windowItem);
		bool flag2 = this.windowItem != null && UIItemColorEditor.IsMountLike(this.windowItem);
		string text = (this.windowItem == null) ? slot.ToString() : (UIItemColorEditor.InventoryGroup(this.windowItem) + ", preview window");
		GUILayout.Label(string.Concat(new string[]
		{
			UIItemColorEditor.ItemName(item.ID),
			"  [ID ",
			item.ID.ToString(),
			", ",
			text,
			"]"
		}), Array.Empty<GUILayoutOption>());
		if (this.selectedSlot != null && slot == EquipItemSlot.Class && UIItemColorEditor.Me.baseAsset.equips.ContainsKey(EquipItemSlot.Armor))
		{
			GUILayout.Label("Class is hidden while Armor is equipped — changes won't be visible.", this.warnStyle, Array.Empty<GUILayoutOption>());
		}
		if (flag2)
		{
			GUILayout.Label("Colors come from the mount's NPC (NPC editor); the item's blend modes apply to them.", this.warnStyle, Array.Empty<GUILayoutOption>());
		}
		bool flag3 = UIItemColorEditor.IsHouseItem(this.windowItem);
		bool flag4 = !flag || flag3;
		int num = flag4 ? IMGUIColorPicker.BlendModeChannels(slot, item.ID, this.colorType) : 3;
		if (flag3 && Enumerable.Range(0, 3).All((int c) => !IMGUIColorPicker.ShowsColorChannel(slot, item.ID, c)))
		{
			GUILayout.Label("This model's shader has no color channels, so it can't be tinted.", this.warnStyle, Array.Empty<GUILayoutOption>());
		}
		Action<Action> <>9__1;
		for (int i = 0; i < 3; i++)
		{
			if (flag2)
			{
				if (IMGUIColorPicker.DrawBlendMode(UIItemColorEditor.Channels[i], ref this.blendModes[i]))
				{
					this.OnEdited();
				}
			}
			else if (!flag4 || IMGUIColorPicker.ShowsColorChannel(slot, item.ID, i))
			{
				IMGUIColorPicker imguicolorPicker = this.picker;
				int index = i;
				string label = UIItemColorEditor.Channels[i];
				string[] array = this.hex;
				int num2 = i;
				Vector3[] array2 = this.hsv;
				int num3 = i;
				GUIStyle guistyle = this.warnInlineStyle;
				Action<Action> defer;
				if ((defer = <>9__1) == null)
				{
					defer = (<>9__1 = delegate(Action action)
					{
						this.pendingUiAction = action;
					});
				}
				if (imguicolorPicker.DrawChannel(index, label, ref array[num2], ref array2[num3], guistyle, defer))
				{
					this.OnEdited();
				}
				if (i < num && IMGUIColorPicker.DrawBlendMode(UIItemColorEditor.Channels[i], ref this.blendModes[i]))
				{
					this.OnEdited();
				}
			}
		}
		if (Array.IndexOf<EquipItemSlot>(IMGUIColorPicker.ColorTypeSlots, slot) >= 0)
		{
			GUILayout.Space(4f);
			GUILayout.Label("ColorType", Array.Empty<GUILayoutOption>());
			int num4 = Array.IndexOf<byte>(UIItemColorEditor.ColorTypeValues, this.colorType);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			for (int j = 0; j < UIItemColorEditor.ColorTypeValues.Length; j++)
			{
				string text2 = this.ColorTypeMissing(UIItemColorEditor.ColorTypeValues[j]);
				bool flag5 = text2 == null || j == num4;
				GUIContent content = (text2 == null) ? UIItemColorEditor.ColorTypeContents[j] : new GUIContent(UIItemColorEditor.ColorTypeContents[j].text, UIItemColorEditor.ColorTypeContents[j].tooltip + ". Needs " + text2 + " set under Advanced.");
				bool enabled = GUI.enabled;
				GUI.enabled = (enabled && flag5);
				bool flag6 = GUILayout.Toggle(j == num4, content, GUI.skin.button, Array.Empty<GUILayoutOption>());
				GUI.enabled = enabled;
				if (flag6 && j != num4 && flag5)
				{
					this.colorType = UIItemColorEditor.ColorTypeValues[j];
					this.OnEdited();
				}
			}
			GUILayout.EndHorizontal();
			string text3 = (num4 >= 0) ? this.ColorTypeMissing(this.colorType) : null;
			GUILayout.Label((num4 < 0) ? ("ColorType " + this.colorType.ToString() + " (overlay) isn't supported by the compositor; pick one above.") : ((text3 != null) ? ("This ColorType needs " + text3 + " (Advanced) or the composite will fail.") : (string.IsNullOrWhiteSpace(this.fileD) ? "The item has no base texture (FileD); every ColorType will fail to composite." : "")), this.warnStyle, Array.Empty<GUILayoutOption>());
		}
		this.DrawShapeFields(slot, new EquipItem(item)
		{
			AssetName = this.assetName
		});
		if (!flag2 && !UIItemColorEditor.IsHouseItem(this.windowItem))
		{
			this.DrawAdvanced(slot, item);
		}
		GUILayout.Space(4f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.enabled = this.TargetEdited;
		if (GUILayout.Button(IMGUIColorPicker.Tip("Revert Item", "Undo unsaved changes on this item"), Array.Empty<GUILayoutOption>()))
		{
			this.RevertSelected();
		}
		GUI.enabled = true;
		if (this.selectedSlot != null && this.tryOnBase.ContainsKey(this.selectedSlot.Value) && GUILayout.Button(IMGUIColorPicker.Tip("Take off", "Put back what you were wearing in this slot (drops unsaved changes to this item)"), Array.Empty<GUILayoutOption>()))
		{
			EquipItemSlot takeOff = this.selectedSlot.Value;
			this.pendingUiAction = delegate()
			{
				if (!this.TakeOff(takeOff))
				{
					this.status = "Busy rebuilding; try again in a moment.";
				}
			};
		}
		if (this.windowItem != null && GUILayout.Button(IMGUIColorPicker.Tip("Preview", "Reopen the preview window with the edits"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = new Action(this.RefreshWindow);
		}
		if (GUILayout.Button(IMGUIColorPicker.Tip("Copy Values", "Copy this item's colors, ColorType and blend modes to the clipboard"), Array.Empty<GUILayoutOption>()))
		{
			GUIUtility.systemCopyBuffer = string.Concat(new string[]
			{
				"ItemID=",
				item.ID.ToString(),
				" ColorR=",
				this.hex[0],
				" ColorG=",
				this.hex[1],
				" ColorB=",
				this.hex[2],
				" ColorType=",
				this.colorType.ToString(),
				" BlendModeR=",
				this.blendModes[0].ToString(),
				" BlendModeG=",
				this.blendModes[1].ToString(),
				" BlendModeB=",
				this.blendModes[2].ToString()
			});
			this.status = "Copied to clipboard.";
		}
		if (GUILayout.Button(IMGUIColorPicker.Tip("Paste Values", "Apply colors (and ColorType / blend modes) from the clipboard, e.g. Copy Values from another item"), Array.Empty<GUILayoutOption>()))
		{
			this.pendingUiAction = new Action(this.PasteValues);
		}
		GUILayout.EndHorizontal();
		if (UIItemColorEditor.CanSave)
		{
			this.DrawSaveSection(item);
		}
	}

	// Token: 0x06002E73 RID: 11891 RVA: 0x0012A9FC File Offset: 0x00128BFC
	// Note: this type is marked as 'beforefieldinit'.
	static UIItemColorEditor()
	{
		EquipItemSlot[] array = new EquipItemSlot[7];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.98DC0BBD279A51C3EA190D0F63E57AFD7443A886FF00C604313CFA91D5D27CE0).FieldHandle);
		UIItemColorEditor.BodySlots = array;
		UIItemColorEditor.MeshLabels = new string[]
		{
			"Mesh0",
			"Mesh1",
			"MeshF0",
			"MeshF1"
		};
		UIItemColorEditor.AttachMesh0 = new string[]
		{
			"Mount",
			"Skinned (link to bones)"
		};
		UIItemColorEditor.HelmMesh0 = new string[]
		{
			"Mount",
			"Skinned (link to bones)",
			"Head replacement"
		};
		UIItemColorEditor.HelmMesh1 = new string[]
		{
			"Don't show hair",
			"Show hair",
			"Show beard and hair",
			"Show beard, no hair"
		};
		UIItemColorEditor.ShoulderMesh0 = new string[]
		{
			"Mount",
			"Skinned (link to bones)",
			"Right shoulder only",
			"Left shoulder only"
		};
		UIItemColorEditor.BackMesh0 = new string[]
		{
			"Use back mount",
			"Skinned (link to bones)"
		};
		UIItemColorEditor.WeaponMesh0 = new string[]
		{
			"Mount",
			"Skinned (link to bones)",
			"Dual wield"
		};
		UIItemColorEditor.WeaponMesh1 = new string[]
		{
			"Show both hands",
			"Show only left hand",
			"Show neither hand"
		};
		UIItemColorEditor.BootsMesh0 = new string[]
		{
			"Barefoot",
			"Robe (not used)",
			"Skin tight",
			"Long",
			"Armored",
			"Cuffed",
			"Heels",
			"Armored, no kneepad",
			"Left peg leg",
			"Right peg leg",
			"Double peg leg",
			"Skinny cuff",
			"Short",
			"Cuffed short",
			"Shoes",
			"Big armored",
			"Spikey-icicle cuff",
			"Loose cloth wrap",
			"Ninja sandals",
			"Barbarian",
			"Demon hunter"
		};
		UIItemColorEditor.GlovesMesh0 = new string[]
		{
			"Skin",
			"Long",
			"Short",
			"Long cuffed",
			"Short cuffed",
			"Armor 01",
			"Armor 02",
			"Bracer",
			"Big armored",
			"Spikey cuff (not made)",
			"Armored, no elbow plate",
			"Armored thick forearm",
			"Loose cloth wrap",
			"Barbarian spiked",
			"Demon hunter",
			"Designer plate"
		};
		UIItemColorEditor.ShirtMesh0 = new string[]
		{
			"Skin",
			"Collar",
			"Collared robe",
			"Cow catcher armor",
			"Short sleeves",
			"Jacket mid collar",
			"Jacket short collar",
			"Mid collar",
			"Short collar",
			"Pirate collar up",
			"Pirate collar down",
			"Cuffed sleeves",
			"Long pirate sleeves",
			"Big shoulder pads",
			"Armored collar",
			"Armored collar, front indent",
			"Cow catcher, no scarf",
			"Ninja vest",
			"Sleeveless gi",
			"Baggy sleeve gi",
			"Open sleeve gi",
			"Combo long coat",
			"Leather rocker jacket",
			"Tattered sleeve robe",
			"Collared baggy sleeves",
			"Jacket with hoody"
		};
		UIItemColorEditor.LegsMesh1 = new string[]
		{
			"Skin",
			"Robe",
			"Baggy",
			"Waist coat",
			"Medium skirt",
			"Tabard",
			"Pants",
			"Harem",
			"Waist coat split tails",
			"Waist coat mid",
			"Waist coat short",
			"Short skirt",
			"Long loin cloth",
			"Fancy medium robe",
			"Trench coat (not made)",
			"Short gi",
			"Short gi split",
			"Combo long coat",
			"Combo long coat split",
			"Mid gi split",
			"Mid gi",
			"Tattered robe"
		};
		UIItemColorEditor.ArmorAssetMesh0 = new string[]
		{
			"Boots drawn after armor",
			"Robe: boots drawn under armor"
		};
		UIItemColorEditor.ArmorAssetMesh1 = new string[]
		{
			"Gloves drawn after armor",
			"Sleeves: gloves drawn under armor"
		};
		UIItemColorEditor.ArmorRegion = new string[]
		{
			"Body only",
			"Full: hides eyes + mouth",
			"Full: hides mouth",
			"Full: hides eyes"
		};
		UIItemColorEditor.DecalRegion = new string[]
		{
			"Body only",
			"Full texture"
		};
		UIItemColorEditor.EditedTextColor = new Color(1f, 0.62f, 0.25f);
		UIItemColorEditor.EditedTint = new Color(1f, 0.7f, 0.35f);
		UIItemColorEditor.SearchFilters = new int[]
		{
			-1,
			2,
			9,
			7,
			8,
			17,
			3,
			5,
			6,
			19,
			12,
			-2,
			14,
			16,
			-3
		};
		UIItemColorEditor.SearchFilterNames = new string[]
		{
			"Any",
			"Armor",
			"Helm",
			"Shoulders",
			"Back",
			"Back acc.",
			"Belt",
			"Gloves",
			"Boots",
			"Decal",
			"Pet",
			"Mount",
			"Rod",
			"Bobber",
			"House"
		};
	}

	// Token: 0x04002BFC RID: 11260
	private const float SlowApplyDebounce = 0.15f;

	// Token: 0x04002BFD RID: 11261
	private static readonly string[] Channels = new string[]
	{
		"R",
		"G",
		"B"
	};

	// Token: 0x04002BFE RID: 11262
	private static readonly byte[] ColorTypeValues = new byte[]
	{
		0,
		1,
		2,
		5
	};

	// Token: 0x04002BFF RID: 11263
	private static readonly GUIContent[] ColorTypeContents = new GUIContent[]
	{
		new GUIContent("None", "No dye: the diffuse texture (FileC) is used as is; R/G/B are ignored"),
		new GUIContent("3 Color", "Fully dyeable: the color mask (FileCM) tints the base texture with R/G/B"),
		new GUIContent("Partial", "Partly dyeable: the color mask tints red/green areas, blue shows the diffuse texture (FileC)"),
		new GUIContent("Partial 3", "Partly dyeable: the color mask tints red/green/blue areas, black shows the diffuse texture (FileC)")
	};

	// Token: 0x04002C00 RID: 11264
	private static readonly EquipItemSlot[] BodySlots;

	// Token: 0x04002C01 RID: 11265
	private readonly Dictionary<EquipItemSlot, EquipItem> originals = new Dictionary<EquipItemSlot, EquipItem>();

	// Token: 0x04002C02 RID: 11266
	private EntityAsset lastApplied;

	// Token: 0x04002C03 RID: 11267
	private EquipItemSlot? selectedSlot;

	// Token: 0x04002C04 RID: 11268
	private EquipItemSlot? requestedSlot;

	// Token: 0x04002C05 RID: 11269
	private readonly Dictionary<EquipItemSlot, EquipItem> tryOnBase = new Dictionary<EquipItemSlot, EquipItem>();

	// Token: 0x04002C06 RID: 11270
	private Item requestedTryOn;

	// Token: 0x04002C07 RID: 11271
	private Item windowItem;

	// Token: 0x04002C08 RID: 11272
	private bool windowEdited;

	// Token: 0x04002C09 RID: 11273
	private bool livePetChanged;

	// Token: 0x04002C0A RID: 11274
	private const float WindowApplyDebounce = 0.35f;

	// Token: 0x04002C0B RID: 11275
	private long editCharItemID;

	// Token: 0x04002C0C RID: 11276
	private string inventorySearch = "";

	// Token: 0x04002C0D RID: 11277
	private Vector2 inventoryScroll;

	// Token: 0x04002C0E RID: 11278
	private string houseSearch = "";

	// Token: 0x04002C0F RID: 11279
	private Vector2 houseScroll;

	// Token: 0x04002C10 RID: 11280
	private bool showHouseItems;

	// Token: 0x04002C11 RID: 11281
	private readonly Dictionary<int, EntityAsset> npcAssets = new Dictionary<int, EntityAsset>();

	// Token: 0x04002C12 RID: 11282
	private readonly HashSet<int> npcAssetsLoading = new HashSet<int>();

	// Token: 0x04002C13 RID: 11283
	private readonly string[] hex = new string[3];

	// Token: 0x04002C14 RID: 11284
	private readonly Vector3[] hsv = new Vector3[3];

	// Token: 0x04002C15 RID: 11285
	private byte colorType;

	// Token: 0x04002C16 RID: 11286
	private readonly byte[] blendModes = new byte[3];

	// Token: 0x04002C17 RID: 11287
	private readonly byte[] meshes = new byte[4];

	// Token: 0x04002C18 RID: 11288
	private byte regionType;

	// Token: 0x04002C19 RID: 11289
	private bool isRaw;

	// Token: 0x04002C1A RID: 11290
	private static readonly string[] MeshLabels;

	// Token: 0x04002C1B RID: 11291
	private bool femaleMeshOverride;

	// Token: 0x04002C1C RID: 11292
	private readonly ContentAssetPicker assets = new ContentAssetPicker();

	// Token: 0x04002C1D RID: 11293
	private bool showAdvanced;

	// Token: 0x04002C1E RID: 11294
	private BundleInfo bundle;

	// Token: 0x04002C1F RID: 11295
	private int? pickedBundleID;

	// Token: 0x04002C20 RID: 11296
	private string assetName;

	// Token: 0x04002C21 RID: 11297
	private string fileCM;

	// Token: 0x04002C22 RID: 11298
	private string fileD;

	// Token: 0x04002C23 RID: 11299
	private string fileC;

	// Token: 0x04002C24 RID: 11300
	private bool pendingSlowApply;

	// Token: 0x04002C25 RID: 11301
	private float lastEditTime;

	// Token: 0x04002C26 RID: 11302
	private bool pendingRevertAll;

	// Token: 0x04002C27 RID: 11303
	private bool requestClose;

	// Token: 0x04002C28 RID: 11304
	private int closeWaitFrames;

	// Token: 0x04002C29 RID: 11305
	private string status = "";

	// Token: 0x04002C2A RID: 11306
	private const float SaveTimeout = 15f;

	// Token: 0x04002C2B RID: 11307
	private const int MaxItemNameLength = 50;

	// Token: 0x04002C2C RID: 11308
	private UIItemColorEditor.SaveMode saveMode;

	// Token: 0x04002C2D RID: 11309
	private string newItemName = "";

	// Token: 0x04002C2E RID: 11310
	private string renameText = "";

	// Token: 0x04002C2F RID: 11311
	private bool equipAfterSave = true;

	// Token: 0x04002C30 RID: 11312
	private int pendingSelectItemID;

	// Token: 0x04002C31 RID: 11313
	private float pendingSelectUntil;

	// Token: 0x04002C32 RID: 11314
	private bool saving;

	// Token: 0x04002C33 RID: 11315
	private float saveSentTime;

	// Token: 0x04002C34 RID: 11316
	private Action pendingUiAction;

	// Token: 0x04002C35 RID: 11317
	private readonly IMGUIColorPicker picker = new IMGUIColorPicker();

	// Token: 0x04002C36 RID: 11318
	private readonly PreviewOrbitCamera orbit = new PreviewOrbitCamera();

	// Token: 0x04002C37 RID: 11319
	private readonly PreviewLighting lighting = new PreviewLighting();

	// Token: 0x04002C38 RID: 11320
	private bool orbitEnabled = true;

	// Token: 0x04002C39 RID: 11321
	private bool showOrbitHelp;

	// Token: 0x04002C3A RID: 11322
	private Rect windowRect = new Rect((float)(Screen.width - 380), 80f, 360f, 600f);

	// Token: 0x04002C3B RID: 11323
	private const int PickerWindowId = 1835282;

	// Token: 0x04002C3C RID: 11324
	private const int WindowId = 1835266;

	// Token: 0x04002C3D RID: 11325
	private Vector2 slotScroll;

	// Token: 0x04002C3E RID: 11326
	private Vector2 contentScroll;

	// Token: 0x04002C3F RID: 11327
	private readonly Dictionary<EquipItemSlot, EquipItem> hiddenItems = new Dictionary<EquipItemSlot, EquipItem>();

	// Token: 0x04002C40 RID: 11328
	private bool weaponHidden;

	// Token: 0x04002C41 RID: 11329
	private readonly List<Renderer> weaponRenderersOff = new List<Renderer>();

	// Token: 0x04002C42 RID: 11330
	private readonly PreviewBoundsGuard bounds = new PreviewBoundsGuard();

	// Token: 0x04002C43 RID: 11331
	private readonly Dictionary<EquipItemSlot, EquipItem> outfit = new Dictionary<EquipItemSlot, EquipItem>();

	// Token: 0x04002C44 RID: 11332
	private bool windowShowsNpc;

	// Token: 0x04002C45 RID: 11333
	private float isolatedRefreshAt = -1f;

	// Token: 0x04002C46 RID: 11334
	private static readonly string[] AttachMesh0;

	// Token: 0x04002C47 RID: 11335
	private static readonly string[] HelmMesh0;

	// Token: 0x04002C48 RID: 11336
	private static readonly string[] HelmMesh1;

	// Token: 0x04002C49 RID: 11337
	private static readonly string[] ShoulderMesh0;

	// Token: 0x04002C4A RID: 11338
	private static readonly string[] BackMesh0;

	// Token: 0x04002C4B RID: 11339
	private static readonly string[] WeaponMesh0;

	// Token: 0x04002C4C RID: 11340
	private static readonly string[] WeaponMesh1;

	// Token: 0x04002C4D RID: 11341
	private static readonly string[] BootsMesh0;

	// Token: 0x04002C4E RID: 11342
	private static readonly string[] GlovesMesh0;

	// Token: 0x04002C4F RID: 11343
	private static readonly string[] ShirtMesh0;

	// Token: 0x04002C50 RID: 11344
	private static readonly string[] LegsMesh1;

	// Token: 0x04002C51 RID: 11345
	private static readonly string[] ArmorAssetMesh0;

	// Token: 0x04002C52 RID: 11346
	private static readonly string[] ArmorAssetMesh1;

	// Token: 0x04002C53 RID: 11347
	private static readonly string[] ArmorRegion;

	// Token: 0x04002C54 RID: 11348
	private static readonly string[] DecalRegion;

	// Token: 0x04002C55 RID: 11349
	private bool lastSaveNoEquip;

	// Token: 0x04002C56 RID: 11350
	private bool lastSaveEquip;

	// Token: 0x04002C57 RID: 11351
	private GUIStyle windowStyle;

	// Token: 0x04002C58 RID: 11352
	private GUIStyle rowStyle;

	// Token: 0x04002C59 RID: 11353
	private GUIStyle rowSelStyle;

	// Token: 0x04002C5A RID: 11354
	private GUIStyle rowEditedStyle;

	// Token: 0x04002C5B RID: 11355
	private GUIStyle warnStyle;

	// Token: 0x04002C5C RID: 11356
	private GUIStyle warnInlineStyle;

	// Token: 0x04002C5D RID: 11357
	private static readonly Color EditedTextColor;

	// Token: 0x04002C5E RID: 11358
	private static readonly Color EditedTint;

	// Token: 0x04002C5F RID: 11359
	private int lastDownButton;

	// Token: 0x04002C60 RID: 11360
	private const float EyeSize = 22f;

	// Token: 0x04002C61 RID: 11361
	private GUIStyle eyeStyle;

	// Token: 0x04002C62 RID: 11362
	private Texture2D panelBg;

	// Token: 0x04002C63 RID: 11363
	private int lastControlCount;

	// Token: 0x04002C64 RID: 11364
	private readonly List<InventoryItem> inventoryRows = new List<InventoryItem>();

	// Token: 0x04002C65 RID: 11365
	private readonly List<string> inventoryLabels = new List<string>();

	// Token: 0x04002C66 RID: 11366
	private readonly HashSet<int> ownedItemIDs = new HashSet<int>();

	// Token: 0x04002C67 RID: 11367
	private const float InventoryCheckInterval = 0.25f;

	// Token: 0x04002C68 RID: 11368
	private float inventoryCheckTime = -1f;

	// Token: 0x04002C69 RID: 11369
	private int inventoryRowsKey;

	// Token: 0x04002C6A RID: 11370
	private string inventoryRowsSearch;

	// Token: 0x04002C6B RID: 11371
	private bool inventoryRowsDirty = true;

	// Token: 0x04002C6C RID: 11372
	private const int SearchAny = -1;

	// Token: 0x04002C6D RID: 11373
	private const int SearchTravel = -2;

	// Token: 0x04002C6E RID: 11374
	private const int SearchHouse = -3;

	// Token: 0x04002C6F RID: 11375
	private static readonly int[] SearchFilters;

	// Token: 0x04002C70 RID: 11376
	private static readonly string[] SearchFilterNames;

	// Token: 0x04002C71 RID: 11377
	private const float SearchTimeout = 10f;

	// Token: 0x04002C72 RID: 11378
	private int searchFilter;

	// Token: 0x04002C73 RID: 11379
	private string itemSearch = "";

	// Token: 0x04002C74 RID: 11380
	private float itemSearchSentTime = -1f;

	// Token: 0x04002C75 RID: 11381
	private List<Item> searchResults = new List<Item>();

	// Token: 0x04002C76 RID: 11382
	private string searchMessage = "";

	// Token: 0x04002C77 RID: 11383
	private Vector2 searchScroll;

	// Token: 0x04002C78 RID: 11384
	private bool showSearch;

	// Token: 0x04002C79 RID: 11385
	private const float ListHeight = 150f;

	// Token: 0x04002C7A RID: 11386
	private float rowPitch;

	// Token: 0x04002C7B RID: 11387
	private readonly List<Item> houseRows = new List<Item>();

	// Token: 0x04002C7C RID: 11388
	private readonly List<int> housePlacedUnknown = new List<int>();

	// Token: 0x04002C7D RID: 11389
	private float houseRowsTime = -1f;

	// Token: 0x04002C7E RID: 11390
	private string houseRowsSearch;

	// Token: 0x02000D3C RID: 3388
	private enum SaveMode
	{
		// Token: 0x04004DCF RID: 19919
		None,
		// Token: 0x04004DD0 RID: 19920
		ConfirmOverwrite,
		// Token: 0x04004DD1 RID: 19921
		SaveAsNew
	}
}
