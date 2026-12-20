using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020006AA RID: 1706
public class UINPCDialog : UIMenuWindow
{
	// Token: 0x170004DD RID: 1245
	// (get) Token: 0x06003054 RID: 12372 RVA: 0x0014CEAB File Offset: 0x0014B0AB
	// (set) Token: 0x06003055 RID: 12373 RVA: 0x0014CEB3 File Offset: 0x0014B0B3
	private NPCIATalk currentTalk { get; set; }

	// Token: 0x170004DE RID: 1246
	// (get) Token: 0x06003056 RID: 12374 RVA: 0x0014CEBC File Offset: 0x0014B0BC
	// (set) Token: 0x06003057 RID: 12375 RVA: 0x0014CEC4 File Offset: 0x0014B0C4
	private NPCIATalk rootTalk { get; set; }

	// Token: 0x170004DF RID: 1247
	// (get) Token: 0x06003058 RID: 12376 RVA: 0x0014CECD File Offset: 0x0014B0CD
	// (set) Token: 0x06003059 RID: 12377 RVA: 0x0014CED4 File Offset: 0x0014B0D4
	public static UINPCDialog Instance { get; private set; }

	// Token: 0x0600305A RID: 12378 RVA: 0x0014CEDC File Offset: 0x0014B0DC
	public static void Load(List<NPCIA> Apops, string title, Transform camT, Transform focusT, bool clearWindows = true)
	{
		if (Apops == null || Apops.Count <= 0)
		{
			return;
		}
		foreach (NPCIA npcia in Apops)
		{
			if (npcia.IsAvailable())
			{
				if (clearWindows)
				{
					UIWindow.ClearWindows();
				}
				NPCIA npcia2 = npcia.children.FirstOrDefault((NPCIA p) => p.IsTriggerAvailable());
				if (npcia2 != null)
				{
					NPCIAAction npciaaction = npcia2 as NPCIAAction;
					CTAAsyncCore ctaasyncCore = ((npciaaction != null) ? npciaaction.Action : null) as CTAAsyncCore;
					if (((ctaasyncCore != null) ? ctaasyncCore.OnCompleteActions : null) != null && ctaasyncCore.OnCompleteActions.Count == 0)
					{
						CTANPCIACore ctanpciacore = new CTANPCIACore();
						npcia.Actions.Add(ctanpciacore);
						ctanpciacore.CameraSpot = camT;
						ctanpciacore.FocusSpot = focusT;
						ctanpciacore.Title = title;
						ctanpciacore.Apops = new List<NPCIA>
						{
							npcia
						};
						ctaasyncCore.OnCompleteActions.Add(ctanpciacore);
					}
					Session.Set(npcia2.GetSessionDataID(), 0f);
					UINPCDialog.Load(npcia2, title, camT, focusT);
					break;
				}
				UINPCDialog.Load(npcia, title, camT, focusT);
				break;
			}
		}
	}

	// Token: 0x0600305B RID: 12379 RVA: 0x0014D02C File Offset: 0x0014B22C
	private static void Load(NPCIA npcia, string title, Transform camT, Transform focusT)
	{
		NPCIAAction npciaaction = npcia as NPCIAAction;
		if (npciaaction != null)
		{
			if (npciaaction.Action == null)
			{
				Chat.Notify("This option is not set up yet (apop " + npcia.ID.ToString() + ").", "[FFB71C]", Chat.FilterType.Notification);
				return;
			}
			CTATransferMapCore ctatransferMapCore = npciaaction.Action as CTATransferMapCore;
			if (ctatransferMapCore != null && ctatransferMapCore.MapID == Game.Instance.AreaData.id)
			{
				UINPCDialog.Instance.Close();
			}
			npciaaction.Action.Execute();
		}
		else
		{
			NPCIAShop npciashop = npcia as NPCIAShop;
			if (npciashop != null)
			{
				UIShop.LoadShop(npciashop.ShopID, ShopType.Shop, 0);
			}
			else
			{
				NPCIAQuest npciaquest = npcia as NPCIAQuest;
				if (npciaquest != null)
				{
					UIQuest.ShowQuests(npciaquest.QuestIDs, npciaquest.QuestIDs);
				}
				else
				{
					NPCIATalk npciatalk = npcia as NPCIATalk;
					if (npciatalk != null)
					{
						UINPCDialog.LoadDialog(npciatalk, title, camT, focusT);
					}
				}
			}
		}
		if (npcia.ID == 10609 && Session.MyPlayerData.GetQSValue(244) == 29)
		{
			TutorialSequenceManager.Show(Tutorial.LootAndEquipSequence, null);
		}
	}

