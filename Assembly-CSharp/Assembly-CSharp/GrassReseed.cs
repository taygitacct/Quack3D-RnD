using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000701 RID: 1793
public class GrassReseed : MonoBehaviour
{
	// Token: 0x06003421 RID: 13345 RVA: 0x0016DC58 File Offset: 0x0016BE58
	private void Awake()
	{
		MeshFilter component = base.GetComponent<MeshFilter>();
		if (component == null || component.sharedMesh == null || !component.sharedMesh.isReadable)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		this.mesh = base.GetComponent<MeshFilter>().sharedMesh;
		this.points = this.mesh.vertices;
		this.uvs = this.mesh.uv2;
		this.Reseed();
	}

	// Token: 0x06003422 RID: 13346 RVA: 0x0016DCD0 File Offset: 0x0016BED0
	private void Reseed()
	{
		for (int i = 0; i < this.mesh.vertexCount; i++)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(new Ray(this.points[i] + Vector3.up * 0.15f, Vector3.down), out raycastHit))
			{
				this.newPoints.Add(this.points[i]);
			}
			else
			{
				this.newPoints.Add(this.points[i]);
			}
		}
		this.mesh.SetVertices(this.newPoints);
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x040031F3 RID: 12787
	private Mesh mesh;

	// Token: 0x040031F4 RID: 12788
	private Vector3[] points;

	// Token: 0x040031F5 RID: 12789
	private Vector2[] uvs;

	// Token: 0x040031F6 RID: 12790
	private List<Vector3> newPoints = new List<Vector3>();
}
