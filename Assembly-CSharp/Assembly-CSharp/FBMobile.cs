using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Facebook.Unity;
using UnityEngine;

// Token: 0x02000588 RID: 1416
public class FBMobile : FBManager
{
	// Token: 0x060022D1 RID: 8913 RVA: 0x000CF13A File Offset: 0x000CD33A
	protected override void LoginPlatform()
	{
		FBManager.RequestReadPermission();
	}

	// Token: 0x060022D2 RID: 8914 RVA: 0x000CF141 File Offset: 0x000CD341
	protected override void LogoutPlatform()
	{
		if (FB.IsLoggedIn)
		{
			if (PlayerPrefs.HasKey("FBAT"))
			{
				PlayerPrefs.DeleteKey("FBAT");
				PlayerPrefs.Save();
			}
			FB.LogOut();
		}
	}

	// Token: 0x1700042C RID: 1068
	// (get) Token: 0x060022D3 RID: 8915 RVA: 0x000CF16A File Offset: 0x000CD36A
	protected override string FacebookAccessTokenPlatform
	{
		get
		{
			if (!FB.IsInitialized || !FB.IsLoggedIn)
			{
				return "";
			}
			return AccessToken.CurrentAccessToken.TokenString;
		}
	}

	// Token: 0x060022D4 RID: 8916 RVA: 0x000CF18A File Offset: 0x000CD38A
	protected override void RequestReadPermissionPlatform()
	{
		if (!FB.IsInitialized)
		{
			FB.Init(new InitDelegate(this.OnInitComplete), null, null);
			return;
		}
		this.OnFBInitialized();
	}

	// Token: 0x060022D5 RID: 8917 RVA: 0x000CF1AD File Offset: 0x000CD3AD
	private void OnInitComplete()
	{
		if (!FB.IsInitialized)
		{
			Debug.LogError("Failed to Initialize the Facebook SDK");
			return;
		}
		this.OnFBInitialized();
	}

	// Token: 0x060022D6 RID: 8918 RVA: 0x000CF1C8 File Offset: 0x000CD3C8
	private void OnFBInitialized()
	{
		if (FB.IsLoggedIn)
		{
			this.OnFBLoggedIn();
			return;
		}
		List<string> permissions = new List<string>
		{
			"public_profile",
			"email"
		};
		if (Constants.CurrentPlatform == FacebookUnityPlatform.IOS)
		{
			using (RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider())
			{
				char[] array = "abcdefghijklmnopqrstuvwxyz0123456789".ToCharArray();
				byte[] array2 = new byte[32];
				rngcryptoServiceProvider.GetBytes(array2);
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = (byte)array[(int)array2[i] % array.Length];
				}
				FBMobile.limitedFbNonce = Encoding.ASCII.GetString(array2);
			}
			FB.Mobile.LoginWithTrackingPreference(LoginTracking.ENABLED, permissions, FBMobile.limitedFbNonce, new FacebookDelegate<ILoginResult>(this.RequestReadPermissionsCallback));
			return;
		}
		FB.LogInWithReadPermissions(permissions, new FacebookDelegate<ILoginResult>(this.RequestReadPermissionsCallback));
	}

	// Token: 0x060022D7 RID: 8919 RVA: 0x000CF2A0 File Offset: 0x000CD4A0
	private void RequestReadPermissionsCallback(ILoginResult result)
	{
		if (result.Error != null)
		{
			Debug.LogError("FBSDK: Read Permission Error - " + result.Error);
			this.LogoutPlatform();
			FBManager.OnReadPermission(false, result.Error);
			return;
		}
		if (!FB.IsLoggedIn || result.Cancelled)
		{
			Debug.LogError("FBSDK: Read Permission Error - Request cancelled by Player");
			this.LogoutPlatform();
			FBManager.OnReadPermission(false, "Request cancelled by Player");
			return;
		}
		if (result == null)
		{
			Debug.LogError("Login result is null");
			return;
		}
		this.OnFBLoggedIn();
	}

	// Token: 0x060022D8 RID: 8920 RVA: 0x000CF326 File Offset: 0x000CD526
	private void OnFBLoggedIn()
	{
		PlayerPrefs.SetString("FBAT", FBManager.FacebookAccessToken);
		PlayerPrefs.Save();
		FBManager.OnReadPermission(true, "");
	}

	// Token: 0x060022D9 RID: 8921 RVA: 0x000CF34C File Offset: 0x000CD54C
	protected override void RequestPublishPermissionPlatform()
	{
		FB.LogInWithPublishPermissions(new List<string>
		{
			"publish_actions"
		}, new FacebookDelegate<ILoginResult>(this.RequestPublishPermissionCallback));
	}

	// Token: 0x060022DA RID: 8922 RVA: 0x000CF36F File Offset: 0x000CD56F
	private void RequestPublishPermissionCallback(ILoginResult result)
	{
		if (result.AccessToken.Permissions.Contains("publish_actions"))
		{
			FBManager.OnPublishPermission(true, "");
			return;
		}
		FBManager.OnPublishPermission(false, "Unable to obtain Facebook publish permission");
	}

	// Token: 0x060022DB RID: 8923 RVA: 0x000CF3AC File Offset: 0x000CD5AC
	protected override void PostScreenshotPlatform(string message, byte[] screenshotData)
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddBinaryData("image", screenshotData, "Screenshot.png");
		wwwform.AddField("name", message);
		FB.API("me/photos", HttpMethod.POST, new FacebookDelegate<IGraphResult>(this.PostScreenshotCallback), wwwform);
	}

	// Token: 0x060022DC RID: 8924 RVA: 0x000CF3F4 File Offset: 0x000CD5F4
	private void PostScreenshotCallback(IGraphResult result)
	{
		if (result.Error == null)
		{
			FBManager.OnScreenshotResponse(true);
			return;
		}
		FBManager.OnScreenshotResponse(false);
		if (result.RawResult.Contains("publish_actions"))
		{
			FBManager.ShowPublishPermissionConfirmation();
			return;
		}
		if (result.RawResult.Contains("Error validating access token") || result.RawResult.Contains("active access token"))
		{
			FBManager.RequestReadPermission();
			return;
		}
		MessageBox.Show("Screenshot Problem", result.Error, null);
	}

	// Token: 0x0400200F RID: 8207
	private const int FB_NONCE_SIZE = 32;

	// Token: 0x04002010 RID: 8208
	private static string limitedFbNonce;
}
