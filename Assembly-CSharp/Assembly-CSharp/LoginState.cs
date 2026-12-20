using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SignInWithApple;

// Token: 0x0200058B RID: 1419
public class LoginState : State
{
	// Token: 0x060022F1 RID: 8945 RVA: 0x000CF62C File Offset: 0x000CD82C
	private void Start()
	{
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginState_StartedOk);
		if (Session.pendingGoto != null)
		{
			StateManager.Instance.LoadState("scene.charselect");
		}
		if (Session.pendingServer != null)
		{
			StateManager.Instance.LoadState("scene.charselect");
		}
		this.btnLoginApple.gameObject.SetActive(false);
		this.lblVersion.text = "Version ";
		if (Main.IsPTR)
		{
			UILabel uilabel = this.lblVersion;
			uilabel.text = uilabel.text + "PTRb" + Main.DevBuild.ToString();
			this.lblEnvironment.text = "";
		}
		else if (Main.Environment == global::Environment.PTR || Main.Environment == global::Environment.Code2 || Main.Environment == global::Environment.Code || Main.Environment == global::Environment.Content || Main.Environment == global::Environment.Stage)
		{
			UILabel uilabel2 = this.lblVersion;
			uilabel2.text = uilabel2.text + Main.ClientDisplayVersion + "b" + Main.DevBuild.ToString();
			this.lblEnvironment.text = Main.Environment.ToString() + " Environment";
		}
		else
		{
			this.lblEnvironment.text = Main.ClientDisplayVersion;
		}
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginState_VersionAndEnvironmentTextDisplayedOk);
		UIEventListener uieventListener = UIEventListener.Get(this.btnLoginAQ3D.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick_LoginAQ3D));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnLoginFacebook.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnClick_LoginFB));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnGuest.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnClick_LoginGuest));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnLoginApple.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnClick_LoginApple));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnPrivacyPolicy.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnClick_PrivacyPolicy));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnTermsOfService.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnClick_TermsOfService));
		FBManager.OnReadPermission = (Action<bool, string>)Delegate.Combine(FBManager.OnReadPermission, new Action<bool, string>(this.HandleReadPermission));
		bool active = !PlayerPrefs.HasKey("USERNAME") && !PlayerPrefs.HasKey("PASSWORDENCODE") && !PlayerPrefs.HasKey("GUESTGUIDCONVERTED") && !PlayerPrefs.HasKey("FBAT") && !PlayerPrefs.HasKey("JWT");
		this.btnGuest.gameObject.SetActive(active);
		this.OrLine.SetActive(active);
		if (PlayerPrefs.HasKey("GUESTGUID") && PlayerPrefs.HasKey("GuestGuidCharName"))
		{
			this.lblBtnGuest.text = "Continue as Guest";
		}
		else
		{
			this.lblBtnGuest.text = "Start as New Guest";
		}
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginState_DisplayGuestButtonOk);
		if (Main.IsPTR)
		{
			MessageBox.Show("Public Test Realm (PTR)", "This is a special testing realm which uses a copy of your character. If your account is new, you may not be able to log in. The server may reset often. Please go to options and clear your cache when switching between this and the Live Game.", null);
		}
		else if (LoginManager.firstTimeLoadingLoginState && PlayerPrefs.GetInt("DisableAutoLogin") == 0)
		{
			LoginManager.firstTimeLoadingLoginState = false;
			if (PlayerPrefs.HasKey("LastLoginMethod"))
			{
				switch (PlayerPrefs.GetInt("LastLoginMethod"))
				{
				case 1:
					if (PlayerPrefs.HasKey("USERNAME") && PlayerPrefs.HasKey("PASSWORDENCODE"))
					{
						DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginState_AttemptAutoLoginAQ3D);
						LoginManager.LoginAQ3D(PlayerPrefs.GetString("USERNAME"), Util.Base64Decode(PlayerPrefs.GetString("PASSWORDENCODE")));
					}
					break;
				case 2:
					if (PlayerPrefs.HasKey("FBAT"))
					{
					}
					break;
				case 3:
				{
					bool flag = PlayerPrefs.HasKey("GUESTGUID");
					bool flag2 = PlayerPrefs.HasKey("GuestGuidCharName");
					bool flag3 = PlayerPrefs.HasKey("GUESTGUIDCONVERTED");
					if (flag && flag2 && !flag3)
					{
						DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginState_AttemptAutoLoginGuest);
						LoginManager.LoginGuest();
					}
					break;
				}
				}
			}
		}
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginState_Complete);
		if (Main.EditorAutoLogin.LogIn)
		{
			base.StartCoroutine(this.AutoLogin());
			return;
		}
		AudioManager.PlayBGMClip(this.loginTrack);
	}

	// Token: 0x060022F2 RID: 8946 RVA: 0x000CFA7F File Offset: 0x000CDC7F
	private IEnumerator AutoLogin()
	{
		yield return null;
		this.OnClick_LoginAQ3D(null);
		yield break;
	}

	// Token: 0x060022F3 RID: 8947 RVA: 0x000CFA90 File Offset: 0x000CDC90
	private void OnDestroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnLoginAQ3D.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick_LoginAQ3D));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnLoginFacebook.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnClick_LoginFB));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnGuest.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnClick_LoginGuest));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnLoginApple.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnClick_LoginApple));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnPrivacyPolicy.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnClick_PrivacyPolicy));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnTermsOfService.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnClick_TermsOfService));
		FBManager.OnReadPermission = (Action<bool, string>)Delegate.Remove(FBManager.OnReadPermission, new Action<bool, string>(this.HandleReadPermission));
	}

	// Token: 0x060022F4 RID: 8948 RVA: 0x000CFBE3 File Offset: 0x000CDDE3
	private void OnClick_LoginGuest(GameObject go)
	{
		if (!Main.CheckVersion(Main.pubCurrentVersion, Main.pubMinReq))
		{
			Main.ShowVersionSpecificUpdateRequired(Main.pubMinReq);
			return;
		}
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginState_OnLoginGuestClick);
		LoginManager.LoginGuest();
	}

	// Token: 0x060022F5 RID: 8949 RVA: 0x000CFC14 File Offset: 0x000CDE14
	private void OnClick_LoginFB(GameObject go)
	{
		if (Input.GetKey(KeyCode.LeftShift))
		{
			AssetBundleManager.UnloadAll();
			if (Caching.ClearCache())
			{
				Debug.LogWarning("Cache cleared!");
			}
			else
			{
				Debug.LogWarning("Could not clear cache!");
			}
		}
		if (!Main.CheckVersion(Main.pubCurrentVersion, Main.pubMinReq))
		{
			Main.ShowVersionSpecificUpdateRequired(Main.pubMinReq);
			return;
		}
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginState_OnLoginFBClick);
		FBManager.Login();
	}

	// Token: 0x060022F6 RID: 8950 RVA: 0x000CFC7C File Offset: 0x000CDE7C
	private void HandleReadPermission(bool success, string error)
	{
		if (success)
		{
			LoginManager.LoginFacebook();
			return;
		}
		LoginManager.LoginFailed();
		MessageBox.Show("Facebook Login Failed", error, null);
	}

	// Token: 0x060022F7 RID: 8951 RVA: 0x000CFC98 File Offset: 0x000CDE98
	private void OnClick_LoginAQ3D(GameObject go)
	{
		if (Input.GetKey(KeyCode.LeftShift) || Main.EditorAutoLogin.ClearCache)
		{
			AssetBundleManager.UnloadAll();
			if (Caching.ClearCache())
			{
				Debug.LogWarning("Cache cleared!");
			}
			else
			{
				Debug.LogWarning("Could not clear cache!");
			}
		}
		if (!Main.CheckVersion(Main.pubCurrentVersion, Main.pubMinReq))
		{
			Main.ShowVersionSpecificUpdateRequired(Main.pubMinReq);
			return;
		}
		DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.LoginState_OnLoginUsernamePasswordClick);
		UIAccountCreate.Instance.ShowAQ3DLoginOrCreate();
	}

	// Token: 0x060022F8 RID: 8952 RVA: 0x000CFD11 File Offset: 0x000CDF11
	private void OnClick_LoginApple(GameObject go)
	{
		base.gameObject.GetComponent<SignInWithApple>().Login(new SignInWithApple.Callback(this.OnLogin));
	}

	// Token: 0x060022F9 RID: 8953 RVA: 0x000CFD30 File Offset: 0x000CDF30
	private void OnLogin(SignInWithApple.CallbackArgs args)
	{
		if (!string.IsNullOrWhiteSpace(args.error))
		{
			LoginManager.LoginFailed();
			if (!args.error.Contains("1001") && !args.error.Contains("1000"))
			{
				MessageBox.Show("Apple Login Failed", args.error, null);
			}
			return;
		}
		if (string.IsNullOrEmpty(args.userInfo.idToken))
		{
			LoginManager.LoginFailed();
			MessageBox.Show("Apple Login Failed", "Invalid Token", null);
			return;
		}
		if (args.userInfo.idToken.Split('.', StringSplitOptions.None).Length != 3)
		{
			LoginManager.LoginFailed();
			MessageBox.Show("Apple Login Failed", "Invalid Token", null);
			return;
		}
		PlayerPrefs.SetString("JWT", args.userInfo.idToken);
		PlayerPrefs.Save();
		if (!Main.CheckVersion(Main.pubCurrentVersion, Main.pubMinReq))
		{
			Main.ShowVersionSpecificUpdateRequired(Main.pubMinReq);
			return;
		}
		LoginManager.LoginApple(args.userInfo.idToken);
	}

	// Token: 0x060022FA RID: 8954 RVA: 0x000CFE21 File Offset: 0x000CE021
	private void OnClick_PrivacyPolicy(GameObject go)
	{
		WebView.OpenURL(Main.PrivacyURL);
	}

	// Token: 0x060022FB RID: 8955 RVA: 0x000CFE2D File Offset: 0x000CE02D
	private void OnClick_TermsOfService(GameObject go)
	{
		WebView.OpenURL(Main.TermsURL);
	}

	// Token: 0x060022FC RID: 8956 RVA: 0x000CFE39 File Offset: 0x000CE039
	public void ShowOptions()
	{
		UIOptions.Show();
	}

	// Token: 0x060022FD RID: 8957 RVA: 0x000CFE40 File Offset: 0x000CE040
	private void HideButtons()
	{
		this.btnLoginAQ3D.gameObject.SetActive(false);
		this.btnLoginFacebook.gameObject.SetActive(false);
		this.btnGuest.gameObject.SetActive(false);
	}

	// Token: 0x060022FE RID: 8958 RVA: 0x000CFE75 File Offset: 0x000CE075
	private void ShowButtons()
	{
		this.btnLoginAQ3D.gameObject.SetActive(true);
		this.btnLoginFacebook.gameObject.SetActive(true);
		this.btnGuest.gameObject.SetActive(true);
	}

	// Token: 0x060022FF RID: 8959 RVA: 0x000CFEAA File Offset: 0x000CE0AA
	public override void Close()
	{
		base.Close();
		LoginManager.Instance.Reset();
	}

	// Token: 0x04002017 RID: 8215
	public UIButtonColor btnLoginAQ3D;

	// Token: 0x04002018 RID: 8216
	public UIButtonColor btnLoginFacebook;

	// Token: 0x04002019 RID: 8217
	public UIButtonColor btnGuest;

	// Token: 0x0400201A RID: 8218
	public UIButtonColor btnLoginApple;

	// Token: 0x0400201B RID: 8219
	public UIButtonColor btnPrivacyPolicy;

	// Token: 0x0400201C RID: 8220
	public UIButtonColor btnTermsOfService;

	// Token: 0x0400201D RID: 8221
	public UILabel lblVersion;

	// Token: 0x0400201E RID: 8222
	public UILabel lblEnvironment;

	// Token: 0x0400201F RID: 8223
	public UILabel lblBtnGuest;

	// Token: 0x04002020 RID: 8224
	public GameObject OrLine;

	// Token: 0x04002021 RID: 8225
	public AudioClip loginTrack;
}
