using System;
using UnityEngine;

// Token: 0x02000677 RID: 1655
public class UIHouseItemDetail : MonoBehaviour
{
	// Token: 0x06002C9F RID: 11423 RVA: 0x0011B3B7 File Offset: 0x001195B7
	public void OnInstanceListClick(GameObject obj)
	{
		this.instanceList.Show(this.hItem);
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002CA0 RID: 11424 RVA: 0x0011B3D6 File Offset: 0x001195D6
	public void OnCloseClick(GameObject go)
	{
		this.Clear();
		base.gameObject.SetActive(false);
		this.detailAnchor.SetActive(false);
	}

	// Token: 0x06002CA1 RID: 11425 RVA: 0x0011B3F8 File Offset: 0x001195F8
	public void OnPlaceClick(GameObject go)
	{
		if (!HousingManager.Instance.houseInstance.IsEditing)
		{
			HousingManager.Instance.HandleEditModeChanged(true);
		}
		if (this.iItem != null)
		{
			HousingManager.Instance.houseInstance.RequestAddStartPlacing(this.iItem.ID, false);
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002CA2 RID: 11426 RVA: 0x0011B450 File Offset: 0x00119650
	private void OnDragPlaceStart(GameObject go)
	{
		if (!HousingManager.Instance.houseInstance.IsEditing)
		{
			HousingManager.Instance.HandleEditModeChanged(true);
		}
		if (this.iItem != null)
		{
			HousingManager.Instance.houseInstance.RequestStopPlacing();
			HousingManager.Instance.houseInstance.EnableDrag();
			HousingManager.Instance.houseInstance.RequestAddStartPlacing(this.iItem.ID, false);
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002CA3 RID: 11427 RVA: 0x0011B4C6 File Offset: 0x001196C6
	public void Clear()
	{
		this.instanceList.Clear();
		this.ObjectMount.DestroyChildren();
		this.instanceList.gameObject.SetActive(false);
		this.instanceList.ItemInstanceGrid.transform.DestroyChildren();
	}

	// Token: 0x06002CA4 RID: 11428 RVA: 0x0011B504 File Offset: 0x00119704
	private void OnDestroy()
	{
		this.Clear();
	}

	// Token: 0x06002CA5 RID: 11429 RVA: 0x0011B50C File Offset: 0x0011970C
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnPlace.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnPlaceClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnDragPlace.gameObject);
		uieventListener3.onDragStart = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onDragStart, new UIEventListener.VoidDelegate(this.OnDragPlaceStart));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnInstanceList.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnInstanceListClick));
		HousingManager.Instance.OnHouseItemAdded += this.OnHouseItemAdded;
		HousingManager.Instance.OnHouseItemRemoved += this.OnHouseItemRemoved;
		HousingManager.Instance.OnHouseItemClearAll += this.OnHouseItemClearAll;
	}

