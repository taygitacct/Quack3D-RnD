using System;
using UnityEngine;

// Token: 0x020002B3 RID: 691
public class OverwriteRendererQueue : MonoBehaviour
{
	// Token: 0x06001521 RID: 5409 RVA: 0x00080316 File Offset: 0x0007E516
	private void Start()
	{
		base.GetComponent<Renderer>().material.renderQueue = this.renderQueue;
	}

	// Token: 0x04000F63 RID: 3939
	public int renderQueue = 3000;
}
