using System;
using UnityEngine;

// Token: 0x020003C4 RID: 964
[RequireComponent(typeof(PolygonCollider2D), typeof(MeshFilter), typeof(MeshRenderer))]
public class PolygonDrawScript : MonoBehaviour
{
	// Token: 0x17000405 RID: 1029
	// (get) Token: 0x06001F60 RID: 8032 RVA: 0x000C0D7C File Offset: 0x000BEF7C
	private PolygonCollider2D Poly
	{
		get
		{
			PolygonCollider2D result;
			if ((result = this._poly) == null)
			{
				result = (this._poly = base.gameObject.GetComponent<PolygonCollider2D>());
			}
			return result;
		}
	}

	// Token: 0x17000406 RID: 1030
	// (get) Token: 0x06001F61 RID: 8033 RVA: 0x000C0DA8 File Offset: 0x000BEFA8
	private MeshFilter Filter
	{
		get
		{
			MeshFilter result;
			if ((result = this._filter) == null)
			{
				result = (this._filter = base.gameObject.GetComponent<MeshFilter>());
			}
			return result;
		}
	}

	// Token: 0x17000407 RID: 1031
	// (get) Token: 0x06001F62 RID: 8034 RVA: 0x000C0DD4 File Offset: 0x000BEFD4
	private MeshRenderer Renderer
	{
		get
		{
			MeshRenderer result;
			if ((result = this._renderer) == null)
			{
				result = (this._renderer = base.gameObject.GetComponent<MeshRenderer>());
			}
			return result;
		}
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x000C0DFF File Offset: 0x000BEFFF
	public void Start()
	{
		this.RebuildMesh();
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x000C0E08 File Offset: 0x000BF008
	public void RebuildMesh()
	{
		int[] triangles = new Triangulator(this.Poly.points).Triangulate();
		Vector3[] array = new Vector3[this.Poly.points.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Vector3(this.Poly.points[i].x, this.Poly.points[i].y, 0f);
		}
		Mesh mesh = new Mesh
		{
			vertices = array,
			triangles = triangles
		};
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		this.Filter.mesh = mesh;
	}

	// Token: 0x040018A3 RID: 6307
	private PolygonCollider2D _poly;

	// Token: 0x040018A4 RID: 6308
	private MeshFilter _filter;

	// Token: 0x040018A5 RID: 6309
	private MeshRenderer _renderer;
}
