using System;
using UnityEngine;

// Token: 0x02000757 RID: 1879
public class UIInventoryFriendRequest : UIItem
{
	// Token: 0x0600366D RID: 13933 RVA: 0x0017E648 File Offset: 0x0017C848
	public void Init(IMessage request)
	{
		this.friendRequest = request;
		this.NameLabel.text = this.friendRequest.GetName();
		this.InfoLabel.text = this.friendRequest.GetMessage();
	}

	// Token: 0x0600366E RID: 13934 RVA: 0x0017E67D File Offset: 0x0017C87D
	protected override void OnClick()
	{
		if (this.friendRequest is ResponseFriend)
		{
			this.RequestClick();
			return;
		}
		if (this.friendRequest is ResponseSummon)
		{
			this.GotoClick();
		}
	}

	// Token: 0x0600366F RID: 13935 RVA: 0x0017E6A6 File Offset: 0x0017C8A6
	private void RequestClick()
	{
		Confirmation.Show("Friend Request", "Add " + this.friendRequest.GetName() + " as a friend?", delegate(bool b)
		{
			RequestFriendAdd requestFriendAdd = new RequestFriendAdd();
			requestFriendAdd.FriendID = this.friendRequest.GetID();
			requestFriendAdd.Confirm = b;
			Session.MyPlayerData.friendRequests.Remove(this.friendRequest);
			Game.Instance.aec.sendRequest(requestFriendAdd);
			UnityEngine.Object.Destroy(base.gameObject);
		}, false, true, false);
	}

	// Token: 0x06003670 RID: 13936 RVA: 0x0017E6DC File Offset: 0x0017C8DC
	private void GotoClick()
	{
		ResponseSummon response = (ResponseSummon)this.friendRequest;
		Confirmation.Show("Go To Friend", "Go to " + this.friendRequest.GetName() + " now?", delegate(bool b)
		{
			if (b)
			{
				Game.Instance.SendGotoRequest(response.FriendID, "");
			}
			Session.MyPlayerData.friendRequests.Remove(this.friendRequest);
			UnityEngine.Object.Destroy(this.gameObject);
		}, false, true, false);
	}

	// Token: 0x04003461 RID: 13409
	private IMessage friendRequest;
}
