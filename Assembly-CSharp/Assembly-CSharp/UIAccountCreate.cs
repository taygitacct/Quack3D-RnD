using System;
using System.Collections;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000642 RID: 1602
public class UIAccountCreate : UIWindow
{
	// Token: 0x17000493 RID: 1171
	// (get) Token: 0x06002928 RID: 10536 RVA: 0x000F1074 File Offset: 0x000EF274
	public static UIAccountCreate Instance
	{
		get
		{
			if (UIAccountCreate.instance == null)
			{
				UIAccountCreate.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/AccountCreate"), UIManager.Instance.transform).GetComponent<UIAccountCreate>();
				UIAccountCreate.instance.Init();
			}
			return UIAccountCreate.instance;
		}
	}

	// Token: 0x06002929 RID: 10537 RVA: 0x000F10C0 File Offset: 0x000EF2C0
	protected override void Init()
	{
		base.Init();
		UIEventListener uieventListener = UIEventListener.Get(this.btnForgotPassword.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnForgetPasswordClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnLoginAQ3D.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnLoginAQ3DClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnOpenCreateAccount.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnCreateNewAccountClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnCreateAQ3D.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnCreateAQ3DClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnShowTerms.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnTermsClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnAddAQ3D.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnAddLoginAQ3DClick));
		UIEventListener uieventListener7 = UIEventListener.Get(this.btnConvertGuestShowTerms.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnTermsClick));
		UIEventListener uieventListener8 = UIEventListener.Get(this.btnConvertGuestCreateAQ3D.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.OnConnectGuestToLoginAQ3DClick));
		UIEventListener uieventListener9 = UIEventListener.Get(this.btnConvertToAQ3D.gameObject);
		uieventListener9.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener9.onClick, new UIEventListener.VoidDelegate(this.OnConvertToAQ3DClick));
		UIEventListener uieventListener10 = UIEventListener.Get(this.btnConvertToFacebook.gameObject);
		uieventListener10.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener10.onClick, new UIEventListener.VoidDelegate(this.OnConvertToFacebookClick));
		UIEventListener uieventListener11 = UIEventListener.Get(this.btnResetPassword.gameObject);
		uieventListener11.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener11.onClick, new UIEventListener.VoidDelegate(this.OnResetPasswordClick));
		UIEventListener uieventListener12 = UIEventListener.Get(this.btnReturnToLogin.gameObject);
		uieventListener12.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener12.onClick, new UIEventListener.VoidDelegate(this.OnReturnToLoginClick));
		UIEventListener uieventListener13 = UIEventListener.Get(this.btnBack.gameObject);
		uieventListener13.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener13.onClick, new UIEventListener.VoidDelegate(this.OnBackClick));
		UIEventListener uieventListener14 = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener14.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener14.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		FBManager.OnReadPermission = (Action<bool, string>)Delegate.Combine(FBManager.OnReadPermission, new Action<bool, string>(this.HandleReadPermission));
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.AccountCreate_InitOk);
	}

	// Token: 0x0600292A RID: 10538 RVA: 0x000F13B0 File Offset: 0x000EF5B0
	private void OnDestroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnForgotPassword.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnForgetPasswordClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnLoginAQ3D.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnLoginAQ3DClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnOpenCreateAccount.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnCreateNewAccountClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnCreateAQ3D.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnCreateAQ3DClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnConvertGuestShowTerms.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnTermsClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnResetPassword.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnResetPasswordClick));
		UIEventListener uieventListener7 = UIEventListener.Get(this.btnReturnToLogin.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener8 = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener9 = UIEventListener.Get(this.btnBack.gameObject);
		uieventListener9.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener9.onClick, new UIEventListener.VoidDelegate(this.OnBackClick));
		FBManager.OnReadPermission = (Action<bool, string>)Delegate.Remove(FBManager.OnReadPermission, new Action<bool, string>(this.HandleReadPermission));
	}

	// Token: 0x0600292B RID: 10539 RVA: 0x000F1596 File Offset: 0x000EF796
	private void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x0600292C RID: 10540 RVA: 0x000F159E File Offset: 0x000EF79E
	private void OnTermsClick(GameObject go)
	{
		Confirmation.OpenUrl(Main.TermsURL);
	}

	// Token: 0x0600292D RID: 10541 RVA: 0x000F15AA File Offset: 0x000EF7AA
	private void HideAllStates()
	{
		this.StateLogin.SetActive(false);
		this.StateCreateNewAQ3D.SetActive(false);
		this.StateConvertGuest.SetActive(false);
		this.StateResetPassword.SetActive(false);
		this.StateAddLoginAQ3D.SetActive(false);
	}

	// Token: 0x0600292E RID: 10542 RVA: 0x000F15E8 File Offset: 0x000EF7E8
	private void OnReturnToLoginClick(GameObject go)
	{
		this.ShowAQ3DLoginOrCreate();
	}

	// Token: 0x0600292F RID: 10543 RVA: 0x000F15F0 File Offset: 0x000EF7F0
	private bool VerifyEmailPasswordTerms(string email, string password, bool termsChecked)
	{
		if (!UIAccountCreate.IsValidEmail(email))
		{
			MessageBox.Show("Invalid Email!", "Please enter a valid email address.", null);
			return false;
		}
		if (email == "Username" || email == "" || password == "")
		{
			MessageBox.Show("Incomplete!", "Please enter Email and Password", null);
			return false;
		}
		if (!termsChecked)
		{
			MessageBox.Show("Agree", "You must agree to the Terms and Conditions", null);
			return false;
		}
		return true;
	}

	// Token: 0x06002930 RID: 10544 RVA: 0x000F1666 File Offset: 0x000EF866
	public static bool IsValidEmail(string email)
	{
		return email != null && Regex.IsMatch(email, "^(([\\w-]+\\.)+[\\w-]+|([a-zA-Z]{1}|[\\w-]{2,}))@((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|([a-zA-Z]+[\\w-]+\\.)+[a-zA-Z]{2,4})$");
	}

	// Token: 0x06002931 RID: 10545 RVA: 0x000F1678 File Offset: 0x000EF878
	private void OnBackClick(GameObject go)
	{
		if (this.StateResetPassword.activeSelf)
		{
			this.ShowAQ3DCreate();
			return;
		}
		if (this.StateCreateNewAQ3D.activeSelf)
		{
			this.ShowAQ3DLoginOrCreate();
			return;
		}
		if (this.StateConvertGuest.activeSelf)
		{
			if (this.ConvertToAQ3D.activeSelf)
			{
				this.DrawConvertGuest();
				return;
			}
			this.Close();
		}
	}

	// Token: 0x06002932 RID: 10546 RVA: 0x000F16D4 File Offset: 0x000EF8D4
	public void ShowAQ3DLoginOrCreate()
	{
		this.TitleLabel.text = "Login";
		this.SubtitleLabel.text = "";
		bool flag = false;
		if (PlayerPrefs.HasKey("USERNAME") && PlayerPrefs.HasKey("PASSWORDENCODE"))
		{
			this.LoginUsername.value = PlayerPrefs.GetString("USERNAME");
			this.LoginPassword.value = Util.Base64Decode(PlayerPrefs.GetString("PASSWORDENCODE"));
			this.RememberLogin.value = true;
			flag = Main.EditorAutoLogin.LogIn;
		}
		this.HideAllStates();
		this.SharedPanel.SetActive(true);
		this.StateLogin.SetActive(true);
		this.btnBack.gameObject.SetActive(false);
		if (flag)
		{
			this.OnLoginAQ3DClick(null);
		}
	}

	// Token: 0x06002933 RID: 10547 RVA: 0x000F179A File Offset: 0x000EF99A
	private void OnForgetPasswordClick(GameObject go)
	{
		Confirmation.OpenUrl(Main.WebAccountURL + "/ResetPassword");
	}

	// Token: 0x06002934 RID: 10548 RVA: 0x000F17B0 File Offset: 0x000EF9B0
	private void OnCreateNewAccountClick(GameObject go)
	{
		this.ShowAQ3DCreate();
	}

	// Token: 0x06002935 RID: 10549 RVA: 0x000F17B8 File Offset: 0x000EF9B8
	private void OnLoginAQ3DClick(GameObject go)
	{
		string value = this.LoginUsername.value;
		string value2 = this.LoginPassword.value;
		Loader.show("Log In", 0f);
		this.btnLoginAQ3D.enabled = false;
		if (value == "Username" || value == "" || value2 == "")
		{
			this.btnLoginAQ3D.enabled = true;
			Loader.close();
			return;
		}
		if (this.RememberLogin.value)
		{
			PlayerPrefs.SetString("USERNAME", value);
			PlayerPrefs.SetString("PASSWORDENCODE", Util.Base64Encode(value2));
			PlayerPrefs.Save();
		}
		else
		{
			PlayerPrefs.DeleteKey("USERNAME");
			PlayerPrefs.DeleteKey("PASSWORD");
			PlayerPrefs.DeleteKey("PASSWORDENCODE");
		}
		LoginManager.LoginAQ3D(value, value2);
	}

	// Token: 0x06002936 RID: 10550 RVA: 0x000F1888 File Offset: 0x000EFA88
	public void ShowRecover()
	{
		this.TitleLabel.text = "Account Exists";
		this.SubtitleLabel.text = "";
		this.HideAllStates();
		this.SharedPanel.SetActive(true);
		this.StateResetPassword.SetActive(true);
		this.btnBack.gameObject.SetActive(true);
	}

	// Token: 0x06002937 RID: 10551 RVA: 0x000F18E4 File Offset: 0x000EFAE4
	private void OnResetPasswordClick(GameObject go)
	{
		Confirmation.OpenUrl(Main.WebAccountURL + "/ResetPassword");
	}

	// Token: 0x06002938 RID: 10552 RVA: 0x000F18FC File Offset: 0x000EFAFC
	public void ShowAQ3DCreate()
	{
		this.TitleLabel.text = "New Account";
		this.SubtitleLabel.text = "";
		this.HideAllStates();
		this.SharedPanel.SetActive(true);
		this.StateCreateNewAQ3D.SetActive(true);
		this.btnBack.gameObject.SetActive(true);
	}

	// Token: 0x06002939 RID: 10553 RVA: 0x000F1958 File Offset: 0x000EFB58
	private void OnCreateAQ3DClick(GameObject go)
	{
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.AccountCreate_CreateNewLoginAQ3DClick);
		this.CreateAQ3DLogin(0);
	}

	// Token: 0x0600293A RID: 10554 RVA: 0x000F1970 File Offset: 0x000EFB70
	private void CreateAQ3DLogin(int guestAction = 0)
	{
		if (!this.VerifyEmailPasswordTerms(this.CreateAQ3DUsername.value, this.CreateAQ3DPassword.value, this.CreateAQ3DToggleTerms.value))
		{
			return;
		}
		if (!LoginManager.HasGuestGuid() || LoginManager.HasRealAccount() || guestAction != 0)
		{
			base.StartCoroutine(this.CreateUserLoginAQ3DRoutine(this.CreateAQ3DUsername.value, this.CreateAQ3DPassword.value, guestAction));
			return;
		}
		if (PlayerPrefs.HasKey("GuestGuidCharName"))
		{
			string @string = PlayerPrefs.GetString("GuestGuidCharName");
			Confirmation.Show("You have a guest character!", string.Concat(new string[]
			{
				"Do you want to link your existing guest character '",
				@string,
				"' to this new login, or create a new character?\n\n[ff0000]WARNING: If you create a new character your guest character '",
				@string,
				"' will be permanently discarded![-]"
			}), "Link to '" + @string + "'", "Create New Character", delegate(bool conf)
			{
				this.ConfirmActionForExistingGuest(conf);
			}, false, true, true);
			return;
		}
		this.CreateAQ3DLogin(2);
	}

	// Token: 0x0600293B RID: 10555 RVA: 0x000F1A58 File Offset: 0x000EFC58
	private void ConfirmActionForExistingGuest(bool linkToExisting)
	{
		if (linkToExisting)
		{
			DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.AccountCreate_LinkNewLoginAQ3DToExistingGuest);
			this.CreateAQ3DLogin(1);
			return;
		}
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.AccountCreate_DiscardGuestCreateNewLoginAQ3D);
		this.CreateAQ3DLogin(2);
	}

	// Token: 0x0600293C RID: 10556 RVA: 0x000F1A84 File Offset: 0x000EFC84
	private IEnumerator CreateUserLoginAQ3DRoutine(string email, string password, int guestAction)
	{
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.AccountCreate_AttemptCreateNewLoginAQ3D);
		Loader.show("Connecting...", 0f);
		string linkSource = "";
		if (PlayerPrefs.HasKey("LINKSOURCE"))
		{
			linkSource = PlayerPrefs.GetString("LINKSOURCE");
		}
		WebApiRequestCreateUserLoginAQ3D request = new WebApiRequestCreateUserLoginAQ3D(email, password, guestAction, this.CreateAQ3DNewsLetterOptIn.value, linkSource);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/CreateUserLoginAQ3D", request.GetWWWForm()))
		{
			string errorTitle = "Failed to create AQ3D login";
			string friendlyMsg = "Remote server could not be reached!";
			string customContext = "Email: " + email + " GuestAction: " + guestAction.ToString();
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			Loader.close();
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
			WebApiResponseCreateUserLoginAQ3D webApiResponseCreateUserLoginAQ3D;
			try
			{
				webApiResponseCreateUserLoginAQ3D = JsonConvert.DeserializeObject<WebApiResponseCreateUserLoginAQ3D>(www.downloadHandler.text);
			}
			catch (Exception ex)
			{
				ErrorReporting.Instance.ReportError(errorTitle, "Failed to process response from the server", ex.Message, request.GetWWWForm(), customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (webApiResponseCreateUserLoginAQ3D.Success)
			{
				DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.AccountCreate_NewLoginAQ3DCreatedOk);
				PlayerPrefs.SetString("USERNAME", this.CreateAQ3DUsername.value);
				PlayerPrefs.SetString("PASSWORDENCODE", Util.Base64Encode(this.CreateAQ3DPassword.value));
				PlayerPrefs.Save();
				if (LoginManager.HasGuestGuid())
				{
					PlayerPrefs.SetInt("GUESTGUIDCONVERTED", 1);
				}
				LoginManager.LoginAQ3D(this.CreateAQ3DUsername.value, this.CreateAQ3DPassword.value);
				this.Close();
			}
			else if (webApiResponseCreateUserLoginAQ3D.HasError(WebApiResponseCreateUserLoginAQ3D.Error_UserAccountAlreadyExists))
			{
				this.ExistingEmailLabel.text = this.CreateAQ3DUsername.value;
				this.ShowRecover();
			}
			else if (!webApiResponseCreateUserLoginAQ3D.Success)
			{
				MessageBox.Show("Error!", webApiResponseCreateUserLoginAQ3D.Message, null);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x0600293D RID: 10557 RVA: 0x000F1AA8 File Offset: 0x000EFCA8
	public void ShowAddLoginAQ3D()
	{
		this.TitleLabel.text = "Create Login";
		this.SubtitleLabel.text = "Add Cross Platform Email Login";
		this.HideAllStates();
		this.SharedPanel.SetActive(true);
		this.StateAddLoginAQ3D.SetActive(true);
		this.btnBack.gameObject.SetActive(false);
	}

	// Token: 0x0600293E RID: 10558 RVA: 0x000F1B04 File Offset: 0x000EFD04
	private void OnAddLoginAQ3DClick(GameObject go)
	{
		this.AddAQ3DLogin();
	}

	// Token: 0x0600293F RID: 10559 RVA: 0x000F1B0C File Offset: 0x000EFD0C
	private void AddAQ3DLogin()
	{
		if (!this.VerifyEmailPasswordTerms(this.AddAQ3DUsername.value, this.AddAQ3DPassword.value, this.AddAQ3DToggleTerms.value))
		{
			return;
		}
		if (!PlayerPrefs.HasKey("JWT"))
		{
			MessageBox.Show("Error!", "Unable to locate Apple Web Token", null);
			return;
		}
		string @string = PlayerPrefs.GetString("JWT");
		base.StartCoroutine(this.AddLoginAQ3DRoutine(this.AddAQ3DUsername.value, this.AddAQ3DPassword.value, @string));
	}

	// Token: 0x06002940 RID: 10560 RVA: 0x000F1B8F File Offset: 0x000EFD8F
	private IEnumerator AddLoginAQ3DRoutine(string email, string password, string appleJWT)
	{
		Loader.show("Connecting...", 0f);
		WebApiRequestAddLoginAQ3D request = new WebApiRequestAddLoginAQ3D(email, password, appleJWT);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/AddLoginAQ3D", request.GetWWWForm()))
		{
			string errorTitle = "Failed to add AQ3D login";
			string friendlyMsg = "Remote server could not be reached!";
			string customContext = "Email: " + email;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			Loader.close();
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
			WebApiResponseAddLoginAQ3D webApiResponseAddLoginAQ3D;
			try
			{
				webApiResponseAddLoginAQ3D = JsonConvert.DeserializeObject<WebApiResponseAddLoginAQ3D>(www.downloadHandler.text);
			}
			catch (Exception ex)
			{
				ErrorReporting.Instance.ReportError(errorTitle, "Failed to process response from the server", ex.Message, request.GetWWWForm(), customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (webApiResponseAddLoginAQ3D.Success)
			{
				PlayerPrefs.SetString("USERNAME", this.AddAQ3DUsername.value);
				PlayerPrefs.SetString("PASSWORDENCODE", Util.Base64Encode(this.AddAQ3DPassword.value));
				PlayerPrefs.Save();
				Session.AppleUserHasAQ3DLogin = true;
				this.OnAddLoginAQ3DSuccess();
				MessageBox.Show("Success!", "You have added an AQ3D login that can be used to play from any device!", null);
				this.Close();
			}
			else if (webApiResponseAddLoginAQ3D.HasError(WebApiResponseAddLoginAQ3D.Error_UserAccountAlreadyExists))
			{
				MessageBox.Show("Error!", "That email is already linked to another user.", null);
			}
			else if (!webApiResponseAddLoginAQ3D.Success)
			{
				MessageBox.Show("Error!", webApiResponseAddLoginAQ3D.Message, null);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002941 RID: 10561 RVA: 0x000F1BB3 File Offset: 0x000EFDB3
	public void ShowConvertGuest(string title = "", string subtitle = "", bool delayOpen = false)
	{
		this._title = title;
		this._subtitle = subtitle;
		if (delayOpen)
		{
			this.SharedPanel.SetActive(false);
			base.StartCoroutine(this.DelayDrawConvertGuest());
			return;
		}
		this.DrawConvertGuest();
	}

	// Token: 0x06002942 RID: 10562 RVA: 0x000F1BE6 File Offset: 0x000EFDE6
	private IEnumerator DelayDrawConvertGuest()
	{
		yield return new WaitForSeconds(2.5f);
		this.DrawConvertGuest();
		yield break;
	}

	// Token: 0x06002943 RID: 10563 RVA: 0x000F1BF8 File Offset: 0x000EFDF8
	private void DrawConvertGuest()
	{
		this.TitleLabel.text = ((this._title != "") ? this._title : "Create Login");
		this.SubtitleLabel.text = ((this._subtitle != "") ? this._subtitle : "Create a login to save your progress\nand play from any device!");
		this.HideAllStates();
		this.SharedPanel.SetActive(true);
		this.StateConvertGuest.SetActive(true);
		this.ConvertOptions.SetActive(true);
		this.ConvertToAQ3D.SetActive(false);
		this.btnBack.gameObject.SetActive(false);
	}

	// Token: 0x06002944 RID: 10564 RVA: 0x000F1CA0 File Offset: 0x000EFEA0
	private void OnConvertToAQ3DClick(GameObject go)
	{
		this.ConvertOptions.SetActive(false);
		this.ConvertToAQ3D.SetActive(true);
		this.btnBack.gameObject.SetActive(true);
	}

	// Token: 0x06002945 RID: 10565 RVA: 0x000F1CCB File Offset: 0x000EFECB
	private void OnConvertToFacebookClick(GameObject go)
	{
		FBManager.CreateLoginFacebookForGuest();
	}

	// Token: 0x06002946 RID: 10566 RVA: 0x000F1CD2 File Offset: 0x000EFED2
	private void OnConnectGuestToLoginAQ3DClick(GameObject go)
	{
		this.ConnectGuestToLoginAQ3D();
	}

	// Token: 0x06002947 RID: 10567 RVA: 0x000F1CDC File Offset: 0x000EFEDC
	private void ConnectGuestToLoginAQ3D()
	{
		if (!this.VerifyEmailPasswordTerms(this.ConvertGuestUsername.value, this.ConvertGuestPassword.value, this.ConvertGuestToggleTerms.value))
		{
			return;
		}
		base.StartCoroutine(this.ConnectGuestToLoginAQ3DRoutine(this.ConvertGuestUsername.value, this.ConvertGuestPassword.value));
	}

	// Token: 0x06002948 RID: 10568 RVA: 0x000F1D36 File Offset: 0x000EFF36
	private IEnumerator ConnectGuestToLoginAQ3DRoutine(string email, string password)
	{
		BusyDialog.Show("Connecting...", false);
		if (!LoginManager.HasGuestGuid())
		{
			MessageBox.Show("Error!", "Failed to convert guest to AQ3D account!", null);
			yield break;
		}
		WebApiRequestConnectGuestToLoginAQ3D request = new WebApiRequestConnectGuestToLoginAQ3D(email, password, this.ConvertGuestAQ3DNewsLetterOptIn.value, LoginManager.GetGuestGuid());
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/ConnectGuestToLoginAQ3D", request.GetWWWForm()))
		{
			string errorTitle = "Failed to connect guest to AQ3D login";
			string friendlyMsg = "Remote server could not be reached!";
			string customContext = "Email: " + email;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			BusyDialog.Close();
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
			try
			{
				customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
				friendlyMsg = "Unable to process response from the server.";
				WebApiResponseConnectGuestToLoginAQ3D webApiResponseConnectGuestToLoginAQ3D = JsonConvert.DeserializeObject<WebApiResponseConnectGuestToLoginAQ3D>(www.downloadHandler.text);
				if (webApiResponseConnectGuestToLoginAQ3D.Success)
				{
					Session.IsGuest = false;
					PlayerPrefs.SetInt("GUESTGUIDCONVERTED", 1);
					PlayerPrefs.SetString("USERNAME", email);
					PlayerPrefs.SetString("PASSWORDENCODE", Util.Base64Encode(password));
					PlayerPrefs.Save();
					this.OnConvertGuestSuccess();
					MessageBox.Show("Success!", "You have created a new AQ3D login that can be used to play from any device!", null);
					this.Close();
				}
				else
				{
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, webApiResponseConnectGuestToLoginAQ3D.Message, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				}
			}
			catch (Exception ex)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, request.GetWWWForm(), customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002949 RID: 10569 RVA: 0x000F1D53 File Offset: 0x000EFF53
	public void ConnectGuestToLoginFB()
	{
		base.StartCoroutine(this.ConnectGuestToLoginFBRoutine());
	}

	// Token: 0x0600294A RID: 10570 RVA: 0x000F1D62 File Offset: 0x000EFF62
	private IEnumerator ConnectGuestToLoginFBRoutine()
	{
		BusyDialog.Show("Connecting...", false);
		if (!LoginManager.HasGuestGuid())
		{
			MessageBox.Show("Error!", "Failed to convert guest to Facebook account!", null);
			yield break;
		}
		string customContext = string.Concat(new string[]
		{
			"FAT: ",
			FBManager.FacebookAccessToken,
			" GuestGuid: ",
			LoginManager.GetGuestGuid(),
			"LimitedAuthToken: ",
			FBManager.FacebookAuthenticationToken
		});
		WebApiRequestConnectGuestToLoginFB request = new WebApiRequestConnectGuestToLoginFB(FBManager.FacebookAccessToken, FBManager.FacebookAuthenticationToken, LoginManager.GetGuestGuid());
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/ConnectGuestToLoginFB", request.GetWWWForm()))
		{
			string errorTitle = "Failed to connect guest to Facebook login!";
			string friendlyMsg = "Unable to communicated with the server.";
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			BusyDialog.Close();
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
			WebApiResponseConnectGuestToLoginFB webApiResponseConnectGuestToLoginFB = JsonConvert.DeserializeObject<WebApiResponseConnectGuestToLoginFB>(www.downloadHandler.text);
			if (webApiResponseConnectGuestToLoginFB.Success)
			{
				Session.IsGuest = false;
				PlayerPrefs.SetInt("GUESTGUIDCONVERTED", 1);
				PlayerPrefs.Save();
				this.OnConvertGuestSuccess();
				MessageBox.Show("Success!", "You have created a new Facebook login that can be used to play from any device!", null);
				this.Close();
			}
			else if (webApiResponseConnectGuestToLoginFB.HasError(WebApiResponseConnectGuestToLoginFB.FacebookError_GraphDidNotReturnValidEmail))
			{
				FBManager.Logout();
				FBManager.FacebookEmailPermissionFailedOnGuestLink();
			}
			else
			{
				customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
				ErrorReporting.Instance.ReportError(errorTitle, "Unable to process response from the server.", webApiResponseConnectGuestToLoginFB.Message, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			errorTitle = null;
			friendlyMsg = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x0600294B RID: 10571 RVA: 0x000F1D71 File Offset: 0x000EFF71
	public void OnConvertGuestSuccess()
	{
		if (UIAccountCreate.ConvertGuestSuccess != null)
		{
			UIAccountCreate.ConvertGuestSuccess();
		}
	}

	// Token: 0x0600294C RID: 10572 RVA: 0x000F1D84 File Offset: 0x000EFF84
	public void OnAddLoginAQ3DSuccess()
	{
		if (UIAccountCreate.AddLoginAQ3DSuccess != null)
		{
			UIAccountCreate.AddLoginAQ3DSuccess();
		}
	}

	// Token: 0x0600294D RID: 10573 RVA: 0x000F1D97 File Offset: 0x000EFF97
	private void HandleReadPermission(bool success, string error)
	{
		if (success)
		{
			this.ConnectGuestToLoginFB();
			return;
		}
		LoginManager.LoginFailed();
		MessageBox.Show("Permission Failed", error, null);
	}

	// Token: 0x040026FD RID: 9981
	public const string MatchEmailPattern = "^(([\\w-]+\\.)+[\\w-]+|([a-zA-Z]{1}|[\\w-]{2,}))@((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|([a-zA-Z]+[\\w-]+\\.)+[a-zA-Z]{2,4})$";

	// Token: 0x040026FE RID: 9982
	[Header("Shared UI")]
	public GameObject SharedPanel;

	// Token: 0x040026FF RID: 9983
	public UILabel TitleLabel;

	// Token: 0x04002700 RID: 9984
	public UILabel SubtitleLabel;

	// Token: 0x04002701 RID: 9985
	public UIButtonColor btnBack;

	// Token: 0x04002702 RID: 9986
	public UIButtonColor btnClose;

	// Token: 0x04002703 RID: 9987
	[Header("Login AQ3D")]
	public UIInput LoginUsername;

	// Token: 0x04002704 RID: 9988
	public UIInput LoginPassword;

	// Token: 0x04002705 RID: 9989
	public UIToggle RememberLogin;

	// Token: 0x04002706 RID: 9990
	public UIButtonColor btnLoginAQ3D;

	// Token: 0x04002707 RID: 9991
	public UIButtonColor btnOpenCreateAccount;

	// Token: 0x04002708 RID: 9992
	public UIButtonColor btnForgotPassword;

	// Token: 0x04002709 RID: 9993
	[Header("Create AQ3D")]
	public UIInput CreateAQ3DUsername;

	// Token: 0x0400270A RID: 9994
	public UIInput CreateAQ3DPassword;

	// Token: 0x0400270B RID: 9995
	public UIToggle CreateAQ3DToggleTerms;

	// Token: 0x0400270C RID: 9996
	public UIToggle CreateAQ3DNewsLetterOptIn;

	// Token: 0x0400270D RID: 9997
	public UIButtonColor btnCreateAQ3D;

	// Token: 0x0400270E RID: 9998
	public UIButton btnShowTerms;

	// Token: 0x0400270F RID: 9999
	[Header("Add AQ3D")]
	public UIInput AddAQ3DUsername;

	// Token: 0x04002710 RID: 10000
	public UIInput AddAQ3DPassword;

	// Token: 0x04002711 RID: 10001
	public UIToggle AddAQ3DToggleTerms;

	// Token: 0x04002712 RID: 10002
	public UIToggle AddAQ3DNewsLetterOptIn;

	// Token: 0x04002713 RID: 10003
	public UIButtonColor btnAddAQ3D;

	// Token: 0x04002714 RID: 10004
	public UIButton btnAddAQ3DShowTerms;

	// Token: 0x04002715 RID: 10005
	[Header("Convert Guest")]
	public UIInput ConvertGuestUsername;

	// Token: 0x04002716 RID: 10006
	public UIInput ConvertGuestPassword;

	// Token: 0x04002717 RID: 10007
	public UIToggle ConvertGuestToggleTerms;

	// Token: 0x04002718 RID: 10008
	public UIToggle ConvertGuestAQ3DNewsLetterOptIn;

	// Token: 0x04002719 RID: 10009
	public UIButtonColor btnConvertGuestShowTerms;

	// Token: 0x0400271A RID: 10010
	public UIButtonColor btnConvertGuestCreateAQ3D;

	// Token: 0x0400271B RID: 10011
	public GameObject ConvertOptions;

	// Token: 0x0400271C RID: 10012
	public GameObject ConvertToAQ3D;

	// Token: 0x0400271D RID: 10013
	public UIButtonColor btnConvertToAQ3D;

	// Token: 0x0400271E RID: 10014
	public UIButtonColor btnConvertToFacebook;

	// Token: 0x0400271F RID: 10015
	[Header("Recover Password")]
	public UILabel ExistingEmailLabel;

	// Token: 0x04002720 RID: 10016
	public UIButtonColor btnResetPassword;

	// Token: 0x04002721 RID: 10017
	public UIButtonColor btnReturnToLogin;

	// Token: 0x04002722 RID: 10018
	[Header("States")]
	public GameObject StateLogin;

	// Token: 0x04002723 RID: 10019
	public GameObject StateCreateNewAQ3D;

	// Token: 0x04002724 RID: 10020
	public GameObject StateResetPassword;

	// Token: 0x04002725 RID: 10021
	public GameObject StateConvertGuest;

	// Token: 0x04002726 RID: 10022
	public GameObject StateAddLoginAQ3D;

	// Token: 0x04002727 RID: 10023
	public static Action ConvertGuestSuccess;

	// Token: 0x04002728 RID: 10024
	public static Action AddLoginAQ3DSuccess;

	// Token: 0x04002729 RID: 10025
	private string _title;

	// Token: 0x0400272A RID: 10026
	private string _subtitle;

	// Token: 0x0400272B RID: 10027
	private static UIAccountCreate instance;
}
