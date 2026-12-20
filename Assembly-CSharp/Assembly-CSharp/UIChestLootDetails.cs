using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000655 RID: 1621
public class UIChestLootDetails : MonoBehaviour
{
	// Token: 0x06002A3A RID: 10810 RVA: 0x000F7949 File Offset: 0x000F5B49
	public static void Load(List<Item> LootItems)
	{
	}

	// Token: 0x06002A3B RID: 10811 RVA: 0x000F794C File Offset: 0x000F5B4C
	public void Start()
	{
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		AudioManager.PlaySfx("sfx_engine_equip");
	}

	// Token: 0x06002A3C RID: 10812 RVA: 0x000F79A4 File Offset: 0x000F5BA4
	public void OnCloseClick(GameObject go)
	{
		foreach (UIItem uiitem in this.itemGOs)
		{
			uiitem.Clicked -= this.OnItemClicked;
		}
		foreach (object obj in base.transform)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		this.lootDetailsUITable.gameObject.SetActive(false);
		this.localLootItems = null;
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
	}

	// Token: 0x06002A3D RID: 10813 RVA: 0x000F7A94 File Offset: 0x000F5C94
	public void LoadLoot(List<Item> LootItems)
	{
		this.localLootItems = LootItems;
		this.lootDetailsUITable.gameObject.SetActive(false);
		this.refresh();
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
	}

	// Token: 0x06002A3E RID: 10814 RVA: 0x000F7AF0 File Offset: 0x000F5CF0
	private void OnLootDestroyed()
	{
	}

	// Token: 0x06002A3F RID: 10815 RVA: 0x000F7AF4 File Offset: 0x000F5CF4
	public void refresh()
	{
		foreach (UIItem uiitem in this.itemGOs)
		{
			this.itemGOpool.Release(uiitem.gameObject);
			uiitem.Clicked -= this.OnItemClicked;
		}
		this.itemGOs.Clear();
		foreach (Item item in this.localLootItems)
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIItem component = gameObject.GetComponent<UIItem>();
			component.Init(item);
			component.Clicked += this.OnItemClicked;
			this.itemGOs.Add(component);
		}
		this.lootDetailsUITable = this.container.GetComponent<UITable>();
		this.lootDetailsUITable.Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x06002A40 RID: 10816 RVA: 0x000F7C30 File Offset: 0x000F5E30
	private void OnItemClicked(UIItem si)
	{
		Debug.LogWarning("item click worked");
		if (this.selectedItem != null)
		{
			if (this.selectedItem == si)
			{
				if (!this.UIInventoryItemDetail.Visible)
				{
					this.UIInventoryItemDetail.LoadInventoryItem((InventoryItem)this.selectedItem.Item);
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
		this.selectedItem = (si as UIInventoryItem);
		this.selectedItem.Selected = true;
		this.UIInventoryItemDetail.LoadInventoryItem((InventoryItem)this.selectedItem.Item);
	}

	// Token: 0x040027F8 RID: 10232
	public UIButton btnClose;

	// Token: 0x040027F9 RID: 10233
	public UIItemDetails UIInventoryItemDetail;

	// Token: 0x040027FA RID: 10234
	public GameObject itemGOprefab;

	// Token: 0x040027FB RID: 10235
	private List<Item> localLootItems;

	// Token: 0x040027FC RID: 10236
	private Transform container;

	// Token: 0x040027FD RID: 10237
	private List<UIItem> itemGOs;

	// Token: 0x040027FE RID: 10238
	private UIInventoryItem selectedItem;

	// Token: 0x040027FF RID: 10239
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002800 RID: 10240
	private UITable lootDetailsUITable;
}
