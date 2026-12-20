using System;
using UnityEngine;

// Token: 0x0200020E RID: 526
[ExecuteInEditMode]
public class AnimatedAlpha : MonoBehaviour
{
	// Token: 0x06000C0F RID: 3087 RVA: 0x00047137 File Offset: 0x00045337
	private void OnEnable()
	{
		this.mWidget = base.GetComponent<UIWidget>();
		this.mPanel = base.GetComponent<UIPanel>();
		this.LateUpdate();
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x00047157 File Offset: 0x00045357
	private void LateUpdate()
	{
		if (this.mWidget != null)
		{
			this.mWidget.alpha = this.alpha;
		}
		if (this.mPanel != null)
		{
			this.mPanel.alpha = this.alpha;
		}
	}

	// Token: 0x0400095C RID: 2396
	[Range(0f, 1f)]
	public float alpha = 1f;

	// Token: 0x0400095D RID: 2397
	private UIWidget mWidget;

	// Token: 0x0400095E RID: 2398
	private UIPanel mPanel;
}
