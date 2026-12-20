using System;
using UnityEngine;

// Token: 0x020001C8 RID: 456
public class MobileScaler : MonoBehaviour
{
	// Token: 0x060007C2 RID: 1986 RVA: 0x00026864 File Offset: 0x00024A64
	private void Start()
	{
		float value = (float)Screen.width / (float)Screen.height;
		if (!this.usingConstrained)
		{
			this.root.minimumHeight = (int)Mathf.Clamp((float)((int)Mathf.Lerp(this.narrowestMinHeight, this.widestMinHeight, Mathf.InverseLerp(this.narrowestAspectRatio, this.widestAspectRatio, value))), this.widestMinHeight, this.narrowestMinHeight);
			return;
		}
		this.root.manualHeight = (int)Mathf.Clamp((float)((int)Mathf.Lerp(this.narrowestMinHeight, this.widestMinHeight, Mathf.InverseLerp(this.narrowestAspectRatio, this.widestAspectRatio, value))), this.widestMinHeight, this.narrowestMinHeight);
	}

	// Token: 0x0400068E RID: 1678
	public UIRoot root;

	// Token: 0x0400068F RID: 1679
	public bool usingConstrained;

	// Token: 0x04000690 RID: 1680
	public float narrowestAspectRatio;

	// Token: 0x04000691 RID: 1681
	public float widestAspectRatio;

	// Token: 0x04000692 RID: 1682
	public float narrowestMinHeight;

	// Token: 0x04000693 RID: 1683
	public float widestMinHeight;
}
