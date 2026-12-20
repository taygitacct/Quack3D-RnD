using System;
using UnityEngine;

// Token: 0x02000724 RID: 1828
public class UICameraPlatformInput : MonoBehaviour
{
	// Token: 0x060034C1 RID: 13505 RVA: 0x00171ED8 File Offset: 0x001700D8
	private void Start()
	{
		if (Input.touchSupported)
		{
			base.GetComponent<UICamera>().useMouse = false;
		}
	}
}
