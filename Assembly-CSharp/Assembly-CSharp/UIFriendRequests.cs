using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200074D RID: 1869
public class UIFriendRequests : UIMenuWindow
{
	// Token: 0x060035E5 RID: 13797 RVA: 0x0017A2B3 File Offset: 0x001784B3
	public static void Show()
	{
		if (UIFriendRequests.instance == null)
		{
			UIFriendRequests.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UIFriendRequests"), UIManager.Instance.transform).GetComponent<UIFriendRequests>();
		}
	}

	// Token: 0x060035E6 RID: 13798 RVA: 0x0017A2E8 File Offset: 0x001784E8
	private void OnEnable()
	{
		this.grid.gameObject.SetActive(false);
		base.Init();
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIInventoryFriendRequest>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		this.Load();
	}

	// Token: 0x060035E7 RID: 13799 RVA: 0x0017A351 File Offset: 0x00178551
	public void Load()
	{
		this.refresh();
	}

	// Token: 0x060035E8 RID: 13800 RVA: 0x0017A35C File Offset: 0x0017855C
	public void refresh()
	{
		foreach (UIInventoryFriendRequest uiinventoryFriendRequest in this.itemGOs)
		{
			this.itemGOpool.Release(uiinventoryFriendRequest.gameObject);
		}
		this.itemGOs.Clear();
		foreach (IMessage request in Session.MyPlayerData.friendRequests)
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIInventoryFriendRequest component = gameObject.GetComponent<UIInventoryFriendRequest>();
			component.Init(request);
			this.itemGOs.Add(component);
		}
		this.grid.gameObject.SetActive(true);
		this.grid.repositionNow = true;
	}

	// Token: 0x040033BF RID: 13247
	private static UIFriendRequests instance;

	// Token: 0x040033C0 RID: 13248
	private static DateTime LastPull;

	// Token: 0x040033C1 RID: 13249
	public GameObject itemGOprefab;

	// Token: 0x040033C2 RID: 13250
	private Transform container;

	// Token: 0x040033C3 RID: 13251
	private List<UIInventoryFriendRequest> itemGOs;

	// Token: 0x040033C4 RID: 13252
	private UIInventoryClass selectedItem;

	// Token: 0x040033C5 RID: 13253
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x040033C6 RID: 13254
	public UIGrid grid;
}
