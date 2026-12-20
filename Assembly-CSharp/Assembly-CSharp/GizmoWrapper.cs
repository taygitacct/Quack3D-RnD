using System;
using UnityEngine;

// Token: 0x0200036D RID: 877
public class GizmoWrapper : MonoBehaviour
{
	// Token: 0x06001D89 RID: 7561 RVA: 0x000B917F File Offset: 0x000B737F
	public void Init(GameObject gizmoGO, Gizmo gizmo)
	{
		this.gizmoGO = gizmoGO;
		this.gizmo = gizmo;
	}

	// Token: 0x06001D8A RID: 7562 RVA: 0x000B918F File Offset: 0x000B738F
	public void OnDestroy()
	{
		UnityEngine.Object.Destroy(this.gizmoGO);
	}

	// Token: 0x040016EF RID: 5871
	public GameObject gizmoGO;

	// Token: 0x040016F0 RID: 5872
	public Gizmo gizmo;
}
