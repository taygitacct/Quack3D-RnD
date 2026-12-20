using System;
using UnityEngine;

// Token: 0x02000247 RID: 583
public class TankAlwaysForward : MonoBehaviour
{
	// Token: 0x06000FDE RID: 4062 RVA: 0x0005D20C File Offset: 0x0005B40C
	private void FixedUpdate()
	{
		base.transform.position = base.transform.position + base.transform.forward * this.Speed;
		this.TrailMaterial.mainTextureOffset = new Vector2(this.TrailMaterial.mainTextureOffset.x + this.TrailSpeed, this.TrailMaterial.mainTextureOffset.y);
	}

	// Token: 0x04000BA6 RID: 2982
	public Material TrailMaterial;

	// Token: 0x04000BA7 RID: 2983
	public float Speed;

	// Token: 0x04000BA8 RID: 2984
	public float TrailSpeed;
}
