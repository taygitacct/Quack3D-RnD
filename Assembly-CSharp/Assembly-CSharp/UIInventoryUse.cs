using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200068C RID: 1676
public class UIInventoryUse : UIWindow
{
	// Token: 0x06002DE1 RID: 11745 RVA: 0x00124218 File Offset: 0x00122418
	public static void Load()
	{
		if (UIInventoryUse.instance == null)
		{
			UIWindow.ClearWindows();
			UIInventoryUse.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/InventoryUse"), UIManager.Instance.transform).GetComponent<UIInventoryUse>();
			UIInventoryUse.instance.Init();
		}
	}

	// Token: 0x06002DE2 RID: 11746 RVA: 0x00124264 File Offset: 0x00122464
	public static void Toggle()
	{
		if (UIInventoryUse.instance == null)
		{
			UIInventoryUse.Load();
			return;
		}
		UIInventoryUse.instance.Close();
	}

	// Token: 0x06002DE3 RID: 11747 RVA: 0x00124284 File Offset: 0x00122484
	protected override void Init()
	{
		base.Init();
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIInventoryUseItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		Session.MyPlayerData.ItemAdded += this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved += this.OnItemRemoved;
		Session.MyPlayerData.ItemUpdated += this.OnItemUpdated;
		Game.Instance.combat.CDTrigger += this.OnSpellCast;
		this.curitems = (from x in Session.MyPlayerData.items
		where x.SpellID > 0
		select x).ToList<InventoryItem>();
		this.refresh();
	}

	// Token: 0x06002DE4 RID: 11748 RVA: 0x001243A3 File Offset: 0x001225A3
	private void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06002DE5 RID: 11749 RVA: 0x001243AC File Offset: 0x001225AC
	private void OnItemAdded(InventoryItem iItem)
	{
		this.curitems = Session.MyPlayerData.items;
		GameObject gameObject = this.itemGOpool.Get();
		gameObject.transform.SetParent(this.container, false);
		gameObject.SetActive(true);
		UIInventoryUseItem component = gameObject.GetComponent<UIInventoryUseItem>();
		component.Init(iItem);
		component.Clicked += this.OnItemClicked;
		this.itemGOs.Add(component);
		this.container.GetComponent<UIGrid>().Reposition();
	}

	// Token: 0x06002DE6 RID: 11750 RVA: 0x00124428 File Offset: 0x00122628
	private void OnItemRemoved(InventoryItem iItem)
	{
		this.curitems = Session.MyPlayerData.items;
		for (int i = this.itemGOs.Count - 1; i >= 0; i--)
		{
			UIInventoryUseItem uiinventoryUseItem = this.itemGOs[i];
			if (uiinventoryUseItem.Item == iItem)
			{
				if (this.selectedItem == uiinventoryUseItem)
				{
					this.selectedItem.Selected = false;
				}
				uiinventoryUseItem.gameObject.transform.SetAsLastSibling();
				this.itemGOpool.Release(uiinventoryUseItem.gameObject);
				uiinventoryUseItem.Clicked -= this.OnItemClicked;
				this.itemGOs.RemoveAt(i);
				break;
			}
		}
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().InvalidateBounds();
		this.container.parent.GetComponent<UIPanel>().SetDirty();
	}

	// Token: 0x06002DE7 RID: 11751 RVA: 0x00124508 File Offset: 0x00122708
	private void OnItemUpdated(InventoryItem iItem)
	{
		for (int i = this.itemGOs.Count - 1; i >= 0; i--)
		{
			UIInventoryUseItem uiinventoryUseItem = this.itemGOs[i];
			if (uiinventoryUseItem.Item == iItem)
			{
				uiinventoryUseItem.Init(iItem);
				break;
			}
		}
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().InvalidateBounds();
		this.container.parent.GetComponent<UIPanel>().SetDirty();
	}

