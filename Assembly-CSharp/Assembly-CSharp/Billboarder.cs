using System;
using UnityEngine;

// Token: 0x020006ED RID: 1773
public class Billboarder : MonoBehaviour
{
	// Token: 0x060033DE RID: 13278 RVA: 0x0016C08B File Offset: 0x0016A28B
	private void Start()
	{
	}

	// Token: 0x060033DF RID: 13279 RVA: 0x0016C090 File Offset: 0x0016A290
	private void LateUpdate()
	{
		base.transform.LookAt(base.transform.position + this.cameraT.transform.rotation * Vector3.forward, this.cameraT.transform.rotation * Vector3.up);
	}

	// Token: 0x060033E0 RID: 13280 RVA: 0x0016C0EC File Offset: 0x0016A2EC
	public void setCamera(Camera c)
	{
		this.cameraT = c.transform;
	}

	// Token: 0x0400319D RID: 12701
	private Transform cameraT;
}
