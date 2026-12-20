using System;
using UnityEngine;

// Token: 0x020005F7 RID: 1527
public class UIScrollViewSpringToTop : MonoBehaviour
{
	// Token: 0x0600265B RID: 9819 RVA: 0x000E1A88 File Offset: 0x000DFC88
	public void Start()
	{
		this.scrollView = base.GetComponent<UIScrollView>();
		UIScrollView uiscrollView = this.scrollView;
		uiscrollView.onDragFinished = (UIScrollView.OnDragNotification)Delegate.Combine(uiscrollView.onDragFinished, new UIScrollView.OnDragNotification(this.dragFinished));
		UIScrollView uiscrollView2 = this.scrollView;
		uiscrollView2.onDragStarted = (UIScrollView.OnDragNotification)Delegate.Combine(uiscrollView2.onDragStarted, new UIScrollView.OnDragNotification(this.dragStart));
		this.startPos = this.scrollView.gameObject.transform.localPosition;
	}

	// Token: 0x0600265C RID: 9820 RVA: 0x000E1B0C File Offset: 0x000DFD0C
	private void dragFinished()
	{
		if (this.scrollView != null)
		{
			if (!this.scrollView.shouldMoveVertically && this.scrollView.dragEffect == UIScrollView.DragEffect.MomentumAndSpring)
			{
				SpringPanel.Begin(this.scrollView.GetComponent<UIPanel>().gameObject, this.startPos, 13f).strength = 8f;
				return;
			}
		}
		else
		{
			Debug.Log("grid or scroll view is null FUNC:dragFinished POS:PackageTypeClick.cs");
		}
	}

	// Token: 0x0600265D RID: 9821 RVA: 0x000E1B77 File Offset: 0x000DFD77
	private void dragStart()
	{
	}

	// Token: 0x0400243B RID: 9275
	private UIScrollView scrollView;

	// Token: 0x0400243C RID: 9276
	private Vector3 startPos = Vector3.zero;
}
