using System;
using UnityEngine;

// Token: 0x0200020F RID: 527
[ExecuteInEditMode]
[RequireComponent(typeof(UIWidget))]
public class AnimatedColor : MonoBehaviour
{
	// Token: 0x06000C12 RID: 3090 RVA: 0x000471AA File Offset: 0x000453AA
	private void OnEnable()
	{
		this.mWidget = base.GetComponent<UIWidget>();
		this.LateUpdate();
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x000471BE File Offset: 0x000453BE
	private void LateUpdate()
	{
		this.mWidget.color = this.color;
	}

	// Token: 0x0400095F RID: 2399
	public Color color = Color.white;

	// Token: 0x04000960 RID: 2400
	private UIWidget mWidget;
}
