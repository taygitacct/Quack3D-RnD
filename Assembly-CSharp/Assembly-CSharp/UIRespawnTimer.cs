using System;
using UnityEngine;

// Token: 0x020006CE RID: 1742
public class UIRespawnTimer : MonoBehaviour
{
	// Token: 0x170004EF RID: 1263
	// (get) Token: 0x06003299 RID: 12953 RVA: 0x001649EC File Offset: 0x00162BEC
	// (set) Token: 0x0600329A RID: 12954 RVA: 0x001649F4 File Offset: 0x00162BF4
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible == value)
			{
				return;
			}
			this.visible = value;
			base.gameObject.SetActive(this.visible);
			if (this.visible)
			{
				Entities.Instance.me.RespawnEvent += this.OnSelfRespawn;
				return;
			}
			Entities.Instance.me.RespawnEvent -= this.OnSelfRespawn;
		}
	}

	// Token: 0x170004F0 RID: 1264
	// (get) Token: 0x0600329B RID: 12955 RVA: 0x00164A62 File Offset: 0x00162C62
	public static bool IsVisible
	{
		get
		{
			return UIRespawnTimer.instance != null && UIRespawnTimer.instance.visible;
		}
	}

	// Token: 0x170004F1 RID: 1265
	// (get) Token: 0x0600329C RID: 12956 RVA: 0x00164A7D File Offset: 0x00162C7D
	public static UIRespawnTimer.Mode CurrentMode
	{
		get
		{
			if (!(UIRespawnTimer.instance != null) || !UIRespawnTimer.instance.visible)
			{
				return UIRespawnTimer.Mode.Normal;
			}
			return UIRespawnTimer.instance.mode;
		}
	}

	// Token: 0x170004F2 RID: 1266
	// (get) Token: 0x0600329D RID: 12957 RVA: 0x00164AA4 File Offset: 0x00162CA4
	public static GameObject ButtonTemplate
	{
		get
		{
			if (!(UIRespawnTimer.instance != null) || !(UIRespawnTimer.instance.btnRespawn != null))
			{
				return null;
			}
			return UIRespawnTimer.instance.btnRespawn.gameObject;
		}
	}

	// Token: 0x0600329E RID: 12958 RVA: 0x00164AD6 File Offset: 0x00162CD6
	public static void Show()
	{
		UIRespawnTimer.Show(UIRespawnTimer.Mode.Normal);
	}

	// Token: 0x0600329F RID: 12959 RVA: 0x00164ADE File Offset: 0x00162CDE
	public static void Show(UIRespawnTimer.Mode mode)
	{
		if (UIRespawnTimer.instance == null)
		{
			return;
		}
		UIRespawnTimer.instance.Visible = true;
		UIRespawnTimer.instance.Init(mode, -1f);
	}

	// Token: 0x060032A0 RID: 12960 RVA: 0x00164B09 File Offset: 0x00162D09
	public static void ShowWipe(float seconds)
	{
		if (UIRespawnTimer.instance == null)
		{
			return;
		}
		UIRespawnTimer.instance.Visible = true;
		UIRespawnTimer.instance.Init(UIRespawnTimer.Mode.Wiped, seconds);
	}

	// Token: 0x060032A1 RID: 12961 RVA: 0x00164B30 File Offset: 0x00162D30
	public static void Hide()
	{
		if (UIRespawnTimer.instance != null)
		{
			UIRespawnTimer.instance.CancelInvoke();
			UIRespawnTimer.instance.Visible = false;
		}
	}

	// Token: 0x060032A2 RID: 12962 RVA: 0x00164B54 File Offset: 0x00162D54
	public static void PromptLeaveFight()
	{
		Confirmation.Show("Leave the fight?", "You will leave this challenge and return to the last town you visited.", delegate(bool confirmed)
		{
			if (confirmed)
			{
				Game.Instance.SendExitInstanceRequest();
			}
		}, false, true, false);
	}

	// Token: 0x060032A3 RID: 12963 RVA: 0x00164B88 File Offset: 0x00162D88
	public void Awake()
	{
		UIRespawnTimer.instance = this;
		this.BuildChallengeWidgets();
		UIEventListener uieventListener = UIEventListener.Get(this.btnRespawn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnRespawnClick));
		this.Visible = false;
	}

	// Token: 0x060032A4 RID: 12964 RVA: 0x00164BDC File Offset: 0x00162DDC
	private void BuildChallengeWidgets()
	{
		if (this.btnRespawn == null || this.labelCountDown == null)
		{
			return;
		}
		this.buttonSlot = this.btnRespawn.transform.localPosition;
		this.buttonStep = NGUIMath.CalculateRelativeWidgetBounds(this.btnRespawn.transform).size.y + 8f;
		GameObject gameObject = this.btnRespawn.transform.parent.gameObject;
		this.btnSpectate = UIRespawnTimer.CloneButton(gameObject, this.btnRespawn.gameObject, "ButtonSpectate", "SPECTATE NOW", new UIEventListener.VoidDelegate(this.OnSpectateClick));
		this.btnLeave = UIRespawnTimer.CloneButton(gameObject, this.btnRespawn.gameObject, "ButtonLeave", "LEAVE FIGHT", new UIEventListener.VoidDelegate(this.OnLeaveClick));
		this.btnSpectate.transform.localPosition = this.buttonSlot;
		this.btnLeave.transform.localPosition = this.buttonSlot;
		UILabel componentInChildren = this.btnRespawn.GetComponentInChildren<UILabel>(true);
		GameObject gameObject2 = NGUITools.AddChild(gameObject);
		gameObject2.name = "LabelStatus";
		this.labelStatus = gameObject2.AddComponent<UILabel>();
		if (componentInChildren != null)
		{
			this.labelStatus.ambigiousFont = componentInChildren.ambigiousFont;
			this.labelStatus.fontSize = componentInChildren.fontSize + 2;
			this.labelStatus.effectStyle = componentInChildren.effectStyle;
			this.labelStatus.effectColor = componentInChildren.effectColor;
		}
		this.labelStatus.color = this.labelCountDown.color;
		this.labelStatus.alignment = NGUIText.Alignment.Center;
		this.labelStatus.pivot = UIWidget.Pivot.Bottom;
		this.labelStatus.overflowMethod = UILabel.Overflow.ResizeFreely;
		this.labelStatus.maxLineCount = 0;
		this.labelStatus.depth = this.labelCountDown.depth;
		Vector3 localPosition = this.labelCountDown.transform.localPosition;
		this.labelStatus.transform.localPosition = new Vector3(this.buttonSlot.x, localPosition.y + (float)this.labelCountDown.height * 0.5f + 6f, 0f);
		NGUITools.SetActive(this.btnSpectate.gameObject, false);
		NGUITools.SetActive(this.btnLeave.gameObject, false);
		NGUITools.SetActive(gameObject2, false);
	}

	// Token: 0x060032A5 RID: 12965 RVA: 0x00164E38 File Offset: 0x00163038
	public static UIButton CloneButton(GameObject parent, GameObject template, string name, string text, UIEventListener.VoidDelegate onClick)
	{
		GameObject gameObject = parent.AddChild(template);
		gameObject.name = name;
		NGUITools.SetActive(gameObject, true);
		UIButton component = gameObject.GetComponent<UIButton>();
		if (component != null)
		{
			component.isEnabled = true;
		}
		UILabel componentInChildren = gameObject.GetComponentInChildren<UILabel>(true);
		if (componentInChildren != null)
		{
			UIWidget uiwidget = (component != null && component.tweenTarget != null) ? component.tweenTarget.GetComponent<UIWidget>() : null;
			if (uiwidget != null)
			{
				componentInChildren.overflowMethod = UILabel.Overflow.ShrinkContent;
				componentInChildren.width = Mathf.Max(20, uiwidget.width - 16);
				componentInChildren.height = Mathf.Max(10, uiwidget.height - 6);
			}
			componentInChildren.text = text;
		}
		UIEventListener uieventListener = UIEventListener.Get(gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, onClick);
		return component;
	}

	// Token: 0x060032A6 RID: 12966 RVA: 0x00164F08 File Offset: 0x00163108
	private void Init(UIRespawnTimer.Mode newMode, float countdownSeconds)
	{
		this.mode = newMode;
		base.CancelInvoke();
		foreach (UITweener uitweener in this.Tweens)
		{
			uitweener.tweenFactor = 0f;
			uitweener.PlayForward();
		}
		bool flag = this.mode == UIRespawnTimer.Mode.Challenge;
		bool flag2 = this.mode == UIRespawnTimer.Mode.Wiped;
		NGUITools.SetActive(this.btnRespawn.gameObject, !flag && !flag2);
		this.btnRespawn.isEnabled = false;
		if (this.btnSpectate != null && this.btnLeave != null && this.labelStatus != null)
		{
			NGUITools.SetActive(this.btnSpectate.gameObject, flag);
			NGUITools.SetActive(this.btnLeave.gameObject, flag || flag2);
			NGUITools.SetActive(this.labelStatus.gameObject, flag || flag2);
			this.btnSpectate.transform.localPosition = this.buttonSlot;
			this.btnLeave.transform.localPosition = (flag ? (this.buttonSlot - new Vector3(0f, this.buttonStep, 0f)) : this.buttonSlot);
			this.btnSpectate.isEnabled = true;
			this.btnLeave.isEnabled = true;
			this.labelStatus.text = (flag ? "Your allies are still fighting\nSpectating in" : (flag2 ? "Party wipe!\nEveryone revives in" : ""));
		}
		Player me = Entities.Instance.me;
		this.startTime = GameTime.realtimeSinceServerStartup;
		if (flag)
		{
			this.countdownTotal = 5f;
		}
		else if (flag2)
		{
			this.countdownTotal = Mathf.Max(0f, countdownSeconds);
		}
		else
		{
			this.countdownTotal = ((me != null) ? me.respawnTime : 1f);
		}
		base.InvokeRepeating("OnTimerUpdate", 0f, 0.25f);
	}

	// Token: 0x060032A7 RID: 12967 RVA: 0x001650E7 File Offset: 0x001632E7
	private void OnRespawnClick(GameObject go)
	{
		Game.Instance.SendRespawnRequest();
	}

	// Token: 0x060032A8 RID: 12968 RVA: 0x001650F3 File Offset: 0x001632F3
	private void OnSpectateClick(GameObject go)
	{
		base.CancelInvoke();
		SpectateController spectate = Game.Instance.spectate;
		if (spectate == null)
		{
			return;
		}
		spectate.Enter();
	}

	// Token: 0x060032A9 RID: 12969 RVA: 0x0016510F File Offset: 0x0016330F
	private void OnLeaveClick(GameObject go)
	{
		UIRespawnTimer.PromptLeaveFight();
	}

	// Token: 0x060032AA RID: 12970 RVA: 0x00165116 File Offset: 0x00163316
	private void OnSelfRespawn()
	{
		this.Visible = false;
	}

	// Token: 0x060032AB RID: 12971 RVA: 0x00165120 File Offset: 0x00163320
	private void OnTimerUpdate()
	{
		Player me = Entities.Instance.me;
		if (this.mode == UIRespawnTimer.Mode.Normal && me != null)
		{
			this.countdownTotal = me.respawnTime;
		}
		this.remainingTime = this.countdownTotal - (GameTime.realtimeSinceServerStartup - this.startTime);
		if (this.remainingTime <= 0f)
		{
			base.CancelInvoke();
			this.labelCountDown.text = "0";
			UIRespawnTimer.Mode mode = this.mode;
			if (mode != UIRespawnTimer.Mode.Challenge)
			{
				if (mode != UIRespawnTimer.Mode.Wiped)
				{
					this.btnRespawn.isEnabled = true;
					return;
				}
			}
			else
			{
				SpectateController spectate = Game.Instance.spectate;
				if (spectate == null)
				{
					return;
				}
				spectate.Enter();
				return;
			}
		}
		else
		{
			this.labelCountDown.text = Mathf.CeilToInt(this.remainingTime).ToString();
		}
	}

	// Token: 0x060032AC RID: 12972 RVA: 0x001651DC File Offset: 0x001633DC
	private void OnDestroy()
	{
		base.CancelInvoke();
		UIRespawnTimer.instance = null;
	}

	// Token: 0x04003091 RID: 12433
	private const float Spectate_Countdown = 5f;

	// Token: 0x04003092 RID: 12434
	private const float Button_Gap = 8f;

	// Token: 0x04003093 RID: 12435
	private const float Status_Gap = 6f;

	// Token: 0x04003094 RID: 12436
	public UIButton btnRespawn;

	// Token: 0x04003095 RID: 12437
	public UILabel labelCountDown;

	// Token: 0x04003096 RID: 12438
	public UITweener[] Tweens = new UITweener[3];

	// Token: 0x04003097 RID: 12439
	private UIButton btnSpectate;

	// Token: 0x04003098 RID: 12440
	private UIButton btnLeave;

	// Token: 0x04003099 RID: 12441
	private UILabel labelStatus;

	// Token: 0x0400309A RID: 12442
	private Vector3 buttonSlot;

	// Token: 0x0400309B RID: 12443
	private float buttonStep;

	// Token: 0x0400309C RID: 12444
	private UIRespawnTimer.Mode mode;

	// Token: 0x0400309D RID: 12445
	private float startTime;

	// Token: 0x0400309E RID: 12446
	private float countdownTotal;

	// Token: 0x0400309F RID: 12447
	private float remainingTime;

	// Token: 0x040030A0 RID: 12448
	private static UIRespawnTimer instance;

	// Token: 0x040030A1 RID: 12449
	private bool visible = true;

	// Token: 0x02000DC0 RID: 3520
	public enum Mode
	{
		// Token: 0x040051F5 RID: 20981
		Normal,
		// Token: 0x040051F6 RID: 20982
		Challenge,
		// Token: 0x040051F7 RID: 20983
		Wiped
	}
}