	// Token: 0x06002CA6 RID: 11430 RVA: 0x0011B620 File Offset: 0x00119820
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnPlace.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnPlaceClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnDragPlace.gameObject);
		uieventListener3.onDragStart = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onDragStart, new UIEventListener.VoidDelegate(this.OnDragPlaceStart));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnInstanceList.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnInstanceListClick));
		HousingManager.Instance.OnHouseItemAdded -= this.OnHouseItemAdded;
		HousingManager.Instance.OnHouseItemRemoved -= this.OnHouseItemRemoved;
		HousingManager.Instance.OnHouseItemClearAll -= this.OnHouseItemClearAll;
		this.ObjectMount.DestroyChildren();
	}

	// Token: 0x06002CA7 RID: 11431 RVA: 0x0011B73E File Offset: 0x0011993E
	private void OnHouseItemAdded(ComHouseItem hItem)
	{
		if (this.iItem.ID == hItem.ItemID)
		{
			this.ItemCountUpdate();
		}
	}

	// Token: 0x06002CA8 RID: 11432 RVA: 0x0011B759 File Offset: 0x00119959
	private void OnHouseItemRemoved(int itemID, int houseItemID, int houseID)
	{
		if (this.iItem.ID == itemID)
		{
			this.ItemCountUpdate();
		}
	}

	// Token: 0x06002CA9 RID: 11433 RVA: 0x0011B76F File Offset: 0x0011996F
	private void OnHouseItemClearAll()
	{
		this.ItemCountUpdate();
	}

	// Token: 0x06002CAA RID: 11434 RVA: 0x0011B778 File Offset: 0x00119978
	private void ItemCountUpdate()
	{
		if (HousingManager.Instance.houseInstance == null || !this.inventory.IsHouseInventory())
		{
			this.btnPlace.isEnabled = false;
			this.btnDragPlace.isEnabled = false;
			this.btnInstanceList.isEnabled = false;
			return;
		}
		if (!HousingManager.Instance.houseInstance.IsOwner(Entities.Instance.me))
		{
			this.btnInstanceList.isEnabled = false;
		}
		int num;
		if (!(HousingManager.Instance.houseInstance != null) || !HousingManager.Instance.houseInstance.BuildData.HouseItemCounts.TryGetValue(this.iItem.ID, out num))
		{
			this.btnPlace.isEnabled = true;
			this.btnDragPlace.isEnabled = true;
			return;
		}
		if (num >= this.iItem.Qty)
		{
			this.btnPlace.isEnabled = false;
			this.btnDragPlace.isEnabled = false;
			return;
		}
		this.btnPlace.isEnabled = true;
		this.btnDragPlace.isEnabled = true;
	}

	// Token: 0x06002CAB RID: 11435 RVA: 0x0011B884 File Offset: 0x00119A84
	public void SetAsset(GameObject asset)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(asset);
		gameObject.transform.SetParent(this.ObjectMount, false);
		gameObject.transform.rotation = asset.transform.rotation;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale *= 24f;
		EntityCollisionTriggerSFX componentInChildren = gameObject.GetComponentInChildren<EntityCollisionTriggerSFX>();
		if (componentInChildren != null)
		{
			componentInChildren.PlayPreviewSound();
		}
	}

	// Token: 0x06002CAC RID: 11436 RVA: 0x0011B900 File Offset: 0x00119B00
	public void Show(UIHouseItem hItem, float yOffset, UIHouseItemList inventory)
	{
		this.Clear();
		this.inventory = inventory;
		this.iItem = hItem.iItem;
		this.hItem = hItem;
		this.ItemCountUpdate();
		this.Viewport.sourceCamera = UIManager.Instance.uiCamera;
		this.title.text = "[" + this.iItem.RarityColor + "] " + this.iItem.Name;
		this.description.text = this.iItem.GetDescription();
		if (hItem.Asset != null)
		{
			this.SetAsset(hItem.Asset);
		}
		this.detailAnchor.SetActive(true);
		base.gameObject.SetActive(true);
	}

	// Token: 0x04002A98 RID: 10904
	public InventoryItem iItem;

	// Token: 0x04002A99 RID: 10905
	public UIHouseItem hItem;

	// Token: 0x04002A9A RID: 10906
	public UIViewport Viewport;

	// Token: 0x04002A9B RID: 10907
	public UIButton btnClose;

	// Token: 0x04002A9C RID: 10908
	public UIButton btnPlace;

	// Token: 0x04002A9D RID: 10909
	public UIButton btnDragPlace;

	// Token: 0x04002A9E RID: 10910
	public UIButton btnInstanceList;

	// Token: 0x04002A9F RID: 10911
	public GameObject detailAnchor;

	// Token: 0x04002AA0 RID: 10912
	public Transform ObjectMount;

	// Token: 0x04002AA1 RID: 10913
	public Vector3 initialPosition;

	// Token: 0x04002AA2 RID: 10914
	public UILabel title;

	// Token: 0x04002AA3 RID: 10915
	public UILabel description;

	// Token: 0x04002AA4 RID: 10916
	public UIHouseItemList inventory;

	// Token: 0x04002AA5 RID: 10917
	public UIHouseItemInstanceList instanceList;
}
