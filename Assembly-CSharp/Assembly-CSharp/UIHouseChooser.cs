using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using StatCurves;
using UnityEngine;

// Token: 0x02000674 RID: 1652
public class UIHouseChooser : UIMenuWindow
{
	// Token: 0x170004B1 RID: 1201
	// (get) Token: 0x06002C70 RID: 11376 RVA: 0x0011A402 File Offset: 0x00118602
	// (set) Token: 0x06002C71 RID: 11377 RVA: 0x0011A409 File Offset: 0x00118609
	public static UIHouseChooser Instance { get; private set; }

	// Token: 0x170004B2 RID: 1202
	// (get) Token: 0x06002C72 RID: 11378 RVA: 0x0011A411 File Offset: 0x00118611
	// (set) Token: 0x06002C73 RID: 11379 RVA: 0x0011A419 File Offset: 0x00118619
	public Dictionary<int, InventoryItem> MyMaps { get; private set; }

	// Token: 0x06002C74 RID: 11380 RVA: 0x0011A422 File Offset: 0x00118622
	public static void Show()
	{
		if (UIHouseChooser.Instance == null)
		{
			UIHouseChooser.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/HouseChooser"), UIManager.Instance.transform).GetComponent<UIHouseChooser>();
			UIHouseChooser.Instance.Init();
		}
	}

	// Token: 0x06002C75 RID: 11381 RVA: 0x0011A45E File Offset: 0x0011865E
	public void ShowDetail(HouseData hData, UIHouseSlot hSlot)
	{
		this.HouseSlotDetail.Show(hData, hSlot, this, this.imageDownloader);
		this.HouseSlotDetail.gameObject.SetActive(true);
	}

	// Token: 0x06002C76 RID: 11382 RVA: 0x0011A485 File Offset: 0x00118685
	private void OnDestroy()
	{
		UIHouseChooser.Instance = null;
		this.imageDownloader.DisposeAll();
	}

	// Token: 0x06002C77 RID: 11383 RVA: 0x0011A498 File Offset: 0x00118698
	private void refreshQuestLockPanel()
	{
		if (Session.MyPlayerData.HasBadgeID(765))
		{
			this.QuestLockPanel.SetActive(false);
			return;
		}
		if (Session.MyPlayerData.CurrentlyTrackedQuest != null && Session.MyPlayerData.CurrentlyTrackedQuest.QSIndex == 219)
		{
			this.QuestButtonText.text = "Track Quest";
			this.TrackQuest.isEnabled = false;
			return;
		}
		if ((from qID in Session.MyPlayerData.CurQuests
		select Quests.Get(qID) into q
		where q.QSIndex == 219
		select q).FirstOrDefault<Quest>() != null)
		{
			this.QuestButtonText.text = "Track Quest";
			this.TrackQuest.isEnabled = true;
			return;
		}
		this.QuestButtonText.text = "Start Quest!";
		this.TrackQuest.isEnabled = true;
	}

	// Token: 0x06002C78 RID: 11384 RVA: 0x0011A594 File Offset: 0x00118794
	protected override void Init()
	{
		base.Init();
		this.refreshQuestLockPanel();
		this.imageDownloader = new AssetLoader<Texture2D>();
		Dictionary<int, InventoryItem> dictionary = new Dictionary<int, InventoryItem>();
		foreach (InventoryItem inventoryItem in from i in Session.MyPlayerData.items
		where i.Type == ItemType.Map
		select i)
		{
			if (!dictionary.ContainsKey(inventoryItem.ID))
			{
				dictionary.Add(inventoryItem.ID, inventoryItem);
			}
		}
		this.MyMaps = dictionary;
		this.Refresh();
	}

