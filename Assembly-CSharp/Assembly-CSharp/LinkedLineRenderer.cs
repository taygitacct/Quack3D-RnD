using System;
using UnityEngine;

// Token: 0x020002B0 RID: 688
[RequireComponent(typeof(LineRenderer))]
public class LinkedLineRenderer : MonoBehaviour
{
	// Token: 0x06001512 RID: 5394 RVA: 0x0007FE38 File Offset: 0x0007E038
	private void Awake()
	{
		this.lineRenderer = base.GetComponent<LineRenderer>();
		this.pointCount = this.lineRendererPoints.Length;
		this.lineRenderer.positionCount = this.pointCount;
		this.pointList = new Vector3[this.pointCount];
		this.endPoint = this.lineRendererPoints[this.lineRendererPoints.Length - 1];
		this.UpdatePositions();
	}

	// Token: 0x06001513 RID: 5395 RVA: 0x0007FE9E File Offset: 0x0007E09E
	private void LateUpdate()
	{
		if (this.animated)
		{
			this.UpdatePositions();
		}
	}

	// Token: 0x06001514 RID: 5396 RVA: 0x0007FEB0 File Offset: 0x0007E0B0
	private void UpdatePositions()
	{
		if (this.pointCount != this.lineRendererPoints.Length)
		{
			this.lineRenderer.positionCount = this.lineRendererPoints.Length;
			this.pointCount = this.lineRendererPoints.Length;
		}
		for (int i = 0; i < this.pointCount; i++)
		{
			if (this.lineRendererPoints[i] == null)
			{
				return;
			}
			if (this.lineRenderer.useWorldSpace)
			{
				this.pointList[i] = this.lineRendererPoints[i].position;
			}
			else
			{
				this.pointList[i] = this.lineRendererPoints[i].localPosition;
			}
		}
		this.lineRenderer.SetPositions(this.pointList);
	}

	// Token: 0x06001515 RID: 5397 RVA: 0x0007FF62 File Offset: 0x0007E162
	public void ResetFishingEndPoint()
	{
		this.lineRendererPoints[this.lineRendererPoints.Length - 1] = this.endPoint;
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x0007FF7B File Offset: 0x0007E17B
	public void SetFishingEndPoint(Transform transform)
	{
		this.lineRendererPoints[this.lineRendererPoints.Length - 1] = transform;
	}

	// Token: 0x04000F55 RID: 3925
	public Transform[] lineRendererPoints;

	// Token: 0x04000F56 RID: 3926
	private LineRenderer lineRenderer;

	// Token: 0x04000F57 RID: 3927
	private Vector3[] pointList;

	// Token: 0x04000F58 RID: 3928
	private int pointCount;

	// Token: 0x04000F59 RID: 3929
	public bool animated;

	// Token: 0x04000F5A RID: 3930
	private Transform endPoint;
}
