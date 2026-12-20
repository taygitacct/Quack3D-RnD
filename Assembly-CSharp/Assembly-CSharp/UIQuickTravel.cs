using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200077C RID: 1916
public class UIQuickTravel : UIMenuWindow
{
	// Token: 0x06003772 RID: 14194 RVA: 0x00182EAC File Offset: 0x001810AC
	public static void Show()
	{
		if (UIQuickTravel.instance == null)
		{
			UIQuickTravel.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Maps"), UIManager.Instance.transform).GetComponent<UIQuickTravel>();
			UIQuickTravel.instance.Init();
		}
		if (UIQuickTravel.instance.itemGOs != null)
		{
			foreach (UIItem uiitem in UIQuickTravel.instance.itemGOs)
			{
				UIMapListItem uimapListItem = (UIMapListItem)uiitem;
				UIQuickTravel.instance.itemGOpool.Release(uimapListItem.gameObject);
			}
			UIQuickTravel.instance.itemGOs.Clear();
		}
		RegionData regionData = (from x in Session.MyPlayerData.regionList
		where x.ID == UIQuickTravel.FilterRegion
		select x).FirstOrDefault<RegionData>();
		UIQuickTravel.instance.title.text = ((regionData != null) ? regionData.Name : "Battleon");
		UIQuickTravel.instance.InitComplete();
	}

	// Token: 0x06003773 RID: 14195 RVA: 0x00182FC8 File Offset: 0x001811C8
	public void InitComplete()
	{
		this.itemGOs = new List<UIItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		base.gameObject.SetActive(false);
		this.container = this.itemGOprefab.transform.parent;
		this.refresh();
	}

	// Token: 0x06003774 RID: 14196 RVA: 0x00183028 File Offset: 0x00181228
	private void refresh()
	{
		foreach (UIItem uiitem in this.itemGOs)
		{
			UIMapListItem uimapListItem = (UIMapListItem)uiitem;
			this.itemGOpool.Release(uimapListItem.gameObject);
		}
		this.itemGOs.Clear();
		foreach (AreaData ad in (from x in Session.MyPlayerData.areaList
		where x.regionID == UIQuickTravel.FilterRegion
		select x).ToList<AreaData>())
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIMapListItem component = gameObject.GetComponent<UIMapListItem>();
			component.Load(ad);
			component.Clicked += this.OnItemClicked;
			this.itemGOs.Add(component);
		}
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		base.gameObject.SetActive(true);
	}

	// Token: 0x06003775 RID: 14197 RVA: 0x00183184 File Offset: 0x00181384
	private void OnItemClicked(UIItem item)
	{
		UIMapListItem uimapListItem = (UIMapListItem)item;
		if (uimapListItem.IsAvailable())
		{
			AudioManager.PlaySfx("UI_RespawnOrTeleport");
			Game.Instance.SendAreaJoinRequest(uimapListItem.area.id, false, false);
			return;
		}
		Notification.ShowText("Explore the area to unlock it in travel menu.", 3f);
	}

	// Token: 0x0400357D RID: 13693
	public UIScrollView scrollview;

	// Token: 0x0400357E RID: 13694
	public UITable table;

	// Token: 0x0400357F RID: 13695
	public UIGrid grid;

	// Token: 0x04003580 RID: 13696
	public UILabel title;

	// Token: 0x04003581 RID: 13697
	public GameObject itemGOprefab;

	// Token: 0x04003582 RID: 13698
	private Transform container;

	// Token: 0x04003583 RID: 13699
	private List<UIItem> itemGOs;

	// Token: 0x04003584 RID: 13700
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04003585 RID: 13701
	private static UIQuickTravel instance;

	// Token: 0x04003586 RID: 13702
	public static int FilterRegion = 1;
}
