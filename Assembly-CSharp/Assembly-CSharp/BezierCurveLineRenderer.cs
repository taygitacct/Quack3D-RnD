using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020002A9 RID: 681
[RequireComponent(typeof(LineRenderer))]
public class BezierCurveLineRenderer : MonoBehaviour
{
	// Token: 0x060014DE RID: 5342 RVA: 0x0007E0A0 File Offset: 0x0007C2A0
	private void Start()
	{
		this.lineRenderer = base.GetComponent<LineRenderer>();
		this.transforms = new List<Transform>();
		foreach (Transform transform in this.lineRendererPoints)
		{
			if (transform && !this.transforms.Contains(transform))
			{
				this.transforms.Add(transform);
			}
		}
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x0007E100 File Offset: 0x0007C300
	private void Update()
	{
		if (this.transforms == null || this.transforms.Count <= 0 || this.vertexCount < 2)
		{
			this.lineRenderer.positionCount = 0;
			this.lineRenderer.SetPositions(new Vector3[]
			{
				Vector3.zero
			});
			return;
		}
		List<Vector3> list = new List<Vector3>();
		for (float num = 0f; num <= 1f; num += 1f / (float)this.vertexCount)
		{
			Vector3 item = this.CalculateBezierPoint(num, from point in this.transforms
			select point.position);
			list.Add(item);
		}
		if (list.Count != this.vertexCount)
		{
			this.lineRenderer.positionCount = list.Count;
		}
		this.lineRenderer.SetPositions(list.ToArray());
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x0007E1E8 File Offset: 0x0007C3E8
	private Vector3 CalculateBezierPoint(float ratio, IEnumerable<Vector3> points)
	{
		if (points.Count<Vector3>() == 1)
		{
			return points.First<Vector3>();
		}
		List<Vector3> list = new List<Vector3>();
		Vector3? vector = null;
		foreach (Vector3 vector2 in points)
		{
			if (vector == null)
			{
				vector = new Vector3?(vector2);
			}
			else
			{
				list.Add(Vector3.Lerp(vector.Value, vector2, ratio));
				vector = new Vector3?(vector2);
			}
		}
		return this.CalculateBezierPoint(ratio, list);
	}

	// Token: 0x04000F08 RID: 3848
	public Transform[] lineRendererPoints;

	// Token: 0x04000F09 RID: 3849
	[Range(2f, 50f)]
	public int vertexCount = 12;

	// Token: 0x04000F0A RID: 3850
	private List<Transform> transforms;

	// Token: 0x04000F0B RID: 3851
	private LineRenderer lineRenderer;
}
