using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

// Token: 0x0200021F RID: 543
public abstract class UITweener : MonoBehaviour
{
	// Token: 0x17000134 RID: 308
	// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x00048E60 File Offset: 0x00047060
	public float amountPerDelta
	{
		get
		{
			if (this.duration == 0f)
			{
				return 1000f;
			}
			if (this.mDuration != this.duration)
			{
				this.mDuration = this.duration;
				this.mAmountPerDelta = Mathf.Abs(1f / this.duration) * Mathf.Sign(this.mAmountPerDelta);
			}
			return this.mAmountPerDelta;
		}
	}

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x00048EC3 File Offset: 0x000470C3
	// (set) Token: 0x06000CAA RID: 3242 RVA: 0x00048ECB File Offset: 0x000470CB
	public float tweenFactor
	{
		get
		{
			return this.mFactor;
		}
		set
		{
			this.mFactor = Mathf.Clamp01(value);
		}
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00048ED9 File Offset: 0x000470D9
	public Direction direction
	{
		get
		{
			if (this.amountPerDelta >= 0f)
			{
				return Direction.Forward;
			}
			return Direction.Reverse;
		}
	}

	// Token: 0x06000CAC RID: 3244 RVA: 0x00048EEB File Offset: 0x000470EB
	private void Reset()
	{
		if (!this.mStarted)
		{
			this.SetStartToCurrentValue();
			this.SetEndToCurrentValue();
		}
	}

	// Token: 0x06000CAD RID: 3245 RVA: 0x00048F01 File Offset: 0x00047101
	protected virtual void Start()
	{
		this.DoUpdate();
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x00048F09 File Offset: 0x00047109
	protected void Update()
	{
		if (!this.useFixedUpdate)
		{
			this.DoUpdate();
		}
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x00048F19 File Offset: 0x00047119
	protected void FixedUpdate()
	{
		if (this.useFixedUpdate)
		{
			this.DoUpdate();
		}
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x00048F2C File Offset: 0x0004712C
	protected void DoUpdate()
	{
		float num = (this.ignoreTimeScale && !this.useFixedUpdate) ? Time.unscaledDeltaTime : Time.deltaTime;
		float num2 = (this.ignoreTimeScale && !this.useFixedUpdate) ? Time.unscaledTime : Time.time;
		if (!this.mStarted)
		{
			num = 0f;
			this.mStarted = true;
			this.mStartTime = num2 + this.delay;
		}
		if (num2 < this.mStartTime)
		{
			return;
		}
		this.mFactor += ((this.duration == 0f) ? 1f : (this.amountPerDelta * num * this.timeScale));
		if (this.style == UITweener.Style.Loop)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor -= Mathf.Floor(this.mFactor);
			}
		}
		else if (this.style == UITweener.Style.PingPong)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor = 1f - (this.mFactor - Mathf.Floor(this.mFactor));
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
			else if (this.mFactor < 0f)
			{
				this.mFactor = -this.mFactor;
				this.mFactor -= Mathf.Floor(this.mFactor);
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
		}
		if (this.style == UITweener.Style.Once && (this.duration == 0f || this.mFactor > 1f || this.mFactor < 0f))
		{
			this.mFactor = Mathf.Clamp01(this.mFactor);
			this.Sample(this.mFactor, true);
			base.enabled = false;
			if (UITweener.current != this)
			{
				UITweener uitweener = UITweener.current;
				UITweener.current = this;
				if (this.onFinished != null)
				{
					this.mTemp = this.onFinished;
					this.onFinished = new List<EventDelegate>();
					EventDelegate.Execute(this.mTemp);
					for (int i = 0; i < this.mTemp.Count; i++)
					{
						EventDelegate eventDelegate = this.mTemp[i];
						if (eventDelegate != null && !eventDelegate.oneShot)
						{
							EventDelegate.Add(this.onFinished, eventDelegate, eventDelegate.oneShot);
						}
					}
					this.mTemp = null;
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
				{
					this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
				}
				UITweener.current = uitweener;
				return;
			}
		}
		else
		{
			this.Sample(this.mFactor, false);
		}
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x000491B6 File Offset: 0x000473B6
	public void SetOnFinished(EventDelegate.Callback del)
	{
		EventDelegate.Set(this.onFinished, del);
	}

	// Token: 0x06000CB2 RID: 3250 RVA: 0x000491C5 File Offset: 0x000473C5
	public void SetOnFinished(EventDelegate del)
	{
		EventDelegate.Set(this.onFinished, del);
	}

	// Token: 0x06000CB3 RID: 3251 RVA: 0x000491D3 File Offset: 0x000473D3
	public void AddOnFinished(EventDelegate.Callback del)
	{
		EventDelegate.Add(this.onFinished, del);
	}

	// Token: 0x06000CB4 RID: 3252 RVA: 0x000491E2 File Offset: 0x000473E2
	public void AddOnFinished(EventDelegate del)
	{
		EventDelegate.Add(this.onFinished, del);
	}

	// Token: 0x06000CB5 RID: 3253 RVA: 0x000491F0 File Offset: 0x000473F0
	public void RemoveOnFinished(EventDelegate del)
	{
		if (this.onFinished != null)
		{
			this.onFinished.Remove(del);
		}
		if (this.mTemp != null)
		{
			this.mTemp.Remove(del);
		}
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x0004921C File Offset: 0x0004741C
	private void OnDisable()
	{
		this.mStarted = false;
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x00049225 File Offset: 0x00047425
	public void Finish()
	{
		if (base.enabled)
		{
			this.Sample((this.mAmountPerDelta > 0f) ? 1f : 0f, true);
			base.enabled = false;
		}
	}

	// Token: 0x06000CB8 RID: 3256 RVA: 0x00049258 File Offset: 0x00047458
	public void Sample(float factor, bool isFinished)
	{
		float num = Mathf.Clamp01(factor);
		if (this.method == UITweener.Method.EaseIn)
		{
			num = 1f - Mathf.Sin(1.5707964f * (1f - num));
			if (this.steeperCurves)
			{
				num *= num;
			}
		}
		else if (this.method == UITweener.Method.EaseOut)
		{
			num = Mathf.Sin(1.5707964f * num);
			if (this.steeperCurves)
			{
				num = 1f - num;
				num = 1f - num * num;
			}
		}
		else if (this.method == UITweener.Method.EaseInOut)
		{
			num -= Mathf.Sin(num * 6.2831855f) / 6.2831855f;
			if (this.steeperCurves)
			{
				num = num * 2f - 1f;
				float num2 = Mathf.Sign(num);
				num = 1f - Mathf.Abs(num);
				num = 1f - num * num;
				num = num2 * num * 0.5f + 0.5f;
			}
		}
		else if (this.method == UITweener.Method.BounceIn)
		{
			num = this.BounceLogic(num);
		}
		else if (this.method == UITweener.Method.BounceOut)
		{
			num = 1f - this.BounceLogic(1f - num);
		}
		this.OnUpdate((this.animationCurve != null) ? this.animationCurve.Evaluate(num) : num, isFinished);
	}

	// Token: 0x06000CB9 RID: 3257 RVA: 0x0004938C File Offset: 0x0004758C
	private float BounceLogic(float val)
	{
		if (val < 0.363636f)
		{
			val = 7.5685f * val * val;
		}
		else if (val < 0.727272f)
		{
			val = 7.5625f * (val -= 0.545454f) * val + 0.75f;
		}
		else if (val < 0.90909f)
		{
			val = 7.5625f * (val -= 0.818181f) * val + 0.9375f;
		}
		else
		{
			val = 7.5625f * (val -= 0.9545454f) * val + 0.984375f;
		}
		return val;
	}

	// Token: 0x06000CBA RID: 3258 RVA: 0x00049411 File Offset: 0x00047611
	[Obsolete("Use PlayForward() instead")]
	public void Play()
	{
		this.Play(true);
	}

	// Token: 0x06000CBB RID: 3259 RVA: 0x0004941A File Offset: 0x0004761A
	public void PlayForward()
	{
		this.Play(true);
	}

	// Token: 0x06000CBC RID: 3260 RVA: 0x00049423 File Offset: 0x00047623
	public void PlayReverse()
	{
		this.Play(false);
	}

	// Token: 0x06000CBD RID: 3261 RVA: 0x0004942C File Offset: 0x0004762C
	public virtual void Play(bool forward)
	{
		this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		if (!forward)
		{
			this.mAmountPerDelta = -this.mAmountPerDelta;
		}
		if (!base.enabled)
		{
			base.enabled = true;
			this.mStarted = false;
		}
		this.DoUpdate();
	}

	// Token: 0x06000CBE RID: 3262 RVA: 0x0004946B File Offset: 0x0004766B
	public void ResetToBeginning()
	{
		this.mStarted = false;
		this.mFactor = ((this.amountPerDelta < 0f) ? 1f : 0f);
		this.Sample(this.mFactor, false);
	}

	// Token: 0x06000CBF RID: 3263 RVA: 0x000494A0 File Offset: 0x000476A0
	public void Toggle()
	{
		if (this.mFactor > 0f)
		{
			this.mAmountPerDelta = -this.amountPerDelta;
		}
		else
		{
			this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		}
		base.enabled = true;
	}

	// Token: 0x06000CC0 RID: 3264
	protected abstract void OnUpdate(float factor, bool isFinished);

	// Token: 0x06000CC1 RID: 3265 RVA: 0x000494D8 File Offset: 0x000476D8
	public static T Begin<T>(GameObject go, float duration, float delay = 0f) where T : UITweener
	{
		T t = go.GetComponent<T>();
		if (t != null && t.tweenGroup != 0)
		{
			t = default(T);
			T[] components = go.GetComponents<T>();
			int i = 0;
			int num = components.Length;
			while (i < num)
			{
				t = components[i];
				if (t != null && t.tweenGroup == 0)
				{
					break;
				}
				t = default(T);
				i++;
			}
		}
		if (t == null)
		{
			t = go.AddComponent<T>();
			if (t == null)
			{
				string str = "Unable to add ";
				Type typeFromHandle = typeof(T);
				Debug.LogError(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + " to " + NGUITools.GetHierarchy(go), go);
				return default(T);
			}
		}
		t.mStarted = false;
		t.mFactor = 0f;
		t.duration = duration;
		t.mDuration = duration;
		t.delay = delay;
		t.mAmountPerDelta = ((duration > 0f) ? Mathf.Abs(1f / duration) : 1000f);
		t.style = UITweener.Style.Once;
		t.animationCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f, 0f, 1f),
			new Keyframe(1f, 1f, 1f, 0f)
		});
		t.eventReceiver = null;
		t.callWhenFinished = null;
		t.onFinished.Clear();
		if (t.mTemp != null)
		{
			t.mTemp.Clear();
		}
		t.enabled = true;
		return t;
	}

	// Token: 0x06000CC2 RID: 3266 RVA: 0x000496CA File Offset: 0x000478CA
	public virtual void SetStartToCurrentValue()
	{
	}

	// Token: 0x06000CC3 RID: 3267 RVA: 0x000496CC File Offset: 0x000478CC
	public virtual void SetEndToCurrentValue()
	{
	}

	// Token: 0x040009B2 RID: 2482
	public static UITweener current;

	// Token: 0x040009B3 RID: 2483
	[HideInInspector]
	public UITweener.Method method;

	// Token: 0x040009B4 RID: 2484
	[HideInInspector]
	public UITweener.Style style;

	// Token: 0x040009B5 RID: 2485
	[HideInInspector]
	public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 1f),
		new Keyframe(1f, 1f, 1f, 0f)
	});

