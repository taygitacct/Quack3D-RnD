using System;
using UnityEngine;

// Token: 0x020002C5 RID: 709
public class SM_randomRotation : MonoBehaviour
{
	// Token: 0x0600155D RID: 5469 RVA: 0x00081994 File Offset: 0x0007FB94
	public void Start()
	{
		float xAngle = UnityEngine.Random.Range(-this.rotationMaxX, this.rotationMaxX);
		float yAngle = UnityEngine.Random.Range(-this.rotationMaxY, this.rotationMaxY);
		float zAngle = UnityEngine.Random.Range(-this.rotationMaxZ, this.rotationMaxZ);
		base.transform.Rotate(xAngle, yAngle, zAngle);
	}

	// Token: 0x04000FDF RID: 4063
	public float rotationMaxX;

	// Token: 0x04000FE0 RID: 4064
	public float rotationMaxY = 360f;

	// Token: 0x04000FE1 RID: 4065
	public float rotationMaxZ;
}
