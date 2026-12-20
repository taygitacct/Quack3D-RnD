using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x02000378 RID: 888
public class House : MonoBehaviour
{
	// Token: 0x170003EC RID: 1004
	// (get) Token: 0x06001DBC RID: 7612 RVA: 0x000B9A1E File Offset: 0x000B7C1E
	// (set) Token: 0x06001DBD RID: 7613 RVA: 0x000B9A26 File Offset: 0x000B7C26
	public bool IsEditing { get; private set; }

	// Token: 0x170003ED RID: 1005
	// (get) Token: 0x06001DBE RID: 7614 RVA: 0x000B9A2F File Offset: 0x000B7C2F
	// (set) Token: 0x06001DBF RID: 7615 RVA: 0x000B9A37 File Offset: 0x000B7C37
	public HouseData houseData { get; private set; }

	// Token: 0x06001DC0 RID: 7616 RVA: 0x000B9A40 File Offset: 0x000B7C40
	private void Start()
	{
	}

	// Token: 0x06001DC1 RID: 7617 RVA: 0x000B9A42 File Offset: 0x000B7C42
	public bool IsOwner(Player player)
	{
		return player.ID == this.houseData.OwnerID;
	}

	// Token: 0x06001DC2 RID: 7618 RVA: 0x000B9A57 File Offset: 0x000B7C57
	public void Show(HouseData hData, ComHouseBuildData buildData, Dictionary<int, HouseRole> roles)
	{
		HousingManager.Instance.HandleHouseUpdate(hData);
		if (roles != null)
		{
			this.roles = roles;
		}
		HousingManager.Instance.HandleHouseBuildData(buildData);
	}

	// Token: 0x06001DC3 RID: 7619 RVA: 0x000B9A79 File Offset: 0x000B7C79
	public void HandleHousingResponse(Response response)
	{
		byte cmd = response.cmd;
	}

	// Token: 0x06001DC4 RID: 7620 RVA: 0x000B9A82 File Offset: 0x000B7C82
	public void SetBuildData(ComHouseBuildData buildData)
	{
		if (buildData == null)
		{
			UIHouseItemList instance = UIHouseItemList.instance;
			if (instance != null)
			{
				instance.Close();
			}
		}
		this.BuildData = buildData;
	}

	// Token: 0x06001DC5 RID: 7621 RVA: 0x000B9A9E File Offset: 0x000B7C9E
	public void OnDestroy()
	{
		this.Clear(null);
	}

	// Token: 0x06001DC6 RID: 7622 RVA: 0x000B9AA7 File Offset: 0x000B7CA7
	private void HouseRoleTypeSet(HouseRoleType roleType)
	{
		if (roleType == HouseRoleType.Builder)
		{
			Chat.Notify("You are now a builder!", "[FFB71C]", Chat.FilterType.Notification);
		}
	}

	// Token: 0x06001DC7 RID: 7623 RVA: 0x000B9ABC File Offset: 0x000B7CBC
	private void HouseRoleTypeUnset(HouseRoleType roleType)
	{
		if (roleType == HouseRoleType.Builder)
		{
			this.SetBuildData(null);
			this.IsEditing = false;
			this.RequestStopPlacing();
			Chat.Notify("You are no longer a builder.", "[FFB71C]", Chat.FilterType.Notification);
		}
	}

	// Token: 0x06001DC8 RID: 7624 RVA: 0x000B9AE8 File Offset: 0x000B7CE8
	public void HouseRoleUpdate(HouseRole newRole)
	{
		if (newRole.HouseID == this.houseData.HouseID)
		{
			HouseRole houseRole;
			this.roles.TryGetValue(newRole.CharID, out houseRole);
			int num = newRole.RoleBitField;
			if (houseRole != null)
			{
				num = (houseRole.RoleBitField ^ newRole.RoleBitField);
				houseRole.RoleBitField = newRole.RoleBitField;
			}
			else
			{
				this.roles.Add(newRole.CharID, newRole);
			}
			if (newRole.CharID == Entities.Instance.me.ID)
			{
				foreach (object obj in Enum.GetValues(typeof(HouseRoleType)))
				{
					HouseRoleType houseRoleType = (HouseRoleType)obj;
					if ((num & 1 << (int)houseRoleType) == 1)
					{
						if (newRole.HasRole(houseRoleType))
						{
							this.HouseRoleTypeSet(houseRoleType);
						}
						else
						{
							this.HouseRoleTypeUnset(houseRoleType);
						}
					}
				}
			}
		}
	}

