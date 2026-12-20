using System;
using UnityEngine;

// Token: 0x020005C9 RID: 1481
public class DragDropRoot : MonoBehaviour
{
	// Token: 0x06002521 RID: 9505 RVA: 0x000D9EA3 File Offset: 0x000D80A3
	private void Awake()
	{
		DragDropRoot.root = base.transform;
	}

	// Token: 0x04002326 RID: 8998
	public static Transform root;
}
