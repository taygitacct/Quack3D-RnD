using System;
using UnityEngine;

// Token: 0x02000211 RID: 529
[AddComponentMenu("NGUI/Tween/Spring Position")]
public class SpringPosition : MonoBehaviour
{
	// Token: 0x06000C18 RID: 3096 RVA: 0x00047252 File Offset: 0x00045452
	private void Start()
	{
		this.mTrans = base.transform;
		if (this.updateScrollView)
		{
			this.mSv = NGUITools.FindInParents<UIScrollView>(base.gameObject);
		}
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x0004727C File Offset: 0x0004547C
	private void Update()
	{
		float deltaTime = this.ignoreTimeScale ? RealTime.deltaTime : Time.deltaTime;
		if (this.worldSpace)
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.position).sqrMagnitude * 0.001f;
			}
			this.mTrans.position = NGUIMath.SpringLerp(this.mTrans.position, this.target, this.strength, deltaTime);
			if (this.mThreshold >= (this.target - this.mTrans.position).sqrMagnitude)
			{
				this.mTrans.position = this.target;
				this.NotifyListeners();
				base.enabled = false;
			}
		}
		else
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.localPosition).sqrMagnitude * 1E-05f;
			}
			this.mTrans.localPosition = NGUIMath.SpringLerp(this.mTrans.localPosition, this.target, this.strength, deltaTime);
			if (this.mThreshold >= (this.target - this.mTrans.localPosition).sqrMagnitude)
			{
				this.mTrans.localPosition = this.target;
				this.NotifyListeners();
				base.enabled = false;
			}
		}
		if (this.mSv != null)
		{
			this.mSv.UpdateScrollbars(true);
		}
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x00047414 File Offset: 0x00045614
	private void NotifyListeners()
	{
		SpringPosition.current = this;
		if (this.onFinished != null)
		{
			this.onFinished();
		}
		if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
		{
			this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
		}
		SpringPosition.current = null;
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x00047470 File Offset: 0x00045670
	public static SpringPosition Begin(GameObject go, Vector3 pos, float strength)
	{
		SpringPosition springPosition = go.GetComponent<SpringPosition>();
		if (springPosition == null)
		{
			springPosition = go.AddComponent<SpringPosition>();
		}
		springPosition.target = pos;
		springPosition.strength = strength;
		springPosition.onFinished = null;
		if (!springPosition.enabled)
		{
			springPosition.enabled = true;
		}
		return springPosition;
	}

	// Token: 0x04000964 RID: 2404
	public static SpringPosition current;

	// Token: 0x04000965 RID: 2405
	public Vector3 target = Vector3.zero;

	// Token: 0x04000966 RID: 2406
	public float strength = 10f;

	// Token: 0x04000967 RID: 2407
	public bool worldSpace;

	// Token: 0x04000968 RID: 2408
	public bool ignoreTimeScale;

	// Token: 0x04000969 RID: 2409
	public bool updateScrollView;

	// Token: 0x0400096A RID: 2410
	public SpringPosition.OnFinished onFinished;

	// Token: 0x0400096B RID: 2411
	[SerializeField]
	[HideInInspector]
	private GameObject eventReceiver;

	// Token: 0x0400096C RID: 2412
	[SerializeField]
	[HideInInspector]
	public string callWhenFinished;

	// Token: 0x0400096D RID: 2413
	private Transform mTrans;

	// Token: 0x0400096E RID: 2414
	private float mThreshold;

	// Token: 0x0400096F RID: 2415
	private UIScrollView mSv;

	// Token: 0x02000977 RID: 2423
	// (Invoke) Token: 0x06003F48 RID: 16200
	public delegate void OnFinished();
}