	// Token: 0x06001DC9 RID: 7625 RVA: 0x000B9BE4 File Offset: 0x000B7DE4
	private void OnEnable()
	{
		Game instance = Game.Instance;
		instance.onBackgroundClick = (Action)Delegate.Combine(instance.onBackgroundClick, new Action(this.OnBackgroundClick));
		UICamera.onDrag = (UICamera.VectorDelegate)Delegate.Combine(UICamera.onDrag, new UICamera.VectorDelegate(this.OnUICameraDrag));
		UICamera.onDragEnd = (UICamera.VoidDelegate)Delegate.Combine(UICamera.onDragEnd, new UICamera.VoidDelegate(this.OnUICameraDragEnd));
	}

	// Token: 0x06001DCA RID: 7626 RVA: 0x000B9C58 File Offset: 0x000B7E58
	private void OnDisable()
	{
		UICamera.onDrag = (UICamera.VectorDelegate)Delegate.Remove(UICamera.onDrag, new UICamera.VectorDelegate(this.OnUICameraDrag));
		UICamera.onDragEnd = (UICamera.VoidDelegate)Delegate.Remove(UICamera.onDragEnd, new UICamera.VoidDelegate(this.OnUICameraDragEnd));
		if (Game.Instance != null)
		{
			Game instance = Game.Instance;
			instance.onBackgroundClick = (Action)Delegate.Remove(instance.onBackgroundClick, new Action(this.OnBackgroundClick));
		}
	}

	// Token: 0x06001DCB RID: 7627 RVA: 0x000B9CD8 File Offset: 0x000B7ED8
	public void HouseUpdate(HouseData hData)
	{
		if (this.houseData == null || this.houseData.HouseID == hData.HouseID)
		{
			this.houseData = hData;
		}
	}

	// Token: 0x06001DCC RID: 7628 RVA: 0x000B9CFC File Offset: 0x000B7EFC
	public void Clear(Dictionary<int, int> hItemCounts)
	{
		if (this.BuildData != null)
		{
			this.BuildData.HouseItemCounts = hItemCounts;
		}
		this.houseData.HouseItemTotal = 0;
		Util.SafeDestroy(this.houseItemRoot);
		base.StopAllCoroutines();
		this.hItemCurrent = null;
		this.waitingToPlaceUntil = 0f;
		this.comHouseItems.Clear();
		this.houseItems.Clear();
		this.comFrames.Clear();
		this.assetLoader.DisposeAll();
	}

	// Token: 0x06001DCD RID: 7629 RVA: 0x000B9D78 File Offset: 0x000B7F78
	public void EnterEditMode()
	{
		this.IsEditing = true;
	}

	// Token: 0x06001DCE RID: 7630 RVA: 0x000B9D81 File Offset: 0x000B7F81
	public void ExitEditMode()
	{
		this.IsEditing = false;
		this.waitingToPlaceUntil = 0f;
		this.RequestStopPlacing();
	}

	// Token: 0x06001DCF RID: 7631 RVA: 0x000B9D9C File Offset: 0x000B7F9C
	public void DeleteSelectedItem()
	{
		HouseItem hItem = this.hItemCurrent;
		this.RequestStopPlacing();
		this.RequestRemove(hItem);
	}

	// Token: 0x06001DD0 RID: 7632 RVA: 0x000B9DC0 File Offset: 0x000B7FC0
	public void UpdateCurrentItem(HouseItem hItem)
	{
		if (hItem == null)
		{
			return;
		}
		if (Input.GetKey(KeyCode.Delete))
		{
			this.RequestStopPlacing();
			this.RequestRemove(hItem);
			return;
		}
		if (Input.GetKey(KeyCode.LeftShift))
		{
			Quaternion rhs = Quaternion.Euler(0f, Input.mouseScrollDelta.y * Time.deltaTime * 300f, 0f);
			hItem.transform.rotation = hItem.transform.rotation * rhs;
		}
		if (Input.GetKey(KeyCode.LeftControl))
		{
			float d = Input.mouseScrollDelta.y * Time.deltaTime * 4f;
			hItem.transform.localScale = hItem.transform.localScale + Vector3.one * d;
		}
	}

