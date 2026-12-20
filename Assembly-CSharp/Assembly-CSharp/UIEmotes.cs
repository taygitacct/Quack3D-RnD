using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200074A RID: 1866
public class UIEmotes : UIWindow
{
	// Token: 0x060035A8 RID: 13736 RVA: 0x001785E9 File Offset: 0x001767E9
	public static bool HasInstance()
	{
		return UIEmotes.instance != null;
	}

	// Token: 0x060035A9 RID: 13737 RVA: 0x001785F8 File Offset: 0x001767F8
	public static void Show()
	{
		if (UIEmotes.instance == null)
		{
			UIWindow.ClearWindows();
			UIEmotes.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Emotes"), UIManager.Instance.transform).GetComponent<UIEmotes>();
			UIEmotes.instance.Init();
		}
		UIEmotes.instance.Refresh();
	}

	// Token: 0x060035AA RID: 13738 RVA: 0x0017864E File Offset: 0x0017684E
	public static void Toggle()
	{
		if (UIEmotes.instance == null)
		{
			UIEmotes.Show();
			return;
		}
		UIEmotes.instance.Close();
	}

	// Token: 0x060035AB RID: 13739 RVA: 0x0017866D File Offset: 0x0017686D
	public static void ForceCloseEmotesPanel()
	{
		if (UIEmotes.instance != null)
		{
			UIEmotes.instance.Close();
		}
	}

	// Token: 0x060035AC RID: 13740 RVA: 0x00178688 File Offset: 0x00176888
	public void HideAllSectionLabels()
	{
		this.favoriteEmotes.gameObject.SetActive(false);
		this.standardEmotes.gameObject.SetActive(false);
		this.standardUnlockedEmotes.gameObject.SetActive(false);
		this.danceEmotes.gameObject.SetActive(false);
		this.cinematicEmotes.gameObject.SetActive(false);
		this.alphabeticalEmotes.gameObject.SetActive(false);
	}

	// Token: 0x060035AD RID: 13741 RVA: 0x001786FC File Offset: 0x001768FC
	protected override void Init()
	{
		this.LoadPreviewGuyPoses();
		this.pcMode = SettingsManager.ToggleEmotesPanelPCMode;
		this.sortAlphabetical = Entities.Instance.me.lastEmotePanelUsedAlphabetical;
		this.ToggleSectionLabels();
		this.SetEmoteListVersion(this.pcMode);
		base.Init();
		this.itemGOs = new List<UIEmoteButton>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		base.gameObject.SetActive(false);
		this.emoteListIsEmptyLabel.gameObject.SetActive(false);
		this.container = this.itemGOprefab.transform.parent;
		this.scrollTop = this.scrollview.transform.localPosition.y;
	}

	// Token: 0x060035AE RID: 13742 RVA: 0x001787C4 File Offset: 0x001769C4
	private void SetEmoteListVersion(bool pcMode = false)
	{
		if (!pcMode)
		{
			this.scrollview = this.classicScrollView;
			this.title = this.classicTitle;
			this.emoteListIsEmptyLabel = this.classicEmoteListIsEmptyLabel;
			this.itemGOprefab = this.classicItemGOprefab;
			this.revampPanel.gameObject.SetActive(false);
			this.classicPanel.gameObject.SetActive(true);
			this.ScaledWidget = this.classicPanel;
			return;
		}
		this.scrollview = this.revampScrollView;
		this.title = this.revampTitle;
		this.emoteListIsEmptyLabel = this.revampEmoteListIsEmptyLabel;
		this.itemGOprefab = this.revampItemGOprefab;
		this.revampPanel.gameObject.SetActive(true);
		this.classicPanel.gameObject.SetActive(false);
		this.ScaledWidget = this.revampPanel;
	}

