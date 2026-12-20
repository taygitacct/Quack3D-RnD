using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000615 RID: 1557
public class UISettings : UIWindow
{
	// Token: 0x0600279D RID: 10141 RVA: 0x000E99DF File Offset: 0x000E7BDF
	private void Awake()
	{
		UISettings.mInstance = this;
	}

	// Token: 0x0600279E RID: 10142 RVA: 0x000E99E7 File Offset: 0x000E7BE7
	private void OnDestroy()
	{
		UISettings.mInstance = null;
	}

	// Token: 0x0600279F RID: 10143 RVA: 0x000E99EF File Offset: 0x000E7BEF
	public static void Show(UISettings.Tab startingTab = UISettings.Tab.General, float alpha = 0.8f)
	{
		UIWindow.ClearWindows();
		UISettings.CreateInstance(alpha);
		UISettings.mInstance.SetStartingTab(startingTab);
	}

	// Token: 0x060027A0 RID: 10144 RVA: 0x000E9A08 File Offset: 0x000E7C08
	private void SetStartingTab(UISettings.Tab startingTab)
	{
		switch (startingTab)
		{
		default:
			this.tabGeneral.startsActive = true;
			return;
		case UISettings.Tab.Graphics:
			this.tabVisual.startsActive = true;
			return;
		case UISettings.Tab.Audio:
			this.tabAudio.startsActive = true;
			return;
		case UISettings.Tab.KeyBindings:
			this.tabKeyBinding.startsActive = true;
			return;
		case UISettings.Tab.Portraits:
			this.tabPortraits.startsActive = true;
			return;
		case UISettings.Tab.Titles:
			this.tabTitles.startsActive = true;
			return;
		case UISettings.Tab.Advanced:
			this.tabTitles.startsActive = true;
			return;
		}
	}

	// Token: 0x060027A1 RID: 10145 RVA: 0x000E9A94 File Offset: 0x000E7C94
	private static void CreateInstance(float alpha = 1f)
	{
		if (UISettings.mInstance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UISettings"), UIManager.Instance.transform);
			gameObject.name = "UISettings";
			UISettings.mInstance = gameObject.GetComponent<UISettings>();
			UISettings.mInstance.Init();
			UISettings.mInstance.SetAlpha(alpha);
		}
	}

	// Token: 0x060027A2 RID: 10146 RVA: 0x000E9AF4 File Offset: 0x000E7CF4
	public void SetAvailableOptions()
	{
		if (Platform.IsMobile || UIGame.ControlScheme == ControlScheme.HANDHELD)
		{
			using (List<GameObject>.Enumerator enumerator = this.PCOnly.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject gameObject = enumerator.Current;
					gameObject.SetActive(false);
				}
				return;
			}
		}
		foreach (GameObject gameObject2 in this.MobileOnly)
		{
			gameObject2.SetActive(false);
		}
	}

	// Token: 0x060027A3 RID: 10147 RVA: 0x000E9B94 File Offset: 0x000E7D94
	protected override void Init()
	{
		if (UIGame.ControlScheme == ControlScheme.HANDHELD)
		{
			this.tabKeyBinding.gameObject.SetActive(false);
		}
		if (Session.MyPlayerData != null && Session.MyPlayerData.AccessLevel >= 100)
		{
			this.tabDeveloper.gameObject.SetActive(true);
		}
		State currentState = StateManager.CurrentState;
		if (!(currentState is CharSelect) && !(currentState is Game))
		{
			this.tabAdvanced.gameObject.SetActive(false);
		}
		if (!(StateManager.CurrentState is Game))
		{
			this.tabPortraits.gameObject.SetActive(false);
			this.tabTitles.gameObject.SetActive(false);
			this.tabDeveloper.gameObject.SetActive(false);
		}
		base.Init();
		this.UIGrid.Reposition();
	}

	// Token: 0x060027A4 RID: 10148 RVA: 0x000E9C58 File Offset: 0x000E7E58
	protected override void Destroy()
	{
		foreach (KeyValuePair<int, Badge> keyValuePair in Badges.map)
		{
			keyValuePair.Value.isNew = false;
		}
		base.Destroy();
		if (Game.Instance != null)
		{
			Game.Instance.EnableControls();
		}
	}

	// Token: 0x060027A5 RID: 10149 RVA: 0x000E9CD0 File Offset: 0x000E7ED0
	private void SetAlpha(float alpha)
	{
		base.GetComponent<UIPanel>().alpha = alpha;
	}

	// Token: 0x0400257D RID: 9597
	public UIGrid UIGrid;

	// Token: 0x0400257E RID: 9598
	public UIToggle tabGeneral;

	// Token: 0x0400257F RID: 9599
	public UIToggle tabVisual;

	// Token: 0x04002580 RID: 9600
	public UIToggle tabKeyBinding;

	// Token: 0x04002581 RID: 9601
	public UIToggle tabPortraits;

	// Token: 0x04002582 RID: 9602
	[FormerlySerializedAs("titles")]
	public UIToggle tabTitles;

	// Token: 0x04002583 RID: 9603
	public UIToggle tabAudio;

	// Token: 0x04002584 RID: 9604
	public UIToggle tabAdvanced;

	// Token: 0x04002585 RID: 9605
	public UIToggle tabDeveloper;

	// Token: 0x04002586 RID: 9606
	private static UISettings mInstance;

	// Token: 0x04002587 RID: 9607
	public List<GameObject> MobileOnly = new List<GameObject>();

	// Token: 0x04002588 RID: 9608
	public List<GameObject> PCOnly = new List<GameObject>();

	// Token: 0x02000BF6 RID: 3062
	public enum Tab
	{
		// Token: 0x040049BE RID: 18878
		General,
		// Token: 0x040049BF RID: 18879
		Graphics,
		// Token: 0x040049C0 RID: 18880
		Audio,
		// Token: 0x040049C1 RID: 18881
		KeyBindings,
		// Token: 0x040049C2 RID: 18882
		Portraits,
		// Token: 0x040049C3 RID: 18883
		Titles,
		// Token: 0x040049C4 RID: 18884
		Advanced,
		// Token: 0x040049C5 RID: 18885
		Developer
	}
}
