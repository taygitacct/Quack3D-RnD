using System;
using UnityEngine;

// Token: 0x020001A8 RID: 424
public class PopupIA : MonoBehaviour
{
	// Token: 0x06000713 RID: 1811 RVA: 0x00022EC8 File Offset: 0x000210C8
	public void Start()
	{
		if (this.IA != null)
		{
			UnityEngine.Object.Instantiate<GameObject>(ResourceCache.Load<GameObject>("PopupIA"), base.transform.position, Quaternion.identity, base.transform.parent).GetComponent<PopupIATrigger>().IA = this.IA;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040005E7 RID: 1511
	public InteractiveObject IA;
}
