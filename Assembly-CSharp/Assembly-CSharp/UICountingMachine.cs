using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x0200065C RID: 1628
public class UICountingMachine : MonoBehaviour
{
	// Token: 0x1700049A RID: 1178
	// (get) Token: 0x06002A63 RID: 10851 RVA: 0x000F8E66 File Offset: 0x000F7066
	// (set) Token: 0x06002A64 RID: 10852 RVA: 0x000F8E6D File Offset: 0x000F706D
	public static UICountingMachine Instance { get; private set; }

	// Token: 0x06002A65 RID: 10853 RVA: 0x000F8E78 File Offset: 0x000F7078
	public static void Init(UIGame uigame)
	{
		if (UICountingMachine.Instance != null || uigame == null)
		{
			return;
		}
		UIActionButton uiactionButton = uigame.ActionBar.spellButtons[0];
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(uigame.gameObject);
		if (uiactionButton == null || uiroot == null)
		{
			return;
		}
		GameObject gameObject = NGUITools.AddChild(uiroot.gameObject);
		gameObject.name = "UICountingMachine";
		UIPanel uipanel = gameObject.AddComponent<UIPanel>();
		UIPanel uipanel2 = NGUITools.FindInParents<UIPanel>(uiactionButton.gameObject);
		uipanel.depth = ((uipanel2 != null) ? (uipanel2.depth + 1) : 12);
		UIAnchor uianchor = gameObject.AddComponent<UIAnchor>();
		uianchor.side = UIAnchor.Side.Top;
		uianchor.relativeOffset = new Vector2(0f, -0.2f);
		UICountingMachine.Instance = gameObject.AddComponent<UICountingMachine>();
		UICountingMachine.Instance.Build(uiactionButton);
	}

	// Token: 0x06002A66 RID: 10854 RVA: 0x000F8F44 File Offset: 0x000F7144
	private void Build(UIActionButton styleSource)
	{
		this.label = base.gameObject.AddWidget(1);
		this.label.ambigiousFont = styleSource.LabelKey.ambigiousFont;
		this.label.fontSize = (styleSource.LabelKey.fontSize + 6) * 2;
		this.label.effectStyle = styleSource.LabelKey.effectStyle;
		this.label.effectColor = styleSource.LabelKey.effectColor;
		this.label.alignment = NGUIText.Alignment.Center;
		this.label.pivot = UIWidget.Pivot.Top;
		this.label.overflowMethod = UILabel.Overflow.ResizeFreely;
		this.label.maxLineCount = 0;
		this.Rebuild();
	}

	// Token: 0x06002A67 RID: 10855 RVA: 0x000F8FF5 File Offset: 0x000F71F5
	private void OnDestroy()
	{
		if (UICountingMachine.Instance == this)
		{
			UICountingMachine.Instance = null;
		}
	}

	// Token: 0x06002A68 RID: 10856 RVA: 0x000F900A File Offset: 0x000F720A
	public static void Refresh()
	{
		if (UICountingMachine.Instance != null)
		{
			UICountingMachine.Instance.Rebuild();
		}
	}

	// Token: 0x06002A69 RID: 10857 RVA: 0x000F9024 File Offset: 0x000F7224
	private void Rebuild()
	{
		if (this.label == null)
		{
			return;
		}
		UICountingMachine.visible.Clear();
		foreach (BaseMachine baseMachine in BaseMachine.Map.Values)
		{
			CountingMachine countingMachine = baseMachine as CountingMachine;
			if (countingMachine != null && countingMachine.ShouldDisplay())
			{
				UICountingMachine.visible.Add(countingMachine);
			}
		}
		if (UICountingMachine.visible.Count == 0)
		{
			NGUITools.SetActive(base.gameObject, false);
			return;
		}
		UICountingMachine.visible.Sort((CountingMachine a, CountingMachine b) => a.MachineID.CompareTo(b.MachineID));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < UICountingMachine.visible.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append('\n');
			}
			stringBuilder.Append(UICountingMachine.visible[i].DisplayText());
		}
		this.label.text = stringBuilder.ToString();
		NGUITools.SetActive(base.gameObject, true);
	}

	// Token: 0x04002847 RID: 10311
	private const float Top_Offset_Y = -0.2f;

	// Token: 0x04002849 RID: 10313
	private UILabel label;

	// Token: 0x0400284A RID: 10314
	private static readonly List<CountingMachine> visible = new List<CountingMachine>();
}
