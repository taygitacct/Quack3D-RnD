using System;
using UnityEngine;

// Token: 0x02000717 RID: 1815
[ExecuteInEditMode]
public class ShowMeshBounds : MonoBehaviour
{
	// Token: 0x0600347B RID: 13435 RVA: 0x00170E0F File Offset: 0x0016F00F
	private void Update()
	{
		this.CalcPositons();
		this.DrawBox();
	}

	// Token: 0x0600347C RID: 13436 RVA: 0x00170E20 File Offset: 0x0016F020
	private void CalcPositons()
	{
		Bounds bounds = base.GetComponent<MeshFilter>().mesh.bounds;
		Vector3 center = bounds.center;
		Vector3 extents = bounds.extents;
		this.v3FrontTopLeft = new Vector3(center.x - extents.x, center.y + extents.y, center.z - extents.z);
		this.v3FrontTopRight = new Vector3(center.x + extents.x, center.y + extents.y, center.z - extents.z);
		this.v3FrontBottomLeft = new Vector3(center.x - extents.x, center.y - extents.y, center.z - extents.z);
		this.v3FrontBottomRight = new Vector3(center.x + extents.x, center.y - extents.y, center.z - extents.z);
		this.v3BackTopLeft = new Vector3(center.x - extents.x, center.y + extents.y, center.z + extents.z);
		this.v3BackTopRight = new Vector3(center.x + extents.x, center.y + extents.y, center.z + extents.z);
		this.v3BackBottomLeft = new Vector3(center.x - extents.x, center.y - extents.y, center.z + extents.z);
		this.v3BackBottomRight = new Vector3(center.x + extents.x, center.y - extents.y, center.z + extents.z);
		this.v3FrontTopLeft = base.transform.TransformPoint(this.v3FrontTopLeft);
		this.v3FrontTopRight = base.transform.TransformPoint(this.v3FrontTopRight);
		this.v3FrontBottomLeft = base.transform.TransformPoint(this.v3FrontBottomLeft);
		this.v3FrontBottomRight = base.transform.TransformPoint(this.v3FrontBottomRight);
		this.v3BackTopLeft = base.transform.TransformPoint(this.v3BackTopLeft);
		this.v3BackTopRight = base.transform.TransformPoint(this.v3BackTopRight);
		this.v3BackBottomLeft = base.transform.TransformPoint(this.v3BackBottomLeft);
		this.v3BackBottomRight = base.transform.TransformPoint(this.v3BackBottomRight);
	}

	// Token: 0x0600347D RID: 13437 RVA: 0x00171098 File Offset: 0x0016F298
	private void DrawBox()
	{
		Debug.DrawLine(this.v3FrontTopLeft, this.v3FrontTopRight, this.color);
		Debug.DrawLine(this.v3FrontTopRight, this.v3FrontBottomRight, this.color);
		Debug.DrawLine(this.v3FrontBottomRight, this.v3FrontBottomLeft, this.color);
		Debug.DrawLine(this.v3FrontBottomLeft, this.v3FrontTopLeft, this.color);
		Debug.DrawLine(this.v3BackTopLeft, this.v3BackTopRight, this.color);
		Debug.DrawLine(this.v3BackTopRight, this.v3BackBottomRight, this.color);
		Debug.DrawLine(this.v3BackBottomRight, this.v3BackBottomLeft, this.color);
		Debug.DrawLine(this.v3BackBottomLeft, this.v3BackTopLeft, this.color);
		Debug.DrawLine(this.v3FrontTopLeft, this.v3BackTopLeft, this.color);
		Debug.DrawLine(this.v3FrontTopRight, this.v3BackTopRight, this.color);
		Debug.DrawLine(this.v3FrontBottomRight, this.v3BackBottomRight, this.color);
		Debug.DrawLine(this.v3FrontBottomLeft, this.v3BackBottomLeft, this.color);
	}

	// Token: 0x04003259 RID: 12889
	public Color color = Color.green;

	// Token: 0x0400325A RID: 12890
	private Vector3 v3FrontTopLeft;

	// Token: 0x0400325B RID: 12891
	private Vector3 v3FrontTopRight;

	// Token: 0x0400325C RID: 12892
	private Vector3 v3FrontBottomLeft;

	// Token: 0x0400325D RID: 12893
	private Vector3 v3FrontBottomRight;

	// Token: 0x0400325E RID: 12894
	private Vector3 v3BackTopLeft;

	// Token: 0x0400325F RID: 12895
	private Vector3 v3BackTopRight;

	// Token: 0x04003260 RID: 12896
	private Vector3 v3BackBottomLeft;

	// Token: 0x04003261 RID: 12897
	private Vector3 v3BackBottomRight;
}
