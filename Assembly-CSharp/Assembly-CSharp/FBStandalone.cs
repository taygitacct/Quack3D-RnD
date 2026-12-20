using System;
using System.Collections;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000589 RID: 1417
public class FBStandalone : FBManager
{
	// Token: 0x060022DE RID: 8926 RVA: 0x000CF47B File Offset: 0x000CD67B
	protected override void LoginPlatform()
	{
		if (FBManager.HasFacebookAccessToken())
		{
			LoginManager.LoginFacebook();
			return;
		}
		FBManager.RequestReadPermission();
	}

	// Token: 0x060022DF RID: 8927 RVA: 0x000CF48F File Offset: 0x000CD68F
	protected override void LogoutPlatform()
	{
		this.DeleteFacebookAccessToken();
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x000CF497 File Offset: 0x000CD697
	private IEnumerator CreateFBConnectRecordRoutine()
	{
		this.FBConnectState = SystemInfo.deviceUniqueIdentifier + "_" + Util.TokenGenerator();
		WWWForm form = new WWWForm();
		form.AddField("State", this.FBConnectState);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL_ForceSecure + "/Game/RequestFBconnect", form))
		{
			string errorTitle = "Login Facebook Failed!";
			string friendlyMsg = "Failed to connect with Facebook.";
			string customContext = "FBConnectState: " + this.FBConnectState;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			Loader.close();
			if (www.isHttpError)
			{
				friendlyMsg = "Failed to connect with Facebook. Please try again later.";
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.isNetworkError)
			{
				friendlyMsg = "Failed to connect with Facebook. Please check your connection or try again later.";
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x000CF4A8 File Offset: 0x000CD6A8
	private string GetFacebookOauthUrl(bool rerequest, string permissions)
	{
		string text = string.Concat(new string[]
		{
			"https://www.facebook.com/dialog/oauth?client_id=516395781857744&state=",
			this.FBConnectState,
			"&redirect_uri=",
			this.FB_REDIRECT,
			"&scope=",
			permissions
		});
		if (rerequest)
		{
			text += "&auth_type=rerequest";
		}
		return text;
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x000CF4FF File Offset: 0x000CD6FF
	private void PollForAccessToken()
	{
		this.newTokenReceived = false;
		this.isPolling = true;
		this.ActivePollForAccessTokenRoutine = this.PollForAccessTokenRoutine();
		base.StartCoroutine(this.ActivePollForAccessTokenRoutine);
	}

	// Token: 0x060022E3 RID: 8931 RVA: 0x000CF528 File Offset: 0x000CD728
	private IEnumerator PollForAccessTokenRoutine()
	{
		WWWForm form = new WWWForm();
		form.AddField("state", this.FBConnectState);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL_ForceSecure + "/Game/PollFBConnect", form))
		{
			string errorTitle = "Login Facebook Failed";
			string friendlyMsg = "Failed to obtain AccessToken.";
			string customContext = "FBConnectState: " + this.FBConnectState;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			try
			{
				APIResponse apiresponse = JsonConvert.DeserializeObject<APIResponse>(www.downloadHandler.text);
				if (apiresponse.Error != null)
				{
					this.isPolling = false;
					this.ActivePollForAccessTokenRoutine = null;
					throw new Exception(string.Format("result returned with error {0}", apiresponse.Error));
				}
				if (!string.IsNullOrEmpty(apiresponse.Message))
				{
					if (apiresponse.Message != "ERROR")
					{
						this.newTokenReceived = true;
						this.SaveFacebookAccessToken(apiresponse.Message);
						BusyDialog.Close();
						FBManager.rerequest = false;
						this.isPolling = false;
						this.ActivePollForAccessTokenRoutine = null;
						yield break;
					}
					throw new Exception("message was returned with error " + apiresponse.Message);
				}
			}
			catch (Exception exception)
			{
				this.isPolling = false;
				this.ActivePollForAccessTokenRoutine = null;
				Debug.LogException(exception);
				yield break;
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield return new WaitForSeconds(2.2f);
		this.PollForAccessToken();
		yield break;
		yield break;
	}

	// Token: 0x060022E4 RID: 8932 RVA: 0x000CF537 File Offset: 0x000CD737
	private void StopPollingForAccessToken()
	{
		if (this.ActivePollForAccessTokenRoutine != null)
		{
			base.StopCoroutine(this.ActivePollForAccessTokenRoutine);
			this.ActivePollForAccessTokenRoutine = null;
		}
	}

	// Token: 0x1700042D RID: 1069
	// (get) Token: 0x060022E5 RID: 8933 RVA: 0x000CF554 File Offset: 0x000CD754
	protected override string FacebookAccessTokenPlatform
	{
		get
		{
			if (PlayerPrefs.HasKey("FBAT"))
			{
				return PlayerPrefs.GetString("FBAT");
			}
			return "";
		}
	}

	// Token: 0x060022E6 RID: 8934 RVA: 0x000CF572 File Offset: 0x000CD772
	private void SaveFacebookAccessToken(string accessToken)
	{
		PlayerPrefs.SetString("FBAT", accessToken);
		PlayerPrefs.Save();
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x000CF584 File Offset: 0x000CD784
	private void DeleteFacebookAccessToken()
	{
		if (PlayerPrefs.HasKey("FBAT"))
		{
			PlayerPrefs.DeleteKey("FBAT");
			PlayerPrefs.Save();
		}
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x000CF5A1 File Offset: 0x000CD7A1
	protected override void RequestReadPermissionPlatform()
	{
		base.StartCoroutine(this.RequestReadPermissionRoutine());
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x000CF5B0 File Offset: 0x000CD7B0
	private IEnumerator RequestReadPermissionRoutine()
	{
		yield return base.StartCoroutine(this.CreateFBConnectRecordRoutine());
		BusyDialog.Show("Authenticating Facebook", true);
		BusyDialog.Instance.OnClose += this.StopPollingForAccessToken;
		Application.OpenURL(this.GetFacebookOauthUrl(FBManager.rerequest, "email"));
		this.PollForAccessToken();
		while (this.isPolling)
		{
			yield return null;
		}
		if (FBManager.HasFacebookAccessToken())
		{
			FBManager.OnReadPermission(true, "");
		}
		else
		{
			FBManager.OnReadPermission(false, "Unable to obtain Facebook access token");
		}
		yield break;
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x000CF5BF File Offset: 0x000CD7BF
	protected override void RequestPublishPermissionPlatform()
	{
		base.StartCoroutine(this.RequestPublishActionPermissionRoutine());
	}

	// Token: 0x060022EB RID: 8939 RVA: 0x000CF5CE File Offset: 0x000CD7CE
	private IEnumerator RequestPublishActionPermissionRoutine()
	{
		yield return base.StartCoroutine(this.CreateFBConnectRecordRoutine());
		BusyDialog.Show("Requesting Permission", true);
		BusyDialog.Instance.OnClose += this.StopPollingForAccessToken;
		Application.OpenURL(this.GetFacebookOauthUrl(FBManager.rerequest, "publish_actions"));
		this.newTokenReceived = false;
		this.PollForAccessToken();
		while (this.isPolling)
		{
			yield return null;
		}
		if (this.newTokenReceived)
		{
			FBManager.OnPublishPermission(true, "");
		}
		else
		{
			FBManager.OnPublishPermission(false, "Unable to obtain Facebook publish permission");
		}
		yield break;
	}

	// Token: 0x060022EC RID: 8940 RVA: 0x000CF5DD File Offset: 0x000CD7DD
	protected override void PostScreenshotPlatform(string message, byte[] screenshotData)
	{
		base.StartCoroutine(this.PostScreenshotRoutine(message, screenshotData));
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x000CF5EE File Offset: 0x000CD7EE
	private IEnumerator PostScreenshotRoutine(string message, byte[] screenshotData)
	{
		if (!FBManager.HasFacebookAccessToken())
		{
			FBManager.OnScreenshotResponse(false);
			MessageBox.Show("Facebook Required", "You must first link your account to Facebook in order to use the selfie cam!", null);
			yield break;
		}
		BusyDialog.Show("Validating Permission", false);
		using (UnityWebRequest www = UnityWebRequest.Get("https://graph.facebook.com/me/permissions?access_token=" + FBManager.FacebookAccessToken))
		{
			yield return www;
			if (www.error != null)
			{
				FBManager.OnScreenshotResponse(false);
				MessageBox.Show("Connection Problem", "Failed to communicate with Facebook, please try again!", null);
				yield break;
			}
			if (!www.downloadHandler.text.Contains("publish_actions"))
			{
				FBManager.OnScreenshotResponse(false);
				FBManager.ShowPublishPermissionConfirmation();
				yield break;
			}
		}
		UnityWebRequest www = null;
		BusyDialog.Show("Posting to Facebook", false);
		WWWForm wwwForm = new WWWForm();
		wwwForm.AddBinaryData("image", screenshotData, "Screenshot.png");
		wwwForm.AddField("name", message);
		using (UnityWebRequest www = UnityWebRequest.Post("https://graph.facebook.com/me/photos?access_token=" + FBManager.FacebookAccessToken, wwwForm))
		{
			string errorTitle = "Failed to Post Screenshot";
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, wwwForm, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				FBManager.OnScreenshotResponse(false);
				yield break;
			}
			if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, wwwForm, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				FBManager.OnScreenshotResponse(false);
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, wwwForm, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.downloadHandler.text.Contains("publish_actions"))
			{
				FBManager.OnScreenshotResponse(false);
				FBManager.ShowPublishPermissionConfirmation();
				yield break;
			}
			FBManager.OnScreenshotResponse(true);
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		www = null;
		yield break;
		yield break;
	}

	// Token: 0x04002011 RID: 8209
	private string FB_REDIRECT = Main.FBRedirectURL_ForceSecure + "/fbconnect/Aq3dFB2.html";

	// Token: 0x04002012 RID: 8210
	private string FBConnectState;

	// Token: 0x04002013 RID: 8211
	private IEnumerator ActivePollForAccessTokenRoutine;

	// Token: 0x04002014 RID: 8212
	private bool FBConnectCreatedOk;

	// Token: 0x04002015 RID: 8213
	private bool isPolling;

	// Token: 0x04002016 RID: 8214
	private bool newTokenReceived;
}
