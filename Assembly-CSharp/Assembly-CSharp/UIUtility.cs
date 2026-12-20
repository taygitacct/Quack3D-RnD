using System;
using UnityEngine;

// Token: 0x020006DC RID: 1756
public class UIUtility : MonoBehaviour
{
	// Token: 0x06003331 RID: 13105 RVA: 0x00168B5C File Offset: 0x00166D5C
	public void EnableAndDisable()
	{
		base.gameObject.SetActive(!base.gameObject.activeSelf);
	}
}
