using System;
using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000048 RID: 72
public class FBWindowsFriendsManager : MonoBehaviour
{
	// Token: 0x060001E8 RID: 488 RVA: 0x0000D8A9 File Offset: 0x0000BAA9
	public void Button_OpenReceivedInvitations()
	{
		if (FB.IsLoggedIn)
		{
			FB.OpenFriendFinderDialog(new FacebookDelegate<IGamingServicesFriendFinderResult>(this.OpenFriendsDialogCallBack));
			return;
		}
		this.Logger.DebugWarningLog("Login First");
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0000D8D4 File Offset: 0x0000BAD4
	private void OpenFriendsDialogCallBack(IGamingServicesFriendFinderResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog("Friends Dialog openned succesflly");
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0000D900 File Offset: 0x0000BB00
	public void Button_GetFriendFinderInvitations()
	{
		if (FB.IsLoggedIn)
		{
			FB.GetFriendFinderInvitations(new FacebookDelegate<IFriendFinderInvitationResult>(this.GetFriendFinderInvitationsCallback));
			return;
		}
		this.Logger.DebugWarningLog("Login First");
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000D92C File Offset: 0x0000BB2C
	private void GetFriendFinderInvitationsCallback(IFriendFinderInvitationResult receivedInvitations)
	{
		this.Logger.DebugLog("Processing received invitations...");
		if (FB.IsLoggedIn)
		{
			foreach (object obj in this.ReceivedInvitationsPanelTransform)
			{
				UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
			if (receivedInvitations.Error != null)
			{
				this.Logger.DebugErrorLog(receivedInvitations.Error);
				return;
			}
			if (receivedInvitations.Invitations.Count <= 0)
			{
				this.Logger.DebugLog("No invitations received.");
				return;
			}
			using (IEnumerator<FriendFinderInviation> enumerator2 = receivedInvitations.Invitations.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					FriendFinderInviation item = enumerator2.Current;
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ShowReceivedInvitation);
					gameObject.transform.SetParent(this.ReceivedInvitationsPanelTransform, false);
					gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
					Button button = gameObject.GetComponent<Button>();
					button.onClick.AddListener(delegate()
					{
						button.interactable = false;
						FB.DeleteFriendFinderInvitation(item.Id, new FacebookDelegate<IFriendFinderInvitationResult>(this.DeleteFriendFinderInvitationCallback));
					});
					gameObject.GetComponentInChildren<Text>().text = string.Concat(new string[]
					{
						"ApplicationName: ",
						item.ApplicationName,
						"\nFrom: ",
						item.FromName,
						"\nTo: ",
						item.ToName,
						"\nMessage: ",
						item.Message,
						"\nTime: ",
						item.CreatedTime
					});
				}
				return;
			}
		}
		this.Logger.DebugWarningLog("Login First");
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000DB40 File Offset: 0x0000BD40
	private void DeleteFriendFinderInvitationCallback(IFriendFinderInvitationResult receivedInvitations)
	{
		if (receivedInvitations.Error != null)
		{
			this.Logger.DebugErrorLog(receivedInvitations.Error);
		}
		else
		{
			this.Logger.DebugLog("Inviation deleted succesfully. Give a reward at this point if you want.");
		}
		this.Button_GetFriendFinderInvitations();
	}

	// Token: 0x0400017F RID: 383
	public FBWindowsLogsManager Logger;

	// Token: 0x04000180 RID: 384
	public Transform ReceivedInvitationsPanelTransform;

	// Token: 0x04000181 RID: 385
	public GameObject ShowReceivedInvitation;
}
