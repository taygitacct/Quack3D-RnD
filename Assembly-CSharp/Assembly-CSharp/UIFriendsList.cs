using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200066C RID: 1644
public class UIFriendsList : UIMenuWindow
{
	// Token: 0x06002C38 RID: 11320 RVA: 0x00119071 File Offset: 0x00117271
	public static void Toggle()
	{
		if (UIFriendsList.instance == null)
		{
			UIFriendsList.Show();
			return;
		}
		UIFriendsList.instance.Close();
	}

	// Token: 0x06002C39 RID: 11321 RVA: 0x00119090 File Offset: 0x00117290
	public static void Show()
	{
		if (UIFriendsList.instance == null)
		{
			UIFriendsList.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UIFriendsList"), UIManager.Instance.transform).GetComponent<UIFriendsList>();
			UIFriendsList.instance.Init();
		}
	}

	// Token: 0x06002C3A RID: 11322 RVA: 0x001190CC File Offset: 0x001172CC
	protected override void Init()
	{
		base.Init();
		UIEventListener uieventListener = UIEventListener.Get(this.btnSummon.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSummonClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnFriendRequests.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnRequestsClick));
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIInventoryFriend>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		this.detail.gameObject.SetActive(false);
		this.btnFriendRequests.isEnabled = (Session.MyPlayerData.friendRequests.Count > 0);
		if (PlayerPrefs.HasKey("CurrentServer"))
		{
			string @string = PlayerPrefs.GetString("CurrentServer");
			if (!string.IsNullOrEmpty(@string))
			{
				this.ServerStatus.text = "Your Server - " + @string;
			}
		}
	}

	// Token: 0x06002C3B RID: 11323 RVA: 0x001191E4 File Offset: 0x001173E4
	private void OnEnable()
	{
		Session.MyPlayerData.FriendsUpdated += this.UpdatedFriends;
		Game.Instance.SendFriendListRequest();
		if (this.btnFriendRequests.GetComponent<UINotificationIcon>() != null)
		{
			this.btnFriendRequests.GetComponent<UINotificationIcon>().ShouldIBeOn();
		}
	}

	// Token: 0x06002C3C RID: 11324 RVA: 0x00119235 File Offset: 0x00117435
	private void OnDisable()
	{
		Session.MyPlayerData.FriendsUpdated -= this.UpdatedFriends;
	}

	// Token: 0x06002C3D RID: 11325 RVA: 0x0011924D File Offset: 0x0011744D
	public void UpdatedFriends()
	{
		if (this.selected != null && Session.MyPlayerData.friendsList.IndexOf(this.selected.Friend) < 0)
		{
			this.selected = null;
		}
		this.refresh();
	}

	// Token: 0x06002C3E RID: 11326 RVA: 0x00119288 File Offset: 0x00117488
	public void refresh()
	{
		foreach (UIInventoryFriend uiinventoryFriend in this.itemGOs)
		{
			uiinventoryFriend.gameObject.transform.SetAsLastSibling();
			this.itemGOpool.Release(uiinventoryFriend.gameObject);
			uiinventoryFriend.Clicked -= this.OnFriendClicked;
		}
		this.itemGOs.Clear();
		foreach (FriendData friend in (from x in Session.MyPlayerData.friendsList
		orderby x.ServerID descending
		select x).ThenBy((FriendData y) => y.strName).ToList<FriendData>())
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIInventoryFriend component = gameObject.GetComponent<UIInventoryFriend>();
			component.Init(friend);
			component.Clicked += this.OnFriendClicked;
			this.itemGOs.Add(component);
		}
		this.grid.Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x06002C3F RID: 11327 RVA: 0x00119414 File Offset: 0x00117614
	private void OnFriendClicked(UIItem si)
	{
		if (this.selected != null)
		{
			this.selected.Selected = false;
		}
		this.selectFriend(si as UIInventoryFriend);
	}

	// Token: 0x06002C40 RID: 11328 RVA: 0x0011943C File Offset: 0x0011763C
	private void selectFriend(UIInventoryFriend f)
	{
		this.selected = f;
		this.selected.Selected = true;
		this.detail.gameObject.SetActive(true);
		this.detail.Init(f.Friend);
		f.Selected = true;
	}

	// Token: 0x06002C41 RID: 11329 RVA: 0x0011947A File Offset: 0x0011767A
	public void OnSummonClick(GameObject go)
	{
		UISummonWord.Show();
	}

	// Token: 0x06002C42 RID: 11330 RVA: 0x00119481 File Offset: 0x00117681
	public void OnRequestsClick(GameObject go)
	{
		UIFriendRequests.Show();
	}

	// Token: 0x04002A1E RID: 10782
	public UIButton btnSummon;

	// Token: 0x04002A1F RID: 10783
	public UIButton btnSummonJoin;

	// Token: 0x04002A20 RID: 10784
	public UIButton btnFriendRequests;

	// Token: 0x04002A21 RID: 10785
	public UILabel BtnFriendRequestsLabel;

	// Token: 0x04002A22 RID: 10786
	public UILabel ServerStatus;

	// Token: 0x04002A23 RID: 10787
	public UISprite BtnFriendRequestsSprite;

	// Token: 0x04002A24 RID: 10788
	public UISprite BtnFriendRequestsSprite2;

	// Token: 0x04002A25 RID: 10789
	private static UIFriendsList instance;

	// Token: 0x04002A26 RID: 10790
	public UIFriendDetail detail;

	// Token: 0x04002A27 RID: 10791
	public GameObject itemGOprefab;

	// Token: 0x04002A28 RID: 10792
	private Transform container;

	// Token: 0x04002A29 RID: 10793
	private List<UIInventoryFriend> itemGOs;

	// Token: 0x04002A2A RID: 10794
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002A2B RID: 10795
	public UIGrid grid;

	// Token: 0x04002A2C RID: 10796
	private UIInventoryFriend selected;
}
