using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200077E RID: 1918
public class UIRegions : UIMenuWindow
{
	// Token: 0x0600377A RID: 14202 RVA: 0x00183228 File Offset: 0x00181428
	public static void Toggle()
	{
		if (UIRegions.instance == null)
		{
			UIRegions.Show();
			return;
		}
		UIRegions.instance.Close();
	}

	// Token: 0x0600377B RID: 14203 RVA: 0x00183248 File Offset: 0x00181448
	public static void Show()
	{
		if (!UIRegions.CheckAccess())
		{
			return;
		}
		if (UIRegions.instance == null)
		{
			Session.MyPlayerData.LoadQuestAreas();
			UIRegions.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Regions"), UIManager.Instance.transform).GetComponent<UIRegions>();
			UIRegions.instance.Init();
			WorldMap.Show();
		}
		UIRegions.instance.refresh();
	}

	// Token: 0x0600377C RID: 14204 RVA: 0x001832B0 File Offset: 0x001814B0
	private void OnEnable()
	{
		if (UIRegions.instance != null)
		{
			WorldMap.instance.ResetMap();
		}
	}

	// Token: 0x0600377D RID: 14205 RVA: 0x001832CC File Offset: 0x001814CC
	private static bool CheckAccess()
	{
		if (Entities.Instance.me.Level < 3)
		{
			MessageBox.Show("Travel", "Travel is available starting at Level " + 3.ToString() + "!", null);
			return false;
		}
		return true;
	}

	// Token: 0x0600377E RID: 14206 RVA: 0x00183314 File Offset: 0x00181514
	protected override void Init()
	{
		base.Init();
		this.itemGOs = new List<UIRegionListItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		base.gameObject.SetActive(false);
		this.container = this.itemGOprefab.transform.parent;
		Session.MyPlayerData.AreasReceived += this.MyPlayerData_AreasReceived;
	}

	// Token: 0x0600377F RID: 14207 RVA: 0x00183388 File Offset: 0x00181588
	private void MyPlayerData_AreasReceived()
	{
		this.refresh();
	}

	// Token: 0x06003780 RID: 14208 RVA: 0x00183390 File Offset: 0x00181590
	private void refresh()
	{
		if (Session.MyPlayerData.regionList == null)
		{
			Game.Instance.SendMapsListRequest();
			return;
		}
		foreach (UIRegionListItem uiregionListItem in this.itemGOs)
		{
			this.itemGOpool.Release(uiregionListItem.gameObject);
		}
		this.itemGOs.Clear();
		foreach (RegionData rd in Session.MyPlayerData.regionList)
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIRegionListItem component = gameObject.GetComponent<UIRegionListItem>();
			component.Load(rd);
			component.Clicked += this.OnItemClicked;
			this.itemGOs.Add(component);
		}
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		base.gameObject.SetActive(true);
	}

	// Token: 0x06003781 RID: 14209 RVA: 0x001834D4 File Offset: 0x001816D4
	private void OnItemClicked(UIItem item)
	{
		UIQuickTravel.FilterRegion = ((UIRegionListItem)item).region.ID;
		UIQuickTravel.Show();
	}

	// Token: 0x06003782 RID: 14210 RVA: 0x001834F0 File Offset: 0x001816F0
	protected override void Destroy()
	{
		if (WorldMap.instance != null)
		{
			UnityEngine.Object.Destroy(WorldMap.instance.gameObject);
		}
		Session.MyPlayerData.AreasReceived -= this.MyPlayerData_AreasReceived;
		base.Destroy();
		UIRegions.instance = null;
	}

	// Token: 0x0400358C RID: 13708
	private const int Level_Restriction = 3;

	// Token: 0x0400358D RID: 13709
	public UIScrollView scrollview;

	// Token: 0x0400358E RID: 13710
	public UITable table;

	// Token: 0x0400358F RID: 13711
	public UIGrid grid;

	// Token: 0x04003590 RID: 13712
	public UILabel title;

	// Token: 0x04003591 RID: 13713
	public GameObject itemGOprefab;

	// Token: 0x04003592 RID: 13714
	private Transform container;

	// Token: 0x04003593 RID: 13715
	private List<UIRegionListItem> itemGOs;

	// Token: 0x04003594 RID: 13716
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04003595 RID: 13717
	private static UIRegions instance;
}
