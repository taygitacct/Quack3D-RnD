using System;
using UnityEngine;

// Token: 0x020002CA RID: 714
public class SimpleRotation : MonoBehaviour
{
	// Token: 0x0600156E RID: 5486 RVA: 0x00082176 File Offset: 0x00080376
	private void Start()
	{
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x00082178 File Offset: 0x00080378
	private void Update()
	{
		base.transform.Rotate(0f, 0f, -360f * Time.deltaTime);
	}
}