	// Token: 0x060035AF RID: 13743 RVA: 0x00178894 File Offset: 0x00176A94
	private void Refresh()
	{
		this.HideFavoritesFullPanel();
		foreach (UIEmoteButton uiemoteButton in this.itemGOs)
		{
			this.itemGOpool.Release(uiemoteButton.gameObject);
		}
		this.itemGOs.Clear();
		this.DisableAllEmptyFavoriteButtons();
		List<Emote> list = new List<Emote>();
		if (this.me != null && this.me.IsInTransform)
		{
			list = (from p in Emotes.GetUnlockedEmotes()
			orderby p.Name
			select p).ToList<Emote>();
			if (this.me.entitycontroller.isStandardRig)
			{
				using (List<Emote>.Enumerator enumerator2 = list.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Emote emote = enumerator2.Current;
						this.SetEmoteButton(emote, this.container, true, "", false, false, true);
					}
					goto IL_142;
				}
			}
			foreach (Emote emote2 in this.GetTravelformEmotes())
			{
				this.SetEmoteButton(emote2, this.container, true, "", false, false, true);
			}
			IL_142:
			this.emoteListIsEmptyLabel.gameObject.SetActive(this.itemGOs.Count <= 0);
			if (this.pcMode)
			{
				this.HideAllSectionLabels();
				this.categoryBar.SetActive(false);
				this.travelformEmotes.gameObject.SetActive(true);
				this.emoteListIsEmptyLabel.gameObject.SetActive(this.itemGOs.Count <= 0);
				this.ManualReposition(this.container.gameObject);
				base.Invoke("ActivateRevampedGrid", 0.01f);
				this.ActivateRevampedGrid();
				return;
			}
			this.ActivateClassicGrid();
			return;
		}
		else
		{
			if (!this.IsPCMode())
			{
				list = (from p in Emotes.GetUnlockedEmotes()
				orderby p.Name
				select p).ToList<Emote>();
				this.SetEmoteButtons(list);
				this.ActivateClassicGrid();
				return;
			}
			if (!this.IsSectionValid(this.standardEmotes))
			{
				Debug.LogWarning("Emote panel's standard section is invalid for some reason. List is disabled until the prefab is fixed.");
			}
			else
			{
				list = (from e in Emotes.GetAll()
				where !e.IsHidden
				where e.AccessLevel <= this.me.AccessLevel
				select e into p
				orderby p.Name
				select p).ToList<Emote>();
				this.favoriteEmoteIndices = this.GetFavoriteIDs();
				int num = 0;
				bool flag = SettingsManager.EmoteCameras;
				for (int i = 0; i < list.Count; i++)
				{
					bool flag2 = this.IsFave(list[i].ID, this.favoriteEmoteIndices);
					if (flag2)
					{
						this.SetEmoteButton(list[i], this.container, false, "000" + list[i].Name, true, true, false);
						num++;
					}
					bool loadPreviewPoseImmediately = i < 12;
					string str;
					if (this.sortAlphabetical)
					{
						str = "100";
					}
					else if (flag && list[i].HasCamera)
					{
						if (this.IsSectionValid(this.cinematicEmotes))
						{
							str = "900";
						}
						else
						{
							Debug.LogWarning(list[i].Name + " emote tried to be placed in Cinematic Emotes section but something is wrong with the section object.");
							str = "100";
						}
					}
					else if (Emotes.GetCategory(list[i].EmoteCategoryID).Name == "Dance")
					{
						if (this.IsSectionValid(this.danceEmotes))
						{
							str = "300";
						}
						else
						{
							Debug.LogWarning(list[i].Name + " emote tried to be placed in Dance Emotes section but something is wrong with the section object.");
							str = "100";
						}
					}
					else if (list[i].BadgeID >= 1)
					{
						str = "200";
					}
					else
					{
						str = "100";
					}
					this.SetEmoteButton(list[i], this.container, false, str + list[i].Name, loadPreviewPoseImmediately, flag2, false);
				}
				if (num < 8)
				{
					for (int j = 0; j < 8 - num; j++)
					{
						if (!this.revampEmptyItemGOprefab[j].activeSelf)
						{
							this.revampEmptyItemGOprefab[j].SetActive(true);
						}
					}
				}
			}
			this.emoteListIsEmptyLabel.gameObject.SetActive(this.itemGOs.Count <= 0);
			this.ManualReposition(this.container.gameObject);
			base.Invoke("ActivateRevampedGrid", 0.01f);
			return;
		}
	}

	// Token: 0x060035B0 RID: 13744 RVA: 0x00178D98 File Offset: 0x00176F98
	private void ActivateClassicGrid()
	{
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		base.gameObject.SetActive(true);
	}

	// Token: 0x060035B1 RID: 13745 RVA: 0x00178DCC File Offset: 0x00176FCC
	private void ActivateRevampedGrid()
	{
		base.gameObject.SetActive(true);
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		this.scrollview.verticalScrollBar.value = this.LoadLastEmotePanelScrollPosition();
		if (this.sectionTracker != null)
		{
			base.StopCoroutine(this.sectionTracker);
		}
		if (this.categoryBar.activeSelf)
		{
			this.sectionTracker = base.StartCoroutine(this.TrackCurrentSection());
		}
		if (this.puppetCuller != null)
		{
			base.StopCoroutine(this.puppetCuller);
		}
		this.puppetCuller = base.StartCoroutine(this.CullingPuppets());
	}

	// Token: 0x060035B2 RID: 13746 RVA: 0x00178E6C File Offset: 0x0017706C
	private void ManualReposition(GameObject parent)
	{
		List<Transform> list = new List<Transform>();
		foreach (object obj in parent.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.activeSelf)
			{
				list.Add(transform);
			}
		}
		list.Sort(new Comparison<Transform>(UIGrid.SortByName));
		Vector3 vector = Vector3.zero;
		vector = this.revampItemGOprefab.GetComponent<UIEmoteButton>().optionalSizeWidget.localSize;
		vector.z = 5f;
		Vector2 v = default(Vector2);
		Vector2 zero = Vector2.zero;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].gameObject.activeSelf)
			{
				if (list[i].name.ToLower().EndsWith("section"))
				{
					zero.x = list[i].localPosition.x;
					list[i].localPosition = zero;
					zero.x = 0f;
					zero.y -= list[i].GetComponent<UIWidget>().localSize.y;
				}
				else
				{
					v.x = 0f;
					v.y = zero.y;
					list[i].localPosition = v;
					if (i + 1 != list.Count && !list[i + 1].name.ToLower().EndsWith("section"))
					{
						i++;
						v.x = zero.x + (vector.x + vector.z);
						list[i].localPosition = v;
					}
					zero.y -= vector.y + vector.z;
				}
			}
		}
	}

	// Token: 0x060035B3 RID: 13747 RVA: 0x00179084 File Offset: 0x00177284
	public void OnSectionPress()
	{
		UIEmotesSectionButton sectionButton;
		if (UIButton.current.gameObject.TryGetComponent<UIEmotesSectionButton>(out sectionButton))
		{
			this.PrepareToScrollTo(sectionButton);
		}
	}

	// Token: 0x060035B4 RID: 13748 RVA: 0x001790AC File Offset: 0x001772AC
	private List<Emote> GetTravelformEmotes()
	{
		List<Emote> list = new List<Emote>();
		foreach (Emote emote in (from p in Emotes.GetUnlockedEmotes()
		orderby p.Name
		select p).ToList<Emote>())
		{
			if (this.me.entitycontroller != null && this.me.entitycontroller.isStandardRig)
			{
				if (string.IsNullOrEmpty(emote.EmoteFx) || this.me.HasTravelFormEmoteOverrideState(emote.Name))
				{
					list.Add(emote);
				}
			}
			else if (this.me.HasTravelFormEmoteOverrideState(emote.Name))
			{
				list.Add(emote);
			}
		}
		return list;
	}

	// Token: 0x060035B5 RID: 13749 RVA: 0x00179190 File Offset: 0x00177390
	public int[] GetFavoriteIDs()
	{
		string text = SettingsManager.EmoteFavorites;
		int[] array = new int[8];
		if (string.IsNullOrEmpty(text))
		{
			return array;
		}
		string[] array2 = text.Split(',', StringSplitOptions.None);
		for (int i = 0; i < array2.Length; i++)
		{
			int.TryParse(array2[i], out array[i]);
		}
		return array;
	}

	// Token: 0x060035B6 RID: 13750 RVA: 0x001791E4 File Offset: 0x001773E4
	public bool IsFave(int id, int[] faves)
	{
		for (int i = 0; i < faves.Length; i++)
		{
			if (faves[i] == id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060035B7 RID: 13751 RVA: 0x0017920C File Offset: 0x0017740C
	public void DisableAllEmptyFavoriteButtons()
	{
		GameObject[] array = this.revampEmptyItemGOprefab;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
	}

	// Token: 0x060035B8 RID: 13752 RVA: 0x00179238 File Offset: 0x00177438
	private void SetEmoteButtons(List<Emote> emotes)
	{
		foreach (Emote emote in emotes)
		{
			this.SetEmoteButton(emote, this.container, false, "", false, false, false);
		}
	}

	// Token: 0x060035B9 RID: 13753 RVA: 0x00179298 File Offset: 0x00177498
	private bool IsSectionValid(UIEmotesSection emoteSection)
	{
		return emoteSection != null;
	}

	// Token: 0x060035BA RID: 13754 RVA: 0x001792A4 File Offset: 0x001774A4
	private void SetEmoteButton(Emote emote, Transform targetContainer, bool forceDisableCameraIcon = false, string newName = "", bool loadPreviewPoseImmediately = false, bool isFaved = false, bool loadBasic = false)
	{
		GameObject gameObject = this.itemGOpool.Get();
		gameObject.transform.SetParent(targetContainer, false);
		gameObject.SetActive(true);
		if (!string.IsNullOrEmpty(newName))
		{
			gameObject.name = newName;
		}
		UIEmoteButton component = gameObject.GetComponent<UIEmoteButton>();
		component.Load(emote);
		if (this.IsPCMode())
		{
			if (loadBasic)
			{
				component.faveButton.gameObject.SetActive(false);
				component.thumbnailPuppetContainer.SetActive(false);
				component.gameObject.name = emote.Name;
				component.travelformIcon.SetActive(true);
			}
			else
			{
				component.travelformIcon.SetActive(false);
				component.FaveButtonToggle(isFaved);
				if (loadPreviewPoseImmediately)
				{
					component.thumbnailPuppetContainer.SetActive(true);
					component.LoadPreviewPoseImmediately();
				}
			}
			component.Clicked -= this.OnLockedItemClicked;
			component.FaveClicked -= this.OnFaveClicked;
		}
		component.EmoteCameraIcon.gameObject.SetActive(emote.HasCamera && !forceDisableCameraIcon);
		component.Clicked -= this.OnItemClicked;
		if (Emotes.IsEmoteUnlocked(emote))
		{
			component.Clicked += this.OnItemClicked;
			if (this.IsPCMode())
			{
				component.FaveClicked += this.OnFaveClicked;
			}
		}
		else
		{
			component.Clicked += this.OnLockedItemClicked;
			if (this.IsPCMode())
			{
				component.LockEmote();
			}
		}
		this.itemGOs.Add(component);
	}

	// Token: 0x060035BB RID: 13755 RVA: 0x0017941C File Offset: 0x0017761C
	private void OnLockedItemClicked(Emote emote)
	{
		Chat.Notify(emote.Name + " must be unlocked by the " + Badges.Get(emote.BadgeID).Name + " badge.", "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x060035BC RID: 13756 RVA: 0x0017944E File Offset: 0x0017764E
	private void OnItemClicked(Emote emote)
	{
		if (GameTime.realtimeSinceServerStartup - this.lastEmoteTS > 1f)
		{
			this.lastEmoteTS = GameTime.realtimeSinceServerStartup;
			Game.Instance.SendEmoteRequest(emote.ID);
		}
	}

	// Token: 0x060035BD RID: 13757 RVA: 0x00179480 File Offset: 0x00177680
	private void OnFaveClicked(UIEmoteButton emoteButton)
	{
		if (emoteButton.isFaved)
		{
			this.ReplaceFaveIndex(emoteButton.Emote.ID, 0);
			this.UnfavoriteEmoteButtonsByEmote(emoteButton.Emote);
			this.SetEmptyFavoriteButton();
		}
		else if (this.ReplaceFaveIndex(0, emoteButton.Emote.ID))
		{
			this.DisableEmptyFavoriteButton();
			this.SetEmoteButton(emoteButton.Emote, this.container, false, "000" + emoteButton.Emote.Name, true, true, false);
			emoteButton.FaveButtonToggle(true);
		}
		else
		{
			this.ShowFavoritesFullPanel(emoteButton.faveButton.transform.position);
		}
		this.SaveFaves();
		this.ManualReposition(this.container.gameObject);
	}

	// Token: 0x060035BE RID: 13758 RVA: 0x00179538 File Offset: 0x00177738
	private void SaveFaves()
	{
		string text = "";
		for (int i = 0; i < this.favoriteEmoteIndices.Length; i++)
		{
			text += this.favoriteEmoteIndices[i].ToString();
			if (i != this.favoriteEmoteIndices.Length - 1)
			{
				text += ",";
			}
		}
		SettingsManager.EmoteFavorites.Set(text, true, true, false);
	}

	// Token: 0x060035BF RID: 13759 RVA: 0x001795A0 File Offset: 0x001777A0
	private bool ReplaceFaveIndex(int oldIndex, int newIndex)
	{
		for (int i = 0; i < this.favoriteEmoteIndices.Length; i++)
		{
			if (this.favoriteEmoteIndices[i] == oldIndex)
			{
				this.favoriteEmoteIndices[i] = newIndex;
				return true;
			}
		}
		return false;
	}

	// Token: 0x060035C0 RID: 13760 RVA: 0x001795D8 File Offset: 0x001777D8
	private void FindButtonsOfEmote(Emote emote)
	{
		UIEmoteButton[] source = new UIEmoteButton[0];
		foreach (object obj in this.container.transform)
		{
			UIEmoteButton uiemoteButton = (UIEmoteButton)obj;
			if (uiemoteButton.Emote.ID == emote.ID)
			{
				source.Append(uiemoteButton);
			}
		}
	}

	// Token: 0x060035C1 RID: 13761 RVA: 0x00179654 File Offset: 0x00177854
	private void UnfavoriteEmoteButtonsByEmote(Emote emote)
	{
		foreach (UIEmoteButton uiemoteButton in this.container.GetComponentsInChildren<UIEmoteButton>())
		{
			if (uiemoteButton.gameObject.activeSelf && uiemoteButton.Emote != null && uiemoteButton.Emote.ID == emote.ID)
			{
				if (uiemoteButton.gameObject.name.StartsWith("000"))
				{
					uiemoteButton.gameObject.SetActive(false);
				}
				else
				{
					uiemoteButton.FaveButtonToggle(false);
				}
			}
		}
	}

	// Token: 0x060035C2 RID: 13762 RVA: 0x001796D4 File Offset: 0x001778D4
	private void DisableEmptyFavoriteButton()
	{
		foreach (GameObject gameObject in this.revampEmptyItemGOprefab)
		{
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(false);
				return;
			}
		}
	}

	// Token: 0x060035C3 RID: 13763 RVA: 0x0017970C File Offset: 0x0017790C
	private void SetEmptyFavoriteButton()
	{
		foreach (GameObject gameObject in this.revampEmptyItemGOprefab)
		{
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(true);
				gameObject.name = "010";
				return;
			}
		}
	}

	// Token: 0x060035C4 RID: 13764 RVA: 0x00179750 File Offset: 0x00177950
	public void ShowFavoritesFullPanel(Vector3 popupPosition)
	{
		this.FavesFullPopup.gameObject.SetActive(true);
		this.FavesFullPopup.GetComponentInChildren<TweenScale>().ResetToBeginning();
		this.FavesFullPopup.GetComponentInChildren<TweenScale>().PlayForward();
		this.FavesFullPopup.transform.position = popupPosition;
	}

	// Token: 0x060035C5 RID: 13765 RVA: 0x0017979F File Offset: 0x0017799F
	public void HideFavoritesFullPanel()
	{
		this.FavesFullPopup.gameObject.SetActive(false);
	}

	// Token: 0x060035C6 RID: 13766 RVA: 0x001797B4 File Offset: 0x001779B4
	public void PrepareToScrollTo(UIEmotesSectionButton sectionButton)
	{
		if (sectionButton.targetEmotesSection != this.favoriteEmotes)
		{
			if (sectionButton.targetEmotesSection == this.alphabeticalEmotes)
			{
				this.ToggleAlphabetical(true);
			}
			else
			{
				this.ToggleAlphabetical(false);
			}
		}
		base.StartCoroutine(this.ScrollTo(sectionButton));
	}

	// Token: 0x060035C7 RID: 13767 RVA: 0x00179808 File Offset: 0x00177A08
	public void SaveEmotePanelScrollPosition()
	{
		if (this.IsPCMode() && Entities.Instance != null && Entities.Instance.me != null)
		{
			if (this.sortAlphabetical == Entities.Instance.me.lastEmotePanelUsedAlphabetical)
			{
				Entities.Instance.me.lastEmotePanelPosition = this.scrollview.verticalScrollBar.value;
			}
			else
			{
				Entities.Instance.me.lastEmotePanelPosition = 0f;
			}
			Entities.Instance.me.lastEmotePanelUsedAlphabetical = this.sortAlphabetical;
		}
	}

	// Token: 0x060035C8 RID: 13768 RVA: 0x00179891 File Offset: 0x00177A91
	public float LoadLastEmotePanelScrollPosition()
	{
		return Entities.Instance.me.lastEmotePanelPosition;
	}

	// Token: 0x060035C9 RID: 13769 RVA: 0x001798A2 File Offset: 0x00177AA2
	private IEnumerator ScrollTo(UIEmotesSectionButton sectionButton)
	{
		yield return new WaitForEndOfFrame();
		Vector3 target = new Vector3(0f, this.scrollTop, 0f);
		target.y += Mathf.Abs(sectionButton.targetEmotesSection.transform.localPosition.y);
		if (this.springPanel != null)
		{
			this.springPanel.target = target;
			this.springPanel.enabled = true;
		}
		yield break;
	}

	// Token: 0x060035CA RID: 13770 RVA: 0x001798B8 File Offset: 0x00177AB8
	public void ToggleAlphabetical(bool toggle = true)
	{
		if (this.sortAlphabetical != toggle)
		{
			this.sortAlphabetical = toggle;
			this.SaveEmotePanelScrollPosition();
			this.ToggleSectionLabels();
			this.Refresh();
		}
	}

	// Token: 0x060035CB RID: 13771 RVA: 0x001798DC File Offset: 0x00177ADC
	public void ToggleSectionLabels()
	{
		this.favoriteEmotes.gameObject.SetActive(true);
		if (this.sortAlphabetical)
		{
			this.alphabeticalEmotes.gameObject.SetActive(true);
			this.standardEmotes.gameObject.SetActive(false);
			this.standardUnlockedEmotes.gameObject.SetActive(false);
			this.danceEmotes.gameObject.SetActive(false);
			this.cinematicEmotes.gameObject.SetActive(false);
			return;
		}
		this.alphabeticalEmotes.gameObject.SetActive(false);
		this.standardEmotes.gameObject.SetActive(true);
		this.standardUnlockedEmotes.gameObject.SetActive(true);
		this.danceEmotes.gameObject.SetActive(true);
		this.cinematicEmotes.gameObject.SetActive(true);
	}

	// Token: 0x060035CC RID: 13772 RVA: 0x001799AD File Offset: 0x00177BAD
	public IEnumerator TrackCurrentSection()
	{
		List<UIEmotesSectionButton> activeSections = new List<UIEmotesSectionButton>();
		foreach (UIEmotesSectionButton uiemotesSectionButton in this.allSectionButtons)
		{
			uiemotesSectionButton.HighlightEnd();
			if (uiemotesSectionButton.targetEmotesSection.gameObject.activeSelf)
			{
				activeSections.Add(uiemotesSectionButton);
			}
		}
		from t in activeSections
		orderby Mathf.Abs(t.targetEmotesSection.transform.localPosition.y)
		select t;
		UIEmotesSectionButton lastSectionButton = activeSections[0];
		lastSectionButton.HighlightMe();
		for (;;)
		{
			float num = Mathf.Abs(this.scrollview.transform.localPosition.y);
			if (this.IsScrollViewAtBottom())
			{
				if (lastSectionButton != activeSections[activeSections.Count - 1])
				{
					lastSectionButton.HighlightEnd();
					lastSectionButton = activeSections[activeSections.Count - 1];
					lastSectionButton.HighlightMe();
				}
			}
			else
			{
				int i = activeSections.Count - 1;
				while (i >= 0)
				{
					if (num > Mathf.Abs(activeSections[i].targetEmotesSection.transform.localPosition.y) - 180f)
					{
						if (activeSections[i] != lastSectionButton)
						{
							lastSectionButton.HighlightEnd();
							lastSectionButton = activeSections[i];
							lastSectionButton.HighlightMe();
							break;
						}
						break;
					}
					else
					{
						i--;
					}
				}
			}
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x060035CD RID: 13773 RVA: 0x001799BC File Offset: 0x00177BBC
	public bool IsScrollViewAtBottom()
	{
		return this.scrollview.verticalScrollBar.value >= 0.99f;
	}

	// Token: 0x060035CE RID: 13774 RVA: 0x001799D8 File Offset: 0x00177BD8
	public void LoadPreviewGuyPoses()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(SpellFXContainer.mInstance.LoadAsset("EmotesPoseContainer"));
		if (this.previewPoseManager == null)
		{
			this.previewPoseManager = this.revampPanel.GetComponent<SimplePoseManager>();
		}
		this.previewPoseManager.poses = gameObject.GetComponent<SimplePoseManager>().poses;
		UnityEngine.Object.Destroy(gameObject);
	}

	// Token: 0x060035CF RID: 13775 RVA: 0x00179A35 File Offset: 0x00177C35
	public void SetPose(string poseName, SimplePoseObject po)
	{
		po.MatchPose(this.previewPoseManager.GetPoseData(poseName));
	}

	// Token: 0x060035D0 RID: 13776 RVA: 0x00179A49 File Offset: 0x00177C49
	private void OnDestroy()
	{
		this.SaveEmotePanelScrollPosition();
	}

	// Token: 0x060035D1 RID: 13777 RVA: 0x00179A51 File Offset: 0x00177C51
	public bool IsPCMode()
	{
		return this.pcMode;
	}

	// Token: 0x060035D2 RID: 13778 RVA: 0x00179A59 File Offset: 0x00177C59
	private IEnumerator CullingPuppets()
	{
		float scrollViewPos = -1f;
		while (UIEmotes.instance != null)
		{
			if (scrollViewPos > this.revampScrollView.transform.localPosition.y - 150f && scrollViewPos < this.revampScrollView.transform.localPosition.y + 150f)
			{
				this.CullPuppets();
			}
			scrollViewPos = this.revampScrollView.transform.localPosition.y;
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x060035D3 RID: 13779 RVA: 0x00179A68 File Offset: 0x00177C68
	public void CullPuppets()
	{
		float y = this.revampScrollView.panel.GetViewSize().y;
		using (List<UIEmoteButton>.Enumerator enumerator = this.itemGOs.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.gameObject.activeSelf)
				{
					for (int i = 0; i < this.itemGOs.Count; i++)
					{
						SimplePoseObject thumbnailPuppet = this.itemGOs[i].thumbnailPuppet;
						if (thumbnailPuppet != null)
						{
							thumbnailPuppet.gameObject.SetActive(-this.itemGOs[i].transform.localPosition.y > this.revampScrollView.transform.localPosition.y - 200f && -this.itemGOs[i].transform.localPosition.y < this.revampScrollView.transform.localPosition.y + y);
						}
					}
				}
			}
		}
	}

	// Token: 0x04003384 RID: 13188
	private bool pcMode = true;

	// Token: 0x04003385 RID: 13189
	public UIScrollView scrollview;

	// Token: 0x04003386 RID: 13190
	public UITable table;

	// Token: 0x04003387 RID: 13191
	public UILabel title;

	// Token: 0x04003388 RID: 13192
	public UILabel emoteListIsEmptyLabel;

	// Token: 0x04003389 RID: 13193
	public GameObject itemGOprefab;

	// Token: 0x0400338A RID: 13194
	public UIRect classicPanel;

	// Token: 0x0400338B RID: 13195
	public UIScrollView classicScrollView;

	// Token: 0x0400338C RID: 13196
	public UITable classicTable;

	// Token: 0x0400338D RID: 13197
	public UILabel classicTitle;

	// Token: 0x0400338E RID: 13198
	public UILabel classicEmoteListIsEmptyLabel;

	// Token: 0x0400338F RID: 13199
	public GameObject classicItemGOprefab;

	// Token: 0x04003390 RID: 13200
	public UIRect revampPanel;

	// Token: 0x04003391 RID: 13201
	public UIScrollView revampScrollView;

	// Token: 0x04003392 RID: 13202
	public UITable revampTable;

	// Token: 0x04003393 RID: 13203
	public UILabel revampTitle;

	// Token: 0x04003394 RID: 13204
	public UILabel revampEmoteListIsEmptyLabel;

	// Token: 0x04003395 RID: 13205
	public GameObject revampItemGOprefab;

	// Token: 0x04003396 RID: 13206
	public GameObject[] revampEmptyItemGOprefab = new GameObject[8];

	// Token: 0x04003397 RID: 13207
	public UIEmotesSection favoriteEmotes;

	// Token: 0x04003398 RID: 13208
	public UIEmotesSection standardEmotes;

	// Token: 0x04003399 RID: 13209
	public UIEmotesSection standardUnlockedEmotes;

	// Token: 0x0400339A RID: 13210
	public UIEmotesSection cinematicEmotes;

	// Token: 0x0400339B RID: 13211
	public UIEmotesSection alphabeticalEmotes;

	// Token: 0x0400339C RID: 13212
	public UIEmotesSection travelformEmotes;

	// Token: 0x0400339D RID: 13213
	public UIEmotesSection danceEmotes;

	// Token: 0x0400339E RID: 13214
	private bool sortAlphabetical;

	// Token: 0x0400339F RID: 13215
	private float scrollTop;

	// Token: 0x040033A0 RID: 13216
	public SpringPanel springPanel;

	// Token: 0x040033A1 RID: 13217
	public GameObject categoryBar;

	// Token: 0x040033A2 RID: 13218
	public List<UIEmotesSectionButton> allSectionButtons = new List<UIEmotesSectionButton>();

	// Token: 0x040033A3 RID: 13219
	private Coroutine sectionTracker;

	// Token: 0x040033A4 RID: 13220
	private Coroutine puppetCuller;

	// Token: 0x040033A5 RID: 13221
	private AssetBundleLoader abl;

	// Token: 0x040033A6 RID: 13222
	private SimplePoseManager previewPoseManager;

	// Token: 0x040033A7 RID: 13223
	public UIPanel FavesFullPopup;

	// Token: 0x040033A8 RID: 13224
	private Entity me = Entities.Instance.me;

	// Token: 0x040033A9 RID: 13225
	private Transform container;

	// Token: 0x040033AA RID: 13226
	private string defaultButtonName;

	// Token: 0x040033AB RID: 13227
	private List<UIEmoteButton> itemGOs;

	// Token: 0x040033AC RID: 13228
	private int[] favoriteEmoteIndices;

	// Token: 0x040033AD RID: 13229
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x040033AE RID: 13230
	private float lastEmoteTS = float.MinValue;

	// Token: 0x040033AF RID: 13231
	private static UIEmotes instance;
}
