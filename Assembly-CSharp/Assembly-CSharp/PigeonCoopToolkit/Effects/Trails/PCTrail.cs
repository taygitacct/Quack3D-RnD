using System;
using PigeonCoopToolkit.Utillities;
using UnityEngine;

namespace PigeonCoopToolkit.Effects.Trails
{
	// Token: 0x02000836 RID: 2102
	public class PCTrail : IDisposable
	{
		// Token: 0x060039E3 RID: 14819 RVA: 0x0018D3B4 File Offset: 0x0018B5B4
		public PCTrail(int numPoints)
		{
			this.Mesh = new Mesh();
			this.Mesh.MarkDynamic();
			this.verticies = new Vector3[2 * numPoints];
			this.normals = new Vector3[2 * numPoints];
			this.uvs = new Vector2[2 * numPoints];
			this.colors = new Color[2 * numPoints];
			this.indicies = new int[2 * numPoints * 3];
			this.Points = new CircularBuffer<PCTrailPoint>(numPoints);
		}

		// Token: 0x060039E4 RID: 14820 RVA: 0x0018D434 File Offset: 0x0018B634
		public void Dispose()
		{
			if (this.Mesh != null)
			{
				if (Application.isEditor)
				{
					UnityEngine.Object.DestroyImmediate(this.Mesh, true);
				}
				else
				{
					UnityEngine.Object.Destroy(this.Mesh);
				}
			}
			this.Points.Clear();
			this.Points = null;
		}

		// Token: 0x04003907 RID: 14599
		public CircularBuffer<PCTrailPoint> Points;

		// Token: 0x04003908 RID: 14600
		public Mesh Mesh;

		// Token: 0x04003909 RID: 14601
		public Vector3[] verticies;

		// Token: 0x0400390A RID: 14602
		public Vector3[] normals;

		// Token: 0x0400390B RID: 14603
		public Vector2[] uvs;

		// Token: 0x0400390C RID: 14604
		public Color[] colors;

		// Token: 0x0400390D RID: 14605
		public int[] indicies;

		// Token: 0x0400390E RID: 14606
		public int activePointCount;

		// Token: 0x0400390F RID: 14607
		public bool IsActiveTrail;
	}
}
