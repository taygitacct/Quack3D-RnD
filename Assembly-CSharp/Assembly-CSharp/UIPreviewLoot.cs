using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using StatCurves;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020005EB RID: 1515
public class UIPreviewLoot : UIMenuWindow
{
	// Token: 0x060025E6 RID: 9702 RVA: 0x000DD4B0 File Offset: 0x000DB6B0
	protected void OnEnable()
	{
		Game.Instance.ShopLoaded += this.ShopDataLoaded;
		Game.Instance.ReceivedLoot += this.OnReceivedLoot;
		Session.MyPlayerData.ItemUpdated += this.OnItemUpdated;
		Session.MyPlayerData.ItemRemoved += this.OnItemUpdated;
		Session.MyPlayerData.ItemAdded += this.OnItemUpdated;
		Session.MyPlayerData.DailyRewardUpdated += this.OnDailyRewardUpdated;
	}

	// Token: 0x060025E7 RID: 9703 RVA: 0x000DD544 File Offset: 0x000DB744
	protected void OnDisable()
	{
		if (Game.Instance != null)
		{
			Game.Instance.ShopLoaded -= this.ShopDataLoaded;
			Game.Instance.ReceivedLoot -= this.OnReceivedLoot;
		}
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.ItemUpdated -= this.OnItemUpdated;
			Session.MyPlayerData.ItemRemoved -= this.OnItemUpdated;
			Session.MyPlayerData.ItemAdded -= this.OnItemUpdated;
			Session.MyPlayerData.DailyRewardUpdated -= this.OnDailyRewardUpdated;
		}
	}

	// Token: 0x060025E8 RID: 9704 RVA: 0x000DD5E9 File Offset: 0x000DB7E9
	private void OnItemUpdated(InventoryItem obj)
	{
		this.UpdateChestQty();
	}

	// Token: 0x060025E9 RID: 9705 RVA: 0x000DD5F1 File Offset: 0x000DB7F1
	private void OnDailyRewardUpdated(int day, DateTime date, int itemID)
	{
		this.EndDate = Session.MyPlayerData.RewardDate;
	}

	// Token: 0x060025EA RID: 9706 RVA: 0x000DD604 File Offset: 0x000DB804
	public static void LoadShop(int shopID = 114)
	{
		if (Entities.Instance.me.serverState == Entity.State.InCombat)
		{
			Notification.ShowText("Cannot access this feature during combat", 3f);
			return;
		}
		if (Entities.Instance.me.serverState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot access this feature while dead", 3f);
			return;
		}
		if (Entities.Instance.me.serverState == Entity.State.Interacting)
		{
			Notification.ShowText("Cannot access this feature while interacting", 3f);
			return;
		}
		if (UIPreviewLoot.instance == null)
		{
			UIPreviewLoot.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/LootChestScreen"), UIManager.Instance.transform).GetComponent<UIPreviewLoot>();
			UIPreviewLoot.instance.Init();
		}
		Entities.Instance.me.entitycontroller.CancelAction();
		UIPreviewLoot.instance.Load(shopID);
	}

	// Token: 0x060025EB RID: 9707 RVA: 0x000DD6D0 File Offset: 0x000DB8D0
	private void Load(int shopID)
	{
		this.ShopId = shopID;
		this.camMain = Camera.main;
		this.camMain.enabled = false;
		Game.Instance.DisableControls();
		UIGame.Instance.gameObject.SetActive(false);
		this.detailsContainer = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIInventoryItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		AudioManager.PlaySfx("sfx_engine_equip");
		this.RewardGlowParticles = UnityEngine.Object.Instantiate<GameObject>(SpellFXContainer.mInstance.LoadAsset("ChestOpen"), this.OpenChestUI.transform);
		this.RewardGlowParticles.transform.localPosition = new Vector3(0f, 0f, 2000f);
		this.RewardGlowParticles.SetLayerRecursively(LayerMask.NameToLayer("NGUI"));
		this.ParticleSystemsArray = this.RewardGlowParticles.GetComponentsInChildren<ParticleSystem>();
		this.RewardGlowParticles.SetActive(false);
		this.EndDate = Session.MyPlayerData.RewardDate;
		base.InvokeRepeating("CheckDailyTimer", 0f, 1f);
		this.lblGold.transform.parent.gameObject.SetActive(false);
		int num = (from x in Session.MyPlayerData.items
		where x.ID == 1742
		select x).Sum((InventoryItem x) => x.Qty);
		this.LabelTokenQty.text = num.ToString();
		this.LabelTokenQty.parent.GetComponent<UIItemTooltip>().SetItem(Items.Get(1742));
		this.OpenChestUI.SetActive(false);
		this.Menu.SetActive(false);
		this.ShopMenu.SetActive(false);
		this.UIChestButtonPrefab.SetActive(false);
		this.PreviewIconGO.SetActive(false);
		this.Duplicate.SetActive(false);
		Transform transform = Entities.Instance.me.wrapper.transform;
		this.rootGo3D = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("LootBox"), transform.position, transform.rotation);
		this.zoomCamera = this.rootGo3D.transform.Find("ZoomCamera").gameObject;
		this.zoomCamera.GetComponent<Camera>().farClipPlane = Game.Instance.CurrentCell.CameraFarPlane;
		this.playerGO = new GameObject("PlayerLoot");
		this.playerGO.layer = Layers.CUTSCENE;
		this.playerGO.transform.SetParent(this.rootGo3D.transform, false);
		this.assetController = this.playerGO.AddComponent<PlayerAssetController>();
		EntityAsset entityAsset = new EntityAsset(Entities.Instance.me.baseAsset);
		entityAsset.WeaponRequired = EquipItemSlot.None;
		entityAsset.DualWield = false;
		entityAsset.equips.Remove(EquipItemSlot.Weapon);
		this.assetController.Init(entityAsset, null);
		this.zoomCamera.transform.SetPositionAndRotation(this.camMain.transform.position, this.camMain.transform.rotation);
		iTween.MoveTo(this.zoomCamera, this.rootGo3D.transform.Find("LookAtShop").position, 1f);
		iTween.RotateTo(this.zoomCamera, this.rootGo3D.transform.Find("LookAtShop").rotation.eulerAngles, 1f);
		base.StartCoroutine(this.LoadCharacter());
	}

	// Token: 0x060025EC RID: 9708 RVA: 0x000DDA7E File Offset: 0x000DBC7E
	public static void OpenChest(int itemID)
	{
		if (UIPreviewLoot.instance != null)
		{
			UIPreviewLoot.instance.OpenChestByID(itemID);
		}
	}

	// Token: 0x060025ED RID: 9709 RVA: 0x000DDA98 File Offset: 0x000DBC98
	private void CheckDailyTimer()
	{
		if (Session.MyPlayerData.RewardDate < GameTime.ServerTime)
		{
			this.DailyButtonGlow.SetActive(true);
		}
		else
		{
			this.DailyButtonGlow.SetActive(false);
		}
		TimeSpan timeSpan = this.EndDate - GameTime.ServerTime;
		if (timeSpan.TotalSeconds <= 0.0)
		{
			this.DailyButtonTimer.text = "ready!";
			base.CancelInvoke("Tick");
			return;
		}
		this.DailyButtonTimer.text = string.Concat(new string[]
		{
			"[FFC800]",
			timeSpan.Hours.ToString(),
			"h ",
			timeSpan.Minutes.ToString(),
			"m ",
			timeSpan.Seconds.ToString(),
			"s[-]"
		});
	}

	// Token: 0x060025EE RID: 9710 RVA: 0x000DDB80 File Offset: 0x000DBD80
	public void refreshLootDetails()
	{
		foreach (UIInventoryItem uiinventoryItem in this.itemGOs)
		{
			this.itemGOpool.Release(uiinventoryItem.gameObject);
			uiinventoryItem.Clicked -= this.OnLootItemClicked;
		}
		this.itemGOs.Clear();
		this.detailsContainer.parent.GetComponent<UIScrollView>().ResetPosition();
		foreach (Item item in this.localLootItems)
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.detailsContainer, false);
			gameObject.SetActive(true);
			UIInventoryItem component = gameObject.GetComponent<UIInventoryItem>();
			component.Init(item);
			component.Clicked += this.OnLootItemClicked;
			this.itemGOs.Add(component);
		}
		this.lootDetailsUITable.Reposition();
	}

	// Token: 0x060025EF RID: 9711 RVA: 0x000DDCA8 File Offset: 0x000DBEA8
	private void OnLootItemClicked(UIItem si)
	{
		if (this.selectedItem != null)
		{
			if (this.selectedItem == si)
			{
				if (!this.UIItemDetail.Visible)
				{
					this.UIItemDetail.LoadInventoryItem(this.selectedItem.Item);
				}
				else if (si.Item.HasPreview)
				{
					UIPreview.Show(this.selectedItem.Item);
				}
				this.selectedItem.Background.spriteName = "aq3dui-menuslot-selected";
				return;
			}
			this.selectedItem.Selected = false;
		}
		this.selectedItem = si;
		this.selectedItem.Selected = true;
		this.UIItemDetail.LoadInventoryItem(this.selectedItem.Item);
	}

	// Token: 0x060025F0 RID: 9712 RVA: 0x000DDD5E File Offset: 0x000DBF5E
	private IEnumerator LoadCharacter()
	{
		yield return this.assetController.LoadAsset(false);
		this.playerAnimator = this.playerGO.GetComponentInChildren<Animator>();
		Game.Instance.SendShopLoadRequest(this.ShopId, ShopType.Shop);
		yield break;
	}

	// Token: 0x060025F1 RID: 9713 RVA: 0x000DDD6D File Offset: 0x000DBF6D
	private void ShopDataLoaded(Shop shop, string txt)
	{
		if (this.ShopId == shop.ID && shop.Type == ShopType.Shop)
		{
			this.LoadShop(shop);
		}
	}

	// Token: 0x060025F2 RID: 9714 RVA: 0x000DDD8C File Offset: 0x000DBF8C
	private void LoadShop(Shop shop)
	{
		this.ChestListGO.SetActive(true);
		this.ChestDetailGO.SetActive(false);
		this.shop = shop;
		this.ShopTitle.text = shop.Name;
		List<Item> shopChestTypes = (from p in shop.Items
		where p.IsVisibleInStore()
		select p).Cast<Item>().ToList<Item>();
		shopChestTypes = shopChestTypes.Concat((from p in Session.MyPlayerData.items
		where p.Type == ItemType.Chest && !shopChestTypes.Any((Item s) => s.ID == p.ID)
		select p).Cast<Item>()).ToList<Item>();
		for (int i = 0; i < shopChestTypes.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.UIChestButtonPrefab, this.ChestListTable.transform);
			gameObject.SetActive(true);
			ChestButton component = gameObject.GetComponent<ChestButton>();
			component.Init(shopChestTypes[i]);
			this.UIChestButtons.Add(component);
		}
		this.UpdateChestQty();
		this.ChestListTable.Reposition();
		this.ShopMenu.SetActive(true);
		this.Loader.SetActive(false);
	}

	// Token: 0x060025F3 RID: 9715 RVA: 0x000DDEC0 File Offset: 0x000DC0C0
	private void UpdateChestQty()
	{
		int num = (from x in Session.MyPlayerData.items
		where x.ID == 1742
		select x).Sum((InventoryItem x) => x.Qty);
		this.LabelTokenQty.text = num.ToString();
		Dictionary<int, int> dictionary = (from p in Session.MyPlayerData.items
		where p.Type == ItemType.Chest
		select p).GroupBy((InventoryItem p) => p.ID, (int key, IEnumerable<InventoryItem> g) => new
		{
			ID = key,
			Qty = g.Sum((InventoryItem p) => p.Qty)
		}).ToDictionary(p => p.ID, p => p.Qty);
		foreach (ChestButton chestButton in this.UIChestButtons)
		{
			chestButton.SetQty(dictionary.ContainsKey(chestButton.ItemChest.ID) ? dictionary[chestButton.ItemChest.ID] : 0);
		}
		if (this.CurrentSelection != null)
		{
			this.ChestTitle.text = string.Concat(new string[]
			{
				"[",
				this.GetChestColor(this.CurrentSelection.ItemChest),
				"]",
				this.CurrentSelection.ItemChest.Name.ToUpper(),
				" x ",
				this.CurrentSelection.Qty.ToString(),
				"[-]"
			});
			this.OpenButtonNGUI.isEnabled = (this.CurrentSelection.Qty > 0);
		}
	}

	// Token: 0x060025F4 RID: 9716 RVA: 0x000DE0F4 File Offset: 0x000DC2F4
	public void Buy()
	{
		ConfirmationSlider.ConfirmBuy(this.CurrentSelection.ItemChest as ShopItem, ConfirmationSlider.ActionType.Buy, new Action<bool, int>(this.ConfirmationCallbackStackBuy), "");
	}

	// Token: 0x060025F5 RID: 9717 RVA: 0x000DE11D File Offset: 0x000DC31D
	private void ConfirmationCallbackStackBuy(bool confirm, int qty)
	{
		if (confirm)
		{
			Game.Instance.SendBuyRequest(this.ShopId, (this.CurrentSelection.ItemChest as ShopItem).ShopItemID, qty, ShopType.Shop);
		}
	}

	// Token: 0x060025F6 RID: 9718 RVA: 0x000DE149 File Offset: 0x000DC349
	public void OpenDailyRewardsScreen()
	{
		UIDailyRewards.Load(this);
	}

	// Token: 0x060025F7 RID: 9719 RVA: 0x000DE154 File Offset: 0x000DC354
	public void SelectChest(ChestButton curitem)
	{
		if (this.CurrentSelection == curitem)
		{
			return;
		}
		if (this.CurrentSelection != null)
		{
			this.CurrentSelection.Selected(false);
		}
		if (curitem == null)
		{
			this.playerAnimator.Play("NoAction");
			this.CurrentChest.gameObject.SetActive(false);
			this.Menu.SetActive(false);
			return;
		}
		this.CurrentSelection = curitem;
		this.CurrentSelection.Selected(true);
		this.Menu.SetActive(true);
		this.ChestTitle.text = string.Concat(new string[]
		{
			"[",
			this.GetChestColor(curitem.ItemChest),
			"]",
			curitem.ItemChest.Name.ToUpper(),
			" x ",
			curitem.Qty.ToString(),
			"[-]"
		});
		this.ChestCost.text = curitem.ItemChest.Cost.ToString();
		this.ChestCost.BroadcastMessage("UpdateAnchors", SendMessageOptions.DontRequireReceiver);
		this.OpenButtonNGUI.isEnabled = (this.CurrentSelection.Qty > 0);
		ShopItem shopItem = (from p in this.shop.Items
		where p.ID == curitem.ItemChest.ID
		select p).FirstOrDefault<ShopItem>();
		this.BuyButtonNGUI.gameObject.SetActive(shopItem != null && !shopItem.IsNotBuyable && Session.Account.strCountryCode != "BE");
		this.BuyButtonNGUI.transform.parent.GetComponent<UITable>().Reposition();
		this.LoadCurrentChest();
	}

	// Token: 0x060025F8 RID: 9720 RVA: 0x000DE330 File Offset: 0x000DC530
	private string GetChestColor(Item chest)
	{
		switch (chest.Rarity)
		{
		case RarityType.Common:
			return "FFFFFF";
		case RarityType.Rare:
			return "1F87C6";
		case RarityType.Epic:
			return "8239D4";
		}
		return chest.RarityColor;
	}

	// Token: 0x060025F9 RID: 9721 RVA: 0x000DE376 File Offset: 0x000DC576
	private void LoadCurrentChest()
	{
		if (this.CurrentSelection != null)
		{
			this.LoadChest(this.CurrentSelection.ItemChest);
			base.StartCoroutine(this.PlayChestEnter(this.CurrentSelection.ItemChest.Rarity));
		}
	}

	// Token: 0x060025FA RID: 9722 RVA: 0x000DE3B4 File Offset: 0x000DC5B4
	private void LoadChest(Item item)
	{
		if (this.CurrentChest != null)
		{
			this.CurrentChest.gameObject.SetActive(false);
			this.CurrentChest = null;
		}
		if (!this.Chests.ContainsKey(item.Rarity))
		{
			GameObject original;
			switch (item.Rarity)
			{
			case RarityType.Junk:
				original = this.ChestPrefabJunk;
				break;
			case RarityType.Common:
				original = this.ChestPrefabCommon;
				break;
			case RarityType.Uncommon:
				original = this.ChestPrefabUncommon;
				break;
			case RarityType.Rare:
				original = this.ChestPrefabRare;
				break;
			case RarityType.Epic:
				original = this.ChestPrefabEpic;
				break;
			case RarityType.Legendary:
				original = this.ChestPrefabLegendary;
				break;
			default:
				original = this.ChestPrefabCommon;
				break;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
			gameObject.transform.SetParent(this.rootGo3D.transform, false);
			Chest component = gameObject.GetComponent<Chest>();
			component.Init();
			this.Chests[item.Rarity] = component;
		}
		this.CurrentChest = this.Chests[item.Rarity];
		this.CurrentChest.gameObject.SetActive(true);
	}

	// Token: 0x060025FB RID: 9723 RVA: 0x000DE4C4 File Offset: 0x000DC6C4
	public void OnPreviewClick(Item item)
	{
		UIPreview.Show(item);
	}

	// Token: 0x060025FC RID: 9724 RVA: 0x000DE4CC File Offset: 0x000DC6CC
	public void OpenChest()
	{
		this.OpenChestByID(this.CurrentSelection.ItemChest.ID);
	}

	// Token: 0x060025FD RID: 9725 RVA: 0x000DE4E4 File Offset: 0x000DC6E4
	private void OpenChestByID(int itemID)
	{
		Item item = Items.Get(itemID);
		this.CurrentChestItem = item;
		this.LoadChest(item);
		this.PlayChestOpenLoop();
		Game.Instance.aec.sendRequest(new RequestOpenLootBox(itemID));
		this.OpenChestUI.SetActive(true);
		this.NextItemButton.SetActive(false);
		this.TopText.SetActive(false);
		this.Menu.SetActive(false);
		this.ShopMenu.SetActive(false);
		this.zoomCamera.transform.SetPositionAndRotation(this.rootGo3D.transform.Find("LookAtOpen").position, this.rootGo3D.transform.Find("LookAtOpen").rotation);
	}

	// Token: 0x060025FE RID: 9726 RVA: 0x000DE5A1 File Offset: 0x000DC7A1
	public void ShowCurrentChestDetail()
	{
		if (this.CurrentSelection == null)
		{
			return;
		}
		this.ShowChestDetail(this.CurrentSelection);
	}

	// Token: 0x060025FF RID: 9727 RVA: 0x000DE5BE File Offset: 0x000DC7BE
	public void ShowChestDetail(ChestButton curitem)
	{
		this.SelectChest(curitem);
		base.StartCoroutine(this.WaitForLootInfo(curitem.ItemChest.ID));
	}

	// Token: 0x06002600 RID: 9728 RVA: 0x000DE5DF File Offset: 0x000DC7DF
	public IEnumerator WaitForLootInfo(int itemID)
	{
		WWWForm form = new WWWForm();
		form.AddField("IDs", itemID.ToString());
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/getlootboxdata", form))
		{
			string errorTitle = "Failed to load Loot Info!";
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					ApiResponseLootBoxData apiResponseLootBoxData = JsonConvert.DeserializeObject<ApiResponseLootBoxData>(www.downloadHandler.text);
					if (!apiResponseLootBoxData.items.ContainsKey(itemID))
					{
						MessageBox.Show("Error", "LootBox data could not be loaded.", null);
					}
					else
					{
						this.LoadLoot(apiResponseLootBoxData.Name, apiResponseLootBoxData.Rarity, apiResponseLootBoxData.Info, apiResponseLootBoxData.items[itemID]);
					}
				}
				catch (Exception ex)
				{
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					friendlyMsg = "Unable to process response from the server.";
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, form, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002601 RID: 9729 RVA: 0x000DE5F8 File Offset: 0x000DC7F8
	public void LoadLoot(string name, int rarity, string info, List<Item> LootItems)
	{
		this.ShopTitle.text = "Chest Detail";
		this.lblLootboxTitle.text = string.Concat(new string[]
		{
			"[",
			Item.GetRarityColor((RarityType)rarity, false),
			"]",
			name,
			"[-]"
		});
		this.LabelLootboxDesc.text = info;
		this.localLootItems = (from p in LootItems
		orderby p.Rarity descending, p.MaxStack > 1, p.Type == ItemType.ClassToken || p.Type == ItemType.Token
		select p).ToList<Item>();
		this.UIItemDetail.Visible = false;
		this.ChestListGO.SetActive(false);
		this.ChestDetailGO.SetActive(true);
		this.refreshLootDetails();
	}

	// Token: 0x06002602 RID: 9730 RVA: 0x000DE700 File Offset: 0x000DC900
	public void LootShowcaseError(Exception ex = null, string message = null)
	{
		if (message != null)
		{
			Debug.LogError(ex);
		}
		if (ex != null)
		{
			Debug.LogException(ex);
		}
		base.StopCoroutine("ShowNextItem");
		this.ExitChestUI();
		MessageBox.Show("Showcase Failed", "The chest showcase failed. All item rewards have been automatically added to your inventory.", null);
		ErrorReporting.Instance.ReportError("Lootbox_showcase_error", "Lootbox showcase error", ex.Message, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
	}

	// Token: 0x06002603 RID: 9731 RVA: 0x000DE764 File Offset: 0x000DC964
	public void OnReceivedLoot(List<LootBoxRewardItem> newLootItems, int DC)
	{
		newLootItems.Reverse();
		this.lootItems = newLootItems;
		this.CurrentItemIndex = 0;
		this.DCDisplayed = false;
		this.DCAmount = DC;
		base.StartCoroutine("ShowNextItem");
	}

	// Token: 0x06002604 RID: 9732 RVA: 0x000DE794 File Offset: 0x000DC994
	public void OnNextItemClick()
	{
		base.StartCoroutine(this.OnNextItemCoroutine());
	}

	// Token: 0x06002605 RID: 9733 RVA: 0x000DE7A3 File Offset: 0x000DC9A3
	public IEnumerator OnNextItemCoroutine()
	{
		this.StopParticles();
		this.OpenChestUI.GetComponent<Animation>().Play("OpenChestUIExit");
		yield return new WaitForSeconds(0.5f);
		base.StopCoroutine("ShowNextItem");
		base.StartCoroutine("ShowNextItem");
		yield break;
	}

	// Token: 0x06002606 RID: 9734 RVA: 0x000DE7B4 File Offset: 0x000DC9B4
	public void ExitChestUI()
	{
		this.playerAnimator.Play("NoAction");
		this.CurrentChest.gameObject.SetActive(false);
		this.RewardGlowParticles.SetActive(false);
		this.CurrentItemIndex = 0;
		this.OpenChestUI.SetActive(false);
		this.Menu.SetActive(this.CurrentSelection != null);
		this.ShopMenu.SetActive(true);
		this.zoomCamera.transform.SetPositionAndRotation(this.rootGo3D.transform.Find("LookAtShop").position, this.rootGo3D.transform.Find("LookAtShop").rotation);
	}

	// Token: 0x06002607 RID: 9735 RVA: 0x000DE868 File Offset: 0x000DCA68
	public IEnumerator ShowNextItem()
	{
		try
		{
			this.OpenChestUI.GetComponent<Animation>()["OpenChestUIExit"].normalizedTime = 0f;
			this.OpenChestUI.GetComponent<Animation>().Sample();
			this.OpenChestUI.GetComponent<Animation>().Stop();
			this.NextItemButton.SetActive(true);
			UnityEngine.Object.Destroy(this.previewItem);
			this.PreviewIconGO.SetActive(false);
			this.PreviewWindowGO.SetActive(false);
			this.Duplicate.SetActive(false);
			this.DCPreview.gameObject.SetActive(false);
		}
		catch (Exception ex)
		{
			this.LootShowcaseError(ex, null);
		}
		if (this.DCAmount > 0 && !this.DCDisplayed)
		{
			yield return this.ShowDCReward();
			this.DCDisplayed = true;
		}
		else if (this.lootItems != null && this.CurrentItemIndex < this.lootItems.Count)
		{
			yield return this.ShowBundleRewardItem(this.lootItems[this.CurrentItemIndex], this.CurrentItemIndex);
		}
		else
		{
			this.ExitChestUI();
		}
		yield break;
	}

	// Token: 0x06002608 RID: 9736 RVA: 0x000DE877 File Offset: 0x000DCA77
	private IEnumerator ShowDCReward()
	{
		try
		{
			this.LabelItemCount.text = "1/" + (this.lootItems.Count + 1).ToString();
		}
		catch (Exception ex)
		{
			this.LootShowcaseError(ex, null);
		}
		this.PlayChestOpenLoop();
		yield return new WaitForSeconds(0.3f);
		this.PlayChestOpen(RarityType.Rare);
		yield return new WaitForSeconds(0.15f);
		try
		{
			this.ItemName.text = "[4D87DB]Dragon Crystals[-]";
			this.ItemIcon.spriteName = "DragonGem";
			this.ItemIconFg.spriteName = "";
			this.DCPreview.gameObject.SetActive(true);
			this.DCAmountLabel.text = "+" + this.DCAmount.ToString();
			this.DCAmountLabel.BroadcastMessage("UpdateAnchors", SendMessageOptions.DontRequireReceiver);
			iTween.ScaleFrom(this.GoDCPile, new Vector3(0f, 0f, 0f), 1f);
			this.PlayParticles(RarityType.Rare);
			this.TopText.SetActive(true);
		}
		catch (Exception ex2)
		{
			this.LootShowcaseError(ex2, null);
		}
		yield return new WaitForSeconds(0.5f);
		yield break;
	}

	// Token: 0x06002609 RID: 9737 RVA: 0x000DE886 File Offset: 0x000DCA86
	private IEnumerator ShowBundleRewardItem(LootBoxRewardItem CurrentItem, int itemIndex)
	{
		this.CurrentItemIndex++;
		if (CurrentItem == null)
		{
			this.LootShowcaseError(null, "CurrentItem is null");
		}
		try
		{
			this.ItemName.text = "[" + CurrentItem.RarityColor + "]" + CurrentItem.Name;
			if (CurrentItem.Qty > 1)
			{
				UILabel itemName = this.ItemName;
				itemName.text = itemName.text + " x " + CurrentItem.Qty.ToString();
			}
			UILabel itemName2 = this.ItemName;
			itemName2.text += "[-]";
			this.LabelItemCount.text = ((this.DCAmount > 0) ? ((this.CurrentItemIndex + 1).ToString() + "/" + (this.lootItems.Count + 1).ToString()) : (this.CurrentItemIndex.ToString() + "/" + this.lootItems.Count.ToString()));
			this.ItemIcon.spriteName = CurrentItem.Icon;
			this.ItemIconFg.gameObject.SetActive(!string.IsNullOrEmpty(CurrentItem.IconFg));
			this.ItemIconFg.spriteName = CurrentItem.IconFg;
			this.TopText.SetActive(true);
		}
		catch (Exception ex)
		{
			this.LootShowcaseError(ex, null);
		}
		this.PlayChestOpenLoop();
		if (CurrentItem.HasPreview)
		{
			try
			{
				this.PreviewWindowGO.SetActive(true);
			}
			catch (Exception ex2)
			{
				this.LootShowcaseError(ex2, null);
			}
			EntityAsset entityAsset = null;
			if (CurrentItem.TravelParams != null)
			{
				Entities entities = Entities.Instance;
				bool flag;
				if (entities == null)
				{
					flag = (null != null);
				}
				else
				{
					Player me = entities.me;
					if (me == null)
					{
						flag = (null != null);
					}
					else
					{
						EntityAsset baseAsset = me.baseAsset;
						flag = (((baseAsset != null) ? baseAsset.gender : null) != null);
					}
				}
				if ((flag ?? null) == null)
				{
					this.LootShowcaseError(null, "Entities.Instance.me error");
				}
				if (CurrentItem.TravelParams == null)
				{
					this.LootShowcaseError(null, "Travel Params are null");
				}
				int npcid = (Entities.Instance.me.baseAsset.gender == "M") ? CurrentItem.TravelParams.mNpcID : CurrentItem.TravelParams.fNpcID;
				using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetAllNPCAssetData?idtosplit=" + npcid.ToString()))
				{
					string errorTitle = "Failed to Load Travel Form";
					string friendlyMsg = "Unable to communicate with the server.";
					string customContext = "npcid: " + npcid.ToString();
					yield return www.SendWebRequest();
					customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
					if (www.isHttpError)
					{
						ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
						this.LootShowcaseError(null, null);
						yield break;
					}
					if (www.isNetworkError)
					{
						ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
						this.LootShowcaseError(null, null);
						yield break;
					}
					if (www.error != null)
					{
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
						this.LootShowcaseError(null, null);
						yield break;
					}
					try
					{
						entityAsset = JsonConvert.DeserializeObject<Dictionary<int, EntityAsset>>(www.downloadHandler.text)[npcid];
					}
					catch (Exception ex3)
					{
						customContext = "Invalid NPC Data: " + customContext;
						friendlyMsg = "Unable to process response from the server.";
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex3.Message, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
						this.LootShowcaseError(ex3, "Unable to process response from the server.");
						yield break;
					}
					errorTitle = null;
					friendlyMsg = null;
					customContext = null;
				}
				UnityWebRequest www = null;
			}
			else
			{
				if (CurrentItem.Type == ItemType.Pet)
				{
					try
					{
						entityAsset = new EntityAsset
						{
							prefab = CurrentItem.AssetName,
							bundle = CurrentItem.bundle,
							gender = "N"
						};
						goto IL_591;
					}
					catch (Exception ex4)
					{
						this.LootShowcaseError(ex4, null);
						goto IL_591;
					}
				}
				try
				{
					entityAsset = new EntityAsset(Entities.Instance.me.baseAsset);
					entityAsset.equips[CurrentItem.EquipSlot] = CurrentItem;
					if (CurrentItem.IsWeapon)
					{
						entityAsset.WeaponRequired = CurrentItem.EquipSlot;
						entityAsset.DualWield = false;
					}
				}
				catch (Exception ex5)
				{
					this.LootShowcaseError(ex5, null);
				}
			}
			IL_591:
			AssetController previewAssetController = null;
			try
			{
				this.previewItem = new GameObject();
				this.previewItem.layer = LayerMask.NameToLayer("NGUI");
				this.previewItem.transform.SetParent(this.PreviewParentGO.transform, false);
				previewAssetController = ((entityAsset.gender == "N") ? this.previewItem.AddComponent<NPCAssetController>() : this.previewItem.AddComponent<PlayerAssetController>());
				previewAssetController.showorb = false;
				previewAssetController.Init(entityAsset, null);
			}
			catch (Exception ex6)
			{
				this.LootShowcaseError(ex6, null);
			}
			yield return previewAssetController.LoadAsset(false);
			Renderer[] renderers = null;
			try
			{
				if (!string.IsNullOrEmpty(previewAssetController.Error))
				{
					MessageBox.Show("Load Failed", "Item preview could not be loaded. All item rewards have been automatically added to your inventory.", delegate()
					{
						this.OnNextItemClick();
					});
					yield break;
				}
				renderers = this.previewItem.GetComponentsInChildren<Renderer>();
				foreach (Renderer renderer in renderers)
				{
					int num = renderer.sharedMaterials.Length;
					for (int j = 0; j < num; j++)
					{
						RendererPropertyBlock.SetFloat(renderer, j, UIPreviewLoot.ProbeId, 0f);
					}
				}
				this.previewItem.gameObject.SetActive(false);
			}
			catch (Exception ex7)
			{
				this.LootShowcaseError(ex7, null);
			}
			this.PlayChestOpen(CurrentItem.Rarity);
			yield return new WaitForSeconds(0.15f);
			try
			{
				this.previewItem.gameObject.SetActive(true);
				this.PreviewParentGO.transform.parent.localScale = Vector3.one * 180f;
				this.PreviewParentGO.transform.parent.localPosition = new Vector3(0f, -180f, -120f);
				this.PreviewParentGO.transform.localPosition = Vector3.zero;
				this.PreviewParentGO.transform.localRotation = Quaternion.identity;
			}
			catch (Exception ex8)
			{
				this.LootShowcaseError(ex8, null);
			}
			if (CurrentItem.TravelParams != null || CurrentItem.Type == ItemType.Pet)
			{
				try
				{
					SkinnedMeshRenderer[] componentsInChildren = this.previewItem.GetComponentsInChildren<SkinnedMeshRenderer>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].updateWhenOffscreen = true;
					}
				}
				catch (Exception ex9)
				{
					this.LootShowcaseError(ex9, null);
				}
				yield return new WaitForEndOfFrame();
				try
				{
					Bounds bounds = default(Bounds);
					foreach (Renderer renderer2 in renderers)
					{
						if (renderer2 != null)
						{
							bounds.Encapsulate(renderer2.bounds);
						}
					}
					float d = 1f;
					Transform transform = this.PreviewParentGO.transform.FindChildRecursive("Root");
					if (transform != null)
					{
						d = 1f;
						transform.localScale = Vector3.one;
					}
					this.PreviewParentGO.transform.parent.localScale = Vector3.one * 180f / d;
					this.PreviewParentGO.transform.parent.localScale /= bounds.size.z / 5f;
					this.PreviewParentGO.transform.parent.localPosition = Vector3.zero;
					Vector3 vector = bounds.size;
					vector = Vector3.Normalize(vector);
					if (vector.z < 0.9f)
					{
						vector = new Vector3(vector.x, vector.y, vector.z * 2f);
					}
					this.PreviewParentGO.transform.localPosition = new Vector3(this.PreviewParentGO.transform.localPosition.x, -vector.z, this.PreviewParentGO.transform.localPosition.z);
					this.PreviewParentGO.transform.localPosition += Vector3.forward;
					this.PreviewParentGO.transform.GetChild(0).GetChild(0).localPosition = Vector3.zero;
					goto IL_B35;
				}
				catch (Exception ex10)
				{
					this.LootShowcaseError(ex10, null);
					goto IL_B35;
				}
			}
			try
			{
				switch (CurrentItem.EquipSlot)
				{
				case EquipItemSlot.Belt:
					previewAssetController.GetComponentInChildren<Animator>().Play("CheckBelt");
					goto IL_B21;
				case EquipItemSlot.Gloves:
					previewAssetController.GetComponentInChildren<Animator>().Play("Check2Hands");
					goto IL_B21;
				case EquipItemSlot.Boots:
					previewAssetController.GetComponentInChildren<Animator>().Play("CheckBoots");
					goto IL_B21;
				case EquipItemSlot.Shoulders:
					previewAssetController.GetComponentInChildren<Animator>().Play("CheckShoulders");
					goto IL_B21;
				case EquipItemSlot.Back:
					previewAssetController.GetComponentInChildren<Animator>().Play("CheckCape");
					goto IL_B21;
				case EquipItemSlot.Helm:
					previewAssetController.GetComponentInChildren<Animator>().Play("CheckHelm");
					goto IL_B21;
				case EquipItemSlot.Weapon:
				case EquipItemSlot.Pistol:
				case EquipItemSlot.Bow:
					previewAssetController.GetComponentInChildren<Animator>().Play("CheckSword");
					goto IL_B21;
				}
				previewAssetController.GetComponentInChildren<Animator>().Play("Victory");
				IL_B21:;
			}
			catch (Exception ex11)
			{
				this.LootShowcaseError(ex11, null);
				yield break;
			}
			IL_B35:
			try
			{
				iTween.MoveFrom(this.previewItem.gameObject, iTween.Hash(new object[]
				{
					"position",
					new Vector3(0f, 1f, 0f),
					"islocal",
					true,
					"time",
					1
				}));
				iTween.ScaleFrom(this.previewItem.gameObject, new Vector3(0f, 0f, 0f), 1f);
			}
			catch (Exception ex12)
			{
				this.LootShowcaseError(ex12, null);
			}
			previewAssetController = null;
			renderers = null;
		}
		else
		{
			yield return new WaitForSeconds(0.3f);
			this.PlayChestOpen(CurrentItem.Rarity);
			yield return new WaitForSeconds(0.15f);
			this.QtyItemIcon.spriteName = (this.PreviewIcon.spriteName = CurrentItem.Icon);
			this.QtyItemIconFg.gameObject.SetActive(!string.IsNullOrEmpty(CurrentItem.IconFg));
			this.PreviewIconFg.gameObject.SetActive(!string.IsNullOrEmpty(CurrentItem.IconFg));
			this.QtyItemIconFg.spriteName = (this.PreviewIconFg.spriteName = CurrentItem.IconFg);
			this.ItemQtyLabel.text = "+" + CurrentItem.Qty.ToString();
			this.ItemQtyLabel.parent.gameObject.SetActive(CurrentItem.MaxStack > 1);
			this.PreviewIconGO.SetActive(true);
			iTween.ScaleFrom(this.PreviewIcon.gameObject, Vector3.zero, 1f);
		}
		this.RewardGlowParticles.SetActive(true);
		this.PlayParticles(CurrentItem.Rarity);
		yield return new WaitForSeconds(0.5f);
		if (CurrentItem.IsDupe)
		{
			this.Duplicate.SetActive(true);
			this.ChestTokenSprite.spriteName = Items.Get(1742).Icon;
			this.DuplicateQtyLabel.text = "+" + Item.GetLootBoxItemTokenSellPrice(CurrentItem.Rarity).ToString();
		}
		else
		{
			this.Duplicate.SetActive(false);
		}
		yield break;
		yield break;
	}

	// Token: 0x0600260A RID: 9738 RVA: 0x000DE89C File Offset: 0x000DCA9C
	public void OpenShop()
	{
		UIMiniShop.LoadShop(this.ShopId, ShopType.LootBoxItemShop, 1742);
	}

	// Token: 0x0600260B RID: 9739 RVA: 0x000DE8AF File Offset: 0x000DCAAF
	public void CloseWindow()
	{
		this.Close();
	}

	// Token: 0x0600260C RID: 9740 RVA: 0x000DE8B8 File Offset: 0x000DCAB8
	public override void OnBackClick(GameObject go)
	{
		if (this.ChestDetailGO.activeSelf)
		{
			this.ShopTitle.text = this.shop.Name;
			this.ChestListGO.SetActive(true);
			this.ChestDetailGO.SetActive(false);
			this.detailsContainer.parent.GetComponent<UIScrollView>().ResetPosition();
			return;
		}
		base.OnBackClick(go);
	}

	// Token: 0x0600260D RID: 9741 RVA: 0x000DE91D File Offset: 0x000DCB1D
	protected override void Destroy()
	{
		UnityEngine.Object.Destroy(this.rootGo3D);
		this.camMain.enabled = true;
		Game.Instance.EnableControls();
		UIGame.Instance.gameObject.SetActive(true);
		base.Destroy();
	}

	// Token: 0x0600260E RID: 9742 RVA: 0x000DE956 File Offset: 0x000DCB56
	private IEnumerator PlayChestEnter(RarityType rarity)
	{
		this.playerAnimator.CrossFade("ChestEnter", 0.2f, -1, 0f);
		this.CurrentChest.Animator.Play("ChestEnter", -1, 0f);
		yield return new WaitForSeconds(0.3f);
		switch (rarity)
		{
		case RarityType.Uncommon:
		case RarityType.Rare:
			AudioManager.PlaySfx("Chest_Catch_Medium");
			goto IL_C9;
		case RarityType.Epic:
			AudioManager.PlaySfx("Chest_Catch_Heavy");
			goto IL_C9;
		case RarityType.Legendary:
			AudioManager.PlaySfx("Chest_Catch_Frostval");
			goto IL_C9;
		}
		AudioManager.PlaySfx("Chest_Catch_Small");
		IL_C9:
		yield break;
	}

	// Token: 0x0600260F RID: 9743 RVA: 0x000DE96C File Offset: 0x000DCB6C
	private void PlayChestOpen(RarityType rarity)
	{
		try
		{
			AudioManager.Stop("Chest_Jiggle_Loop");
			switch (rarity)
			{
			case RarityType.Uncommon:
			case RarityType.Rare:
				AudioManager.PlaySfx("Chest_Open_Uncommon");
				goto IL_4C;
			case RarityType.Epic:
			case RarityType.Legendary:
				AudioManager.PlaySfx("Chest_Open_Rare");
				goto IL_4C;
			}
			AudioManager.PlaySfx("Chest_Open_Common");
			IL_4C:
			this.playerAnimator.Play("ChestOpen");
			this.CurrentChest.Animator.Play("ChestOpen");
		}
		catch (Exception ex)
		{
			this.LootShowcaseError(ex, null);
		}
	}

	// Token: 0x06002610 RID: 9744 RVA: 0x000DEA08 File Offset: 0x000DCC08
	private void PlayChestOpenLoop()
	{
		try
		{
			if (this.CurrentChestItem != null && this.CurrentChestItem.Rarity == RarityType.Legendary)
			{
				AudioManager.PlaySfx("Chest_Jiggle_Frostval_Loop");
			}
			else
			{
				AudioManager.PlaySfx("Chest_Jiggle_Loop");
			}
			this.playerAnimator.Play("ChestOpenLoop");
			this.CurrentChest.Animator.Play("ChestOpenLoop");
		}
		catch (Exception ex)
		{
			this.LootShowcaseError(ex, null);
		}
	}

	// Token: 0x06002611 RID: 9745 RVA: 0x000DEA84 File Offset: 0x000DCC84
	public void StopParticles()
	{
		ParticleSystem[] particleSystemsArray = this.ParticleSystemsArray;
		for (int i = 0; i < particleSystemsArray.Length; i++)
		{
			particleSystemsArray[i].Stop();
		}
	}

	// Token: 0x06002612 RID: 9746 RVA: 0x000DEAB0 File Offset: 0x000DCCB0
	public void ChangeParticleColor(ParticleSystem ps, Color colorA, Color colorB)
	{
		ParticleSystem.ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
		colorOverLifetime = ps.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient gradient = new Gradient();
		gradient = new Gradient();
		gradient.SetKeys(new GradientColorKey[]
		{
			new GradientColorKey(colorA, 0f),
			new GradientColorKey(colorB, 1f)
		}, new GradientAlphaKey[]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = gradient;
		ps.Play();
	}

	// Token: 0x06002613 RID: 9747 RVA: 0x000DEB54 File Offset: 0x000DCD54
	public void PlayParticles(RarityType rarity)
	{
		switch (rarity)
		{
		case RarityType.Junk:
		{
			ParticleSystem particleSystem = this.ParticleSystemsArray[4];
			particleSystem.main.startSize = 0.05f;
			this.ChangeParticleColor(particleSystem, UIPreviewLoot.White, Color.white);
			this.ChangeParticleColor(this.ParticleSystemsArray[5], Color.white, Color.white);
			return;
		}
		case RarityType.Common:
		{
			this.ParticleSystemsArray[1].Play();
			ParticleSystem particleSystem = this.ParticleSystemsArray[0];
			ParticleSystem.MainModule main = particleSystem.main;
			main.maxParticles = 33;
			main.startSize = 2f;
			this.ChangeParticleColor(particleSystem, UIPreviewLoot.White, Color.white);
			particleSystem = this.ParticleSystemsArray[4];
			particleSystem.main.startSize = 0.05f;
			this.ChangeParticleColor(particleSystem, Color.white, Color.white);
			this.ChangeParticleColor(this.ParticleSystemsArray[5], Color.white, Color.white);
			return;
		}
		case RarityType.Uncommon:
		{
			this.ParticleSystemsArray[1].Play();
			ParticleSystem particleSystem = this.ParticleSystemsArray[0];
			this.ChangeParticleColor(particleSystem, Color.white, UIPreviewLoot.Green);
			ParticleSystem.MainModule main = particleSystem.main;
			main.maxParticles = 33;
			main.startSize = 2f;
			particleSystem = this.ParticleSystemsArray[2];
			this.ChangeParticleColor(particleSystem, Color.white, UIPreviewLoot.Green);
			particleSystem = this.ParticleSystemsArray[4];
			this.ChangeParticleColor(particleSystem, Color.green, UIPreviewLoot.Green);
			particleSystem.main.startSize = 0.05f;
			this.ChangeParticleColor(this.ParticleSystemsArray[5], UIPreviewLoot.Green, Color.green);
			return;
		}
		case RarityType.Rare:
		{
			this.ParticleSystemsArray[1].Play();
			ParticleSystem particleSystem = this.ParticleSystemsArray[0];
			this.ChangeParticleColor(particleSystem, UIPreviewLoot.White, Color.blue);
			ParticleSystem.MainModule main = particleSystem.main;
			main.maxParticles = 44;
			main.startSize = 2.5f;
			particleSystem = this.ParticleSystemsArray[2];
			this.ChangeParticleColor(particleSystem, Color.blue, UIPreviewLoot.Blue);
			particleSystem = this.ParticleSystemsArray[4];
			this.ChangeParticleColor(particleSystem, Color.blue, UIPreviewLoot.Blue);
			particleSystem.main.startSize = 0.06f;
			this.ChangeParticleColor(this.ParticleSystemsArray[5], UIPreviewLoot.Blue, Color.blue);
			return;
		}
		case RarityType.Epic:
		{
			this.ParticleSystemsArray[1].Play();
			this.ParticleSystemsArray[3].Play();
			ParticleSystem particleSystem = this.ParticleSystemsArray[0];
			this.ChangeParticleColor(particleSystem, UIPreviewLoot.White, UIPreviewLoot.Purple);
			ParticleSystem.MainModule main = particleSystem.main;
			main.maxParticles = 55;
			main.startSize = 3f;
			particleSystem = this.ParticleSystemsArray[2];
			this.ChangeParticleColor(particleSystem, UIPreviewLoot.Purple2, UIPreviewLoot.Purple);
			particleSystem = this.ParticleSystemsArray[4];
			this.ChangeParticleColor(particleSystem, UIPreviewLoot.Purple2, UIPreviewLoot.Purple);
			particleSystem.main.startSize = 0.07f;
			this.ChangeParticleColor(this.ParticleSystemsArray[5], UIPreviewLoot.Purple, UIPreviewLoot.Purple2);
			return;
		}
		case RarityType.Legendary:
		{
			this.ParticleSystemsArray[1].Play();
			this.ParticleSystemsArray[3].Play();
			ParticleSystem particleSystem = this.ParticleSystemsArray[0];
			this.ChangeParticleColor(particleSystem, UIPreviewLoot.White, UIPreviewLoot.Gold);
			ParticleSystem.MainModule main = particleSystem.main;
			main.maxParticles = 60;
			main.startSize = 3f;
			particleSystem = this.ParticleSystemsArray[2];
			this.ChangeParticleColor(particleSystem, UIPreviewLoot.Gold2, UIPreviewLoot.Gold);
			particleSystem = this.ParticleSystemsArray[4];
			this.ChangeParticleColor(particleSystem, UIPreviewLoot.Gold2, UIPreviewLoot.Gold);
			particleSystem.main.startSize = 0.07f;
			this.ChangeParticleColor(this.ParticleSystemsArray[5], UIPreviewLoot.Gold, UIPreviewLoot.Gold2);
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x040023B4 RID: 9140
	private static UIPreviewLoot instance;

	// Token: 0x040023B5 RID: 9141
	private static readonly int ProbeId = Shader.PropertyToID("_Probe");

	// Token: 0x040023B6 RID: 9142
	private int ShopId;

	// Token: 0x040023B7 RID: 9143
	private List<ChestButton> UIChestButtons = new List<ChestButton>();

	// Token: 0x040023B8 RID: 9144
	public GameObject UIChestButtonPrefab;

	// Token: 0x040023B9 RID: 9145
	public GameObject ChestListGO;

	// Token: 0x040023BA RID: 9146
	public UIGrid ChestListTable;

	// Token: 0x040023BB RID: 9147
	public GameObject NextItemButton;

	// Token: 0x040023BC RID: 9148
	public UILabel LabelItemCount;

	// Token: 0x040023BD RID: 9149
	public UILabel ShopTitle;

	// Token: 0x040023BE RID: 9150
	private List<LootBoxRewardItem> lootItems;

	// Token: 0x040023BF RID: 9151
	private int CurrentItemIndex;

	// Token: 0x040023C0 RID: 9152
	public UILabel ItemName;

	// Token: 0x040023C1 RID: 9153
	public UILabel ChestTitle;

	// Token: 0x040023C2 RID: 9154
	public UILabel ChestCost;

	// Token: 0x040023C3 RID: 9155
	public GameObject OpenChestUI;

	// Token: 0x040023C4 RID: 9156
	public UISprite ItemIcon;

	// Token: 0x040023C5 RID: 9157
	public UISprite ItemIconFg;

	// Token: 0x040023C6 RID: 9158
	public UISprite PreviewIcon;

	// Token: 0x040023C7 RID: 9159
	public UISprite PreviewIconFg;

	// Token: 0x040023C8 RID: 9160
	public UISprite QtyItemIcon;

	// Token: 0x040023C9 RID: 9161
	public UISprite QtyItemIconFg;

	// Token: 0x040023CA RID: 9162
	public GameObject TopText;

	// Token: 0x040023CB RID: 9163
	public GameObject PreviewParentGO;

	// Token: 0x040023CC RID: 9164
	public GameObject PreviewIconGO;

	// Token: 0x040023CD RID: 9165
	public GameObject PreviewWindowGO;

	// Token: 0x040023CE RID: 9166
	public GameObject Menu;

	// Token: 0x040023CF RID: 9167
	public GameObject ShopMenu;

	// Token: 0x040023D0 RID: 9168
	public GameObject Loader;

	// Token: 0x040023D1 RID: 9169
	public UIButton OpenButtonNGUI;

	// Token: 0x040023D2 RID: 9170
	public UIButton BuyButtonNGUI;

	// Token: 0x040023D3 RID: 9171
	private GameObject previewItem;

	// Token: 0x040023D4 RID: 9172
	public GameObject Duplicate;

	// Token: 0x040023D5 RID: 9173
	public UISprite ChestTokenSprite;

	// Token: 0x040023D6 RID: 9174
	public UILabel DuplicateQtyLabel;

	// Token: 0x040023D7 RID: 9175
	public UILabel LabelTokenQty;

	// Token: 0x040023D8 RID: 9176
	public GameObject DCPreview;

	// Token: 0x040023D9 RID: 9177
	public UILabel DCAmountLabel;

	// Token: 0x040023DA RID: 9178
	public UILabel ItemQtyLabel;

	// Token: 0x040023DB RID: 9179
	public GameObject GoDCPile;

	// Token: 0x040023DC RID: 9180
	public GameObject DailyButtonGlow;

	// Token: 0x040023DD RID: 9181
	public UILabel DailyButtonTimer;

	// Token: 0x040023DE RID: 9182
	private GameObject zoomCamera;

	// Token: 0x040023DF RID: 9183
	private Camera camMain;

	// Token: 0x040023E0 RID: 9184
	private GameObject playerGO;

	// Token: 0x040023E1 RID: 9185
	private ChestButton CurrentSelection;

	// Token: 0x040023E2 RID: 9186
	private AssetController assetController;

	// Token: 0x040023E3 RID: 9187
	private DateTime EndDate;

	// Token: 0x040023E4 RID: 9188
	[Header("Loot Details")]
	public UIItemDetails UIItemDetail;

	// Token: 0x040023E5 RID: 9189
	public GameObject itemGOprefab;

	// Token: 0x040023E6 RID: 9190
	public GameObject ChestDetailGO;

	// Token: 0x040023E7 RID: 9191
	public UITable lootDetailsUITable;

	// Token: 0x040023E8 RID: 9192
	public UILabel lblLootboxTitle;

	// Token: 0x040023E9 RID: 9193
	public UILabel LabelLootboxDesc;

	// Token: 0x040023EA RID: 9194
	private List<Item> localLootItems;

	// Token: 0x040023EB RID: 9195
	private Transform detailsContainer;

	// Token: 0x040023EC RID: 9196
	private List<UIInventoryItem> itemGOs;

	// Token: 0x040023ED RID: 9197
	private UIItem selectedItem;

	// Token: 0x040023EE RID: 9198
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x040023EF RID: 9199
	public GameObject ChestPrefabJunk;

	// Token: 0x040023F0 RID: 9200
	public GameObject ChestPrefabCommon;

	// Token: 0x040023F1 RID: 9201
	public GameObject ChestPrefabUncommon;

	// Token: 0x040023F2 RID: 9202
	public GameObject ChestPrefabRare;

	// Token: 0x040023F3 RID: 9203
	public GameObject ChestPrefabEpic;

	// Token: 0x040023F4 RID: 9204
	public GameObject ChestPrefabLegendary;

	// Token: 0x040023F5 RID: 9205
	private Dictionary<RarityType, Chest> Chests = new Dictionary<RarityType, Chest>();

	// Token: 0x040023F6 RID: 9206
	private Chest CurrentChest;

	// Token: 0x040023F7 RID: 9207
	private Animator playerAnimator;

	// Token: 0x040023F8 RID: 9208
	private Dictionary<int, int> chestQty;

	// Token: 0x040023F9 RID: 9209
	private int DCAmount;

	// Token: 0x040023FA RID: 9210
	private bool DCDisplayed;

	// Token: 0x040023FB RID: 9211
	private GameObject rootGo3D;

	// Token: 0x040023FC RID: 9212
	private ParticleSystem[] ParticleSystemsArray;

	// Token: 0x040023FD RID: 9213
	private GameObject RewardGlowParticles;

	// Token: 0x040023FE RID: 9214
	private Shop shop;

	// Token: 0x040023FF RID: 9215
	public Item CurrentChestItem;

	// Token: 0x04002400 RID: 9216
	private static Color32 White = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 50);

	// Token: 0x04002401 RID: 9217
	private static Color32 Green = new Color32(96, byte.MaxValue, 197, byte.MaxValue);

	// Token: 0x04002402 RID: 9218
	private static Color32 Blue = new Color32(96, 189, byte.MaxValue, byte.MaxValue);

	// Token: 0x04002403 RID: 9219
	private static Color32 Purple = new Color32(129, 88, 216, byte.MaxValue);

	// Token: 0x04002404 RID: 9220
	private static Color32 Purple2 = new Color32(117, 42, 178, byte.MaxValue);

	// Token: 0x04002405 RID: 9221
	private static Color32 Gold = new Color32(249, 242, 99, byte.MaxValue);

	// Token: 0x04002406 RID: 9222
	private static Color32 Gold2 = new Color32(byte.MaxValue, 176, 20, byte.MaxValue);
}