	// Token: 0x0600305C RID: 12380 RVA: 0x0014D124 File Offset: 0x0014B324
	private static void LoadDialog(NPCIATalk npciatalk, string title, Transform camT, Transform focusT)
	{
		if (UINPCDialog.Instance == null)
		{
			UINPCDialog.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/NPCDialog"), UIManager.Instance.transform).GetComponent<UINPCDialog>();
			UINPCDialog.Instance.rootTalk = npciatalk;
			UINPCDialog.Instance.camT = camT;
			UINPCDialog.Instance.focusT = focusT;
			UINPCDialog.Instance.Init();
		}
		UINPCDialog.Instance.LoadTalk(npciatalk, title, camT, focusT);
	}

	// Token: 0x0600305D RID: 12381 RVA: 0x0014D19A File Offset: 0x0014B39A
	public void toggleEditable()
	{
		if (Session.MyPlayerData.AccessLevel > 99)
		{
			this.editable = !this.editable;
			this.refreshEditable();
		}
	}

	// Token: 0x0600305E RID: 12382 RVA: 0x0014D1C0 File Offset: 0x0014B3C0
	private void LoadTalk(NPCIATalk npciatalk, string title, Transform camT, Transform focusT)
	{
		this.currentTalk = npciatalk;
		this.defaultTitle = title;
		List<NPCIA> list = (from p in npciatalk.children
		where p.IsAvailable()
		select p).ToList<NPCIA>();
		NPCIA npcia = list.FirstOrDefault((NPCIA p) => p.ApopState == ApopState.QuestTurnin);
		if (npcia != null)
		{
			UINPCDialog.Load(npcia, title, camT, focusT);
			return;
		}
		if (string.IsNullOrEmpty(npciatalk.Text) && list.Count == 1)
		{
			if (!(list[0] is NPCIAQuest))
			{
				NPCIAAction npciaaction = list[0] as NPCIAAction;
				if (!(((npciaaction != null) ? npciaaction.Action : null) is CTAQuestLoadCore))
				{
					goto IL_C6;
				}
			}
			UINPCDialog.Load(list[0], title, camT, focusT);
			return;
		}
		IL_C6:
		this.refresh();
	}

	// Token: 0x0600305F RID: 12383 RVA: 0x0014D29C File Offset: 0x0014B49C
	protected override void Init()
	{
		base.Init();
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<GameObject>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		ApopMap.Cleared += this.closeInstance;
		this.rootTalk.RequirementUpdated += this.ApopRequirementUpdated;
		if (Session.MyPlayerData.AccessLevel < 100)
		{
			this.editableButton.SetActive(false);
		}
		NPCCamController.BeginNPCPush(this.camT, this.focusT, NPCCamController.MASK_BASE | 1 << Layers.NPCS);
	}

	// Token: 0x06003060 RID: 12384 RVA: 0x0014D351 File Offset: 0x0014B551
	private void closeInstance()
	{
		this.Close();
	}

	// Token: 0x06003061 RID: 12385 RVA: 0x0014D359 File Offset: 0x0014B559
	private void ApopRequirementUpdated()
	{
		if (!this.rootTalk.IsRequirementMet())
		{
			this.Destroy();
		}
	}

	// Token: 0x06003062 RID: 12386 RVA: 0x0014D36E File Offset: 0x0014B56E
	private void OnEnable()
	{
		Session.MyPlayerData.QuestStateUpdated += this.OnQuestStateUpdated;
	}

