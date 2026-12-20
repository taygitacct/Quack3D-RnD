using System;
using UnityEngine;

// Token: 0x02000707 RID: 1799
public static class MathUtil
{
	// Token: 0x0600343A RID: 13370 RVA: 0x0016E864 File Offset: 0x0016CA64
	public static bool LinePlaneIntersection(out Vector3 intersection, Vector3 linePoint, Vector3 lineVec, Vector3 planeNormal, Vector3 planePoint)
	{
		intersection = Vector3.zero;
		float num = Vector3.Dot(lineVec, planeNormal);
		if (num != 0f)
		{
			float d = Vector3.Dot(planePoint - linePoint, planeNormal) / num;
			Vector3 b = lineVec * d;
			intersection = linePoint + b;
			return true;
		}
		return false;
	}
}
