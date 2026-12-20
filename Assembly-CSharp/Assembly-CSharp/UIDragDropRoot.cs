using System;
using UnityEngine;

// Token: 0x020001D9 RID: 473
[AddComponentMenu("NGUI/Interaction/Drag and Drop Root")]
public class UIDragDropRoot : MonoBehaviour
{
	// Token: 0x06000848 RID: 2120 RVA: 0x00029724 File Offset: 0x00027924
	private void OnEnable()
	{
		UIDragDropRoot.root = base.transform;
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x00029731 File Offset: 0x00027931
	private void OnDisable()
	{
		if (UIDragDropRoot.root == base.transform)
		{
			UIDragDropRoot.root = null;
		}
	}

	// Token: 0x040006FF RID: 1791
	public static Transform root;
}
