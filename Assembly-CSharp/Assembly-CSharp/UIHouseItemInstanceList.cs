using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x02000678 RID: 1656
public class UIHouseItemInstanceList : MonoBehaviour
{
	// Token: 0x06002CAE RID: 11438 RVA: 0x0011B9C8 File Offset: 0x00119BC8
	public void OnCloseClick(GameObject go)
	{
		this.Clear();
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002CAF RID: 11439 RVA: 0x0011B9DC File Offset: 0x00119BDC
	public void Clear()
	{
		if (this.dataList != null)
		{
			this.dataList.Clear();
		}
		this.ItemInstanceGrid.transform.DestroyChildren();
		this.ObjectMount.DestroyChildren();
	}

	// Token: 0x06002CB0 RID: 11440 RVA: 0x0011BA0C File Offset: 0x00119C0C
	private void OnDestroy()
	{
		this.Clear();
	}

	// Token: 0x06002CB1 RID: 11441 RVA: 0x0011BA14 File Offset: 0x00119C14
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		HousingManager.Instance.OnHouseItemAdded += this.OnHouseItemAdded;
		HousingManager.Instance.OnHouseItemRemoved += this.OnHouseItemRemoved;
		HousingManager.Instance.OnHouseItemClearAll += this.OnHouseItemClearAll;
		HousingManager.Instance.OnHouseItemListRecieved += this.OnHouseItemListResponse;
	}

	// Token: 0x06002CB2 RID: 11442 RVA: 0x0011BAAC File Offset: 0x00119CAC
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		HousingManager.Instance.OnHouseItemAdded -= this.OnHouseItemAdded;
		HousingManager.Instance.OnHouseItemRemoved -= this.OnHouseItemRemoved;
		HousingManager.Instance.OnHouseItemClearAll -= this.OnHouseItemClearAll;
		HousingManager.Instance.OnHouseItemListRecieved -= this.OnHouseItemListResponse;
	}

	// Token: 0x06002CB3 RID: 11443 RVA: 0x0011BB44 File Offset: 0x00119D44
	private void refresh()
	{
		this.ItemInstanceGrid.transform.DestroyChildren();
		List<ComHouseItemListData> list = new List<ComHouseItemListData>();
		int houseID = HousingManager.Instance.houseInstance.houseData.HouseID;
		list.AddRange(from x in this.dataList
		where x.HouseID == houseID
		orderby x.ID descending
		select x);
		list.AddRange(from x in this.dataList
		where x.HouseID != houseID
		orderby x.HouseID descending, x.ID
		select x);
		foreach (ComHouseItemListData rowData in list)
		{
			UIHouseItemRow component = UnityEngine.Object.Instantiate<GameObject>(this.RowTemplate).GetComponent<UIHouseItemRow>();
			component.Init(rowData);
			component.transform.SetParent(this.ItemInstanceGrid.transform, false);
		}
		this.ItemInstanceGrid.Reposition();
		this.scrollView.RestrictWithinBounds(true);
	}

	// Token: 0x06002CB4 RID: 11444 RVA: 0x0011BCAC File Offset: 0x00119EAC
	private void OnHouseItemListResponse(List<ComHouseItemListData> listData, int itemID)
	{
		if (listData != null && itemID == this.iItem.ID)
		{
			this.dataList = listData;
			this.refresh();
		}
	}

	// Token: 0x06002CB5 RID: 11445 RVA: 0x0011BCCC File Offset: 0x00119ECC
	private void OnHouseItemAdded(ComHouseItem hItem)
	{
		if (this.iItem.ID == hItem.ItemID)
		{
			ComHouseItemListData comHouseItemListData = new ComHouseItemListData();
			comHouseItemListData.ID = hItem.ID;
			House houseInstance = HousingManager.Instance.houseInstance;
			comHouseItemListData.HouseID = houseInstance.houseData.HouseID;
			comHouseItemListData.ItemID = hItem.ItemID;
			this.dataList.Add(comHouseItemListData);
			this.refresh();
		}
	}

	// Token: 0x06002CB6 RID: 11446 RVA: 0x0011BD38 File Offset: 0x00119F38
	private void OnHouseItemRemoved(int itemID, int houseItemID, int houseID)
	{
		if (this.iItem.ID == itemID)
		{
			ComHouseItemListData comHouseItemListData = (from x in this.dataList
			where x.ID == houseItemID && x.HouseID == houseID
			select x).FirstOrDefault<ComHouseItemListData>();
			if (comHouseItemListData != null)
			{
				this.dataList.Remove(comHouseItemListData);
				this.refresh();
			}
		}
	}

	// Token: 0x06002CB7 RID: 11447 RVA: 0x0011BD9A File Offset: 0x00119F9A
	private void OnHouseItemClearAll()
	{
		this.ItemCountUpdate();
	}

	// Token: 0x06002CB8 RID: 11448 RVA: 0x0011BDA2 File Offset: 0x00119FA2
	private void ItemCountUpdate()
	{
	}

	// Token: 0x06002CB9 RID: 11449 RVA: 0x0011BDA4 File Offset: 0x00119FA4
	public void SetAsset(GameObject asset)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(asset);
		gameObject.transform.SetParent(this.ObjectMount, false);
		gameObject.transform.rotation = asset.transform.rotation;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale *= 1.5f;
	}

	// Token: 0x06002CBA RID: 11450 RVA: 0x0011BE0C File Offset: 0x0011A00C
	public void Show(UIHouseItem hItem)
	{
		this.Clear();
		this.iItem = hItem.iItem;
		this.hItem = hItem;
		AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseItemList, 0, this.iItem.ID, 0, 0));
		this.Viewport.sourceCamera = UIManager.Instance.uiCamera;
		this.title.text = "[" + this.iItem.RarityColor + "] " + this.iItem.Name;
		base.gameObject.SetActive(true);
	}

	// Token: 0x04002AA6 RID: 10918
	public UIViewport Viewport;

	// Token: 0x04002AA7 RID: 10919
	public UIButton btnClose;

	// Token: 0x04002AA8 RID: 10920
	public Transform ObjectMount;

	// Token: 0x04002AA9 RID: 10921
	public Vector3 initialPosition;

	// Token: 0x04002AAA RID: 10922
	public UILabel title;

	// Token: 0x04002AAB RID: 10923
	public GameObject RowTemplate;

	// Token: 0x04002AAC RID: 10924
	public UIGrid ItemInstanceGrid;

	// Token: 0x04002AAD RID: 10925
	public UIScrollView scrollView;

	// Token: 0x04002AAE RID: 10926
	private InventoryItem iItem;

	// Token: 0x04002AAF RID: 10927
	private UIHouseItem hItem;

	// Token: 0x04002AB0 RID: 10928
	private List<ComHouseItemListData> dataList = new List<ComHouseItemListData>();
}
