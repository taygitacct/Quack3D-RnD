using System;
using UnityEngine;

// Token: 0x020002B2 RID: 690
public class OverwriteParticleSystemRendererQueue : MonoBehaviour
{
	// Token: 0x0600151F RID: 5407 RVA: 0x000802EB File Offset: 0x0007E4EB
	private void Start()
	{
		base.GetComponent<ParticleSystemRenderer>().material.renderQueue = this.renderQueue;
	}

	// Token: 0x04000F62 RID: 3938
	public int renderQueue = 3000;
}
