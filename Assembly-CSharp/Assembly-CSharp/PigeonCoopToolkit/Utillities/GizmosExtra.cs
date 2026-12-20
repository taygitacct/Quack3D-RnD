using System;
using UnityEngine;

namespace PigeonCoopToolkit.Utillities
{
	// Token: 0x0200082D RID: 2093
	public static class GizmosExtra
	{
		// Token: 0x0600399D RID: 14749 RVA: 0x0018B47C File Offset: 0x0018967C
		public static void GizmosDrawCircle(Vector3 position, Vector3 up, float size, int divisions)
		{
			Vector3 vector = Quaternion.Euler(90f, 0f, 0f) * (up * size);
			for (int i = 0; i < divisions; i++)
			{
				Vector3 vector2 = Quaternion.AngleAxis(360f / (float)divisions, up) * vector;
				Gizmos.DrawLine(position + vector, position + vector2);
				vector = vector2;
			}
		}

		// Token: 0x0600399E RID: 14750 RVA: 0x0018B4E0 File Offset: 0x001896E0
		public static void GizmosDrawArrow(Vector3 from, Vector3 to, float arrowSize)
		{
			Gizmos.DrawLine(from, to);
			Vector3 point = (to - from).normalized * arrowSize;
			Gizmos.DrawLine(to, to - Quaternion.Euler(0f, 0f, 45f) * point);
			Gizmos.DrawLine(to, to - Quaternion.Euler(0f, 0f, -45f) * point);
		}
	}
}
