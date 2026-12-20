using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

// Token: 0x020001E4 RID: 484
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Play Animation")]
public class UIPlayAnimation : MonoBehaviour
{
	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060008C4 RID: 2244 RVA: 0x0002C095 File Offset: 0x0002A295
	private bool dualState
	{
		get
		{
			return this.trigger == Trigger.OnPress || this.trigger == Trigger.OnHover;
		}
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x0002C0AC File Offset: 0x0002A2AC
	private void Awake()
	{
		UIButton component = base.GetComponent<UIButton>();
		if (component != null)
		{
			this.dragHighlight = component.dragHighlight;
		}
		if (this.eventReceiver != null && EventDelegate.IsValid(this.onFinished))
		{
			this.eventReceiver = null;
			this.callWhenFinished = null;
		}
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x0002C100 File Offset: 0x0002A300
	private void Start()
	{
		this.mStarted = true;
		if (this.target == null && this.animator == null)
		{
			this.animator = base.GetComponentInChildren<Animator>();
		}
		if (this.animator != null)
		{
			if (this.animator.enabled)
			{
				this.animator.enabled = false;
			}
			return;
		}
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<Animation>();
		}
		if (this.target != null && this.target.enabled)
		{
			this.target.enabled = false;
		}
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x0002C1A8 File Offset: 0x0002A3A8
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
		if (UICamera.currentTouch != null)
		{
			if (this.trigger == Trigger.OnPress || this.trigger == Trigger.OnPressTrue)
			{
				this.mActivated = (UICamera.currentTouch.pressed == base.gameObject);
			}
			if (this.trigger == Trigger.OnHover || this.trigger == Trigger.OnHoverTrue)
			{
				this.mActivated = (UICamera.currentTouch.current == base.gameObject);
			}
		}
		UIToggle component = base.GetComponent<UIToggle>();
		if (component != null)
		{
			EventDelegate.Add(component.onChange, new EventDelegate.Callback(this.OnToggle));
		}
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x0002C258 File Offset: 0x0002A458
	private void OnDisable()
	{
		UIToggle component = base.GetComponent<UIToggle>();
		if (component != null)
		{
			EventDelegate.Remove(component.onChange, new EventDelegate.Callback(this.OnToggle));
		}
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x0002C28D File Offset: 0x0002A48D
	private void OnHover(bool isOver)
	{
		if (!base.enabled)
		{
			return;
		}
		if (this.trigger == Trigger.OnHover || (this.trigger == Trigger.OnHoverTrue && isOver) || (this.trigger == Trigger.OnHoverFalse && !isOver))
		{
			this.Play(isOver, this.dualState);
		}
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x0002C2C8 File Offset: 0x0002A4C8
	private void OnPress(bool isPressed)
	{
		if (!base.enabled)
		{
			return;
		}
		if (UICamera.currentTouchID == -2 || UICamera.currentTouchID == -3)
		{
			return;
		}
		if (this.trigger == Trigger.OnPress || (this.trigger == Trigger.OnPressTrue && isPressed) || (this.trigger == Trigger.OnPressFalse && !isPressed))
		{
			this.Play(isPressed, this.dualState);
		}
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x0002C320 File Offset: 0x0002A520
	private void OnClick()
	{
		if (UICamera.currentTouchID == -2 || UICamera.currentTouchID == -3)
		{
			return;
		}
		if (base.enabled && this.trigger == Trigger.OnClick)
		{
			this.Play(true, false);
		}
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x0002C34D File Offset: 0x0002A54D
	private void OnDoubleClick()
	{
		if (UICamera.currentTouchID == -2 || UICamera.currentTouchID == -3)
		{
			return;
		}
		if (base.enabled && this.trigger == Trigger.OnDoubleClick)
		{
			this.Play(true, false);
		}
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x0002C37C File Offset: 0x0002A57C
	private void OnSelect(bool isSelected)
	{
		if (!base.enabled)
		{
			return;
		}
		if (this.trigger == Trigger.OnSelect || (this.trigger == Trigger.OnSelectTrue && isSelected) || (this.trigger == Trigger.OnSelectFalse && !isSelected))
		{
			this.Play(isSelected, this.dualState);
		}
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x0002C3BC File Offset: 0x0002A5BC
	private void OnToggle()
	{
		if (!base.enabled || UIToggle.current == null)
		{
			return;
		}
		if (this.trigger == Trigger.OnActivate || (this.trigger == Trigger.OnActivateTrue && UIToggle.current.value) || (this.trigger == Trigger.OnActivateFalse && !UIToggle.current.value))
		{
			this.Play(UIToggle.current.value, this.dualState);
		}
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0002C42C File Offset: 0x0002A62C
	private void OnDragOver()
	{
		if (base.enabled && this.dualState)
		{
			if (UICamera.currentTouch.dragged == base.gameObject)
			{
				this.Play(true, true);
				return;
			}
			if (this.dragHighlight && this.trigger == Trigger.OnPress)
			{
				this.Play(true, true);
			}
		}
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x0002C482 File Offset: 0x0002A682
	private void OnDragOut()
	{
		if (base.enabled && this.dualState && UICamera.hoveredObject != base.gameObject)
		{
			this.Play(false, true);
		}
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0002C4AE File Offset: 0x0002A6AE
	private void OnDrop(GameObject go)
	{
		if (base.enabled && this.trigger == Trigger.OnPress && UICamera.currentTouch.dragged != base.gameObject)
		{
			this.Play(false, true);
		}
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x0002C4E0 File Offset: 0x0002A6E0
	public void Play(bool forward)
	{
		this.Play(forward, true);
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x0002C4EC File Offset: 0x0002A6EC
	public void Play(bool forward, bool onlyIfDifferent)
	{
		if (this.target || this.animator)
		{
			if (onlyIfDifferent)
			{
				if (this.mActivated == forward)
				{
					return;
				}
				this.mActivated = forward;
			}
			if (this.clearSelection && UICamera.selectedObject == base.gameObject)
			{
				UICamera.selectedObject = null;
			}
			int num = (int)(-(int)this.playDirection);
			Direction direction = forward ? this.playDirection : ((Direction)num);
			ActiveAnimation activeAnimation = this.target ? ActiveAnimation.Play(this.target, this.clipName, direction, this.ifDisabledOnPlay, this.disableWhenFinished) : ActiveAnimation.Play(this.animator, this.clipName, direction, this.ifDisabledOnPlay, this.disableWhenFinished);
			if (activeAnimation != null)
			{
				if (this.resetOnPlay)
				{
					activeAnimation.Reset();
				}
				for (int i = 0; i < this.onFinished.Count; i++)
				{
					EventDelegate.Add(activeAnimation.onFinished, new EventDelegate.Callback(this.OnFinished), true);
				}
			}
		}
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x0002C5F1 File Offset: 0x0002A7F1
	public void PlayForward()
	{
		this.Play(true);
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x0002C5FA File Offset: 0x0002A7FA
	public void PlayReverse()
	{
		this.Play(false);
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x0002C604 File Offset: 0x0002A804
	private void OnFinished()
	{
		if (UIPlayAnimation.current == null)
		{
			UIPlayAnimation.current = this;
			EventDelegate.Execute(this.onFinished);
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
			{
				this.eventReceiver.SendMessage(this.callWhenFinished, SendMessageOptions.DontRequireReceiver);
			}
			this.eventReceiver = null;
			UIPlayAnimation.current = null;
		}
	}

	// Token: 0x04000773 RID: 1907
	public static UIPlayAnimation current;

	// Token: 0x04000774 RID: 1908
	public Animation target;

	// Token: 0x04000775 RID: 1909
	public Animator animator;

	// Token: 0x04000776 RID: 1910
	public string clipName;

	// Token: 0x04000777 RID: 1911
	public Trigger trigger;

	// Token: 0x04000778 RID: 1912
	public Direction playDirection = Direction.Forward;

	// Token: 0x04000779 RID: 1913
	public bool resetOnPlay;

	// Token: 0x0400077A RID: 1914
	public bool clearSelection;

	// Token: 0x0400077B RID: 1915
	public EnableCondition ifDisabledOnPlay;

	// Token: 0x0400077C RID: 1916
	public DisableCondition disableWhenFinished;

	// Token: 0x0400077D RID: 1917
	public List<EventDelegate> onFinished = new List<EventDelegate>();

	// Token: 0x0400077E RID: 1918
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x0400077F RID: 1919
	[HideInInspector]
	[SerializeField]
	private string callWhenFinished;

	// Token: 0x04000780 RID: 1920
	private bool mStarted;

	// Token: 0x04000781 RID: 1921
	private bool mActivated;

	// Token: 0x04000782 RID: 1922
	private bool dragHighlight;
}
