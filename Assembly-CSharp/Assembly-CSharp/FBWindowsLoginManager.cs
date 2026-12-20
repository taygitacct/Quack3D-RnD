using System;
using System.Collections;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200004B RID: 75
public class FBWindowsLoginManager : MonoBehaviour
{
	// Token: 0x060001F8 RID: 504 RVA: 0x0000DCEC File Offset: 0x0000BEEC
	public void LogInReadButton()
	{
		if (FB.IsInitialized)
		{
			FB.LogInWithReadPermissions(this.Permissions.text.Split(',', StringSplitOptions.None), new FacebookDelegate<ILoginResult>(this.AuthCallback));
			return;
		}
		this.Logger.DebugWarningLog("Not Init");
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000DD2A File Offset: 0x0000BF2A
	public void LogInPublishButton()
	{
		if (FB.IsInitialized)
		{
			FB.LogInWithPublishPermissions(this.Permissions.text.Split(',', StringSplitOptions.None), new FacebookDelegate<ILoginResult>(this.AuthCallback));
			return;
		}
		this.Logger.DebugWarningLog("Not Init");
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0000DD68 File Offset: 0x0000BF68
	public void LogOutButton()
	{
		if (FB.IsLoggedIn)
		{
			FB.LogOut();
			this.Logger.DebugLog("Logged out");
			return;
		}
		this.Logger.DebugWarningLog("Login First");
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000DD98 File Offset: 0x0000BF98
	private void AuthCallback(ILoginResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog("Error: " + result.Error);
			return;
		}
		if (FB.IsLoggedIn)
		{
			AccessToken currentAccessToken = AccessToken.CurrentAccessToken;
			this.Logger.DebugLog("aToken.UserId: " + currentAccessToken.UserId);
			foreach (string str in currentAccessToken.Permissions)
			{
				this.Logger.DebugLog("perm: " + str);
			}
			this.GetCurrentProfile();
			return;
		}
		this.Logger.DebugWarningLog("User cancelled login");
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000DE58 File Offset: 0x0000C058
	public void GetCurrentProfile()
	{
		this.Logger.DebugLog("Getting current user profile ...");
		FB.CurrentProfile(delegate(IProfileResult result)
		{
			if (result.Error != null)
			{
				this.Logger.DebugErrorLog(result.Error);
				return;
			}
			this.Logger.DebugLog("UserID: " + result.CurrentProfile.UserID);
			this.Logger.DebugLog("Name: " + result.CurrentProfile.Name);
			this.Logger.DebugLog("First Name: " + result.CurrentProfile.FirstName);
			this.Logger.DebugLog("Email: " + result.CurrentProfile.Email);
			this.Logger.DebugLog("ImageURL: " + result.CurrentProfile.ImageURL);
			this.GetUserLocale();
			this.UserName.text = result.CurrentProfile.Name + " " + result.CurrentProfile.LastName;
			if (result.CurrentProfile.ImageURL != "" && result.CurrentProfile.ImageURL != null)
			{
				base.StartCoroutine(this.LoadPictureFromUrl(result.CurrentProfile.ImageURL, this.UserImage));
			}
		});
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000DE7B File Offset: 0x0000C07B
	public void GetUserLocale()
	{
		FB.GetUserLocale(delegate(ILocaleResult result)
		{
			if (result.Error != null)
			{
				this.Logger.DebugErrorLog("Error getting user locale: " + result.Error);
				return;
			}
			this.Logger.DebugLog("User Locale: " + result.Locale);
		});
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000DE8E File Offset: 0x0000C08E
	private IEnumerator LoadPictureFromUrl(string url, RawImage itemImage)
	{
		Texture2D UserPicture = new Texture2D(32, 32);
		WWW www = new WWW(url);
		yield return www;
		www.LoadImageIntoTexture(UserPicture);
		www.Dispose();
		www = null;
		itemImage.texture = UserPicture;
		yield break;
	}

	// Token: 0x04000189 RID: 393
	public FBWindowsLogsManager Logger;

	// Token: 0x0400018A RID: 394
	public InputField Permissions;

	// Token: 0x0400018B RID: 395
	public RawImage UserImage;

	// Token: 0x0400018C RID: 396
	public Text UserName;
}
