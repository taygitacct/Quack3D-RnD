using System;
using UnityEngine;

// Token: 0x020001D7 RID: 471
[AddComponentMenu("NGUI/Interaction/Drag and Drop Container")]
public class UIDragDropContainer : MonoBehaviour
{
	// Token: 0x0600082D RID: 2093 RVA: 0x00028C27 File Offset: 0x00026E27
	protected virtual void Start()
	{
		if (this.reparentTarget == null)
		{
			this.reparentTarget = base.transform;
		}
	}

	// Token: 0x040006EA RID: 1770
	public Transform reparentTarget;
}
