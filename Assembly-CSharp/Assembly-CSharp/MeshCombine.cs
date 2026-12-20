using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000709 RID: 1801
public class MeshCombine : MonoBehaviour
{
	// Token: 0x0600343E RID: 13374 RVA: 0x0016EB08 File Offset: 0x0016CD08
	private void Start()
	{
	}

	// Token: 0x0400320E RID: 12814
	public Transform RootBone;

	// Token: 0x0400320F RID: 12815
	public List<SkinnedMeshRenderer> pieces = new List<SkinnedMeshRenderer>();
}
