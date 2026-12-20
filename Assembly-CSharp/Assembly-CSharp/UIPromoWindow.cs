using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020006C2 RID: 1730
public class UIPromoWindow : UIWindow
{
	// Token: 0x06003206 RID: 12806 RVA: 0x00160384 File Offset: 0x0015E584
	public static void Show()
	{
		if (UIPromoWindow.wasShownThisSession || Entities.Instance.me.Level <= 2)
		{
			return;
		}
		UIPromoWindow.LoadShownPromos();
		if (UIPromoWindow.instance == null)
		{
			UIWindow.ClearWindows();
			UIPromoWindow.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/PromoWindow"), UIManager.Instance.transform).GetComponent<UIPromoWindow>();
			UIPromoWindow.instance.Init();
			UIPromoWindow.instance.View.SetActive(false);
		}
		UIPromoWindow.instance.StartCoroutine(UIPromoWindow.instance.GrabPromos());
		UIPromoWindow.wasShownThisSession = true;
	}

	// Token: 0x06003207 RID: 12807 RVA: 0x0016041C File Offset: 0x0015E61C
	protected override void Init()
	{
		base.Init();
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnAction.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnActionClick));
	}

	// Token: 0x06003208 RID: 12808 RVA: 0x00160492 File Offset: 0x0015E692
	public IEnumerator GrabPromos()
	{
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Game/GetCustomScreens"))
		{
			string errorTitle = "Failed to load promos!";
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					UIPromoWindow.promos = JsonConvert.DeserializeObject<List<CustomPromoScreen>>(JsonConvert.DeserializeObject<APIResponse>(www.downloadHandler.text).Message);
				}
				catch (Exception ex)
				{
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					friendlyMsg = "Unable to process response from the server.";
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
				UIPromoWindow.instance.LoadPromo();
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06003209 RID: 12809 RVA: 0x0016049A File Offset: 0x0015E69A
	public virtual void OnCloseClick(GameObject go)
	{
		this.Destroy();
	}

	// Token: 0x0600320A RID: 12810 RVA: 0x001604A4 File Offset: 0x0015E6A4
	protected override void Destroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnAction.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnActionClick));
		base.Destroy();
	}

	// Token: 0x0600320B RID: 12811 RVA: 0x0016051C File Offset: 0x0015E71C
	public void LoadPromo()
	{
		using (List<CustomPromoScreen>.Enumerator enumerator = UIPromoWindow.shownPromos.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				CustomPromoScreen c = enumerator.Current;
				UIPromoWindow.promos = (from x in UIPromoWindow.promos
				where x.ID != c.ID
				select x).ToList<CustomPromoScreen>();
			}
		}
		if (UIPromoWindow.promos.Count == 0)
		{
			this.Destroy();
			return;
		}
		UIPromoWindow.currentPromo = UIPromoWindow.promos[0];
		UIPromoWindow.instance.LabelButton.text = UIPromoWindow.currentPromo.Label;
		UIPromoWindow.currentPromo.LastShown = new DateTime?(DateTime.Now);
		base.StartCoroutine(UIPromoWindow.instance.LoadTexture());
	}

	// Token: 0x0600320C RID: 12812 RVA: 0x001605F4 File Offset: 0x0015E7F4
	public IEnumerator LoadTexture()
	{
		UnityWebRequest www = UnityWebRequestTexture.GetTexture(Main.APPLICATION_PATH + "/" + UIPromoWindow.currentPromo.URLImage);
		using (www)
		{
			string errorTitle = "Failed to LoadTexture";
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "URLImage: " + UIPromoWindow.currentPromo.URLImage;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					this.TargetTexture.mainTexture = DownloadHandlerTexture.GetContent(www);
				}
				catch (Exception ex)
				{
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				}
			}
			if (UIPromoWindow.currentPromo.Action == "")
			{
				this.btnAction.gameObject.SetActive(false);
			}
			UIPromoWindow.instance.View.SetActive(true);
			UIPromoWindow.shownPromos.Add(UIPromoWindow.currentPromo);
			try
			{
				PlayerPrefs.SetString("PromosLastShown", JsonConvert.SerializeObject(UIPromoWindow.shownPromos));
			}
			catch (Exception ex2)
			{
				ErrorReporting.Instance.ReportError(errorTitle, "Unable to save shown promotions.", ex2.Message, null, customContext, ex2, true, null, MessageBoxWithDetails.Type.Status);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest unityWebRequest = null;
		yield break;
		yield break;
	}

	// Token: 0x0600320D RID: 12813 RVA: 0x00160604 File Offset: 0x0015E804
	public void OnActionClick(GameObject go)
	{
		string action = UIPromoWindow.currentPromo.Action;
		if (action[0] == '/')
		{
			string[] msgparts = action.Substring(1).Split(' ', StringSplitOptions.None);
			string a = msgparts[0].ToLower();
			if (!(a == "join"))
			{
				if (!(a == "www"))
				{
					if (!(a == "iapstore"))
					{
						if (!(a == "shop"))
						{
							if (a == "craftshop")
							{
								if (msgparts.Length > 1 && msgparts[1].Length > 0)
								{
									UIMerge.Load(int.Parse(msgparts[1]));
								}
							}
						}
						else if (msgparts.Length > 1 && msgparts[1].Length > 0)
						{
							UIShop.LoadShop(int.Parse(msgparts[1]), ShopType.Shop, 0);
						}
					}
					else
					{
						UIIAPStore.Show(false);
					}
				}
				else if (msgparts.Length > 1 && msgparts[1].Length > 0)
				{
					Confirmation.OpenUrl(msgparts[1]);
				}
			}
			else if (msgparts.Length > 1 && msgparts[1].Length > 0)
			{
				if (Entities.Instance.me.Level < UIPromoWindow.currentPromo.MinLevel)
				{
					Confirmation.Show("Level", "This area is recommended for level " + UIPromoWindow.currentPromo.MinLevel.ToString() + " or higher.  Do you want to continue?", delegate(bool b)
					{
						if (b)
						{
							this.JoinArea(msgparts[1]);
						}
					}, false, true, false);
					return;
				}
				this.JoinArea(msgparts[1]);
			}
		}
		this.Destroy();
	}

	// Token: 0x0600320E RID: 12814 RVA: 0x001607CC File Offset: 0x0015E9CC
	public static void LoadShownPromos()
	{
		if (PlayerPrefs.HasKey("PromosLastShown"))
		{
			try
			{
				UIPromoWindow.shownPromos = JsonConvert.DeserializeObject<List<CustomPromoScreen>>(PlayerPrefs.GetString("PromosLastShown"));
			}
			catch
			{
				Debug.LogError("Error Parsing PromosLastShown");
			}
			if (UIPromoWindow.shownPromos.Count >= 1)
			{
				try
				{
					foreach (CustomPromoScreen customPromoScreen in UIPromoWindow.shownPromos)
					{
						if ((DateTime.Now - customPromoScreen.LastShown.Value).TotalDays >= 1.0)
						{
							customPromoScreen.ID = -99;
						}
					}
					UIPromoWindow.shownPromos = (from x in UIPromoWindow.shownPromos
					where x.ID != -99
					select x).ToList<CustomPromoScreen>();
				}
				catch
				{
					Debug.LogError("Error culling shownPromos");
				}
			}
		}
	}

	// Token: 0x0600320F RID: 12815 RVA: 0x001608E4 File Offset: 0x0015EAE4
	private void JoinArea(string name)
	{
		Game.Instance.SendAreaJoinCommand(name);
	}

	// Token: 0x04002FF8 RID: 12280
	public static List<CustomPromoScreen> promos;

	// Token: 0x04002FF9 RID: 12281
	private static UIPromoWindow instance;

	// Token: 0x04002FFA RID: 12282
	private static bool wasShownThisSession = false;

	// Token: 0x04002FFB RID: 12283
	public string URL;

	// Token: 0x04002FFC RID: 12284
	public UITexture TargetTexture;

	// Token: 0x04002FFD RID: 12285
	public UIButton btnClose;

	// Token: 0x04002FFE RID: 12286
	public UIButton btnAction;

	// Token: 0x04002FFF RID: 12287
	public UILabel LabelButton;

	// Token: 0x04003000 RID: 12288
	public GameObject View;

	// Token: 0x04003001 RID: 12289
	private static CustomPromoScreen currentPromo;

	// Token: 0x04003002 RID: 12290
	private static List<CustomPromoScreen> shownPromos = new List<CustomPromoScreen>();
}
