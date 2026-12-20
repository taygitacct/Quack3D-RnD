using System;
using UnityEngine;

// Token: 0x020002C6 RID: 710
public class SM_randomScale : MonoBehaviour
{
	// Token: 0x0600155F RID: 5471 RVA: 0x000819FC File Offset: 0x0007FBFC
	public void Start()
	{
		float num = UnityEngine.Random.Range(this.minScale, this.maxScale);
		base.transform.localScale = new Vector3(num, num, num);
	}

	// Token: 0x04000FE2 RID: 4066
	public float minScale = 1f;

	// Token: 0x04000FE3 RID: 4067
	public float maxScale = 2f;
}
