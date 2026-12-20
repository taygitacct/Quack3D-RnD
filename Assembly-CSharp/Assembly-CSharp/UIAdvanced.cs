using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x0200060E RID: 1550
public class UIAdvanced : MonoBehaviour
{
	// Token: 0x06002722 RID: 10018 RVA: 0x000E69BC File Offset: 0x000E4BBC
	public void DeleteAccountFirstClick()
	{
		Confirmation.Show("Account Deletion", "Deleting your account is permanent and ALL characters, purchases, and data will be lost. This cannot be reverted. Are you sure you want to delete your account?", new Action<bool>(this.DeleteAccountConfirmation), false, true, false);
	}

	// Token: 0x06002723 RID: 10019 RVA: 0x000E69DC File Offset: 0x000E4BDC
	private void DeleteAccountConfirmation(bool a)
	{
		if (a)
		{
			if (PlayerPrefs.GetInt("LastLoginMethod") == 1)
			{
				string text = Util.Base64Decode(PlayerPrefs.GetString("PASSWORDENCODE"));
				ConfirmationTextField.Show("Confirmation", "We are sad to see you go. Type your password below to permanently delete your account and its information.", new Action<bool>(this.onDeleteConfirmed), text, " ", true, text.Length);
				return;
			}
			ConfirmationTextField.Show("Confirmation", "We are sad to see you go. Type DELETE below to permanently delete your account and its information.", new Action<bool>(this.onDeleteConfirmed), "DELETE");
		}
	}

	// Token: 0x06002724 RID: 10020 RVA: 0x000E6A52 File Offset: 0x000E4C52
	private void onDeleteConfirmed(bool b)
	{
		if (b)
		{
			this.deleteAccount.gameObject.SetActive(false);
			this.accountSectionTitle.SetActive(false);
			Loader.show("Good luck and keep Battling On!", 0f);
			base.StartCoroutine(this.DeletionWaiter());
		}
	}

	// Token: 0x06002725 RID: 10021 RVA: 0x000E6A90 File Offset: 0x000E4C90
	private IEnumerator DeletionWaiter()
	{
		yield return base.StartCoroutine(this.DeleteUser());
		yield break;
	}

	// Token: 0x06002726 RID: 10022 RVA: 0x000E6A9F File Offset: 0x000E4C9F
	private IEnumerator DeleteUser()
	{
		WebApiRequestUserDelete request = new WebApiRequestUserDelete(Session.Account.UserID, Session.Account.strToken);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/UserDelete", request.GetWWWForm()))
		{
			string errorTitle = "Failed to delete user";
			string friendlyMsg = "Remote server could not be reached!";
			string customContext = "User ID: " + Session.Account.UserID.ToString();
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			Debug.Log("WWW Ok!: " + www.downloadHandler.text);
			AEC.getInstance().sendRequest(new RequestDisconnect());
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x040024FA RID: 9466
	public UIScrollView scrollView;

	// Token: 0x040024FB RID: 9467
	public UIButton deleteAccount;

	// Token: 0x040024FC RID: 9468
	public GameObject accountSectionTitle;
}
