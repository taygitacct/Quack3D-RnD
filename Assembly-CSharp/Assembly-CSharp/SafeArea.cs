using System;
using UnityEngine;

// Token: 0x020005F3 RID: 1523
public class SafeArea : MonoBehaviour
{
	// Token: 0x06002646 RID: 9798 RVA: 0x000E14DE File Offset: 0x000DF6DE
	private void Start()
	{
		this.root = NGUITools.FindInParents<UIRoot>(base.gameObject);
		this.widget = base.GetComponent<UIWidget>();
		this.UpdateAnchors();
	}

	// Token: 0x06002647 RID: 9799 RVA: 0x000E1504 File Offset: 0x000DF704
	[ContextMenu("Execute")]
	public void UpdateAnchors()
	{
		if (this.widget == null)
		{
			this.widget = base.GetComponent<UIWidget>();
		}
		float num = 2f / (base.transform.lossyScale.x * (float)Screen.height);
		this.mPixelSizeAdjustment = num;
		Rect safeArea = Screen.safeArea;
		this.widget.transform.localPosition = new Vector3(safeArea.x + safeArea.width / 2f - (float)(Screen.width / 2), safeArea.y + safeArea.height / 2f - (float)(Screen.height / 2), 0f) * this.mPixelSizeAdjustment;
		this.widget.height = Mathf.CeilToInt(safeArea.height * this.mPixelSizeAdjustment);
		this.widget.width = Mathf.CeilToInt((float)this.widget.height * safeArea.width / safeArea.height);
	}

	// Token: 0x04002429 RID: 9257
	public UIRoot root;

	// Token: 0x0400242A RID: 9258
	public UIWidget widget;

	// Token: 0x0400242B RID: 9259
	private float mPixelSizeAdjustment;
}
