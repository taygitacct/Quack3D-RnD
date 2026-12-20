using System;
using UnityEngine;

// Token: 0x020002BD RID: 701
public class SM_destroyThisTimed : MonoBehaviour
{
	// Token: 0x06001546 RID: 5446 RVA: 0x00080F72 File Offset: 0x0007F172
	public void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.destroyTime);
	}

	// Token: 0x04000FA6 RID: 4006
	public float destroyTime = 5f;
}