	// Token: 0x040009B6 RID: 2486
	[HideInInspector]
	public bool ignoreTimeScale = true;

	// Token: 0x040009B7 RID: 2487
	[HideInInspector]
	public float delay;

	// Token: 0x040009B8 RID: 2488
	[HideInInspector]
	public float duration = 1f;

	// Token: 0x040009B9 RID: 2489
	[HideInInspector]
	public bool steeperCurves;

	// Token: 0x040009BA RID: 2490
	[HideInInspector]
	public int tweenGroup;

	// Token: 0x040009BB RID: 2491
	[Tooltip("By default, Update() will be used for tweening. Setting this to 'true' will make the tween happen in FixedUpdate() insted.")]
	public bool useFixedUpdate;

	// Token: 0x040009BC RID: 2492
	[HideInInspector]
	public List<EventDelegate> onFinished = new List<EventDelegate>();

	// Token: 0x040009BD RID: 2493
	[HideInInspector]
	public GameObject eventReceiver;

	// Token: 0x040009BE RID: 2494
	[HideInInspector]
	public string callWhenFinished;

	// Token: 0x040009BF RID: 2495
	[NonSerialized]
	public float timeScale = 1f;

	// Token: 0x040009C0 RID: 2496
	private bool mStarted;

	// Token: 0x040009C1 RID: 2497
	private float mStartTime;

	// Token: 0x040009C2 RID: 2498
	private float mDuration;

	// Token: 0x040009C3 RID: 2499
	private float mAmountPerDelta = 1000f;

	// Token: 0x040009C4 RID: 2500
	private float mFactor;

	// Token: 0x040009C5 RID: 2501
	private List<EventDelegate> mTemp;

	// Token: 0x0200097B RID: 2427
	[DoNotObfuscateNGUI]
	public enum Method
	{
		// Token: 0x04003D75 RID: 15733
		Linear,
		// Token: 0x04003D76 RID: 15734
		EaseIn,
		// Token: 0x04003D77 RID: 15735
		EaseOut,
		// Token: 0x04003D78 RID: 15736
		EaseInOut,
		// Token: 0x04003D79 RID: 15737
		BounceIn,
		// Token: 0x04003D7A RID: 15738
		BounceOut
	}

	// Token: 0x0200097C RID: 2428
	[DoNotObfuscateNGUI]
	public enum Style
	{
		// Token: 0x04003D7C RID: 15740
		Once,
		// Token: 0x04003D7D RID: 15741
		Loop,
		// Token: 0x04003D7E RID: 15742
		PingPong
	}
}
