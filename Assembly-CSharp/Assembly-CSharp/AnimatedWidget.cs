using System;
using UnityEngine;

// Token: 0x02000210 RID: 528
[ExecuteInEditMode]
public class AnimatedWidget : MonoBehaviour
{
	// Token: 0x06000C15 RID: 3093 RVA: 0x000471E4 File Offset: 0x000453E4
	private void OnEnable()
	{
		this.mWidget = base.GetComponent<UIWidget>();
		this.LateUpdate();
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x000471F8 File Offset: 0x000453F8
	private void LateUpdate()
	{
		if (this.mWidget != null)
		{
			this.mWidget.width = Mathf.RoundToInt(this.width);
			this.mWidget.height = Mathf.RoundToInt(this.height);
		}
	}

	// Token: 0x04000961 RID: 2401
	public float width = 1f;

	// Token: 0x04000962 RID: 2402
	public float height = 1f;

	// Token: 0x04000963 RID: 2403
	private UIWidget mWidget;
}
