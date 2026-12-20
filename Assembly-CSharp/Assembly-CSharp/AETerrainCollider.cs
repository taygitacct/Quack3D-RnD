using System;
using UnityEngine;

// Token: 0x02000365 RID: 869
public class AETerrainCollider : AECollider
{
	// Token: 0x06001D3A RID: 7482 RVA: 0x000B6C88 File Offset: 0x000B4E88
	public void InitHeightMap(AEMeshCollider mesh)
	{
		this.Center = new AEVector3(mesh.Center.X, mesh.Center.Y, mesh.Center.Z);
		this.boundingMin = new AEVector3(float.MaxValue, float.MaxValue, float.MaxValue);
		this.boundingMax = new AEVector3(float.MinValue, float.MinValue, float.MinValue);
		for (int i = 0; i < mesh.vertices.Length; i++)
		{
			this.boundingMin = AEVector3.Min(this.boundingMin, mesh.vertices[i]);
			this.boundingMax = AEVector3.Max(this.boundingMax, mesh.vertices[i]);
		}
		string str = "boundingMin: ";
		AEVector3 aevector = this.boundingMin;
		Debug.Log(str + ((aevector != null) ? aevector.ToString() : null));
		string str2 = "boundingMax: ";
		AEVector3 aevector2 = this.boundingMax;
		Debug.Log(str2 + ((aevector2 != null) ? aevector2.ToString() : null));
		AEVector3[] array = new AEVector3[]
		{
			mesh.vertices[mesh.triangles[0]],
			mesh.vertices[mesh.triangles[1]],
			mesh.vertices[mesh.triangles[2]]
		};
		for (int j = 1; j < 3; j++)
		{
			if ((double)Mathf.Abs(array[0].Z - array[j].Z) <= 0.01)
			{
				this.scaleX = Mathf.Abs(array[0].X - array[j].X);
			}
			if ((double)Mathf.Abs(array[0].X - array[j].X) <= 0.01)
			{
				this.scaleZ = Mathf.Abs(array[0].Z - array[j].Z);
			}
		}
		Debug.Log("scaleX: " + this.scaleX.ToString());
		Debug.Log("scaleZ: " + this.scaleZ.ToString());
		int num = Mathf.RoundToInt((this.boundingMax.X - this.boundingMin.X) / this.scaleX + 1f);
		int num2 = Mathf.RoundToInt((this.boundingMax.Z - this.boundingMin.Z) / this.scaleZ + 1f);
		Debug.Log(num);
		Debug.Log(num2);
		this.heightmap = new float[num, num2];
		for (int k = 0; k < mesh.vertices.Length; k++)
		{
			AEVector3 aevector3 = mesh.vertices[k];
			int num3 = Mathf.RoundToInt((aevector3.X - this.boundingMin.X) / this.scaleX);
			int num4 = Mathf.RoundToInt((aevector3.Z - this.boundingMin.Z) / this.scaleZ);
			this.heightmap[num3, num4] = aevector3.Y;
		}
	}

	// Token: 0x0400168A RID: 5770
	public float[,] heightmap;

	// Token: 0x0400168B RID: 5771
	public float scaleX;

	// Token: 0x0400168C RID: 5772
	public float scaleZ;

	// Token: 0x0400168D RID: 5773
	public AEVector3 boundingMin;

	// Token: 0x0400168E RID: 5774
	public AEVector3 boundingMax;
}
