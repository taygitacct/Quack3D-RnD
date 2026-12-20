using System;
using UnityEngine;

// Token: 0x020002C7 RID: 711
public class SM_rotateThis : MonoBehaviour
{
	// Token: 0x06001561 RID: 5473 RVA: 0x00081A4C File Offset: 0x0007FC4C
	private void Start()
	{
		this.rotationVector = new Vector3(this.rotationSpeedX, this.rotationSpeedY, this.rotationSpeedZ);
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x00081A6C File Offset: 0x0007FC6C
	private void Update()
	{
		if (this.local)
		{
			base.transform.Rotate(this.rotationVector * Time.deltaTime);
			return;
		}
		base.transform.Rotate(this.rotationVector * Time.deltaTime, Space.World);
	}

	// Token: 0x04000FE4 RID: 4068
	public float rotationSpeedX = 90f;

	// Token: 0x04000FE5 RID: 4069
	public float rotationSpeedY;

	// Token: 0x04000FE6 RID: 4070
	public float rotationSpeedZ;

	// Token: 0x04000FE7 RID: 4071
	public bool local = true;

	// Token: 0x04000FE8 RID: 4072
	private Vector3 rotationVector;
}
