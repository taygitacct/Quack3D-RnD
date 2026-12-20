using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020006B5 RID: 1717
public class UINews : UIFullscreenWindow
{
	// Token: 0x06003174 RID: 12660 RVA: 0x0015C464 File Offset: 0x0015A664
	public static void LoadNewsApop()
	{
		if (UINews.NewsID > 0 && UINews.CurrentNPCIA == null)
		{
			DialogueSlotManager.Initialized += UINews.CancelOrClose;
			ApopDownloader.GetApops(new List<int>
			{
				UINews.NewsID
			}, new Action<List<NPCIA>>(UINews.OnLoadEndHandler));
		}
	}

	// Token: 0x06003175 RID: 12661 RVA: 0x0015C4B2 File Offset: 0x0015A6B2
	public static void OnApopMapCleared()
	{
		UINews.CurrentNPCIA = null;
		UINews.LoadNewsApop();
	}

	// Token: 0x06003176 RID: 12662 RVA: 0x0015C4BF File Offset: 0x0015A6BF
	private static void CancelOrClose()
	{
		DialogueSlotManager.Initialized -= UINews.CancelOrClose;
		if (UINews.instance != null)
		{
			UINews.instance.Close();
		}
	}

	// Token: 0x06003177 RID: 12663 RVA: 0x0015C4EC File Offset: 0x0015A6EC
	private static void OnLoadEndHandler(List<NPCIA> loadedApops)
	{
		if (loadedApops == null || loadedApops.Count == 0)
		{
			Loader.close();
			return;
		}
		NPCIA apop = ApopMap.GetApop(UINews.NewsID);
		if (loadedApops[0].ID == UINews.NewsID && apop != null)
		{
			UINews.CurrentNPCIA = apop;
			if (UINews.CanShowNews() && UINews.IsAvailable())
			{
				UINews.UpdateNewsPrefs();
				UINews.LoadCurrentNews();
				return;
			}
			Loader.close();
		}
	}

	// Token: 0x06003178 RID: 12664 RVA: 0x0015C550 File Offset: 0x0015A750
	public static bool CanShowNews()
	{
		return !PlayerPrefs.HasKey("NewsVersion") || !PlayerPrefs.HasKey("NewsExpire") || PlayerPrefs.GetInt("NewsVersion") < UINews.NewsVersion || JsonConvert.DeserializeObject<DateTime>(PlayerPrefs.GetString("NewsExpire")) < DateTime.Now;
	}

	// Token: 0x06003179 RID: 12665 RVA: 0x0015C5A8 File Offset: 0x0015A7A8
	public static void UpdateNewsPrefs()
	{
		string value = JsonConvert.SerializeObject(DateTime.Now.AddHours((double)UINews.NewsCooldown));
		PlayerPrefs.SetString("NewsExpire", value);
		PlayerPrefs.SetInt("NewsVersion", UINews.NewsVersion);
		PlayerPrefs.Save();
	}

	// Token: 0x0600317A RID: 12666 RVA: 0x0015C5F4 File Offset: 0x0015A7F4
	public static bool IsAvailable()
	{
		if (UINews.NewsState == NewsState.Hidden || UINews.NewsID == 0 || UINews.CurrentNPCIA == null || !UINews.CurrentNPCIA.IsAvailable())
		{
			return false;
		}
		return UINews.CurrentNPCIA.children.Any((NPCIA npcia) => npcia.IsAvailable() || npcia.DontHideWhenLocked);
	}

	// Token: 0x0600317B RID: 12667 RVA: 0x0015C654 File Offset: 0x0015A854
	public static void LoadCurrentNews()
	{
		if (Loader.IsVisible)
		{
			Loader.close();
		}
		if (!UINews.IsAvailable())
		{
			return;
		}
		if (UINews.NewsState == NewsState.NewsUI)
		{
			UINews.LoadNews(UINews.CurrentNPCIA);
			return;
		}
		UINPCDialog.Load(new List<NPCIA>
		{
			UINews.CurrentNPCIA
		}, UINews.Title, null, null, false);
	}

