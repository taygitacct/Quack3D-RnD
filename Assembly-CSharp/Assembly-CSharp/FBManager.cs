using System;
using Facebook.Unity;
using UnityEngine;

// Token: 0x02000587 RID: 1415
public abstract class FBManager : MonoBehaviour
{
	// Token: 0x060022BA RID: 8890 RVA: 0x000CEEF6 File Offset: 0x000CD0F6
	public static void Initialize()
	{
		FBManager.instance = new GameObject("FBManager").AddComponent<FBStandalone>();
	}

	// Token: 0x17000429 RID: 1065
	// (get) Token: 0x060022BB RID: 8891 RVA: 0x000CEF0C File Offset: 0x000CD10C
	public static string FacebookAccessToken
	{
		get
		{
			return FBManager.instance.FacebookAccessTokenPlatform;
		}
	}

	// Token: 0x1700042A RID: 1066
	// (get) Token: 0x060022BC RID: 8892 RVA: 0x000CEF18 File Offset: 0x000CD118
	public static string FacebookAuthenticationToken
	{
		get
		{
			if (!FB.IsInitialized || !FB.IsLoggedIn || FB.Mobile.CurrentAuthenticationToken() == null)
			{
				return "";
			}
			return FB.Mobile.CurrentAuthenticationToken().TokenString;
		}
	}

	// Token: 0x060022BD RID: 8893 RVA: 0x000CEF3F File Offset: 0x000CD13F
	public static void Login()
	{
		FBManager.instance.LoginPlatform();
	}

	// Token: 0x060022BE RID: 8894 RVA: 0x000CEF4B File Offset: 0x000CD14B
	public static void Logout()
	{
		FBManager.instance.LogoutPlatform();
	}

	// Token: 0x060022BF RID: 8895 RVA: 0x000CEF57 File Offset: 0x000CD157
	public static void PostScreenshot(string message, byte[] screenshotData)
	{
		FBManager.instance.PostScreenshotPlatform(message, screenshotData);
	}

	// Token: 0x060022C0 RID: 8896 RVA: 0x000CEF65 File Offset: 0x000CD165
	public static bool HasFacebookAccessToken()
	{
		return FBManager.FacebookAccessToken != null && FBManager.FacebookAccessToken != "" && FBManager.FacebookAccessToken != "ERROR";
	}

	// Token: 0x060022C1 RID: 8897 RVA: 0x000CEF90 File Offset: 0x000CD190
	public static void RequestReadPermission()
	{
		FBManager.instance.RequestReadPermissionPlatform();
	}

	// Token: 0x060022C2 RID: 8898 RVA: 0x000CEF9C File Offset: 0x000CD19C
	public static void RequestPublishActionPermission()
	{
		FBManager.instance.RequestPublishPermissionPlatform();
	}

	// Token: 0x060022C3 RID: 8899 RVA: 0x000CEFA8 File Offset: 0x000CD1A8
	public static void CreateLoginFacebookForGuest()
	{
		FBManager.RequestReadPermission();
	}

	// Token: 0x1700042B RID: 1067
	// (get) Token: 0x060022C4 RID: 8900
	protected abstract string FacebookAccessTokenPlatform { get; }

	// Token: 0x060022C5 RID: 8901
	protected abstract void RequestReadPermissionPlatform();

	// Token: 0x060022C6 RID: 8902
	protected abstract void RequestPublishPermissionPlatform();

	// Token: 0x060022C7 RID: 8903
	protected abstract void LoginPlatform();

	// Token: 0x060022C8 RID: 8904
	protected abstract void LogoutPlatform();

	// Token: 0x060022C9 RID: 8905
	protected abstract void PostScreenshotPlatform(string message, byte[] screenshotData);

	// Token: 0x060022CA RID: 8906 RVA: 0x000CEFAF File Offset: 0x000CD1AF
	public static void ShowPublishPermissionConfirmation()
	{
		Confirmation.Show("Permission Required", "To use the selfie camera and share images you must accept the Facebook publish permission.", "Open Facebook", "Cancel", delegate(bool ok)
		{
			if (ok)
			{
				FBManager.RequestPublishActionPermission();
			}
		}, false, true, true);
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x000CEFEC File Offset: 0x000CD1EC
	public static void FacebookEmailPermissionFailedOnGuestLink()
	{
		Confirmation.Show("Email Required", "You must accept the Facebook email permission so we can create a unique account for you.  Would you like to try again?", delegate(bool b)
		{
			if (b)
			{
				FBManager.alreadyAskedAboutEmailPermission = true;
				FBManager.rerequest = true;
				FBManager.CreateLoginFacebookForGuest();
			}
		}, false, true, false);
	}

	// Token: 0x060022CC RID: 8908 RVA: 0x000CF020 File Offset: 0x000CD220
	public static void FacebookEmailPermissionFailedOnLogin()
	{
		if (FBManager.alreadyAskedAboutEmailPermission)
		{
			MessageBox.Show("Facebook Error", "We did not receive your email address from Facebook, let's create an AQ3D login instead!", "Ok", delegate()
			{
				UIAccountCreate.Instance.ShowAQ3DCreate();
			});
			return;
		}
		Confirmation.Show("Email Required", "You must accept the Facebook email permission so we can create a unique account for you.  Would you like to try again?", delegate(bool b)
		{
			if (b)
			{
				FBManager.alreadyAskedAboutEmailPermission = true;
				FBManager.rerequest = true;
				FBManager.Login();
			}
		}, false, true, false);
	}

	// Token: 0x060022CD RID: 8909 RVA: 0x000CF09C File Offset: 0x000CD29C
	public static void AskIntentionForAQ3DAccount(string charName)
	{
		Confirmation.Show("You already have an AQ3D login!", "Do you want to link Facebook to your existing character '" + charName + "', or create a new character?", "Link to '" + charName + "'", "Create New Character", delegate(bool conf)
		{
			FBManager.ConfirmActionForExistingUser(conf);
		}, false, true, true);
	}

	// Token: 0x060022CE RID: 8910 RVA: 0x000CF0FA File Offset: 0x000CD2FA
	private static void ConfirmActionForExistingUser(bool linkToExisting)
	{
		if (linkToExisting)
		{
			UIVerifyAQ3D.Load();
			return;
		}
		FBManager.AQ3DIntention = 1;
		LoginManager.LoginFacebook();
	}

	// Token: 0x04002005 RID: 8197
	protected const string FacebookAppID = "516395781857744";

	// Token: 0x04002006 RID: 8198
	public static bool rerequest;

	// Token: 0x04002007 RID: 8199
	public static bool alreadyAskedAboutEmailPermission = false;

	// Token: 0x04002008 RID: 8200
	public static FBManager instance;

	// Token: 0x04002009 RID: 8201
	public static Action<bool> OnScreenshotResponse;

	// Token: 0x0400200A RID: 8202
	public static Action<bool, string> OnReadPermission;

	// Token: 0x0400200B RID: 8203
	public static Action<bool, string> OnPublishPermission;

	// Token: 0x0400200C RID: 8204
	public static int AQ3DIntention = 0;

	// Token: 0x0400200D RID: 8205
	public static string VerifiedAQ3DEmail = "";

	// Token: 0x0400200E RID: 8206
	public static string VerifiedAQ3DPassword = "";

	// Token: 0x02000B94 RID: 2964
	public enum AQ3DIntentions
	{
		// Token: 0x04004802 RID: 18434
		IgnoreCreateNew = 1,
		// Token: 0x04004803 RID: 18435
		LinkToExisting
	}
}
