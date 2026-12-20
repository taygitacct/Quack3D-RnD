using System;
using UnityEngine;

// Token: 0x02000249 RID: 585
public class TankProjectile : MonoBehaviour
{
	// Token: 0x06000FE2 RID: 4066 RVA: 0x0005D5D5 File Offset: 0x0005B7D5
	private void Start()
	{
		base.Invoke("DestroySelf", this.Lifetime);
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x0005D5E8 File Offset: 0x0005B7E8
	private void DestroySelf()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x0005D5F5 File Offset: 0x0005B7F5
	private void Update()
	{
		base.transform.position = base.transform.position + base.transform.forward * this.Speed * Time.deltaTime;
	}

	// Token: 0x04000BB7 RID: 2999
	public float Speed;

	// Token: 0x04000BB8 RID: 3000
	public float Lifetime;
}
