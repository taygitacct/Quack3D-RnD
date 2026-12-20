using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200077F RID: 1919
public class UIRegionsMap : UIMenuWindow
{
	// Token: 0x06003784 RID: 14212 RVA: 0x00183538 File Offset: 0x00181738
	public static void Show()
	{
	}

	// Token: 0x06003785 RID: 14213 RVA: 0x0018353C File Offset: 0x0018173C
	public void InitComplete()
	{
		this.itemGOs = new List<UIItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		base.gameObject.SetActive(false);
		this.container = this.itemGOprefab.transform.parent;
		this.refresh();
	}

	// Token: 0x06003786 RID: 14214 RVA: 0x0018359C File Offset: 0x0018179C
	private void refresh()
	{
		foreach (UIItem uiitem in this.itemGOs)
		{
			UIMapListItem uimapListItem = (UIMapListItem)uiitem;
			this.itemGOpool.Release(uimapListItem.gameObject);
		}
		this.itemGOs.Clear();
		this.container.GetComponent<UITable>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		base.gameObject.SetActive(true);
	}

	// Token: 0x06003787 RID: 14215 RVA: 0x0018363C File Offset: 0x0018183C
	public void OnItemClicked(UIItem item)
	{
	}

	// Token: 0x04003596 RID: 13718
	public UIScrollView scrollview;

	// Token: 0x04003597 RID: 13719
	public UITable table;

	// Token: 0x04003598 RID: 13720
	public UIGrid grid;

	// Token: 0x04003599 RID: 13721
	public UILabel title;

	// Token: 0x0400359A RID: 13722
	public GameObject itemGOprefab;

	// Token: 0x0400359B RID: 13723
	private Transform container;

	// Token: 0x0400359C RID: 13724
	private List<UIItem> itemGOs;

	// Token: 0x0400359D RID: 13725
	private ObjectPool<GameObject> itemGOpool;
}
