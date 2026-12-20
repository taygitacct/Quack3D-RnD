using System;
using UnityEngine;

// Token: 0x02000241 RID: 577
public class DestroyAfterTime : MonoBehaviour
{
	// Token: 0x06000FCC RID: 4044 RVA: 0x0005CDE0 File Offset: 0x0005AFE0
	private void Start()
	{
		base.Invoke("DestroyMe", this.lifetime);
	}

	// Token: 0x06000FCD RID: 4045 RVA: 0x0005CDF3 File Offset: 0x0005AFF3
	private void DestroyMe()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04000B8F RID: 2959
	public float lifetime;
}
