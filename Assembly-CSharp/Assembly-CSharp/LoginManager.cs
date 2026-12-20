using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.CrashReportHandler;
using UnityEngine.Networking;

// Token: 0x02000318 RID: 792
public class LoginManager : MonoBehaviour
{
	// Token: 0x17000367 RID: 871
	// (get) Token: 0x06001A1E RID: 6686 RVA: 0x000A6DFC File Offset: 0x000A4FFC
	public static LoginManager Instance
	{
		get
		{
			return LoginManager.instance;
		}
	}

	// Token: 0x06001A1F RID: 6687 RVA: 0x000A6E03 File Offset: 0x000A5003
	public static void Initialize()
	{
		LoginManager.instance = new GameObject("LoginManager").AddComponent<LoginManager>();
	}

	// Token: 0x06001A20 RID: 6688 RVA: 0x000A6E19 File Offset: 0x000A5019
	public static void LoginAQ3D(string email, string password)
	{
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginManager_AttemptLoginAQ3D);
		LoginManager.instance.StartCoroutine(LoginManager.instance.LoginAQ3DRoutine(email, password));
	}

	// Token: 0x06001A21 RID: 6689 RVA: 0x000A6E3E File Offset: 0x000A503E
	private IEnumerator LoginAQ3DRoutine(string email, string password)
	{
		Loader.show("Logging in with AQ3D Account...", 0f);
		WebApiRequestLoginAQ3D request = new WebApiRequestLoginAQ3D(email, password);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL_ForceSecure + "/Game/LoginAQ3D", request.GetWWWForm()))
		{
			string errorTitle = "Login Error";
			string friendlyMsg = "There was an error with login. Please check your connection or try again later.";
			string customContext = "Email: " + email;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				friendlyMsg = "The login server is currently experiencing issues. Please try again later.";
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				friendlyMsg = "There was an error connecting to the login server. The login server may currently be offline. Please check your connection or try again later.";
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					WebApiResponseLoginAQ3D webApiResponseLoginAQ3D = JsonConvert.DeserializeObject<WebApiResponseLoginAQ3D>(www.downloadHandler.text);
					if (webApiResponseLoginAQ3D.HasStandardErrorActions())
					{
						yield break;
					}
					DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginManager_ResponseSuccessLoginAQ3D);
					PlayerPrefs.SetInt("HasAQ3DAccount", webApiResponseLoginAQ3D.Account.UserID);
					PlayerPrefs.SetInt("LastLoginMethod", 1);
					PlayerPrefs.Save();
					Session.Account = webApiResponseLoginAQ3D.Account;
					Session.IsGuest = false;
					Session.IsReconnectable = true;
					LoginManager.LoginSuccess();
				}
				catch (Exception ex)
				{
					LoginManager.LoginFailed();
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06001A22 RID: 6690 RVA: 0x000A6E54 File Offset: 0x000A5054
	public static void LoginFacebook()
	{
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginManager_AttemptLoginFacebook);
		LoginManager.instance.StartCoroutine(LoginManager.instance.LoginFacebookRoutine(0));
	}

	// Token: 0x06001A23 RID: 6691 RVA: 0x000A6E78 File Offset: 0x000A5078
	private IEnumerator LoginFacebookRoutine(int acceptedTerms)
	{
		Loader.show("Logging in with Facebook...", 0f);
		string guestToken = LoginManager.HasGuestGuid() ? LoginManager.GetGuestGuid() : "";
		string linkSource = "";
		if (PlayerPrefs.HasKey("LINKSOURCE"))
		{
			linkSource = PlayerPrefs.GetString("LINKSOURCE");
		}
		WebApiRequestLoginFacebook request = new WebApiRequestLoginFacebook(FBManager.FacebookAccessToken, FBManager.FacebookAuthenticationToken, guestToken, LoginManager.GetAQ3DUserID(), FBManager.AQ3DIntention, FBManager.VerifiedAQ3DEmail, FBManager.VerifiedAQ3DPassword, linkSource, acceptedTerms);
		FBManager.AQ3DIntention = 0;
		FBManager.VerifiedAQ3DEmail = "";
		FBManager.VerifiedAQ3DPassword = "";
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL_ForceSecure + "/Game/LoginFacebook", request.GetWWWForm()))
		{
			string errorTitle = "Login Facebook Failed!";
			string friendlyMsg = "Unable to login with Facebook. Please try again or contact support at " + Main.SupportURL;
			string customContext = "UserID: " + LoginManager.GetAQ3DUserID().ToString();
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					WebApiResponseLoginFacebook webApiResponseLoginFacebook = JsonConvert.DeserializeObject<WebApiResponseLoginFacebook>(www.downloadHandler.text);
					if (webApiResponseLoginFacebook.HasStandardErrorActions())
					{
						yield break;
					}
					if (webApiResponseLoginFacebook.HasError(WebApiResponseLoginFacebook.FacebookError_InvalidAccessToken))
					{
						BusyDialog.Close();
						Loader.close();
						Debug.LogError("Invalid facebook access token, retrying!");
						FBManager.Logout();
						FBManager.Login();
						Debug.LogError("Invalid facebook access after retry");
						yield break;
					}
					if (webApiResponseLoginFacebook.HasError(WebApiResponseLoginFacebook.FacebookError_GraphDidNotReturnValidEmail))
					{
						BusyDialog.Close();
						Loader.close();
						Debug.LogError("Graph did not return valid email, reprompting!");
						FBManager.Logout();
						FBManager.FacebookEmailPermissionFailedOnLogin();
						yield break;
					}
					if (webApiResponseLoginFacebook.HasError(WebApiResponseLoginFacebook.FacebookError_AskUserIntentionForAQ3DAccount))
					{
						BusyDialog.Close();
						Loader.close();
						Debug.LogError("Facebook ask user intention");
						FBManager.AskIntentionForAQ3DAccount(webApiResponseLoginFacebook.CharacterName);
					}
					else if (webApiResponseLoginFacebook.HasError(WebApiResponseLoginFacebook.FacebookError_HasNotAcceptedTOS))
					{
						UIAcceptTerms.Show(new UIAcceptTerms.onAcceptedTerms(this.acceptedTermsFB));
						Debug.LogError("Facebook: has not accepted TOS");
						Loader.close();
						yield break;
					}
					DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginManager_ResponseSuccessLoginFacebook);
					PlayerPrefs.SetInt("LastLoginMethod", 2);
					PlayerPrefs.Save();
					Session.Account = webApiResponseLoginFacebook.Account;
					Session.IsGuest = false;
					Session.IsReconnectable = true;
					LoginManager.LoginSuccess();
				}
				catch (Exception ex)
				{
					LoginManager.LoginFailed();
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, request.GetWWWForm(), customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06001A24 RID: 6692 RVA: 0x000A6E8E File Offset: 0x000A508E
	private void acceptedTermsFB()
	{
		LoginManager.instance.StartCoroutine(LoginManager.instance.LoginFacebookRoutine(1));
	}

	// Token: 0x06001A25 RID: 6693 RVA: 0x000A6EA6 File Offset: 0x000A50A6
	public static void LoginGuest()
	{
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginManager_AttemptLoginGuest);
		LoginManager.instance.StartCoroutine(LoginManager.instance.LoginGuestRoutine(0));
	}

	// Token: 0x06001A26 RID: 6694 RVA: 0x000A6ECA File Offset: 0x000A50CA
	private IEnumerator LoginGuestRoutine(int acceptedTerms)
	{
		Loader.show("Logging in as Guest...", 0f);
		string linkSource = "";
		if (PlayerPrefs.HasKey("LINKSOURCE"))
		{
			linkSource = PlayerPrefs.GetString("LINKSOURCE");
		}
		WebApiRequestLoginGuest request = new WebApiRequestLoginGuest(LoginManager.GetGuestGuid(), linkSource, acceptedTerms);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL_ForceSecure + "/Game/LoginGuest", request.GetWWWForm()))
		{
			string errorTitle = "Login Guest Failed!";
			string friendlyMsg = "Unable to login as a Guest. Please try again or contact support at " + Main.SupportURL;
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					WebApiResponseLoginGuest webApiResponseLoginGuest = JsonConvert.DeserializeObject<WebApiResponseLoginGuest>(www.downloadHandler.text);
					if (webApiResponseLoginGuest.HasStandardErrorActions())
					{
						yield break;
					}
					if (webApiResponseLoginGuest.HasError(WebApiResponseLoginGuest.GuestError_HasNotAcceptedTOS))
					{
						UIAcceptTerms.Show(new UIAcceptTerms.onAcceptedTerms(this.acceptedTermsGuest));
						Loader.close();
						yield break;
					}
					DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginManager_ResponseSuccessLoginGuest);
					PlayerPrefs.SetInt("LastLoginMethod", 3);
					PlayerPrefs.Save();
					Session.Account = webApiResponseLoginGuest.Account;
					Session.IsGuest = true;
					Session.IsReconnectable = true;
					LoginManager.LoginSuccess();
				}
				catch (Exception ex)
				{
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
					LoginManager.LoginFailed();
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06001A27 RID: 6695 RVA: 0x000A6EE0 File Offset: 0x000A50E0
	private void acceptedTermsGuest()
	{
		LoginManager.instance.StartCoroutine(LoginManager.instance.LoginGuestRoutine(1));
	}

	// Token: 0x06001A28 RID: 6696 RVA: 0x000A6EF8 File Offset: 0x000A50F8
	public static void LoginApple(string idToken)
	{
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginManager_AttemptLoginApple);
		LoginManager.instance.StartCoroutine(LoginManager.instance.LoginAppleRoutine(idToken, 0));
	}

	// Token: 0x06001A29 RID: 6697 RVA: 0x000A6F1D File Offset: 0x000A511D
	private IEnumerator LoginAppleRoutine(string idToken, int acceptedTerms)
	{
		Loader.show("Logging in with Apple...", 0f);
		string text = "";
		this.cachedAppleID = idToken;
		if (PlayerPrefs.HasKey("LINKSOURCE"))
		{
			text = PlayerPrefs.GetString("LINKSOURCE");
		}
		Debug.Log("Login idToken: " + idToken + " linkSource: " + text);
		WebApiRequestLoginApple request = new WebApiRequestLoginApple(idToken, text, acceptedTerms);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL_ForceSecure + "/Game/LoginApple", request.GetWWWForm()))
		{
			string errorTitle = "Login Apple Failed!";
			string friendlyMsg = "Unable to login with Apple. Please try again or contact support at " + Main.SupportURL;
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				Debug.Log("login failed");
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				Debug.Log("login failed");
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				Debug.Log("login failed: " + www.error);
				LoginManager.LoginFailed();
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					WebApiResponseLoginApple webApiResponseLoginApple = JsonConvert.DeserializeObject<WebApiResponseLoginApple>(www.downloadHandler.text);
					if (webApiResponseLoginApple.HasStandardErrorActions())
					{
						yield break;
					}
					if (webApiResponseLoginApple.HasError(WebApiResponseLoginApple.AppleError_HasNotAcceptedTOS))
					{
						UIAcceptTerms.Show(new UIAcceptTerms.onAcceptedTerms(this.acceptedTermsApple));
						Loader.close();
						yield break;
					}
					DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginManager_ResponseSuccessLoginApple);
					PlayerPrefs.SetInt("LastLoginMethod", 4);
					PlayerPrefs.Save();
					Session.Account = webApiResponseLoginApple.Account;
					Session.AppleUserHasAQ3DLogin = webApiResponseLoginApple.HasLoginAQ3D;
					Session.IsGuest = false;
					Session.IsReconnectable = true;
					LoginManager.LoginSuccess();
				}
				catch (Exception ex)
				{
					Debug.Log("login failed: " + ex.Message + " www.txt: " + www.downloadHandler.text);
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
					LoginManager.LoginFailed();
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06001A2A RID: 6698 RVA: 0x000A6F3A File Offset: 0x000A513A
	private void acceptedTermsApple()
	{
		LoginManager.instance.StartCoroutine(LoginManager.instance.LoginAppleRoutine(this.cachedAppleID, 1));
	}

	// Token: 0x06001A2B RID: 6699 RVA: 0x000A6F58 File Offset: 0x000A5158
	public void Reset()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x000A6F60 File Offset: 0x000A5160
	public static string GetGuestGuid()
	{
		if (PlayerPrefs.HasKey("GUESTGUID"))
		{
			return PlayerPrefs.GetString("GUESTGUID");
		}
		string text = Guid.NewGuid().ToString();
		PlayerPrefs.SetString("GUESTGUID", text);
		PlayerPrefs.Save();
		LoginManager.firstGuestSession = true;
		return text;
	}

	// Token: 0x06001A2D RID: 6701 RVA: 0x000A6FAF File Offset: 0x000A51AF
	public static bool HasGuestGuid()
	{
		return PlayerPrefs.HasKey("GUESTGUID");
	}

	// Token: 0x06001A2E RID: 6702 RVA: 0x000A6FBB File Offset: 0x000A51BB
	public static bool HasAQ3DAccount()
	{
		return PlayerPrefs.HasKey("HasAQ3DAccount");
	}

	// Token: 0x06001A2F RID: 6703 RVA: 0x000A6FC7 File Offset: 0x000A51C7
	public static int GetAQ3DUserID()
	{
		if (LoginManager.HasAQ3DAccount())
		{
			return PlayerPrefs.GetInt("HasAQ3DAccount");
		}
		return 0;
	}

	// Token: 0x06001A30 RID: 6704 RVA: 0x000A6FDC File Offset: 0x000A51DC
	public static bool HasRealAccount()
	{
		return (PlayerPrefs.HasKey("USERNAME") && PlayerPrefs.HasKey("PASSWORDENCODE")) || PlayerPrefs.HasKey("GUESTGUIDCONVERTED") || PlayerPrefs.HasKey("FBAT");
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x000A700E File Offset: 0x000A520E
	public static void LoginSuccess()
	{
		CrashReportHandler.SetUserMetadata("aq3dUserId", Session.Account.UserID.ToString());
		LoginManager.instance.StartCoroutine(LoginManager.instance.DownloadData());
	}

	// Token: 0x06001A32 RID: 6706 RVA: 0x000A703E File Offset: 0x000A523E
	public static void LoginFailed()
	{
		BusyDialog.Close();
		Loader.close();
	}

	// Token: 0x06001A33 RID: 6707 RVA: 0x000A704A File Offset: 0x000A524A
	private IEnumerator DownloadData()
	{
		if (Session.Account == null)
		{
			yield break;
		}
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Login_Success);
		Loader.show("Loading Spells...", 0f);
		yield return WebAPI.Get<Dictionary<int, List<EffectVersion>>>("/Game/GetEffectTemplates", "Failed to load effect templates.", delegate(Dictionary<int, List<EffectVersion>> callback)
		{
			EffectTemplates.Init(callback);
		}, delegate(float progress)
		{
			Loader.show("Loading Spells...", 0.33f + progress / 3f);
		});
		yield return WebAPI.Get<Dictionary<int, List<SpellVersion>>>("/Game/GetEntitySpellTemplates", "Failed to load entity spell templates.", delegate(Dictionary<int, List<SpellVersion>> callback)
		{
			SpellTemplates.Init(callback);
		}, delegate(float progress)
		{
			Loader.show("Loading Spells...", 0.33f + progress / 3f);
		});
		yield return WebAPI.Get<List<MachineSpellTemplate>>("/Game/GetMachineSpellTemplates", "Failed to load machine spell templates.", delegate(List<MachineSpellTemplate> callback)
		{
			MachineSpellTemplates.Init(callback);
		}, delegate(float progress)
		{
			Loader.show("Loading Spells...", 0.66f + progress / 3f);
		});
		yield return WebAPI.Get<StyleCollection>("/Game/GetStyleCollection", "Failed to load style collection.", delegate(StyleCollection callback)
		{
			StylesUtil.Init(callback);
		}, null);
		yield return WebAPI.Get<List<SheathType>>("/Game/GetSheathTypes", "Failed to retrieve sheath types.", delegate(List<SheathType> callback)
		{
			Sheathing.Instance.AddSheatheTypes(callback);
		}, null);
		yield return WebAPI.Get<Dictionary<int, Item>>("/Game/GetDailyRewards", "Failed to retrieve daily rewards.", delegate(Dictionary<int, Item> callback)
		{
			DailyRewards.Init(callback);
		}, null);
		yield return WebAPI.Get<Dictionary<int, ComColor>>("/Game/GetColors", "Failed to load color palette.", delegate(Dictionary<int, ComColor> callback)
		{
			Colors.Init(callback);
		}, null);
		yield return WebAPI.Get<ComEmoteData>("/Game/GetEmoteData", "Failed to load emote data.", delegate(ComEmoteData emoteData)
		{
			Emotes.AddEmoteData(emoteData);
		}, null);
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Login_TemplatesDownloaded);
		Loader.show("Loading Assets...", 0f);
		AssetBundleManager.UnloadAll();
		foreach (KeyValuePair<string, BundleInfo> keyValuePair in Session.Account.bundles)
		{
			string name = keyValuePair.Key;
			BundleInfo value = keyValuePair.Value;
			AssetBundleLoader requestBundle = AssetBundleManager.LoadAssetBundle(value, null);
			while (!requestBundle.isDone)
			{
				Loader.show("Loading " + name + "...", requestBundle.GetProgress());
				yield return null;
			}
			if (!string.IsNullOrEmpty(requestBundle.Error))
			{
				MessageBoxWithDetails.Show("Load Failure", "Unable to load " + name + " asset bundle.", MessageBoxWithDetails.Type.Status, "URL: " + requestBundle.FullUrl + "\n\nError: " + requestBundle.Error, null);
				Loader.close();
				yield break;
			}
			requestBundle.Dispose();
			name = null;
			requestBundle = null;
		}
		Dictionary<string, BundleInfo>.Enumerator enumerator = default(Dictionary<string, BundleInfo>.Enumerator);
		Dictionary<string, MixerTrack> mixerTracks = new Dictionary<string, MixerTrack>();
		AssetBundleLoader requestGameBundle = AssetBundleManager.LoadAssetBundle(Session.Account.GameAssets_Bundle, null);
		yield return requestGameBundle;
		AssetBundleRequest abr = requestGameBundle.Asset.LoadAssetAsync<GameObject>("GameAudio");
		yield return abr;
		GameObject gameObject = abr.asset as GameObject;
		if (gameObject != null)
		{
			foreach (MixerTrack mixerTrack in from x in gameObject.GetComponent<SFXPlayer>().MixerTracks
			where x.Clip != null
			select x)
			{
				if (!mixerTracks.ContainsKey(mixerTrack.Name))
				{
					mixerTracks[mixerTrack.Name] = mixerTrack;
				}
			}
		}
		GameObject gameObject2 = GameObject.Find("GameAudio");
		if (gameObject2 != null)
		{
			foreach (MixerTrack mixerTrack2 in gameObject2.GetComponent<SFXPlayer>().MixerTracks)
			{
				if (!mixerTracks.ContainsKey(mixerTrack2.Name))
				{
					mixerTracks[mixerTrack2.Name] = mixerTrack2;
				}
			}
		}
		UnityEngine.Object.Destroy(gameObject2);
		AudioManager.AddTracks(mixerTracks.Values.ToList<MixerTrack>());
		Loader.close();
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Login_BundlesDownloaded);
		if ((from x in Session.Account.chars
		where !x.Value.bDeleted
		select x).Any<KeyValuePair<int, Player>>())
		{
			StateManager.Instance.LoadState("scene.charselect");
		}
		else
		{
			StateManager.Instance.LoadState("scene.charcreate");
		}
		yield break;
		yield break;
	}

	// Token: 0x06001A34 RID: 6708 RVA: 0x000A7052 File Offset: 0x000A5252
	public static void RefreshMongoData()
	{
		LoginManager.instance.StartCoroutine(LoginManager.instance.RefreshMongoRoutine());
	}

	// Token: 0x06001A35 RID: 6709 RVA: 0x000A7069 File Offset: 0x000A5269
	private IEnumerator RefreshMongoRoutine()
	{
		yield return WebAPI.Get<Dictionary<int, List<EffectVersion>>>("/Game/GetEffectTemplates", "Failed to load effect templates.", delegate(Dictionary<int, List<EffectVersion>> callback)
		{
			EffectTemplates.Init(callback);
		}, null);
		yield return WebAPI.Get<Dictionary<int, List<SpellVersion>>>("/Game/GetEntitySpellTemplates", "Failed to load entity spell templates.", delegate(Dictionary<int, List<SpellVersion>> callback)
		{
			SpellTemplates.Init(callback);
		}, null);
		yield return WebAPI.Get<List<MachineSpellTemplate>>("/Game/GetMachineSpellTemplates", "Failed to load machine spell templates.", delegate(List<MachineSpellTemplate> callback)
		{
			MachineSpellTemplates.Init(callback);
		}, null);
		yield return WebAPI.Get<StyleCollection>("/Game/GetStyleCollection", "Failed to load style collection.", delegate(StyleCollection callback)
		{
			StylesUtil.Init(callback);
		}, null);
		Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + "Mongo client data refreshed[-]");
		yield break;
	}

	// Token: 0x040013BD RID: 5053
	public static bool firstTimeLoadingLoginState = true;

	// Token: 0x040013BE RID: 5054
	public static bool firstGuestSession = false;

	// Token: 0x040013BF RID: 5055
	private string cachedAppleID;

	// Token: 0x040013C0 RID: 5056
	private static LoginManager instance;
}
