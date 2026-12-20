using System;
using UnityEngine;

// Token: 0x020001DC RID: 476
[AddComponentMenu("NGUI/Interaction/Drag Scroll View")]
public class UIDragScrollView : MonoBehaviour
{
	// Token: 0x0600085D RID: 2141 RVA: 0x0002A1D8 File Offset: 0x000283D8
	private void OnEnable()
	{
		this.mTrans = base.transform;
		if (this.scrollView == null && this.draggablePanel != null)
		{
			this.scrollView = this.draggablePanel;
			this.draggablePanel = null;
		}
		if (this.mStarted && (this.mAutoFind || this.mScroll == null))
		{
			this.FindScrollView();
		}
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x0002A244 File Offset: 0x00028444
	private void Start()
	{
		this.mStarted = true;
		this.FindScrollView();
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x0002A254 File Offset: 0x00028454
	private void FindScrollView()
	{
		UIScrollView uiscrollView = NGUITools.FindInParents<UIScrollView>(this.mTrans);
		if (this.scrollView == null || (this.mAutoFind && uiscrollView != this.scrollView))
		{
			this.scrollView = uiscrollView;
			this.mAutoFind = true;
		}
		else if (this.scrollView == uiscrollView)
		{
			this.mAutoFind = true;
		}
		this.mScroll = this.scrollView;
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x0002A2C2 File Offset: 0x000284C2
	private void OnDisable()
	{
		if (this.mPressed && this.mScroll != null && this.mScroll.GetComponentInChildren<UIWrapContent>() == null)
		{
			this.mScroll.Press(false);
			this.mScroll = null;
		}
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x0002A300 File Offset: 0x00028500
	private void OnPress(bool pressed)
	{
		this.mPressed = pressed;
		if (this.mAutoFind && this.mScroll != this.scrollView)
		{
			this.mScroll = this.scrollView;
			this.mAutoFind = false;
		}
		if (this.scrollView && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			this.scrollView.Press(pressed);
			if (!pressed && this.mAutoFind)
			{
				this.scrollView = NGUITools.FindInParents<UIScrollView>(this.mTrans);
				this.mScroll = this.scrollView;
			}
		}
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x0002A398 File Offset: 0x00028598
	private void OnDrag(Vector2 delta)
	{
		if (this.scrollView && NGUITools.GetActive(this))
		{
			this.scrollView.Drag();
		}
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x0002A3BA File Offset: 0x000285BA
	private void OnScroll(float delta)
	{
		if (this.scrollView && NGUITools.GetActive(this))
		{
			this.scrollView.Scroll(delta);
		}
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x0002A3DD File Offset: 0x000285DD
	public void OnPan(Vector2 delta)
	{
		if (this.scrollView && NGUITools.GetActive(this))
		{
			this.scrollView.OnPan(delta);
		}
	}

	// Token: 0x0400071F RID: 1823
	public UIScrollView scrollView;

	// Token: 0x04000720 RID: 1824
	[HideInInspector]
	[SerializeField]
	private UIScrollView draggablePanel;

	// Token: 0x04000721 RID: 1825
	private Transform mTrans;

	// Token: 0x04000722 RID: 1826
	private UIScrollView mScroll;

	// Token: 0x04000723 RID: 1827
	private bool mAutoFind;

	// Token: 0x04000724 RID: 1828
	private bool mStarted;

	// Token: 0x04000725 RID: 1829
	[NonSerialized]
	private bool mPressed;
}
