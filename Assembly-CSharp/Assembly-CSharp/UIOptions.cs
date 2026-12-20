using System;
using UnityEngine;

// Token: 0x020006BB RID: 1723
public class UIOptions : UIWindow
{
	// Token: 0x0600319F RID: 12703 RVA: 0x0015D168 File Offset: 0x0015B368
	private void Awake()
	{
		UIOptions.mInstance = this;
		this.Init();
		this.settings.Clicked += this.OnSettingsClick;
		this.exit.Clicked += this.OnExitClick;
		this.cache.Clicked += this.OnCacheClick;
		this.fblogout.Clicked += this.OnLogoutClick;
		this.ResetSettings.Clicked += this.OnResetSettingsClick;
	}

	// Token: 0x060031A0 RID: 12704 RVA: 0x0015D1F4 File Offset: 0x0015B3F4
	private void OnDestroy()
	{
		UIOptions.mInstance = null;
		this.settings.Clicked -= this.OnSettingsClick;
		this.exit.Clicked -= this.OnExitClick;
		this.cache.Clicked -= this.OnCacheClick;
		this.fblogout.Clicked -= this.OnLogoutClick;
		this.ResetSettings.Clicked -= this.OnResetSettingsClick;
	}

	// Token: 0x060031A1 RID: 12705 RVA: 0x0015D27C File Offset: 0x0015B47C
	public static void Show()
	{
		UIWindow.ClearWindows();
		if (UIOptions.mInstance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UIOptions"), UIManager.Instance.transform);
			gameObject.name = "UIOptions";
			UIOptions.mInstance = gameObject.GetComponent<UIOptions>();
		}
	}

	// Token: 0x060031A2 RID: 12706 RVA: 0x0015D2CC File Offset: 0x0015B4CC
	protected override void Init()
	{
		base.Init();
		this.fblogout.gameObject.SetActive(!string.IsNullOrEmpty(FBManager.FacebookAccessToken) || !string.IsNullOrEmpty(FBManager.FacebookAuthenticationToken));
		this.container.GetComponent<UIGrid>().Reposition();
	}

	// Token: 0x060031A3 RID: 12707 RVA: 0x0015D31B File Offset: 0x0015B51B
	private void OnExitClick(UIItem item)
	{
		Confirmation.Show("Exit Game", "The application will close, are you sure?", delegate(bool b)
		{
			if (b)
			{
				Application.Quit();
			}
		}, false, true, false);
	}

	// Token: 0x060031A4 RID: 12708 RVA: 0x0015D34E File Offset: 0x0015B54E
	private void OnSettingsClick(UIItem item)
	{
		UISettings.Show(UISettings.Tab.General, 0.8f);
	}

	// Token: 0x060031A5 RID: 12709 RVA: 0x0015D35B File Offset: 0x0015B55B
	private void OnCacheClick(UIItem item)
	{
		Confirmation.Show("Clear Cache", "Warning! This will delete all local content. Are you sure you want to clear cache?", delegate(bool b)
		{
			if (b)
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
				this.Close();
			}
		}, false, true, false);
	}

	// Token: 0x060031A6 RID: 12710 RVA: 0x0015D37B File Offset: 0x0015B57B
	private void OnResetSettingsClick(UIItem item)
	{
		Confirmation.Show("Reset Settings", "Warning! This will delete all user preferences and guest account progress. Are you sure you want to reset settings?", delegate(bool b)
		{
			if (b)
			{
				PlayerPrefs.DeleteAll();
				PlayerPrefs.Save();
				this.Close();
			}
		}, false, true, false);
	}

	// Token: 0x060031A7 RID: 12711 RVA: 0x0015D39C File Offset: 0x0015B59C
	private void OnLogoutClick(UIItem item)
	{
		FBManager.Logout();
		this.fblogout.gameObject.SetActive(false);
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().InvalidateBounds();
		this.container.parent.GetComponent<UIPanel>().SetDirty();
	}

	// Token: 0x04002F95 RID: 12181
	private static UIOptions mInstance;

	// Token: 0x04002F96 RID: 12182
	public Transform container;

	// Token: 0x04002F97 RID: 12183
	public UIItem exit;

	// Token: 0x04002F98 RID: 12184
	public UIItem settings;

	// Token: 0x04002F99 RID: 12185
	public UIItem cache;

	// Token: 0x04002F9A RID: 12186
	public UIItem fblogout;

	// Token: 0x04002F9B RID: 12187
	public UIItem ResetSettings;
}