	// Token: 0x06002DE8 RID: 11752 RVA: 0x00124586 File Offset: 0x00122786
	public void OnMCAddClick()
	{
		UIIAPStore.Show(false);
	}

	// Token: 0x06002DE9 RID: 11753 RVA: 0x00124590 File Offset: 0x00122790
	public void refresh()
	{
		foreach (UIInventoryUseItem uiinventoryUseItem in this.itemGOs)
		{
			uiinventoryUseItem.gameObject.transform.SetAsLastSibling();
			this.itemGOpool.Release(uiinventoryUseItem.gameObject);
			uiinventoryUseItem.Clicked -= this.OnItemClicked;
		}
		this.itemGOs.Clear();
		foreach (InventoryItem item in this.curitems)
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIInventoryUseItem component = gameObject.GetComponent<UIInventoryUseItem>();
			component.Init(item);
			component.Clicked += this.OnItemClicked;
			this.itemGOs.Add(component);
		}
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x06002DEA RID: 11754 RVA: 0x001246D0 File Offset: 0x001228D0
	private void OnItemClicked(UIItem si)
	{
		if (this.selectedItem != null)
		{
			this.selectedItem.Selected = false;
		}
		this.selectedItem = (si as UIInventoryItem);
		InventoryItem inventoryItem = (InventoryItem)si.Item;
		if (inventoryItem.IsGuardian && !Session.MyPlayerData.IsGuardian())
		{
			Confirmation.Show("Guardian Only", "You need to be a Guardian to use this item, would you like to become a Guardian?", delegate(bool b)
			{
				if (b)
				{
					UIIAPStore.Show(false);
				}
			}, false, true, false);
			return;
		}
		if (inventoryItem.Level > Entities.Instance.me.Level)
		{
			Notification.ShowText("Requires Level " + inventoryItem.Level.ToString() + " to use", 3f);
			return;
		}
		Game.Instance.SendItemUseRequest(inventoryItem);
	}

	// Token: 0x06002DEB RID: 11755 RVA: 0x0012479C File Offset: 0x0012299C
	public void OnSpellCast(int spellId, float cooldown)
	{
		for (int i = this.itemGOs.Count - 1; i >= 0; i--)
		{
			UIInventoryUseItem uiinventoryUseItem = this.itemGOs[i];
			if (uiinventoryUseItem.spell.ID == spellId)
			{
				uiinventoryUseItem.CoolDown(Time.time, cooldown);
			}
		}
	}

	// Token: 0x06002DEC RID: 11756 RVA: 0x001247E8 File Offset: 0x001229E8
	protected override void Destroy()
	{
		Session.MyPlayerData.ItemAdded -= this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved -= this.OnItemRemoved;
		Session.MyPlayerData.ItemUpdated -= this.OnItemUpdated;
		Game.Instance.combat.CDTrigger -= this.OnSpellCast;
		base.Destroy();
	}

	// Token: 0x04002BC8 RID: 11208
	public static Color colorbtndefault = new Color(0.78431374f, 0.78431374f, 0.78431374f);

	// Token: 0x04002BC9 RID: 11209
	public static Color colorbtnselected = new Color(0.8666667f, 0.50980395f, 0.08627451f);

	// Token: 0x04002BCA RID: 11210
	private static UIInventoryUse instance;

	// Token: 0x04002BCB RID: 11211
	public UIButton btnClose;

	// Token: 0x04002BCC RID: 11212
	public List<InventoryItem> curitems;

	// Token: 0x04002BCD RID: 11213
	public GameObject itemGOprefab;

	// Token: 0x04002BCE RID: 11214
	private Transform container;

	// Token: 0x04002BCF RID: 11215
	private List<UIInventoryUseItem> itemGOs;

	// Token: 0x04002BD0 RID: 11216
	private UIItem selectedItem;

	// Token: 0x04002BD1 RID: 11217
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002BD2 RID: 11218
	private UIItemDetails uiInventoryItemDetail;
}
