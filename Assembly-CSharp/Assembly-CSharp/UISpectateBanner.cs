using System;
using UnityEngine;

// Token: 0x020006D4 RID: 1748
public class UISpectateBanner : MonoBehaviour
{
	// Token: 0x060032EF RID: 13039 RVA: 0x00167578 File Offset: 0x00165778
	public static UISpectateBanner Create(SpectateController controller)
	{
		UIGame instance = UIGame.Instance;
		UIRoot uiroot = (instance != null) ? NGUITools.FindInParents<UIRoot>(instance.gameObject) : null;
		if (uiroot == null)
		{
			return null;
		}
		GameObject gameObject = NGUITools.AddChild(uiroot.gameObject);
		gameObject.name = "UISpectateBanner";
		UIPanel uipanel = gameObject.AddComponent<UIPanel>();
		UIPanel uipanel2 = (instance.ActionBar != null) ? NGUITools.FindInParents<UIPanel>(instance.ActionBar.gameObject) : null;
		uipanel.depth = ((uipanel2 != null) ? (uipanel2.depth + 1) : 12);
		UIAnchor uianchor = gameObject.AddComponent<UIAnchor>();
		uianchor.side = UIAnchor.Side.Bottom;
		uianchor.relativeOffset = new Vector2(0f, 0.16f);
		UISpectateBanner uispectateBanner = gameObject.AddComponent<UISpectateBanner>();
		uispectateBanner.controller = controller;
		uispectateBanner.Build(instance);
		NGUITools.SetActive(gameObject, false);
		return uispectateBanner;
	}