	// Token: 0x06002C79 RID: 11385 RVA: 0x0011A648 File Offset: 0x00118848
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.OpenPublicHouseListBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onOpenPublicHouseListClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.TrackQuest.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onTrackQuestClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.OpenInventory.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.onOpenInventoryClicked));
		HousingManager.Instance.PersonalHouseDataAdded += this.OnHouseDataAdded;
		Session.MyPlayerData.QuestStateUpdated += this.refreshQuestLockPanel;
		Session.MyPlayerData.CurrentlyTrackedQuestUpdated += this.refreshLock;
	}

	// Token: 0x06002C7A RID: 11386 RVA: 0x0011A72C File Offset: 0x0011892C
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.OpenPublicHouseListBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onOpenPublicHouseListClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.TrackQuest.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onTrackQuestClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.OpenInventory.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.onOpenInventoryClicked));
		HousingManager.Instance.PersonalHouseDataAdded -= this.OnHouseDataAdded;
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.QuestStateUpdated -= this.refreshQuestLockPanel;
			Session.MyPlayerData.CurrentlyTrackedQuestUpdated -= this.refreshLock;
		}
	}

	// Token: 0x06002C7B RID: 11387 RVA: 0x0011A815 File Offset: 0x00118A15
	private void onOpenInventoryClicked(GameObject go)
	{
		UIHouseItemList.Show((from x in Session.MyPlayerData.items
		where x.Type == ItemType.HouseItem
		select x).ToList<InventoryItem>(), false);
	}

	// Token: 0x06002C7C RID: 11388 RVA: 0x0011A850 File Offset: 0x00118A50
	private void refreshLock(Quest quest)
	{
		this.refreshQuestLockPanel();
	}

	// Token: 0x06002C7D RID: 11389 RVA: 0x0011A858 File Offset: 0x00118A58
	private void onTrackQuestClicked(GameObject go)
	{
		Quest quest = (from qID in Session.MyPlayerData.CurQuests
		select Quests.Get(qID) into q
		where q.QSIndex == 219
		select q).FirstOrDefault<Quest>();
		if (quest != null)
		{
			Session.MyPlayerData.TrackQuest(quest.ID);
			return;
		}
		AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseQuest, 0, 0, 0, 0));
	}

	// Token: 0x06002C7E RID: 11390 RVA: 0x0011A8E6 File Offset: 0x00118AE6
	private void OnHouseDataAdded(HouseData hData)
	{
		this.Refresh();
	}

	// Token: 0x06002C7F RID: 11391 RVA: 0x0011A8F0 File Offset: 0x00118AF0
	private void Refresh()
	{
		foreach (UIHouseSlot uihouseSlot in from x in this.HouseSlotGrid.GetComponentsInChildren<UIHouseSlot>()
		where x != this.HouseSlotTemplate
		select x)
		{
			uihouseSlot.gameObject.SetActive(false);
			UnityEngine.Object.Destroy(uihouseSlot.gameObject);
		}
		foreach (HouseData hData in HousingManager.Instance.PersonalHouseData.Values)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.HouseSlotTemplate.gameObject);
			UIHouseSlot component = gameObject.GetComponent<UIHouseSlot>();
			component.Init(hData, this, this.imageDownloader);
			component.gameObject.SetActive(true);
			gameObject.transform.SetParent(this.HouseSlotGrid.transform, false);
		}
		this.HouseSlotGrid.Reposition();
	}

	// Token: 0x06002C80 RID: 11392 RVA: 0x0011A9F8 File Offset: 0x00118BF8
	private void onOpenPublicHouseListClicked(GameObject go)
	{
		UIPublicHouseChooser.Show();
	}

	// Token: 0x04002A78 RID: 10872
	public UIButton OpenPublicHouseListBtn;

	// Token: 0x04002A79 RID: 10873
	public UIButton OpenInventory;

	// Token: 0x04002A7B RID: 10875
	public UIGrid HouseSlotGrid;

	// Token: 0x04002A7C RID: 10876
	public UIHouseSlot HouseSlotTemplate;

	// Token: 0x04002A7D RID: 10877
	public UIHouseSlotDetail HouseSlotDetail;

	// Token: 0x04002A7E RID: 10878
	public UIButton TrackQuest;

	// Token: 0x04002A7F RID: 10879
	public UILabel QuestButtonText;

	// Token: 0x04002A80 RID: 10880
	public GameObject QuestLockPanel;

	// Token: 0x04002A82 RID: 10882
	private AssetLoader<Texture2D> imageDownloader;
}
