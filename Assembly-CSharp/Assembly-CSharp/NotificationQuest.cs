using System;
using UnityEngine;

// Token: 0x02000604 RID: 1540
public abstract class NotificationQuest : MonoBehaviour
{
	// Token: 0x060026FB RID: 9979 RVA: 0x000E6237 File Offset: 0x000E4437
	public virtual void Activate()
	{
		base.gameObject.SetActive(true);
	}
}