	// Token: 0x06001DD1 RID: 7633 RVA: 0x000B9E85 File Offset: 0x000B8085
	public void EnableDrag()
	{
		this.dragCurrentObject = true;
	}

	// Token: 0x06001DD2 RID: 7634 RVA: 0x000B9E8E File Offset: 0x000B808E
	private void OnUICameraDrag(GameObject go, Vector2 vec)
	{
	}

	// Token: 0x06001DD3 RID: 7635 RVA: 0x000B9E90 File Offset: 0x000B8090
	private void OnUICameraDragEnd(GameObject go)
	{
		if (this.dragCurrentObject && this.hItemCurrent != null)
		{
			Game.Instance.OnPress(this.hItemCurrent.gameObject, true, this.hItemCurrent);
		}
		this.dragCurrentObject = false;
	}

	// Token: 0x06001DD4 RID: 7636 RVA: 0x000B9ECC File Offset: 0x000B80CC
	private void ProcessComFrames()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, ComFrame> keyValuePair in this.comFrames)
		{
			int key = keyValuePair.Key;
			ComFrame value = keyValuePair.Value;
			ComHouseItemMove lerpedCom = value.GetLerpedCom();
			HouseItem houseItem;
			if (lerpedCom != null && this.houseItems.TryGetValue(lerpedCom.ID, out houseItem))
			{
				houseItem.Move(lerpedCom);
				houseItem.gameObject.SetActive(true);
				if (value.IsComplete)
				{
					houseItem.Solidify();
					hashSet.Add(key);
				}
			}
		}
		foreach (int key2 in hashSet)
		{
			this.comFrames.Remove(key2);
		}
	}

	// Token: 0x06001DD5 RID: 7637 RVA: 0x000B9FC8 File Offset: 0x000B81C8
	public void Update()
	{
		this.UpdateCurrentItem(this.hItemCurrent);
		this.ProcessComFrames();
	}

	// Token: 0x06001DD6 RID: 7638 RVA: 0x000B9FDC File Offset: 0x000B81DC
	public void OnBackgroundClick()
	{
		this.RequestStopPlacing();
	}

	// Token: 0x06001DD7 RID: 7639 RVA: 0x000B9FE4 File Offset: 0x000B81E4
	public void OnHouseItemClick(HouseItem hItem)
	{
		if (!this.CanBuild())
		{
			return;
		}
		if (this.WaitingToPlace)
		{
			Debug.LogWarning("Clicked on an item while waiting to place another");
			Chat.Notify("Still loading the item you picked, try again in a moment.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		if (hItem.PlacerID <= 0)
		{
			Gizmo.Enable(hItem.transform, null, false, false, false);
			ComHouseItemMove comHouseItemMove = hItem.GenerateMove();
			comHouseItemMove.PlacerID = Entities.Instance.me.ID;
			this.RequestMove(comHouseItemMove);
		}
	}

	// Token: 0x06001DD8 RID: 7640 RVA: 0x000BA058 File Offset: 0x000B8258
	public void FixedUpdate()
	{
	}

	// Token: 0x06001DD9 RID: 7641 RVA: 0x000BA05A File Offset: 0x000B825A
	public void RequestClearAll()
	{
		AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseItemClearAll, 0, 0, 0, 0));
	}

	// Token: 0x06001DDA RID: 7642 RVA: 0x000BA070 File Offset: 0x000B8270
	private void RequestRemove(HouseItem hItem)
	{
		if (hItem == null)
		{
			return;
		}
		AEC.getInstance().sendRequest(new RequestHouseItemRemove(hItem.ID));
	}

	// Token: 0x06001DDB RID: 7643 RVA: 0x000BA091 File Offset: 0x000B8291
	public void RequestSave()
	{
		AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseSave, 0, 0, 0, 0));
	}

	// Token: 0x06001DDC RID: 7644 RVA: 0x000BA0A7 File Offset: 0x000B82A7
	public void RequestExit()
	{
		AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseExit, 0, 0, 0, 0));
	}

	// Token: 0x06001DDD RID: 7645 RVA: 0x000BA0BD File Offset: 0x000B82BD
	private void RequestMove(ComHouseItemMove comMove)
	{
		AEC.getInstance().sendRequest(new RequestHouseItemMove(comMove));
	}

	// Token: 0x06001DDE RID: 7646 RVA: 0x000BA0D0 File Offset: 0x000B82D0
	private Item GetItem(int itemID)
	{
		return (from x in this.BuildData.BuildInventory
		where x.ID == itemID
		select x).First<InventoryItem>();
	}

	// Token: 0x06001DDF RID: 7647 RVA: 0x000BA10C File Offset: 0x000B830C
	public void DuplicateSelected()
	{
		if (this.hItemCurrent != null)
		{
			int num;
			if (this.BuildData.HouseItemCounts.TryGetValue(this.hItemCurrent.ItemID, out num) && num >= this.GetItem(this.hItemCurrent.ItemID).MaxStack)
			{
				return;
			}
			this.RequestAdd(this.hItemCurrent.GenerateAdd());
		}
	}

	// Token: 0x06001DE0 RID: 7648 RVA: 0x000BA171 File Offset: 0x000B8371
	public void RequestAdd(ComHouseItem chItem)
	{
		AEC.getInstance().sendRequest(new RequestHouseItemAdd(chItem));
	}

	// Token: 0x06001DE1 RID: 7649 RVA: 0x000BA184 File Offset: 0x000B8384
	public void RequestAddStartPlacing(int itemID, bool enableDrag = false)
	{
		if (!this.CanAddItems())
		{
			return;
		}
		int num;
		if (this.BuildData.HouseItemCounts.TryGetValue(itemID, out num) && num >= this.GetItem(itemID).MaxStack)
		{
			return;
		}
		int num2 = HousingManager.Instance.MaxHouseItems(this.houseData);
		if (this.houseItems.Count >= num2)
		{
			Chat.Notify("You cannot place more than " + num2.ToString("n0") + " items in this house!", "[FFB71C]", Chat.FilterType.Notification);
			if (this.IsOwner(Entities.Instance.me) && this.houseData.HouseItemUpgrades < HousingManager.Instance.HouseItemUpgradeLimit)
			{
				if (Session.MyPlayerData.IsGuardian())
				{
					Chat.Notify("You can increase your house's item limit by purchasing an upgrade in your house's settings menu.", "[FFB71C]", Chat.FilterType.Notification);
					return;
				}
				Chat.Notify("You can increase your house's item limit by purchasing an upgrade in your house's settings menu, or by becoming a guardian!", "[FFB71C]", Chat.FilterType.Notification);
			}
			return;
		}
		if (enableDrag)
		{
			this.EnableDrag();
		}
		ComHouseItem comHouseItem = new ComHouseItem();
		comHouseItem.ItemID = itemID;
		comHouseItem.PlacerID = Entities.Instance.me.ID;
		this.waitingToPlaceUntil = Time.unscaledTime + 10f;
		this.RequestAdd(comHouseItem);
	}

	// Token: 0x06001DE2 RID: 7650 RVA: 0x000BA2A0 File Offset: 0x000B84A0
	public void SelectItem(int houseItemID)
	{
		HouseItem hItem;
		if (this.houseItems.TryGetValue(houseItemID, out hItem))
		{
			HousingManager.Instance.HandleEditModeChanged(true);
			this.OnHouseItemClick(hItem);
		}
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x000BA2D0 File Offset: 0x000B84D0
	private void StartPlacing(HouseItem hItem)
	{
		this.RequestStopPlacing();
		HousingManager.Instance.HandleEditModeChanged(true);
		if (!this.CanBuild())
		{
			Debug.LogError("Tried to start placing item while not in edit mode");
			return;
		}
		if (hItem.Locked)
		{
			Debug.LogError("placing of locked house items is not allowd");
		}
		this.hItemCurrent = hItem;
		this.hItemCurrent.PlacerID = Entities.Instance.me.ID;
		this.hItemCurrent.Liquify();
		base.StartCoroutine("HouseItemUpdater");
	}

	// Token: 0x06001DE4 RID: 7652 RVA: 0x000BA34B File Offset: 0x000B854B
	public void StopPlacing()
	{
		base.StopCoroutine("HouseItemUpdater");
		this.hItemCurrent = null;
	}

	// Token: 0x06001DE5 RID: 7653 RVA: 0x000BA360 File Offset: 0x000B8560
	public void RequestStopPlacing()
	{
		base.StopCoroutine("HouseItemUpdater");
		if (this.hItemCurrent != null)
		{
			Gizmo.Disable(this.hItemCurrent.transform);
			this.hItemCurrent.LockUntilServerSync();
			this.hItemCurrent.Solidify();
			ComHouseItemMove comHouseItemMove = this.hItemCurrent.GenerateMove();
			comHouseItemMove.PlacerID = -1;
			this.RequestMove(comHouseItemMove);
			this.hItemCurrent = null;
		}
		if (UIHouseItemList.IsOpenAndDisabled)
		{
			UIHouseItemList.Enable();
		}
	}

	// Token: 0x06001DE6 RID: 7654 RVA: 0x000BA3D9 File Offset: 0x000B85D9
	private IEnumerator HouseItemUpdater()
	{
		for (;;)
		{
			this.RequestMove(this.hItemCurrent.GenerateMove());
			yield return new WaitForSeconds(ComFrame.UpdateInterval);
		}
		yield break;
	}

	// Token: 0x06001DE7 RID: 7655 RVA: 0x000BA3E8 File Offset: 0x000B85E8
	private void CreateRootGameObject()
	{
		if (this.houseItemRoot == null)
		{
			this.houseItemRoot = new GameObject("HouseItemRoot");
		}
	}

	// Token: 0x170003EE RID: 1006
	// (get) Token: 0x06001DE8 RID: 7656 RVA: 0x000BA408 File Offset: 0x000B8608
	private bool WaitingToPlace
	{
		get
		{
			return Time.unscaledTime < this.waitingToPlaceUntil;
		}
	}

	// Token: 0x170003EF RID: 1007
	// (get) Token: 0x06001DE9 RID: 7657 RVA: 0x000BA418 File Offset: 0x000B8618
	public IEnumerable<int> PlacedItemIDs
	{
		get
		{
			return (from h in this.houseItems.Values
			where h != null
			select h.ItemID).Distinct<int>().ToList<int>();
		}
	}

	// Token: 0x06001DEA RID: 7658 RVA: 0x000BA484 File Offset: 0x000B8684
	public void RetintItems(int itemID, EquipItem tint)
	{
		foreach (HouseItem houseItem in this.houseItems.Values)
		{
			if (houseItem != null && houseItem.ItemID == itemID)
			{
				AssetController.ApplyItemTint(houseItem.gameObject, tint);
			}
		}
	}

	// Token: 0x06001DEB RID: 7659 RVA: 0x000BA4F4 File Offset: 0x000B86F4
	private void InitHouseItem(GameObject Asset, int comHouseItemID, HouseItemInfo hItemInfo)
	{
		if (Asset == null)
		{
			ComHouseItem comHouseItem;
			this.comHouseItems.TryGetValue(comHouseItemID, out comHouseItem);
			Debug.LogError(string.Format("House item {0} (item {1}) has no loadable asset", comHouseItemID, (comHouseItem != null) ? new int?(comHouseItem.ItemID) : null));
			if (comHouseItem != null && comHouseItem.PlacerID == Entities.Instance.me.ID)
			{
				this.waitingToPlaceUntil = 0f;
				Chat.Notify("That item could not be loaded.", "[FFB71C]", Chat.FilterType.Notification);
				AEC.getInstance().sendRequest(new RequestHouseItemRemove(comHouseItemID));
			}
			return;
		}
		HouseItem houseItem = UnityEngine.Object.Instantiate<GameObject>(Asset).AddComponent<HouseItem>();
		ComHouseItem comHouseItem2;
		if (hItemInfo != null && this.comHouseItems.TryGetValue(comHouseItemID, out comHouseItem2))
		{
			AssetController.ApplyItemTint(houseItem.gameObject, hItemInfo.ToTintItem(comHouseItem2.ItemID));
		}
		this.CreateRootGameObject();
		houseItem.transform.SetParent(this.houseItemRoot.transform, true);
		this.houseItems[comHouseItemID] = houseItem;
		if (this.comFrames.ContainsKey(comHouseItemID))
		{
			houseItem.Liquify();
			return;
		}
		ComHouseItem comHouseItem3;
		if (!this.comHouseItems.TryGetValue(comHouseItemID, out comHouseItem3))
		{
			Debug.LogWarning(string.Format("comHouseItem with id {0} is missing, cannot sync!", comHouseItemID));
			return;
		}
		if (comHouseItem3.PlacerID == Entities.Instance.me.ID)
		{
			if (!comHouseItem3.Duplicate)
			{
				comHouseItem3.Rotation = (Quaternion.Euler(0f, Game.Instance.camController.transform.eulerAngles.y + 180f, 0f) * houseItem.transform.rotation).eulerAngles;
				comHouseItem3.Position = Entities.Instance.me.position + Entities.Instance.me.wrapperTransform.forward * 2f;
				comHouseItem3.Scale = houseItem.transform.localScale;
			}
			houseItem.Init(comHouseItem3);
			this.waitingToPlaceUntil = 0f;
			if (this.dragCurrentObject)
			{
				Gizmo.Enable(houseItem.transform, null, true, false, false);
				Game.Instance.OnPress(houseItem.gameObject, true, houseItem);
			}
			else
			{
				Gizmo.Enable(houseItem.transform, null, false, false, false);
			}
			this.StartPlacing(houseItem);
			return;
		}
		houseItem.Init(comHouseItem3);
		houseItem.gameObject.SetActive(true);
	}

	// Token: 0x06001DEC RID: 7660 RVA: 0x000BA765 File Offset: 0x000B8965
	private IEnumerator waitForHouseItemDownload()
	{
		while (!this.assetLoader.IsFinished)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001DED RID: 7661 RVA: 0x000BA774 File Offset: 0x000B8974
	public Coroutine AddItems(List<ComHouseItem> hItems, Dictionary<int, HouseItemInfo> hItemInfos)
	{
		foreach (ComHouseItem comHouseItem in hItems)
		{
			this.AddItem(comHouseItem, hItemInfos[comHouseItem.ItemID], true);
		}
		return base.StartCoroutine("waitForHouseItemDownload");
	}

	// Token: 0x06001DEE RID: 7662 RVA: 0x000BA7DC File Offset: 0x000B89DC
	public void AddItem(ComHouseItem comHouseItem, HouseItemInfo hItemInfo, bool ignoreCounts = false)
	{
		this.comHouseItems[comHouseItem.ID] = comHouseItem;
		this.assetLoader.Get(hItemInfo.AssetName, hItemInfo.bInfo, delegate(GameObject asset)
		{
			this.InitHouseItem(asset, comHouseItem.ID, hItemInfo);
		}, true);
		if (!ignoreCounts)
		{
			if (this.BuildData != null)
			{
				int num;
				this.BuildData.HouseItemCounts.TryGetValue(comHouseItem.ItemID, out num);
				this.BuildData.HouseItemCounts[comHouseItem.ItemID] = num + 1;
			}
			this.houseData.HouseItemTotal++;
			HousingManager.Instance.HandleHouseItemAdd(comHouseItem);
		}
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x000BA8B8 File Offset: 0x000B8AB8
	public void MoveItem(ComHouseItemMove comMove)
	{
		ComFrame comFrame;
		if (this.comFrames.TryGetValue(comMove.ID, out comFrame))
		{
			this.comFrames[comMove.ID].AddNewCom(comMove);
			return;
		}
		if (comMove.PlacerID > 0)
		{
			if (comMove.PlacerID == Entities.Instance.me.ID)
			{
				HouseItem hItem;
				if (this.houseItems.TryGetValue(comMove.ID, out hItem))
				{
					this.StartPlacing(hItem);
					return;
				}
			}
			else
			{
				this.comFrames[comMove.ID] = new ComFrame();
				this.comFrames[comMove.ID].AddNewCom(comMove);
				HouseItem houseItem;
				if (this.houseItems.TryGetValue(comMove.ID, out houseItem))
				{
					houseItem.Liquify();
					return;
				}
			}
		}
		else
		{
			if (comFrame != null)
			{
				this.comFrames.Remove(comMove.ID);
			}
			HouseItem houseItem2;
			if (this.houseItems.TryGetValue(comMove.ID, out houseItem2))
			{
				houseItem2.Move(comMove);
				houseItem2.Solidify();
			}
		}
	}

	// Token: 0x06001DF0 RID: 7664 RVA: 0x000BA9B8 File Offset: 0x000B8BB8
	public void RemoveItem(int HouseItemID, int itemID, int houseID)
	{
		if (houseID == this.houseData.HouseID)
		{
			if (this.hItemCurrent != null && this.hItemCurrent.ID == HouseItemID)
			{
				this.StopPlacing();
			}
			HouseItem houseItem;
			if (this.houseItems.TryGetValue(HouseItemID, out houseItem))
			{
				Util.SafeDestroy(houseItem.gameObject);
			}
			this.houseData.HouseItemTotal--;
			this.houseItems.Remove(HouseItemID);
			this.comHouseItems.Remove(HouseItemID);
			this.comFrames.Remove(HouseItemID);
		}
		if (this.BuildData != null)
		{
			Dictionary<int, int> houseItemCounts = this.BuildData.HouseItemCounts;
			houseItemCounts[itemID]--;
		}
		HousingManager.Instance.HandleHouseItemRemove(itemID, HouseItemID, houseID);
	}

	// Token: 0x06001DF1 RID: 7665 RVA: 0x000BAA80 File Offset: 0x000B8C80
	public void ProcessItems(ResponseHouseItems respHouseItems)
	{
		if (respHouseItems.ItemsToRemove != null)
		{
			foreach (ComHouseItem comHouseItem in respHouseItems.ItemsToRemove)
			{
				this.RemoveItem(comHouseItem.ID, comHouseItem.ItemID, respHouseItems.HouseID);
			}
		}
		if (respHouseItems.ItemsToAdd != null)
		{
			foreach (ComHouseItem comHouseItem2 in respHouseItems.ItemsToAdd)
			{
				this.AddItem(comHouseItem2, respHouseItems.HouseItemInfos[comHouseItem2.ItemID], false);
			}
		}
	}

	// Token: 0x06001DF2 RID: 7666 RVA: 0x000BAB48 File Offset: 0x000B8D48
	public HouseRole GetRole(int charID)
	{
		HouseRole houseRole = null;
		this.roles.TryGetValue(charID, out houseRole);
		if (houseRole == null)
		{
			if (this.roles.Count > HousingManager.Instance.HouseMaxRoles)
			{
				Notification.ShowText(string.Format("You cannot have more than {0} roles per house!", HousingManager.Instance.HouseMaxRoles), 3f);
				return null;
			}
			houseRole = new HouseRole();
			houseRole.CharID = charID;
			houseRole.HouseID = this.houseData.HouseID;
			houseRole.CharName = Entities.Instance.GetPlayerById(charID).name;
		}
		return houseRole;
	}

	// Token: 0x06001DF3 RID: 7667 RVA: 0x000BABDC File Offset: 0x000B8DDC
	public bool IsBuilder(Entity player)
	{
		HouseRole houseRole = null;
		this.roles.TryGetValue(player.ID, out houseRole);
		return houseRole != null && houseRole.HasRole(HouseRoleType.Builder);
	}

	// Token: 0x06001DF4 RID: 7668 RVA: 0x000BAC10 File Offset: 0x000B8E10
	public bool CanUseInventory()
	{
		return this.BuildData != null && this.IsBuilder(Entities.Instance.me);
	}

	// Token: 0x06001DF5 RID: 7669 RVA: 0x000BAC2C File Offset: 0x000B8E2C
	public bool CanBuild()
	{
		return this.IsEditing && this.IsBuilder(Entities.Instance.me);
	}

	// Token: 0x06001DF6 RID: 7670 RVA: 0x000BAC48 File Offset: 0x000B8E48
	public bool CanAddItems()
	{
		return this.BuildData != null && this.IsEditing && this.IsBuilder(Entities.Instance.me);
	}

	// Token: 0x06001DF7 RID: 7671 RVA: 0x000BAC6C File Offset: 0x000B8E6C
	public void InventoryItemAdd(int houseID, InventoryItem iItem)
	{
		if (houseID == this.houseData.HouseID)
		{
			Items.Add(iItem);
			this.BuildData.BuildInventory.Add(iItem);
		}
	}

	// Token: 0x06001DF8 RID: 7672 RVA: 0x000BAC94 File Offset: 0x000B8E94
	public void InventoryItemUpdate(int houseID, long charItemID, int quantity)
	{
		if (houseID == this.houseData.HouseID)
		{
			InventoryItem inventoryItem = (from x in this.BuildData.BuildInventory
			where x.CharItemID == charItemID
			select x).FirstOrDefault<InventoryItem>();
			if (inventoryItem != null)
			{
				inventoryItem.Qty = quantity;
			}
		}
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x000BACE8 File Offset: 0x000B8EE8
	public void InventoryItemRemove(int houseID, long charItemID)
	{
		if (houseID == this.houseData.HouseID)
		{
			InventoryItem inventoryItem = (from x in this.BuildData.BuildInventory
			where x.CharItemID == charItemID
			select x).FirstOrDefault<InventoryItem>();
			if (inventoryItem != null)
			{
				this.BuildData.BuildInventory.Remove(inventoryItem);
			}
		}
	}

	// Token: 0x04001732 RID: 5938
	private const float UpdateInterval = 0.2f;

	// Token: 0x04001733 RID: 5939
	private const float MaxPlacementDistance = 10f;

	// Token: 0x04001734 RID: 5940
	private const float PlacingForce = 450f;

	// Token: 0x04001735 RID: 5941
	public HouseItem hItemCurrent;

	// Token: 0x04001736 RID: 5942
	private Dictionary<string, AssetBundleLoader> bundleLoaders = new Dictionary<string, AssetBundleLoader>();

	// Token: 0x04001737 RID: 5943
	private Dictionary<string, House.HouseItemLoader> houseItemLoaders = new Dictionary<string, House.HouseItemLoader>();

	// Token: 0x04001738 RID: 5944
	private Dictionary<int, HouseItem> houseItems = new Dictionary<int, HouseItem>();

	// Token: 0x04001739 RID: 5945
	private Dictionary<int, ComHouseItem> comHouseItems = new Dictionary<int, ComHouseItem>();

	// Token: 0x0400173A RID: 5946
	public ComHouseBuildData BuildData;

	// Token: 0x0400173B RID: 5947
	private Dictionary<int, ComFrame> comFrames = new Dictionary<int, ComFrame>();

	// Token: 0x0400173C RID: 5948
	private AssetLoader<GameObject> assetLoader = new AssetLoader<GameObject>();

	// Token: 0x0400173E RID: 5950
	public Action<bool> onEditModeChanged;

	// Token: 0x0400173F RID: 5951
	private bool dragCurrentObject;

	// Token: 0x04001740 RID: 5952
	private GameObject houseItemRoot;

	// Token: 0x04001742 RID: 5954
	private Dictionary<int, HouseRole> roles = new Dictionary<int, HouseRole>();

	// Token: 0x04001743 RID: 5955
	private const float WaitingToPlaceTimeout = 10f;

	// Token: 0x04001744 RID: 5956
	private float waitingToPlaceUntil;

	// Token: 0x02000B32 RID: 2866
	private class HouseItemLoader
	{
		// Token: 0x040044E3 RID: 17635
		public AssetBundleRequest abr;

		// Token: 0x040044E4 RID: 17636
		public HashSet<int> comHouseItemIDs = new HashSet<int>();

		// Token: 0x040044E5 RID: 17637
		public GameObject Asset;
	}
}
