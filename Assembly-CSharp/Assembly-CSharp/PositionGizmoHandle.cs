using System;
using UnityEngine;

// Token: 0x0200036E RID: 878
public class PositionGizmoHandle : AxisGizmoHandle
{
	// Token: 0x06001D8C RID: 7564 RVA: 0x000B91A4 File Offset: 0x000B73A4
	public Vector3 GetNewTargetPosition(Transform target, Vector3 delta)
	{
		return target.position + delta;
	}
}
