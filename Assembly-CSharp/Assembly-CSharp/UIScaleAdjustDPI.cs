using System;
using UnityEngine;

// Token: 0x020005F6 RID: 1526
public class UIScaleAdjustDPI : MonoBehaviour
{
	// Token: 0x06002658 RID: 9816 RVA: 0x000E1A18 File Offset: 0x000DFC18
	private void Awake()
	{
	}

	// Token: 0x06002659 RID: 9817 RVA: 0x000E1A1C File Offset: 0x000DFC1C
	private void ApplyScale()
	{
		base.transform.localScale = Vector3.one * this.ScaleFactor;
		int num = (int)(700f * this.ScaleFactor);
		if ((num & 1) == 1)
		{
			num++;
		}
		this.root.minimumHeight = num;
		this.root.UpdateScale(true);
	}

	// Token: 0x04002439 RID: 9273
	public UIRoot root;

	// Token: 0x0400243A RID: 9274
	public float ScaleFactor = 1f;
}
