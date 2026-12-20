using System;
using UnityEngine;

// Token: 0x02000206 RID: 518
[RequireComponent(typeof(UIPanel))]
[AddComponentMenu("NGUI/Internal/Spring Panel")]
public class SpringPanel : MonoBehaviour
{
	// Token: 0x06000B2D RID: 2861 RVA: 0x0003FF11 File Offset: 0x0003E111
	private void Start()
	{
		this.mPanel = base.GetComponent<UIPanel>();
		this.mDrag = base.GetComponent<UIScrollView>();
		this.mTrans = base.transform;
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x0003FF37 File Offset: 0x0003E137
	private void Update()
	{
		this.AdvanceTowardsPosition();
	}

	// Token: 0x06000B2F RID: 2863 RVA: 0x0003FF40 File Offset: 0x0003E140
	protected virtual void AdvanceTowardsPosition()
	{
		this.mDelta += RealTime.deltaTime;
		bool flag = false;
		Vector3 localPosition = this.mTrans.localPosition;
		Vector3 vector = NGUIMath.SpringLerp(localPosition, this.target, this.strength, this.mDelta);
		if ((localPosition - this.target).sqrMagnitude < 0.01f)
		{
			vector = this.target;
			base.enabled = false;
			flag = true;
			this.mDelta = 0f;
		}
		else
		{
			vector.x = Mathf.Round(vector.x);
			vector.y = Mathf.Round(vector.y);
			vector.z = Mathf.Round(vector.z);
			if ((vector - localPosition).sqrMagnitude < 0.01f)
			{
				return;
			}
			this.mDelta = 0f;
		}
		this.mTrans.localPosition = vector;
		Vector3 vector2 = vector - localPosition;
		Vector2 clipOffset = this.mPanel.clipOffset;
		clipOffset.x -= vector2.x;
		clipOffset.y -= vector2.y;
		this.mPanel.clipOffset = clipOffset;
		if (this.mDrag != null)
		{
			this.mDrag.UpdateScrollbars(false);
		}
		if (flag && this.onFinished != null)
		{
			SpringPanel.current = this;
			this.onFinished();
			SpringPanel.current = null;
		}
	}

	// Token: 0x06000B30 RID: 2864 RVA: 0x000400A4 File Offset: 0x0003E2A4
	public static SpringPanel Begin(GameObject go, Vector3 pos, float strength)
	{
		SpringPanel springPanel = go.GetComponent<SpringPanel>();
		if (springPanel == null)
		{
			springPanel = go.AddComponent<SpringPanel>();
		}
		springPanel.target = pos;
		springPanel.strength = strength;
		springPanel.onFinished = null;
		springPanel.enabled = true;
		return springPanel;
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x000400E8 File Offset: 0x0003E2E8
	public static SpringPanel Stop(GameObject go)
	{
		SpringPanel component = go.GetComponent<SpringPanel>();
		if (component != null && component.enabled)
		{
			if (component.onFinished != null)
			{
				component.onFinished();
			}
			component.enabled = false;
		}
		return component;
	}

	// Token: 0x040008C6 RID: 2246
	public static SpringPanel current;

	// Token: 0x040008C7 RID: 2247
	public Vector3 target = Vector3.zero;

	// Token: 0x040008C8 RID: 2248
	public float strength = 10f;

	// Token: 0x040008C9 RID: 2249
	public SpringPanel.OnFinished onFinished;

	// Token: 0x040008CA RID: 2250
	[NonSerialized]
	private UIPanel mPanel;

	// Token: 0x040008CB RID: 2251
	[NonSerialized]
	private Transform mTrans;

	// Token: 0x040008CC RID: 2252
	[NonSerialized]
	private UIScrollView mDrag;

	// Token: 0x040008CD RID: 2253
	[NonSerialized]
	private float mDelta;

	// Token: 0x02000960 RID: 2400
	// (Invoke) Token: 0x06003F0B RID: 16139
	public delegate void OnFinished();
}
