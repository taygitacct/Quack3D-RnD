using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

// Token: 0x020001F0 RID: 496
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Toggle")]
public class UIToggle : UIWidgetContainer
{
	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06000991 RID: 2449 RVA: 0x00031E94 File Offset: 0x00030094
	// (set) Token: 0x06000992 RID: 2450 RVA: 0x00031EAB File Offset: 0x000300AB
	public bool value
	{
		get
		{
			if (!this.mStarted)
			{
				return this.startsActive;
			}
			return this.mIsActive;
		}
		set
		{
			if (!this.mStarted)
			{
				this.startsActive = value;
				return;
			}
			if (this.group == 0 || value || this.optionCanBeNone || !this.mStarted)
			{
				this.Set(value, true);
			}
		}
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x06000993 RID: 2451 RVA: 0x00031EE4 File Offset: 0x000300E4
	public bool isColliderEnabled
	{
		get
		{
			Collider component = base.GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000994 RID: 2452 RVA: 0x00031F20 File Offset: 0x00030120
	// (set) Token: 0x06000995 RID: 2453 RVA: 0x00031F28 File Offset: 0x00030128
	[Obsolete("Use 'value' instead")]
	public bool isChecked
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x00031F34 File Offset: 0x00030134
	public static UIToggle GetActiveToggle(int group)
	{
		for (int i = 0; i < UIToggle.list.size; i++)
		{
			UIToggle uitoggle = UIToggle.list.buffer[i];
			if (uitoggle != null && uitoggle.group == group && uitoggle.mIsActive)
			{
				return uitoggle;
			}
		}
		return null;
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x00031F80 File Offset: 0x00030180
	private void OnEnable()
	{
		UIToggle.list.Add(this);
	}

	// Token: 0x06000998 RID: 2456 RVA: 0x00031F8D File Offset: 0x0003018D
	private void OnDisable()
	{
		UIToggle.list.Remove(this);
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x00031F9C File Offset: 0x0003019C
	public void Start()
	{
		if (this.mStarted)
		{
			return;
		}
		if (this.startsChecked)
		{
			this.startsChecked = false;
			this.startsActive = true;
		}
		if (!Application.isPlaying)
		{
			if (this.checkSprite != null && this.activeSprite == null)
			{
				this.activeSprite = this.checkSprite;
				this.checkSprite = null;
			}
			if (this.checkAnimation != null && this.activeAnimation == null)
			{
				this.activeAnimation = this.checkAnimation;
				this.checkAnimation = null;
			}
			if (Application.isPlaying && this.activeSprite != null)
			{
				this.activeSprite.alpha = (this.invertSpriteState ? (this.startsActive ? 0f : 1f) : (this.startsActive ? 1f : 0f));
			}
			if (EventDelegate.IsValid(this.onChange))
			{
				this.eventReceiver = null;
				this.functionName = null;
				return;
			}
		}
		else
		{
			this.mIsActive = !this.startsActive;
			this.mStarted = true;
			bool flag = this.instantTween;
			this.instantTween = true;
			this.Set(this.startsActive, true);
			this.instantTween = flag;
		}
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x000320D6 File Offset: 0x000302D6
	private void OnClick()
	{
		if (base.enabled && this.isColliderEnabled && UICamera.currentTouchID != -2)
		{
			this.value = !this.value;
		}
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x00032100 File Offset: 0x00030300
	public void Set(bool state, bool notify = true)
	{
		if (this.validator != null && !this.validator(state))
		{
			return;
		}
		if (!this.mStarted)
		{
			this.mIsActive = state;
			this.startsActive = state;
			if (this.activeSprite != null)
			{
				this.activeSprite.alpha = (this.invertSpriteState ? (state ? 0f : 1f) : (state ? 1f : 0f));
				return;
			}
		}
		else if (this.mIsActive != state)
		{
			if (this.group != 0 && state)
			{
				int i = 0;
				int size = UIToggle.list.size;
				while (i < size)
				{
					UIToggle uitoggle = UIToggle.list.buffer[i];
					if (uitoggle != this && uitoggle.group == this.group)
					{
						uitoggle.Set(false, true);
					}
					if (UIToggle.list.size != size)
					{
						size = UIToggle.list.size;
						i = 0;
					}
					else
					{
						i++;
					}
				}
			}
			this.mIsActive = state;
			if (this.activeSprite != null)
			{
				if (this.instantTween || !NGUITools.GetActive(this))
				{
					this.activeSprite.alpha = (this.invertSpriteState ? (this.mIsActive ? 0f : 1f) : (this.mIsActive ? 1f : 0f));
				}
				else
				{
					TweenAlpha.Begin(this.activeSprite.gameObject, 0.15f, this.invertSpriteState ? (this.mIsActive ? 0f : 1f) : (this.mIsActive ? 1f : 0f), 0f);
				}
			}
			if (notify && UIToggle.current == null)
			{
				UIToggle uitoggle2 = UIToggle.current;
				UIToggle.current = this;
				if (EventDelegate.IsValid(this.onChange))
				{
					EventDelegate.Execute(this.onChange);
				}
				else if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName))
				{
					this.eventReceiver.SendMessage(this.functionName, this.mIsActive, SendMessageOptions.DontRequireReceiver);
				}
				UIToggle.current = uitoggle2;
			}
			if (this.animator != null)
			{
				ActiveAnimation activeAnimation = ActiveAnimation.Play(this.animator, null, state ? Direction.Forward : Direction.Reverse, EnableCondition.IgnoreDisabledState, DisableCondition.DoNotDisable);
				if (activeAnimation != null && (this.instantTween || !NGUITools.GetActive(this)))
				{
					activeAnimation.Finish();
					return;
				}
			}
			else if (this.activeAnimation != null)
			{
				ActiveAnimation activeAnimation2 = ActiveAnimation.Play(this.activeAnimation, null, state ? Direction.Forward : Direction.Reverse, EnableCondition.IgnoreDisabledState, DisableCondition.DoNotDisable);
				if (activeAnimation2 != null && (this.instantTween || !NGUITools.GetActive(this)))
				{
					activeAnimation2.Finish();
					return;
				}
			}
			else if (this.tween != null)
			{
				bool active = NGUITools.GetActive(this);
				if (this.tween.tweenGroup != 0)
				{
					UITweener[] componentsInChildren = this.tween.GetComponentsInChildren<UITweener>(true);
					int j = 0;
					int num = componentsInChildren.Length;
					while (j < num)
					{
						UITweener uitweener = componentsInChildren[j];
						if (uitweener.tweenGroup == this.tween.tweenGroup)
						{
							uitweener.Play(state);
							if (this.instantTween || !active)
							{
								uitweener.tweenFactor = (state ? 1f : 0f);
							}
						}
						j++;
					}
					return;
				}
				this.tween.Play(state);
				if (this.instantTween || !active)
				{
					this.tween.tweenFactor = (state ? 1f : 0f);
				}
			}
		}
	}

	// Token: 0x0400081D RID: 2077
	public static BetterList<UIToggle> list = new BetterList<UIToggle>();

	// Token: 0x0400081E RID: 2078
	public static UIToggle current;

	// Token: 0x0400081F RID: 2079
	public int group;

	// Token: 0x04000820 RID: 2080
	public UIWidget activeSprite;

	// Token: 0x04000821 RID: 2081
	public bool invertSpriteState;

	// Token: 0x04000822 RID: 2082
	public Animation activeAnimation;

	// Token: 0x04000823 RID: 2083
	public Animator animator;

	// Token: 0x04000824 RID: 2084
	public UITweener tween;

	// Token: 0x04000825 RID: 2085
	public bool startsActive;

	// Token: 0x04000826 RID: 2086
	public bool instantTween;

	// Token: 0x04000827 RID: 2087
	public bool optionCanBeNone;

	// Token: 0x04000828 RID: 2088
	public List<EventDelegate> onChange = new List<EventDelegate>();

	// Token: 0x04000829 RID: 2089
	public UIToggle.Validate validator;

	// Token: 0x0400082A RID: 2090
	[HideInInspector]
	[SerializeField]
	private UISprite checkSprite;

	// Token: 0x0400082B RID: 2091
	[HideInInspector]
	[SerializeField]
	private Animation checkAnimation;

	// Token: 0x0400082C RID: 2092
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x0400082D RID: 2093
	[HideInInspector]
	[SerializeField]
	private string functionName = "OnActivate";

	// Token: 0x0400082E RID: 2094
	[HideInInspector]
	[SerializeField]
	private bool startsChecked;

	// Token: 0x0400082F RID: 2095
	private bool mIsActive = true;

	// Token: 0x04000830 RID: 2096
	private bool mStarted;

	// Token: 0x02000952 RID: 2386
	// (Invoke) Token: 0x06003EE2 RID: 16098
	public delegate bool Validate(bool choice);
}