	// Token: 0x0600317C RID: 12668 RVA: 0x0015C6A8 File Offset: 0x0015A8A8
	public static void LoadNews(NPCIA Apop)
	{
		if (Apop != null)
		{
			foreach (NPCIA npcia in Apop.children)
			{
				if (npcia.IsAvailable() || npcia.DontHideWhenLocked)
				{
					UIWindow.ClearWindows();
					UINews.Load(Apop);
					return;
				}
			}
		}
		Loader.close();
	}

	// Token: 0x0600317D RID: 12669 RVA: 0x0015C71C File Offset: 0x0015A91C
	public static void Load(NPCIA npcia)
	{
		NPCIA npcia2 = (from p in npcia.children
		where p.IsTriggerAvailable()
		select p).FirstOrDefault<NPCIA>();
		if (npcia2 != null)
		{
			if (npcia2 is NPCIAAction && ((NPCIAAction)npcia2).Action is CTAAsyncCore)
			{
				CTAAsyncCore ctaasyncCore = ((NPCIAAction)npcia2).Action as CTAAsyncCore;
				if (ctaasyncCore.OnCompleteActions != null && ctaasyncCore.OnCompleteActions.Count == 0)
				{
					CTANPCIACore ctanpciacore = new CTANPCIACore();
					npcia.Actions.Add(ctanpciacore);
					ctanpciacore.Title = UINews.Title;
					ctanpciacore.Apops = new List<NPCIA>
					{
						npcia
					};
					ctaasyncCore.OnCompleteActions.Add(ctanpciacore);
				}
			}
			Session.Set(npcia2.GetSessionDataID(), 0f);
			UINews.Load(npcia2);
			return;
		}
		using (List<IARequiredCore>.Enumerator enumerator = npcia.Requirements.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.IsRequirementMet(Session.MyPlayerData))
				{
					return;
				}
			}
		}
		if (npcia is NPCIAAction)
		{
			((NPCIAAction)npcia).Action.Execute();
			return;
		}
		if (npcia is NPCIAShop)
		{
			UIShop.LoadShop(((NPCIAShop)npcia).ShopID, ShopType.Shop, 0);
			return;
		}
		if (npcia is NPCIAQuest)
		{
			UIQuest.ShowQuests(((NPCIAQuest)npcia).QuestIDs, ((NPCIAQuest)npcia).QuestIDs);
			return;
		}
		if (npcia is NPCIATalk)
		{
			UINews.LoadDialog((NPCIATalk)npcia);
		}
	}

	// Token: 0x0600317E RID: 12670 RVA: 0x0015C8AC File Offset: 0x0015AAAC
	private static void LoadDialog(NPCIATalk npciatalk)
	{
		if (UINews.instance == null)
		{
			UINews.CreateInstance();
		}
		UINews.instance.LoadTalk(npciatalk);
	}

	// Token: 0x0600317F RID: 12671 RVA: 0x0015C8CB File Offset: 0x0015AACB
	private static void CreateInstance()
	{
		UINews.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/NewsUI"), UIManager.Instance.transform).GetComponent<UINews>();
		UINews.instance.Init();
	}

	// Token: 0x06003180 RID: 12672 RVA: 0x0015C8FC File Offset: 0x0015AAFC
	protected override void Init()
	{
		base.Init();
		this.container = this.newsOptionGO.transform.parent;
		this.itemGOs = new List<GameObject>();
		this.itemGOpool = new ObjectPool<GameObject>(this.newsOptionGO, 0);
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		Session.MyPlayerData.QuestObjectiveUpdated += this.OnQuestObjectiveUpdated;
	}

	// Token: 0x06003181 RID: 12673 RVA: 0x0015C989 File Offset: 0x0015AB89
	private void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06003182 RID: 12674 RVA: 0x0015C994 File Offset: 0x0015AB94
	private void OnQuestObjectiveUpdated(int questID, int qoID)
	{
		List<NPCIA> list = (from p in this.rootNPCIA.children
		where p.IsAvailable()
		select p).ToList<NPCIA>();
		if (list.Count > 0 && list[0].ApopState == ApopState.QuestTurnin)
		{
			UINews.Load(list[0]);
			return;
		}
		this.refresh();
	}

	// Token: 0x06003183 RID: 12675 RVA: 0x0015CA04 File Offset: 0x0015AC04
	protected override void Destroy()
	{
		NPCCamController.Close();
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		Session.MyPlayerData.QuestObjectiveUpdated -= this.OnQuestObjectiveUpdated;
		DialogueSlotManager.Initialized -= UINews.CancelOrClose;
		base.Destroy();
	}

	// Token: 0x06003184 RID: 12676 RVA: 0x0015CA74 File Offset: 0x0015AC74
	private void LoadTalk(NPCIATalk npciatalk)
	{
		if (this.rootNPCIA == npciatalk)
		{
			return;
		}
		this.rootNPCIA = npciatalk;
		List<NPCIA> list = (from p in npciatalk.children
		where p.IsAvailable()
		select p).ToList<NPCIA>();
		if (list.Count > 0 && list[0].ApopState == ApopState.QuestTurnin)
		{
			UINews.Load(list[0]);
			return;
		}
		this.refresh();
	}

	// Token: 0x06003185 RID: 12677 RVA: 0x0015CAED File Offset: 0x0015ACED
	protected override void Resume()
	{
		base.Resume();
		this.refresh();
	}

	// Token: 0x06003186 RID: 12678 RVA: 0x0015CAFC File Offset: 0x0015ACFC
	private void refresh()
	{
		this.btnClose.gameObject.SetActive(true);
		this.apopImage.gameObject.SetActive(false);
		this.newsAction.gameObject.SetActive(false);
		this.currentOption = null;
		foreach (GameObject gameObject in this.itemGOs)
		{
			gameObject.GetComponent<UINewsOption>().Clicked -= this.OnOptionClicked;
			gameObject.GetComponent<UINewsOption>().Clicked -= this.OnOptionWithImageClicked;
			gameObject.transform.SetAsLastSibling();
			this.itemGOpool.Release(gameObject);
		}
		this.itemGOs.Clear();
		this.InstanceObjects();
		EventDelegate.Add(this.ScrollBar.onChange, new EventDelegate.Callback(this.CheckAlertVis));
	}

	// Token: 0x06003187 RID: 12679 RVA: 0x0015CBF8 File Offset: 0x0015ADF8
	private void CheckAlertVis()
	{
		if (this.ScrollBar.value > 0.85f)
		{
			this.Alert.gameObject.SetActive(false);
			return;
		}
		this.Alert.gameObject.SetActive(true);
	}

	// Token: 0x06003188 RID: 12680 RVA: 0x0015CC2F File Offset: 0x0015AE2F
	private void OnChildActionClicked(NPCIA npcia)
	{
		UINews.Load(npcia);
		this.Close();
	}

	// Token: 0x06003189 RID: 12681 RVA: 0x0015CC3D File Offset: 0x0015AE3D
	private void OnOptionClicked(UINewsOption si)
	{
		UINews.Load(si.npcia);
		this.Close();
	}

	// Token: 0x0600318A RID: 12682 RVA: 0x0015CC50 File Offset: 0x0015AE50
	private void OnOptionWithImageClicked(UINewsOption si)
	{
		if (this.currentOption != null)
		{
			this.currentOption.label.color = Color.white;
			this.currentOption.selected.SetActive(false);
		}
		si.selected.SetActive(true);
		si.label.color = new Color32(250, 222, 138, byte.MaxValue);
		base.StartCoroutine(this.ShowApopImage(si));
	}

	// Token: 0x0600318B RID: 12683 RVA: 0x0015CCD4 File Offset: 0x0015AED4
	private IEnumerator ShowApopImage(UINewsOption si)
	{
		yield return null;
		if (this.currentOption == si)
		{
			yield break;
		}
		this.currentOption = si;
		if (!Loader.IsVisible)
		{
			BusyDialog.Show("Downloading image...", false);
		}
		if (si.npcia.ImageUrl != this.apopImage.name)
		{
			using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(Main.APPLICATION_PATH + "/" + si.npcia.ImageUrl))
			{
				string errorTitle = "Load Error";
				string friendlyMsg = "Failed to load news image: " + si.npcia.ImageUrl;
				yield return www.SendWebRequest();
				if (www.isHttpError)
				{
					ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else if (www.isNetworkError)
				{
					ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else if (www.error != null)
				{
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else
				{
					try
					{
						Texture content = DownloadHandlerTexture.GetContent(www);
						UnityEngine.Object.DestroyImmediate(this.apopImage.mainTexture, true);
						this.apopImage.width = Mathf.CeilToInt((float)this.apopImage.height * (float)content.width / (float)content.height);
						this.apopImage.mainTexture = content;
						this.apopImage.name = si.npcia.ImageUrl;
					}
					catch (Exception ex)
					{
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
					}
				}
				errorTitle = null;
				friendlyMsg = null;
			}
			UnityWebRequest www = null;
		}
		if (BusyDialog.IsVisible)
		{
			BusyDialog.Close();
		}
		this.newsAction.gameObject.SetActive(false);
		int i = 1;
		int childCount = this.actionTable.transform.childCount;
		while (i < childCount)
		{
			UnityEngine.Object.Destroy(this.actionTable.transform.GetChild(i).gameObject);
			i++;
		}
		if (si.npcia is NPCIATalk)
		{
			using (List<NPCIA>.Enumerator enumerator = si.npcia.children.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					NPCIA child = enumerator.Current;
					bool active = true;
					if (!child.DontHideWhenLocked)
					{
						using (List<IARequiredCore>.Enumerator enumerator2 = child.Requirements.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (!enumerator2.Current.IsRequirementMet(Session.MyPlayerData))
								{
									active = false;
									break;
								}
							}
						}
					}
					UINewsAction component = UnityEngine.Object.Instantiate<UINewsAction>(this.newsAction, this.newsAction.transform.parent).GetComponent<UINewsAction>();
					component.Label.text = child.Label;
					component.Button.GetComponent<UISprite>().UpdateAnchors();
					component.Button.onClick.Clear();
					component.Button.onClick.Add(new EventDelegate(delegate()
					{
						this.OnChildActionClicked(child);
					}));
					component.gameObject.SetActive(active);
				}
				goto IL_534;
			}
		}
		this.newsAction.Label.text = si.npcia.Label;
		this.newsAction.Button.GetComponent<UISprite>().UpdateAnchors();
		this.newsAction.Button.onClick.Clear();
		this.newsAction.Button.onClick.Add(new EventDelegate(delegate()
		{
			this.OnOptionClicked(si);
		}));
		this.newsAction.gameObject.SetActive(true);
		IL_534:
		this.container.gameObject.SetActive(true);
		this.btnClose.gameObject.SetActive(true);
		this.apopImage.gameObject.SetActive(true);
		this.actionTable.Reposition();
		yield return null;
		Loader.close();
		yield break;
		yield break;
	}

	// Token: 0x0600318C RID: 12684 RVA: 0x0015CCEA File Offset: 0x0015AEEA
	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(this.apopImage.mainTexture);
	}

	// Token: 0x0600318D RID: 12685 RVA: 0x0015CCFC File Offset: 0x0015AEFC
	private IEnumerator ShowApopImageNew(NPCIA npcia, UITexture apopImage)
	{
		if (npcia.ImageUrl != apopImage.name)
		{
			using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(Main.APPLICATION_PATH + "/" + npcia.ImageUrl))
			{
				string errorTitle = "Load Error";
				string friendlyMsg = "Failed to load news image: " + npcia.ImageUrl;
				yield return www.SendWebRequest();
				if (www.isHttpError)
				{
					ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else if (www.isNetworkError)
				{
					ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else if (www.error != null)
				{
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else
				{
					try
					{
						Texture content = DownloadHandlerTexture.GetContent(www);
						UnityEngine.Object.DestroyImmediate(apopImage.mainTexture, true);
						apopImage.width = Mathf.CeilToInt((float)apopImage.height * (float)content.width / (float)content.height);
						apopImage.mainTexture = content;
						apopImage.name = npcia.ImageUrl;
					}
					catch (Exception ex)
					{
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
					}
				}
				errorTitle = null;
				friendlyMsg = null;
			}
			UnityWebRequest www = null;
		}
		if (BusyDialog.IsVisible)
		{
			BusyDialog.Close();
		}
		int i = 1;
		int childCount = this.actionTable.transform.childCount;
		while (i < childCount)
		{
			UnityEngine.Object.Destroy(this.actionTable.transform.GetChild(i).gameObject);
			i++;
		}
		if (npcia is NPCIATalk)
		{
			foreach (NPCIA npcia2 in npcia.children)
			{
				if (!npcia2.DontHideWhenLocked)
				{
					using (List<IARequiredCore>.Enumerator enumerator2 = npcia2.Requirements.GetEnumerator())
					{
						while (enumerator2.MoveNext() && enumerator2.Current.IsRequirementMet(Session.MyPlayerData))
						{
						}
					}
				}
			}
		}
		this.container.gameObject.SetActive(true);
		this.btnClose.gameObject.SetActive(true);
		apopImage.gameObject.SetActive(true);
		this.actionTable.Reposition();
		yield return null;
		Loader.close();
		yield break;
		yield break;
	}

	// Token: 0x0600318E RID: 12686 RVA: 0x0015CD1C File Offset: 0x0015AF1C
	public void InstanceObjects()
	{
		int i = 0;
		int count = this.rootNPCIA.children.Count;
		while (i < count)
		{
			NPCIA npcia = this.rootNPCIA.children[i];
			if (npcia is NPCIATalk)
			{
				((NPCIATalk)npcia).parent = this.rootNPCIA;
			}
			if (npcia.IsAvailable() || npcia.DontHideWhenLocked)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.newsOptionGO, this.container);
				this.Instance = gameObject.GetComponent<UINewsListItem>();
				this.Instance.init(npcia);
			}
			i++;
		}
		this.newsOptionGO.SetActive(false);
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		this.container.GetComponent<UIGrid>().Reposition();
		UnityEngine.Object.Instantiate<GameObject>(this.Spacer, this.container);
		this.Spacer.SetActive(false);
	}

	// Token: 0x04002F6F RID: 12143
	public GameObject newsOptionGO;

	// Token: 0x04002F70 RID: 12144
	public UINewsListItem Instance;

	// Token: 0x04002F71 RID: 12145
	public UITexture apopImage;

	// Token: 0x04002F72 RID: 12146
	public UIButton btnClose;

	// Token: 0x04002F73 RID: 12147
	public UINewsAction newsAction;

	// Token: 0x04002F74 RID: 12148
	public UITable actionTable;

	// Token: 0x04002F75 RID: 12149
	public Transform container;

	// Token: 0x04002F76 RID: 12150
	private List<GameObject> itemGOs;

	// Token: 0x04002F77 RID: 12151
	private NPCIA rootNPCIA;

	// Token: 0x04002F78 RID: 12152
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002F79 RID: 12153
	private static UINews instance;

	// Token: 0x04002F7A RID: 12154
	private UINewsOption currentOption;

	// Token: 0x04002F7B RID: 12155
	public static string Title = "News";

	// Token: 0x04002F7C RID: 12156
	public static int NewsID;

	// Token: 0x04002F7D RID: 12157
	public static NewsState NewsState;

	// Token: 0x04002F7E RID: 12158
	public static int NewsVersion;

	// Token: 0x04002F7F RID: 12159
	public static byte NewsCooldown;

	// Token: 0x04002F80 RID: 12160
	public static NPCIA CurrentNPCIA;

	// Token: 0x04002F81 RID: 12161
	public UIScrollView Promos;

	// Token: 0x04002F82 RID: 12162
	public UISprite Alert;

	// Token: 0x04002F83 RID: 12163
	public UIScrollBar ScrollBar;

	// Token: 0x04002F84 RID: 12164
	public GameObject Spacer;

	// Token: 0x04002F85 RID: 12165
	public bool shownNews = true;
}