	// Token: 0x06003063 RID: 12387 RVA: 0x0014D386 File Offset: 0x0014B586
	private void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.QuestStateUpdated -= this.OnQuestStateUpdated;
		}
	}

	// Token: 0x06003064 RID: 12388 RVA: 0x0014D3A5 File Offset: 0x0014B5A5
	private void OnQuestStateUpdated()
	{
		this.LoadTalk(this.currentTalk, this.defaultTitle, this.camT, this.focusT);
	}

	// Token: 0x06003065 RID: 12389 RVA: 0x0014D3C5 File Offset: 0x0014B5C5
	public override void OnBackClick(GameObject go)
	{
		this.Back();
	}

	// Token: 0x06003066 RID: 12390 RVA: 0x0014D3CD File Offset: 0x0014B5CD
	public override void Back()
	{
		if (this.currentTalk != this.rootTalk && this.currentTalk.parent != null)
		{
			this.BackToTalk(this.currentTalk.parent as NPCIATalk, this.defaultTitle);
			return;
		}
		base.Back();
	}

	// Token: 0x06003067 RID: 12391 RVA: 0x0014D410 File Offset: 0x0014B610
	protected override void Destroy()
	{
		ApopMap.Cleared -= this.closeInstance;
		this.rootTalk.RequirementUpdated -= this.ApopRequirementUpdated;
		AudioManager.PlayNpcFarewell(Entities.Instance.me.InteractingNPC);
		Entities.Instance.me.EndNPCInteraction();
		NPCCamController.Close();
		base.Destroy();
	}

	// Token: 0x06003068 RID: 12392 RVA: 0x0014D474 File Offset: 0x0014B674
	private void BackToTalk(NPCIATalk npciatalk, string title)
	{
		if (npciatalk == null)
		{
			base.Back();
			return;
		}
		this.currentTalk = npciatalk;
		this.defaultTitle = title;
		List<NPCIA> list = (from p in npciatalk.children
		where p.IsAvailable()
		select p).ToList<NPCIA>();
		if (list.Count == 1 && (list[0] is NPCIAQuest || (list[0] is NPCIAAction && ((NPCIAAction)list[0]).Action is CTAQuestLoadCore)))
		{
			this.Back();
			return;
		}
		this.refresh();
	}

	// Token: 0x06003069 RID: 12393 RVA: 0x0014D513 File Offset: 0x0014B713
	protected override void Resume()
	{
		base.Resume();
		this.BackToTalk(this.currentTalk, this.defaultTitle);
	}

	// Token: 0x0600306A RID: 12394 RVA: 0x0014D530 File Offset: 0x0014B730
	private void refresh()
	{
		this.apopImage.transform.parent.gameObject.SetActive(false);
		if (string.IsNullOrEmpty(this.currentTalk.Text))
		{
			this.lblDialog.gameObject.SetActive(false);
			this.dialogArrow.SetActive(false);
		}
		else
		{
			this.lblDialog.gameObject.SetActive(true);
			this.lblDialog.text = "[222222]" + Entities.Instance.me.ScrubText(this.currentTalk.Text) + "[-]";
			while (this.lblDialog.height < 60)
			{
				UILabel uilabel = this.lblDialog;
				uilabel.text += "\n";
			}
			this.dialogArrow.SetActive(true);
		}
		this.lblTitle.text = (string.IsNullOrEmpty(this.currentTalk.Title) ? this.defaultTitle : this.currentTalk.Title);
		this.lblSubtitle.text = this.currentTalk.Subtitle;
		foreach (GameObject gameObject in this.itemGOs)
		{
			gameObject.GetComponent<UINPCDialogOption>().Clicked -= this.OnLockedOptionClicked;
			gameObject.GetComponent<UINPCDialogOption>().Clicked -= this.OnOptionClicked;
			gameObject.GetComponent<UINPCDialogOption>().Clicked -= this.OnOptionWithImageClicked;
			gameObject.GetComponent<UINPCDialogOption>().Clicked -= this.OnBackClicked;
			gameObject.transform.SetAsLastSibling();
			this.itemGOpool.Release(gameObject);
		}
		this.itemGOs.Clear();
		bool flag = true;
		foreach (NPCIA npcia in this.currentTalk.children)
		{
			if (npcia.IsAvailable() || npcia.DontHideWhenLocked)
			{
				GameObject gameObject2 = this.itemGOpool.Get();
				gameObject2.transform.SetParent(this.container, false);
				gameObject2.SetActive(true);
				this.itemGOs.Add(gameObject2);
				UINPCDialogOption component = gameObject2.GetComponent<UINPCDialogOption>();
				component.npcia = npcia;
				if (component)
				{
					float num = Mathf.Min(Mathf.Round((float)Session.MyPlayerData.GetQSValue(npcia.sagaID) / (float)Session.MyPlayerData.QuestStrings[npcia.sagaID].MaxValue * 100f), 100f);
					if (npcia.sagaID <= 0)
					{
						component.buttonTitle.text = "[000000]" + npcia.CurrentLabel + "[-]";
					}
					else
					{
						string text;
						if (num <= 0f)
						{
							text = new Color32(133, 133, 133, byte.MaxValue).ToBBCode();
						}
						else if (num >= 100f)
						{
							text = new Color32(14, 107, 0, byte.MaxValue).ToBBCode();
						}
						else
						{
							text = new Color32(50, 50, 50, byte.MaxValue).ToBBCode();
						}
						string text2 = (num > 0f) ? (num.ToString() + "% Quest Complete") : "Quest Not Started";
						component.buttonTitle.text = string.Concat(new string[]
						{
							"[000000]",
							npcia.CurrentLabel,
							"[-] \n",
							text,
							text2,
							"[-]"
						});
					}
				}
				component.icon.spriteName = npcia.Icon;
				ApopState apopState = npcia.ApopState;
				if (apopState == ApopState.Talk)
				{
					component.GuideIcon.gameObject.SetActive(false);
				}
				else if (npcia.Icon == "Icon-Quest" || npcia.Icon == "Icon-QuestTurnin")
				{
					component.GuideIcon.gameObject.SetActive(false);
				}
				else
				{
					component.GuideIcon.gameObject.SetActive(true);
				}
				if (apopState == ApopState.QuestAvailable)
				{
					component.GuideIcon.color = Color.white;
					component.GuideIcon.spriteName = "Icon-Quest";
				}
				else if (apopState == ApopState.QuestTurnin)
				{
					component.GuideIcon.color = Color.white;
					component.GuideIcon.spriteName = "Icon-QuestTurnin";
				}
				else if (apopState == ApopState.QuestObjective)
				{
					component.GuideIcon.color = Color.white;
					component.GuideIcon.spriteName = "Icon-QuestObjective";
				}
				else if (apopState == ApopState.LockedQuestAvailable)
				{
					component.GuideIcon.color = Color.gray;
					component.GuideIcon.spriteName = "Icon-Quest";
				}
				else if (apopState == ApopState.LockedQuestTurnin)
				{
					component.GuideIcon.color = Color.gray;
					component.GuideIcon.spriteName = "Icon-QuestTurnin";
				}
				else if (apopState == ApopState.LockedQuestObjective)
				{
					component.GuideIcon.color = Color.gray;
					component.GuideIcon.spriteName = "Icon-QuestObjective";
				}
				if (npcia.IsAvailable())
				{
					if (string.IsNullOrEmpty(npcia.ImageUrl))
					{
						component.Clicked += this.OnOptionClicked;
					}
					else
					{
						component.npcia.ImageTitle = npcia.ImageTitle;
						component.npcia.ImageDesc = npcia.ImageDesc;
						component.Clicked += this.OnOptionWithImageClicked;
					}
					component.pulse.enabled = (npcia.ApopState == ApopState.QuestTurnin);
					if (flag && !string.IsNullOrEmpty(npcia.ImageUrl))
					{
						flag = false;
						this.OnOptionWithImageClicked(component);
					}
					component.Lock.enabled = false;
					component.buttonTitle.color = Color.white;
				}
				else
				{
					component.Lock.enabled = true;
					component.buttonTitle.color = Color.gray;
					component.Clicked += this.OnLockedOptionClicked;
				}
			}
		}
		if (this.currentTalk.parent != null)
		{
			GameObject gameObject3 = this.itemGOpool.Get();
			gameObject3.transform.SetParent(this.container, false);
			gameObject3.SetActive(true);
			this.itemGOs.Add(gameObject3);
			UINPCDialogOption component2 = gameObject3.GetComponent<UINPCDialogOption>();
			component2.npcia = this.currentTalk.parent;
			component2.buttonTitle.text = "Back";
			component2.icon.spriteName = "Icon-Chat";
			component2.GuideIcon.gameObject.SetActive(false);
			component2.Lock.enabled = false;
			component2.Clicked += this.OnBackClicked;
			component2.pulse.enabled = false;
			component2.buttonTitle.color = Color.black;
		}
		this.lblDialog.transform.GetComponentInChildren<UISprite>().ResetAndUpdateAnchors();
		this.container.GetComponent<UITable>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		this.currentOption = null;
		if (Session.MyPlayerData.CurrentlyTrackedQuest != null && Session.MyPlayerData.CurrentlyTrackedQuest.ID == 4514 && !Session.MyPlayerData.IsItemEquipped(15046))
		{
			TutorialSequenceManager.Show(Tutorial.FishingRodEquipSequence, null);
		}
	}

	// Token: 0x0600306B RID: 12395 RVA: 0x0014DCC0 File Offset: 0x0014BEC0
	private void OnBackClicked(UINPCDialogOption si)
	{
		this.Back();
	}

	// Token: 0x0600306C RID: 12396 RVA: 0x0014DCC8 File Offset: 0x0014BEC8
	private void OnLockedOptionClicked(UINPCDialogOption si)
	{
		string message = string.IsNullOrEmpty(si.npcia.RequirementsText) ? "You do not meet the requirements!" : si.npcia.RequirementsText;
		MessageBox.Show("Locked", message, null);
	}

	// Token: 0x0600306D RID: 12397 RVA: 0x0014DD06 File Offset: 0x0014BF06
	private void OnOptionClicked(UINPCDialogOption si)
	{
		UINPCDialog.Load(si.npcia, this.defaultTitle, this.camT, this.focusT);
	}

	// Token: 0x0600306E RID: 12398 RVA: 0x0014DD25 File Offset: 0x0014BF25
	private void OnOptionClicked(NPCIA incoming)
	{
		UINPCDialog.Load(incoming, this.defaultTitle, this.camT, this.focusT);
	}

	// Token: 0x0600306F RID: 12399 RVA: 0x0014DD3F File Offset: 0x0014BF3F
	private void OnOptionWithImageClicked(UINPCDialogOption si)
	{
		base.StartCoroutine(this.ShowApopImage(si));
	}

	// Token: 0x06003070 RID: 12400 RVA: 0x0014DD4F File Offset: 0x0014BF4F
	private IEnumerator ShowApopImage(UINPCDialogOption si)
	{
		yield return null;
		if (this.currentOption == si)
		{
			yield break;
		}
		this.currentOption = si;
		this.apopImage.mainTexture = null;
		this.apopImage.enabled = false;
		this.apopImage.name = "Blank";
		if (si.npcia is NPCIATalk)
		{
			this.newsAction.gameObject.SetActive(true);
			this.newsAction.Label.text = si.npcia.children[0].Label;
			this.newsAction.Button.GetComponent<UISprite>().UpdateAnchors();
			this.newsAction.Button.onClick.Clear();
			this.newsAction.Button.onClick.Add(new EventDelegate(delegate()
			{
				this.OnOptionClicked(si.npcia.children[0]);
			}));
		}
		this.btnCloseImage.onClick.Clear();
		this.btnCloseImage.onClick.Add(new EventDelegate(delegate()
		{
			this.currentOption = null;
			this.apopImage.transform.parent.gameObject.SetActive(false);
		}));
		this.apopImage.transform.parent.gameObject.SetActive(true);
		this.progressBar.SetActive(false);
		if (!string.IsNullOrEmpty(si.npcia.ImageUrl))
		{
			if (si.npcia.sagaID > 0)
			{
				UIProgressBar component = this.progressBar.GetComponent<UISlider>();
				float num = (float)Session.MyPlayerData.GetQSValue(si.npcia.sagaID) / (float)Session.MyPlayerData.QuestStrings[si.npcia.sagaID].MaxValue;
				num = Mathf.Min(1f, num);
				component.value = num;
				this.lblProgress.text = Mathf.Round(num * 100f).ToString() + "% Completed";
			}
			if (!string.IsNullOrEmpty(this.currentOption.npcia.ImageTitle))
			{
				this.lblImageTitle.gameObject.SetActive(true);
				this.lblImageTitle.text = this.currentOption.npcia.ImageTitle;
			}
			else
			{
				this.lblImageTitle.gameObject.SetActive(false);
			}
			if (!string.IsNullOrEmpty(this.currentOption.npcia.ImageDesc))
			{
				this.lblImageDesc.gameObject.SetActive(true);
				this.lblImageDesc.text = this.currentOption.npcia.ImageDesc;
			}
			else
			{
				this.lblImageDesc.gameObject.SetActive(false);
			}
		}
		bool isVisible = Loader.IsVisible;
		this.loader.SetActive(true);
		if (si.npcia.ImageUrl != this.apopImage.name)
		{
			using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(Main.APPLICATION_PATH + "/" + si.npcia.ImageUrl))
			{
				string errorTitle = "Load Error";
				string friendlyMsg = "Failed to menu image: " + si.npcia.ImageUrl;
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
						if (this.ApopImage != null)
						{
							UnityEngine.Object.Destroy(this.ApopImage);
						}
						this.ApopImage = DownloadHandlerTexture.GetContent(www);
						this.apopImage.mainTexture = this.ApopImage;
						this.apopImage.name = si.npcia.ImageUrl;
						float aspectRatio = (float)this.ApopImage.width / (float)this.ApopImage.height;
						this.apopImage.aspectRatio = aspectRatio;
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
		this.loader.SetActive(false);
		this.apopImage.enabled = true;
		this.progressBar.SetActive(si.npcia.sagaID > 0 && !string.IsNullOrEmpty(si.npcia.ImageUrl));
		this.imagePanelTable.Reposition();
		yield break;
		yield break;
	}

	// Token: 0x06003071 RID: 12401 RVA: 0x0014DD65 File Offset: 0x0014BF65
	private void OnDestroy()
	{
		if (this.ApopImage != null)
		{
			UnityEngine.Object.Destroy(this.ApopImage);
		}
	}

	// Token: 0x06003072 RID: 12402 RVA: 0x0014DD80 File Offset: 0x0014BF80
	private void refreshEditable()
	{
		this.editableInputField.SetActive(this.editable);
		this.saveButton.SetActive(this.editable);
		if (this.editable)
		{
			this.editableInputField.GetComponent<UIInput>().value = this.lblDialog.text;
		}
	}

	// Token: 0x06003073 RID: 12403 RVA: 0x0014DDD2 File Offset: 0x0014BFD2
	public void sendSaveRequest()
	{
		Game.Instance.SendApopUpdateRequest(this.currentTalk.ID, this.editableInputField.GetComponent<UIInput>().value);
		this.Close();
	}

	// Token: 0x06003074 RID: 12404 RVA: 0x0014DDFF File Offset: 0x0014BFFF
	public bool IsCurrentID(int _id)
	{
		return _id == this.currentTalk.ID;
	}

	// Token: 0x06003075 RID: 12405 RVA: 0x0014DE12 File Offset: 0x0014C012
	public int GetCurrentID()
	{
		return this.currentTalk.ID;
	}

	// Token: 0x06003076 RID: 12406 RVA: 0x0014DE20 File Offset: 0x0014C020
	public void AdjustStartingDepth(int startDepth)
	{
		if (UIWindow.CurrentWindow != null)
		{
			UIPanel component = UIWindow.CurrentWindow.GetComponent<UIPanel>();
			if (component != null)
			{
				component.renderQueue = UIPanel.RenderQueue.StartAt;
				component.startingRenderQueue += startDepth;
			}
		}
	}

	// Token: 0x04002E56 RID: 11862
	public UILabel lblDialog;

	// Token: 0x04002E57 RID: 11863
	public UILabel lblTitle;

	// Token: 0x04002E58 RID: 11864
	public UILabel lblSubtitle;

	// Token: 0x04002E59 RID: 11865
	public GameObject editableButton;

	// Token: 0x04002E5A RID: 11866
	public GameObject editableInputField;

	// Token: 0x04002E5B RID: 11867
	public GameObject saveButton;

	// Token: 0x04002E5C RID: 11868
	public GameObject dialogArrow;

	// Token: 0x04002E5D RID: 11869
	public GameObject itemGOprefab;

	// Token: 0x04002E5E RID: 11870
	public UITexture apopImage;

	// Token: 0x04002E5F RID: 11871
	public UINewsAction newsAction;

	// Token: 0x04002E60 RID: 11872
	public UIButton btnCloseImage;

	// Token: 0x04002E61 RID: 11873
	public GameObject progressBar;

	// Token: 0x04002E62 RID: 11874
	public UILabel lblImageTitle;

	// Token: 0x04002E63 RID: 11875
	public UILabel lblImageDesc;

	// Token: 0x04002E64 RID: 11876
	public UILabel lblProgress;

	// Token: 0x04002E65 RID: 11877
	public GameObject loader;

	// Token: 0x04002E66 RID: 11878
	public UITable imagePanelTable;

	// Token: 0x04002E67 RID: 11879
	private Transform container;

	// Token: 0x04002E68 RID: 11880
	private List<GameObject> itemGOs;

	// Token: 0x04002E6B RID: 11883
	private string defaultTitle;

	// Token: 0x04002E6C RID: 11884
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002E6E RID: 11886
	private Transform camT;

	// Token: 0x04002E6F RID: 11887
	private Transform focusT;

	// Token: 0x04002E70 RID: 11888
	private UINPCDialogOption currentOption;

	// Token: 0x04002E71 RID: 11889
	private Texture2D ApopImage;

	// Token: 0x04002E72 RID: 11890
	private bool editable;
}
