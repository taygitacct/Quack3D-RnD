using System;
using UnityEngine;

// Token: 0x020001C4 RID: 452
public class Projectile : MonoBehaviour
{
	// Token: 0x060007A9 RID: 1961 RVA: 0x00026256 File Offset: 0x00024456
	public void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.duration);
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x00026269 File Offset: 0x00024469
	public void Update()
	{
		base.transform.position += base.transform.forward * this.velocity * Time.deltaTime;
	}

	// Token: 0x0400067C RID: 1660
	public float velocity;

	// Token: 0x0400067D RID: 1661
	public float duration;
}
