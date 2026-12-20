using System;
using System.Collections;
using System.Globalization;
using CodeStage.AdvancedFPSCounter;
using GameAnalyticsSDK;
using IngameDebugConsole;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;

// Token: 0x0200058D RID: 1421
public class Main : MonoBehaviour
{
	// Token: 0x06002301 RID: 8961 RVA: 0x000CFEC4 File Offset: 0x000CE0C4
	private void Awake()
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		Main.IsPTR = this.PTR;
		Main.LoadingScreen = ((this.loadingScreenVideo != null && this.loadingScreenVideoStill != null) ? this.loadingScreenVideoStill : this.loadingScreen);
		LoadingScreenVideo.Create(base.gameObject, this.loadingScreenVideo);
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		Screen.sleepTimeout = -1;
		if (Platform.IsEditor)
		{
			UIGame.ControlScheme = this.controlScheme;
		}
		Main.httpPrefix = (Platform.IsMobile ? "https://" : "http://");
		Debug.unityLogger.filterLogType = (this.EnableLog ? LogType.Log : LogType.Warning);
		if (PlayerPrefs.HasKey("PASSWORD") && !PlayerPrefs.HasKey("PASSWORDENCODE"))
		{
			string value = Util.Base64Encode(PlayerPrefs.GetString("PASSWORD"));
			PlayerPrefs.DeleteKey("PASSWORD");
			PlayerPrefs.SetString("PASSWORDENCODE", value);
			PlayerPrefs.Save();
		}
		base.gameObject.AddComponent<SteamManager>();
		base.gameObject.AddComponent<SteamSystem>();
	}

	// Token: 0x06002302 RID: 8962 RVA: 0x000CFFD1 File Offset: 0x000CE1D1
	private void Start()
	{
		this.Init();
	}

	// Token: 0x06002303 RID: 8963 RVA: 0x000CFFDC File Offset: 0x000CE1DC
	private void Init()
	{
		Shader.globalMaximumLOD = int.MaxValue;
		TextureCompositor.Instance = TextureCompositor.Init(base.transform, true);
		SettingsManager.ToggleFPSMonitorUpdated += this.ToggleFPSMonitor;
		this.ToggleFPSMonitor(SettingsManager.FPSMonitor);
		SettingsManager.ToggleDebugOutputLogUpdated += this.ToggleDebugOutputLogUpdated;
		this.ToggleDebugOutputLogUpdated(SettingsManager.DebugOutputLog);
		AudioManager.Init(base.GetComponent<SFXPlayer>());
		AEC.IsLogEnabled = this.ShowMessages;
		StateManager.Instance.LoadState("scene.initialize");
		this.Initialize();
	}

	// Token: 0x06002304 RID: 8964 RVA: 0x000D0071 File Offset: 0x000CE271
	private void ToggleDebugOutputLogUpdated(bool enabled)
	{
		DebugLogManager debugLogManager = UnityEngine.Object.FindObjectOfType<DebugLogManager>();
		if (debugLogManager == null)
		{
			return;
		}
		debugLogManager.gameObject.SetActive(enabled);
	}

	// Token: 0x06002305 RID: 8965 RVA: 0x000D0088 File Offset: 0x000CE288
	private void Initialize()
	{
		base.StartCoroutine(this.InitializeRoutine());
	}

	// Token: 0x06002306 RID: 8966 RVA: 0x000D0097 File Offset: 0x000CE297
	private IEnumerator InitializeRoutine()
	{
		GameAnalytics.Initialize();
		base.gameObject.AddComponent<FirebaseRemoteNotification>().Init();
		NotificationManager.Instance.CancelAdventureAwaitsNotification();
		GlobalApiRequestGetClientPlatformVersion globalApiRequestGetClientPlatformVersion = new GlobalApiRequestGetClientPlatformVersion(this.clientID);
		using (UnityWebRequest w = UnityWebRequest.Get(globalApiRequestGetClientPlatformVersion.GetURL()))
		{
			string errorTitle = "Unable to load version data";
			string friendlyMsg = "Please check your internet connection and press OK to try again!";
			string customContext = w.url;
			yield return w.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(w, customContext);
			if (w.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, w.error, w.responseCode, null, customContext, null, true, new Action(this.Initialize), MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (w.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, w.error, null, customContext, null, true, new Action(this.Initialize), MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (w.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, w.error, null, customContext, null, true, new Action(this.Initialize), MessageBoxWithDetails.Type.Status);
				yield break;
			}
			try
			{
				GlobalApiResponseGetClientPlatformVersion globalApiResponseGetClientPlatformVersion = JsonConvert.DeserializeObject<GlobalApiResponseGetClientPlatformVersion>(w.downloadHandler.text);
				string text = globalApiResponseGetClientPlatformVersion.minRequiredVersion;
				if (text == null)
				{
					text = "0.0.0";
				}
				string version = Application.version;
				Main.pubCurrentVersion = version;
				Main.pubMinReq = text;
				if (globalApiResponseGetClientPlatformVersion == null)
				{
					Main.ShowGenericUpdateRequired();
					yield break;
				}
				if (globalApiResponseGetClientPlatformVersion.Error == GlobalApiResponseGetClientPlatformVersion.Error_ClientIdNotFound)
				{
					Main.ShowGenericUpdateRequired();
					yield break;
				}
				if (globalApiResponseGetClientPlatformVersion.clientVersion == null)
				{
					errorTitle = "Client version record was null";
					friendlyMsg = "Please check your internet connection and try again!";
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, w.downloadHandler.text, null, customContext, null, false, null, MessageBoxWithDetails.Type.Status);
					Main.ShowGenericUpdateRequired();
					yield break;
				}
				Main.ClientID = globalApiResponseGetClientPlatformVersion.clientVersion.clientID;
				Main.ClientDisplayVersion = Application.version;
				Main.BundlePath = globalApiResponseGetClientPlatformVersion.clientVersion.bundlePath;
				Main.Environment = globalApiResponseGetClientPlatformVersion.clientVersion.environment;
				Main.DevBuild = this.devBuild;
				Main.LocalhostWebAPI = this.localhostWebAPI;
				Main.LocalBundleOverrideEnabled = this.localBundleOverride;
				Main.LocalBundleRoots = (this.localBundleRoots ?? new string[0]);
				if (Platform.IsEditor)
				{
					Main.EditorAutoLogin = this.editorAutoLogin;
				}
				else
				{
					Main.EditorAutoLogin = new EditorAutoLogin();
				}
				if (!Main.CheckVersion(version, text))
				{
					this.delayShowVersionUpdateRequired = true;
					this.delayRequiredClientVersion = globalApiResponseGetClientPlatformVersion.minRequiredVersion;
					PlayerPrefs.SetInt("DisableAutoLogin", 1);
					PlayerPrefs.Save();
				}
				if (PlayerPrefs.GetInt("Environment") != (int)Main.Environment)
				{
					PlayerPrefs.DeleteKey("CurrentServerID");
					PlayerPrefs.SetInt("Environment", (int)Main.Environment);
					PlayerPrefs.Save();
					Caching.ClearCache();
				}
				Main.InitEnvironmentURLs();
			}
			catch (Exception ex)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, null, true, new Action(this.Initialize), MessageBoxWithDetails.Type.Status);
				yield break;
			}
		}
		UnityWebRequest w = null;
		using (UnityWebRequest w = DeviceTracking.Instance.RecordDeviceData(""))
		{
			yield return w.SendWebRequest();
			long.TryParse(w.downloadHandler.text, out DeviceTracking.Instance.EventBitTracker);
			SettingsManager.Init();
			DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.Main_SettingsInitialized);
			FBManager.Initialize();
			DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.Main_FBManagerInitialized);
			LoginManager.Initialize();
			DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.Main_LoginManagerInitialized);
			StateManager.Instance.LoadState("scene.login");
			DeviceTracking.Instance.RecordDeviceEvent(DeviceTracking.DeviceEvent.Main_LoginStateLoadedOk);
			if (Main.IsPTR)
			{
				UIManager.Instance.AddPTRWatermark(this.devBuild);
			}
			NotificationManager.Init();
			if (this.delayShowVersionUpdateRequired && this.delayRequiredClientVersion != null)
			{
				Main.ShowVersionSpecificUpdateRequired(this.delayRequiredClientVersion);
			}
		}
		w = null;
		yield break;
		yield break;
	}

	// Token: 0x06002307 RID: 8967 RVA: 0x000D00A6 File Offset: 0x000CE2A6
	public static void OpenAppleAppStore()
	{
		Application.OpenURL("https://itunes.apple.com/us/app/adventurequest-3d/id968076300");
		Application.Quit();
	}

	// Token: 0x06002308 RID: 8968 RVA: 0x000D00B7 File Offset: 0x000CE2B7
	public static void OpenGooglePlayStore()
	{
		Application.OpenURL("https://play.google.com/store/apps/details?id=com.battleon.aq3d");
		Application.Quit();
	}

	// Token: 0x06002309 RID: 8969 RVA: 0x000D00C8 File Offset: 0x000CE2C8
	public static void CloseApplication()
	{
		Application.Quit();
	}

	// Token: 0x0600230A RID: 8970 RVA: 0x000D00D0 File Offset: 0x000CE2D0
	public static void InitEnvironmentURLs()
	{
		if (Main.IsPTR)
		{
			Main.BugReportURL = "https://bugs.artix.com/tracker/category?appID=17";
			Main.Environment = global::Environment.PTR;
		}
		switch (Main.Environment)
		{
		case global::Environment.Live:
			Main.APPLICATION_PATH = Main.httpPrefix + "cdn.aq3d.com/game";
			Main.WebServiceURL_ForceSecure = "https://game.aq3d.com/api";
			Main.WebServiceURL = Main.httpPrefix + "game.aq3d.com/api";
			Main.WebAccountURL = Main.httpPrefix + "game.aq3d.com/account";
			Main.FBRedirectURL_ForceSecure = "https://game.aq3d.com";
			break;
		case global::Environment.LiveBypassCDN:
			Main.APPLICATION_PATH = Main.httpPrefix + "game.aq3d.com/game";
			Main.WebServiceURL_ForceSecure = "https://game.aq3d.com/api";
			Main.WebServiceURL = Main.httpPrefix + "game.aq3d.com/api";
			Main.WebAccountURL = Main.httpPrefix + "game.aq3d.com/account";
			Main.FBRedirectURL_ForceSecure = "https://game.aq3d.com";
			break;
		case global::Environment.Stage:
			Main.APPLICATION_PATH = Main.httpPrefix + "stage.aq3d.com/game";
			Main.WebServiceURL_ForceSecure = "https://stage.aq3d.com/api";
			Main.WebServiceURL = Main.httpPrefix + "stage.aq3d.com/api";
			Main.WebAccountURL = Main.httpPrefix + "stage.aq3d.com/account";
			Main.FBRedirectURL_ForceSecure = "https://stage.aq3d.com";
			break;
		case global::Environment.Content:
			Main.APPLICATION_PATH = Main.httpPrefix + "content.aq3d.com/game";
			Main.WebServiceURL_ForceSecure = "https://content.aq3d.com/api";
			Main.WebServiceURL = Main.httpPrefix + "content.aq3d.com/api";
			Main.WebAccountURL = Main.httpPrefix + "content.aq3d.com/account";
			Main.FBRedirectURL_ForceSecure = "https://content.aq3d.com";
			break;
		case global::Environment.Code:
			Main.APPLICATION_PATH = Main.httpPrefix + "code.aq3d.com/game";
			Main.WebServiceURL_ForceSecure = "https://code.aq3d.com/api";
			Main.WebServiceURL = Main.httpPrefix + "code.aq3d.com/api";
			Main.WebAccountURL = Main.httpPrefix + "code.aq3d.com/account";
			Main.FBRedirectURL_ForceSecure = "https://code.aq3d.com";
			break;
		case global::Environment.Code2:
			Main.APPLICATION_PATH = Main.httpPrefix + "code2.aq3d.com/game";
			Main.WebServiceURL_ForceSecure = "https://code2.aq3d.com/api";
			Main.WebServiceURL = Main.httpPrefix + "code2.aq3d.com/api";
			Main.WebAccountURL = Main.httpPrefix + "code2.aq3d.com/account";
			Main.FBRedirectURL_ForceSecure = "https://code2.aq3d.com";
			break;
		case global::Environment.PTR:
			Main.APPLICATION_PATH = Main.httpPrefix + "ptr.aq3d.com/game";
			Main.WebServiceURL_ForceSecure = "https://ptr.aq3d.com/api";
			Main.WebServiceURL = Main.httpPrefix + "ptr.aq3d.com/api";
			Main.WebAccountURL = Main.httpPrefix + "ptr.aq3d.com/account";
			Main.FBRedirectURL_ForceSecure = "https://ptr.aq3d.com";
			break;
		}
		if (Main.LocalhostWebAPI)
		{
			Main.WebServiceURL = "http://localhost:51232";
			Main.WebServiceURL_ForceSecure = "http://localhost:51232";
		}
		Main.AssetBundleURL = Main.GetBundlePath();
		Main.TextureURL = Main.APPLICATION_PATH + "/gamefiles/textures/";
		Debug.Log("APPLICATION_PATH : '" + Main.APPLICATION_PATH + "'");
		Debug.Log("WebServiceURL_ForceSecure: " + Main.WebServiceURL_ForceSecure);
		Debug.Log("WebServiceURL: " + Main.WebServiceURL);
		Debug.Log("WebAccountURL: " + Main.WebAccountURL);
		Debug.Log("FacebookRedirectPrefix: " + Main.FBRedirectURL_ForceSecure);
		Debug.Log("TextureURL: " + Main.TextureURL);
		LocalBundleOverride.LogStatus();
		Main.EnvironmentsInitialized = true;
	}

	// Token: 0x0600230B RID: 8971 RVA: 0x000D0430 File Offset: 0x000CE630
	private static string GetBundlePath()
	{
		string text = "/pc/";
		Main.BundlePlatformFolder = text.Trim('/');
		return Main.APPLICATION_PATH + "/gamefiles/" + Main.BundlePath + text;
	}

	// Token: 0x0600230C RID: 8972 RVA: 0x000D046B File Offset: 0x000CE66B
	public void OnApplicationQuit()
	{
		Debug.Log(" > OnApplicationQuit");
		if (AEC.getInstance() != null)
		{
			AEC.getInstance().close();
		}
		NotificationManager.Instance.ScheduleAdventureAwaitsNotification();
	}

	// Token: 0x0600230D RID: 8973 RVA: 0x000D0498 File Offset: 0x000CE698
	public static void ShowGenericUpdateRequired()
	{
		MessageBox.Show("Update Required", "Close and reopen Steam to install the latest AQ3D update to play!", "Exit", delegate()
		{
			Main.CloseApplication();
		});
	}

	// Token: 0x0600230E RID: 8974 RVA: 0x000D04CD File Offset: 0x000CE6CD
	public static void ShowVersionSpecificUpdateRequired(string minRequiredVersion)
	{
		MessageBox.Show("Update Required", "Close and reopen Steam to install AQ3D version " + minRequiredVersion + "!", "Exit", delegate()
		{
			Main.CloseApplication();
		});
	}

	// Token: 0x0600230F RID: 8975 RVA: 0x000D050D File Offset: 0x000CE70D
	private void ToggleFPSMonitor(bool newValue)
	{
		AFPSCounter.Instance.OperationMode = (newValue ? OperationMode.Normal : OperationMode.Disabled);
	}

	// Token: 0x06002310 RID: 8976 RVA: 0x000D0520 File Offset: 0x000CE720
	private void OnDisable()
	{
		SettingsManager.ToggleFPSMonitorUpdated -= this.ToggleFPSMonitor;
		SettingsManager.ToggleDebugOutputLogUpdated -= this.ToggleDebugOutputLogUpdated;
	}

	// Token: 0x06002311 RID: 8977 RVA: 0x000D0544 File Offset: 0x000CE744
	public static bool CheckVersion(string currentVersion, string requiredVersion)
	{
		int num = int.Parse(requiredVersion.Substring(0, 1));
		int num2 = int.Parse(requiredVersion.Substring(2, requiredVersion.Substring(2).LastIndexOf(".")));
		int num3 = int.Parse(requiredVersion.Substring(requiredVersion.LastIndexOf(".") + 1));
		int num4 = int.Parse(currentVersion.Substring(0, 1));
		int num5 = int.Parse(currentVersion.Substring(2, currentVersion.Substring(2).LastIndexOf(".")));
		int num6 = int.Parse(currentVersion.Substring(currentVersion.LastIndexOf(".") + 1));
		if (num != num4)
		{
			return num4 > num;
		}
		if (num2 == num5)
		{
			return num6 >= num3;
		}
		return num5 > num2;
	}

	// Token: 0x0400202A RID: 8234
	public const string GLOBAL_BUILD_VERSION_PATH_EDITOR = "http://global.aq3d.com/api/Client/GetClientVersion?key=7qNbrUHnRrpg&clientID=";

	// Token: 0x0400202B RID: 8235
	public static int ClientID;

	// Token: 0x0400202C RID: 8236
	public static string ClientDisplayVersion;

	// Token: 0x0400202D RID: 8237
	public static int DevBuild;

	// Token: 0x0400202E RID: 8238
	public static global::Environment Environment;

	// Token: 0x0400202F RID: 8239
	public static bool IsPTR;

	// Token: 0x04002030 RID: 8240
	public static bool LocalhostWebAPI;

	// Token: 0x04002031 RID: 8241
	public static EditorAutoLogin EditorAutoLogin;

	// Token: 0x04002032 RID: 8242
	public static Texture2D LoadingScreen;

	// Token: 0x04002033 RID: 8243
	public static string APPLICATION_PATH;

	// Token: 0x04002034 RID: 8244
	public static string TextureURL;

	// Token: 0x04002035 RID: 8245
	public static string AssetBundleURL;

	// Token: 0x04002036 RID: 8246
	public static string WebServiceURL;

	// Token: 0x04002037 RID: 8247
	public static string WebServiceURL_ForceSecure;

	// Token: 0x04002038 RID: 8248
	public static string WebAccountURL;

	// Token: 0x04002039 RID: 8249
	public static string FBRedirectURL_ForceSecure;

	// Token: 0x0400203A RID: 8250
	public static string BundlePath;

	// Token: 0x0400203B RID: 8251
	public static string BundlePlatformFolder = "web";

	// Token: 0x0400203C RID: 8252
	public static bool LocalBundleOverrideEnabled;

	// Token: 0x0400203D RID: 8253
	public static string[] LocalBundleRoots = new string[0];

	// Token: 0x0400203E RID: 8254
	public static string TermsURL = "https://www.artix.com/policy-terms";

	// Token: 0x0400203F RID: 8255
	public static string PrivacyURL = "https://www.artix.com/policy-privacy/";

	// Token: 0x04002040 RID: 8256
	public static string BugReportURL = "https://bugs.artix.com/tracker/category?appID=11";

	// Token: 0x04002041 RID: 8257
	public static string ContactSupportURL = "https://support.artix.com/hc/en-us/requests/new?ticket_form_id=360000070392";

	// Token: 0x04002042 RID: 8258
	public static string StatusTwitterURL = "https://twitter.com/aq3dstatus";

	// Token: 0x04002043 RID: 8259
	public static bool EnvironmentsInitialized;

	// Token: 0x04002044 RID: 8260
	public static string httpPrefix = "https://";

	// Token: 0x04002045 RID: 8261
	public static string SupportURL = "http://support.artix.com";

	// Token: 0x04002046 RID: 8262
	[Tooltip("Background image of the loading screens. The one place to set it: scene.initialize, scene.login, Loader and LoaderScreenie all show this image (see LoadingScreenTexture.cs). Not used while a Loading Screen Video is set.")]
	public Texture2D loadingScreen;

	// Token: 0x04002047 RID: 8263
	[Tooltip("Optional. A video (.mp4 or .webm) that plays on the loading screens in place of the Loading Screen image. Empty = the image only.")]
	public VideoClip loadingScreenVideo;

	// Token: 0x04002048 RID: 8264
	[ReadOnly]
	[Tooltip("Made automatically when this scene is saved: the first frame of Loading Screen Video, saved as an image next to it. It shows for the moment before the video's first frame is decoded, and stays if the video cannot play.")]
	public Texture2D loadingScreenVideoStill;

	// Token: 0x04002049 RID: 8265
	public int clientID;

	// Token: 0x0400204A RID: 8266
	public int devBuild;

	// Token: 0x0400204B RID: 8267
	public bool localhostWebAPI;

	// Token: 0x0400204C RID: 8268
	public bool PTR;

	// Token: 0x0400204D RID: 8269
	public EditorAutoLogin editorAutoLogin;

	// Token: 0x0400204E RID: 8270
	[Header("Dev-only local bundle override (Editor / Development Build only)")]
	[Tooltip("Load locally built asset bundles from the Local Bundle Roots instead of the content server. Compiled out of release builds. See LocalBundleOverride.cs.")]
	public bool localBundleOverride;

	// Token: 0x0400204F RID: 8271
	[Tooltip("Root folders holding locally built bundles, e.g. C:/AE/AQ3D/Characters/AssetBundles and C:/AE/AQ3D/Maps/AssetBundles. The platform folder (pc, osx, ...) is appended automatically. Newest matching file wins.")]
	public string[] localBundleRoots;

	// Token: 0x04002050 RID: 8272
	public static string pubMinReq;

	// Token: 0x04002051 RID: 8273
	public static string pubCurrentVersion;

	// Token: 0x04002052 RID: 8274
	[ReadOnly]
	public ClientVersion clientVersion;

	// Token: 0x04002053 RID: 8275
	public ControlScheme controlScheme;

	// Token: 0x04002054 RID: 8276
	[Tooltip("If checked the editor will display ALL messages (Log+), unchecked only Warning+ will be displayed")]
	public bool EnableLog;

	// Token: 0x04002055 RID: 8277
	public bool ShowMessages;

	// Token: 0x04002056 RID: 8278
	private bool delayShowVersionUpdateRequired;

	// Token: 0x04002057 RID: 8279
	private string delayRequiredClientVersion;

	// Token: 0x04002058 RID: 8280
	public TextureCompositor Compositor;
}