	// Token: 0x060032F0 RID: 13040 RVA: 0x00167644 File Offset: 0x00165844
	private void Build(UIGame uigame)
	{
		UILabel uilabel = null;
		if (uigame.ActionBar != null && uigame.ActionBar.spellButtons != null && uigame.ActionBar.spellButtons.Length != 0 && uigame.ActionBar.spellButtons[0] != null)
		{
			uilabel = uigame.ActionBar.spellButtons[0].LabelKey;
		}
		int num = (uilabel != null) ? uilabel.fontSize : 16;
		this.title = this.MakeLabel("Title", uilabel, num + 6, new Vector3(0f, 46f, 0f), new Color(0.85f, 0.85f, 0.85f));
		this.title.text = "SPECTATING";
		this.nameLabel = this.MakeLabel("Name", uilabel, num * 2 + 4, new Vector3(0f, 10f, 0f), Color.white);
		this.nameLabel.autoResizeBoxCollider = true;
		NGUITools.AddWidgetCollider(this.nameLabel.gameObject);
		this.leftArrow = this.MakeLabel("ArrowLeft", uilabel, num * 2 + 8, new Vector3(-190f, 10f, 0f), Color.white);
		this.leftArrow.text = "<";
		NGUITools.AddWidgetCollider(this.leftArrow.gameObject);
		this.rightArrow = this.MakeLabel("ArrowRight", uilabel, num * 2 + 8, new Vector3(190f, 10f, 0f), Color.white);
		this.rightArrow.text = ">";
		NGUITools.AddWidgetCollider(this.rightArrow.gameObject);
		this.counter = this.MakeLabel("Counter", uilabel, num + 4, new Vector3(0f, -24f, 0f), new Color(0.85f, 0.85f, 0.85f));
		this.hint = this.MakeLabel("Hint", uilabel, num + 2, new Vector3(0f, 78f, 0f), new Color(0.75f, 0.75f, 0.75f));
		GameObject buttonTemplate = UIRespawnTimer.ButtonTemplate;
		if (buttonTemplate != null)
		{
			this.leaveButton = UIRespawnTimer.CloneButton(base.gameObject, buttonTemplate, "ButtonLeave", "LEAVE FIGHT", delegate(GameObject go)
			{
				UIRespawnTimer.PromptLeaveFight();
			});
			this.leaveButton.transform.localPosition = new Vector3(0f, -66f, 0f);
		}
		UIEventListener uieventListener = UIEventListener.Get(this.leftArrow.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(delegate(GameObject go)
		{
			SpectateController spectateController = this.controller;
			if (spectateController == null)
			{
				return;
			}
			spectateController.Previous();
		}));
		UIEventListener uieventListener2 = UIEventListener.Get(this.rightArrow.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(delegate(GameObject go)
		{
			SpectateController spectateController = this.controller;
			if (spectateController == null)
			{
				return;
			}
			spectateController.Next();
		}));
		UIEventListener uieventListener3 = UIEventListener.Get(this.nameLabel.gameObject);
		uieventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener3.onPress, new UIEventListener.BoolDelegate(delegate(GameObject go, bool pressed)
		{
			if (pressed)
			{
				this.swipeTotal = 0f;
				return;
			}
			if (Mathf.Abs(this.swipeTotal) >= 60f)
			{
				if (this.swipeTotal < 0f)
				{
					SpectateController spectateController = this.controller;
					if (spectateController != null)
					{
						spectateController.Next();
					}
				}
				else
				{
					SpectateController spectateController2 = this.controller;
					if (spectateController2 != null)
					{
						spectateController2.Previous();
					}
				}
				this.swipeTotal = 0f;
			}
		}));
		uieventListener3.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener3.onDrag, new UIEventListener.VectorDelegate(delegate(GameObject go, Vector2 delta)
		{
			this.swipeTotal += delta.x;
		}));
	}

	// Token: 0x060032F1 RID: 13041 RVA: 0x00167990 File Offset: 0x00165B90
	private UILabel MakeLabel(string name, UILabel style, int fontSize, Vector3 localPosition, Color color)
	{
		GameObject gameObject = NGUITools.AddChild(base.gameObject);
		gameObject.name = name;
		gameObject.transform.localPosition = localPosition;
		UILabel uilabel = gameObject.AddComponent<UILabel>();
		if (style != null)
		{
			uilabel.ambigiousFont = style.ambigiousFont;
			uilabel.effectStyle = style.effectStyle;
			uilabel.effectColor = style.effectColor;
		}
		uilabel.fontSize = fontSize;
		uilabel.color = color;
		uilabel.alignment = NGUIText.Alignment.Center;
		uilabel.pivot = UIWidget.Pivot.Center;
		uilabel.overflowMethod = UILabel.Overflow.ResizeFreely;
		uilabel.maxLineCount = 1;
		uilabel.depth = 1;
		return uilabel;
	}

	// Token: 0x060032F2 RID: 13042 RVA: 0x00167A24 File Offset: 0x00165C24
	public void Show(string hintText, float hintSeconds)
	{
		NGUITools.SetActive(base.gameObject, true);
		this.hint.text = (hintText ?? "");
		this.hint.alpha = 1f;
		this.hintFadeAt = Time.unscaledTime + hintSeconds;
		this.hintFading = true;
		this.SetWaiting("...");
	}

	// Token: 0x060032F3 RID: 13043 RVA: 0x00167A81 File Offset: 0x00165C81
	public void Hide()
	{
		NGUITools.SetActive(base.gameObject, false);
	}

	// Token: 0x060032F4 RID: 13044 RVA: 0x00167A90 File Offset: 0x00165C90
	public void SetTarget(string playerName, int index, int count)
	{
		this.nameLabel.text = (playerName ?? "");
		this.counter.text = ((count > 0) ? (index.ToString() + " / " + count.ToString()) : "");
		bool state = count > 1;
		NGUITools.SetActive(this.leftArrow.gameObject, state);
		NGUITools.SetActive(this.rightArrow.gameObject, state);
	}

	// Token: 0x060032F5 RID: 13045 RVA: 0x00167B08 File Offset: 0x00165D08
	public void SetWaiting(string text)
	{
		this.nameLabel.text = (text ?? "");
		this.counter.text = "";
		NGUITools.SetActive(this.leftArrow.gameObject, false);
		NGUITools.SetActive(this.rightArrow.gameObject, false);
	}

	// Token: 0x060032F6 RID: 13046 RVA: 0x00167B5C File Offset: 0x00165D5C
	private void Update()
	{
		if (!this.hintFading || this.hint == null)
		{
			return;
		}
		if (Time.unscaledTime < this.hintFadeAt)
		{
			return;
		}
		this.hint.alpha = Mathf.MoveTowards(this.hint.alpha, 0f, Time.unscaledDeltaTime / 1f);
		if (this.hint.alpha <= 0f)
		{
			this.hintFading = false;
		}
	}

	// Token: 0x040030EB RID: 12523
	private const float Bottom_Offset_Y = 0.16f;

	// Token: 0x040030EC RID: 12524
	private const float Swipe_Threshold = 60f;

	// Token: 0x040030ED RID: 12525
	private const float Hint_Fade_Seconds = 1f;

	// Token: 0x040030EE RID: 12526
	private const float Arrow_Spacing = 190f;

	// Token: 0x040030EF RID: 12527
	private SpectateController controller;

	// Token: 0x040030F0 RID: 12528
	private UILabel title;

	// Token: 0x040030F1 RID: 12529
	private UILabel nameLabel;

	// Token: 0x040030F2 RID: 12530
	private UILabel counter;

	// Token: 0x040030F3 RID: 12531
	private UILabel hint;

	// Token: 0x040030F4 RID: 12532
	private UILabel leftArrow;

	// Token: 0x040030F5 RID: 12533
	private UILabel rightArrow;

	// Token: 0x040030F6 RID: 12534
	private UIButton leaveButton;

	// Token: 0x040030F7 RID: 12535
	private float hintFadeAt;

	// Token: 0x040030F8 RID: 12536
	private bool hintFading;

	// Token: 0x040030F9 RID: 12537
	private float swipeTotal;
}
