using System;
using UnityEngine;

// Token: 0x0200023F RID: 575
public class AlwaysForward : MonoBehaviour
{
	// Token: 0x06000FC7 RID: 4039 RVA: 0x0005CD38 File Offset: 0x0005AF38
	private void Update()
	{
		base.transform.position = base.transform.position + base.transform.forward * this.Speed;
		base.transform.Rotate(Vector3.up, this.yRotation);
	}

	// Token: 0x04000B8C RID: 2956
	public float Speed;

	// Token: 0x04000B8D RID: 2957
	public float yRotation;
}
