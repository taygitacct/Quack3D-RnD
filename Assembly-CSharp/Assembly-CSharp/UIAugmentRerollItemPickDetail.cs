using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020001C6 RID: 454
public class UIAugmentRerollItemPickDetail : MonoBehaviour
{
	// Token: 0x1700006C RID: 108
	// (get) Token: 0x060007B9 RID: 1977 RVA: 0x000266A6 File Offset: 0x000248A6
	// (set) Token: 0x060007BA RID: 1978 RVA: 0x000266AE File Offset: 0x000248AE
	public int CurrentBank { get; protected set; }

	// Token: 0x060007BB RID: 1979 RVA: 0x000266B7 File Offset: 0x000248B7
	public void init(GameObject itemListTemp, UITable invTable)
	{
		this.itemListTemplate = itemListTemp;
		this.inventoryTable = invTable;
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x000266C8 File Offset: 0x000248C8
	public void RefreshCurrentItems()
	{
		if (this.CurrentBank >= 0)
		{
			this.currentItems = (from x in Session.MyPlayerData.allItems[this.CurrentBank]
			where !x.IsHidden
			select x).ToList<InventoryItem>();
			return;
		}
		this.currentItems.Clear();
		foreach (KeyValuePair<int, List<InventoryItem>> keyValuePair in Session.MyPlayerData.allItems)
		{
			if (keyValuePair.Key != 0)
			{
				this.currentItems.AddRange((from x in keyValuePair.Value
				where !x.IsHidden
				select x).ToList<InventoryItem>());
			}
		}
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x000267B8 File Offset: 0x000249B8
	public void populateList(List<InventoryItem> validItems)
	{
		foreach (InventoryItem item in validItems)
		{
			UIInventoryItem component = UnityEngine.Object.Instantiate<GameObject>(this.itemListTemplate, this.inventoryTable.transform).GetComponent<UIInventoryItem>();
			component.Item = item;
			component.Init(component.Item);
			component.IconEquipped.gameObject.SetActive(false);
			component.IconCostume.gameObject.SetActive(false);
		}
	}

	// Token: 0x0400068B RID: 1675
	public List<InventoryItem> currentItems;

	// Token: 0x0400068C RID: 1676
	public GameObject itemListTemplate;

	// Token: 0x0400068D RID: 1677
	public UITable inventoryTable;
}
