using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006F0 RID: 1776
public class CombineGrass : MonoBehaviour
{
	// Token: 0x060033E7 RID: 13287 RVA: 0x0016C418 File Offset: 0x0016A618
	private void Start()
	{
		MeshFilter meshFilter = base.gameObject.AddComponent<MeshFilter>();
		base.gameObject.AddComponent<MeshRenderer>().sharedMaterial = this.mobileMaterial;
		this.grass = base.GetComponentsInChildren<GrassVertexData>();
		CombineInstance[] array = new CombineInstance[this.grass.Length];
		int num = 0;
		foreach (GrassVertexData grassVertexData in this.grass)
		{
			Mesh sharedMesh = grassVertexData.gameObject.GetComponentInChildren<MeshFilter>().sharedMesh;
			Mesh mesh = new Mesh
			{
				vertices = sharedMesh.vertices,
				uv = sharedMesh.uv,
				triangles = sharedMesh.triangles,
				normals = sharedMesh.normals
			};
			int vertexCount = sharedMesh.vertexCount;
			List<Vector2> list = new List<Vector2>();
			List<Color> list2 = new List<Color>();
			for (int j = 0; j < vertexCount; j++)
			{
				list.Add(grassVertexData.uv2);
				list2.Add(grassVertexData.vertexColor);
			}
			mesh.SetUVs(1, list);
			mesh.SetColors(list2);
			array[num].mesh = mesh;
			array[num].transform = grassVertexData.gameObject.GetComponentInChildren<MeshFilter>().transform.localToWorldMatrix;
			num++;
			UnityEngine.Object.Destroy(grassVertexData.gameObject);
		}
		meshFilter.mesh = new Mesh();
		meshFilter.mesh.CombineMeshes(array);
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x040031A2 RID: 12706
	private GrassVertexData[] grass;

	// Token: 0x040031A3 RID: 12707
	public Material mobileMaterial;
}
