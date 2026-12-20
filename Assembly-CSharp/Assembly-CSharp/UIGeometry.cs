using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200020A RID: 522
public class UIGeometry
{
	// Token: 0x170000EC RID: 236
	// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00044250 File Offset: 0x00042450
	public bool hasVertices
	{
		get
		{
			return this.verts.Count > 0;
		}
	}

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x06000B91 RID: 2961 RVA: 0x00044260 File Offset: 0x00042460
	public bool hasTransformed
	{
		get
		{
			return this.mRtpVerts != null && this.mRtpVerts.Count > 0 && this.mRtpVerts.Count == this.verts.Count;
		}
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x00044292 File Offset: 0x00042492
	public void Clear()
	{
		this.verts.Clear();
		this.uvs.Clear();
		this.cols.Clear();
		this.mRtpVerts.Clear();
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x000442C0 File Offset: 0x000424C0
	public void ApplyTransform(Matrix4x4 widgetToPanel, bool generateNormals = true)
	{
		if (this.verts.Count > 0)
		{
			this.mRtpVerts.Clear();
			int i = 0;
			int count = this.verts.Count;
			while (i < count)
			{
				this.mRtpVerts.Add(widgetToPanel.MultiplyPoint3x4(this.verts[i]));
				i++;
			}
			if (generateNormals)
			{
				this.mRtpNormal = widgetToPanel.MultiplyVector(Vector3.back).normalized;
				Vector3 normalized = widgetToPanel.MultiplyVector(Vector3.right).normalized;
				this.mRtpTan = new Vector4(normalized.x, normalized.y, normalized.z, -1f);
				return;
			}
		}
		else
		{
			this.mRtpVerts.Clear();
		}
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x00044380 File Offset: 0x00042580
	public void WriteToBuffers(List<Vector3> v, List<Vector2> u, List<Color> c, List<Vector3> n, List<Vector4> t, List<Vector4> u2)
	{
		if (this.mRtpVerts != null && this.mRtpVerts.Count > 0)
		{
			if (n == null)
			{
				int i = 0;
				int count = this.mRtpVerts.Count;
				while (i < count)
				{
					v.Add(this.mRtpVerts[i]);
					u.Add(this.uvs[i]);
					c.Add(this.cols[i]);
					i++;
				}
			}
			else
			{
				int j = 0;
				int count2 = this.mRtpVerts.Count;
				while (j < count2)
				{
					v.Add(this.mRtpVerts[j]);
					u.Add(this.uvs[j]);
					c.Add(this.cols[j]);
					n.Add(this.mRtpNormal);
					t.Add(this.mRtpTan);
					j++;
				}
			}
			if (u2 != null)
			{
				Vector4 zero = Vector4.zero;
				int k = 0;
				int count3 = this.verts.Count;
				while (k < count3)
				{
					zero.x = this.verts[k].x;
					zero.y = this.verts[k].y;
					u2.Add(zero);
					k++;
				}
			}
			if (this.onCustomWrite != null)
			{
				this.onCustomWrite(v, u, c, n, t, u2);
			}
		}
	}

	// Token: 0x0400091C RID: 2332
	public List<Vector3> verts = new List<Vector3>();

	// Token: 0x0400091D RID: 2333
	public List<Vector2> uvs = new List<Vector2>();

	// Token: 0x0400091E RID: 2334
	public List<Color> cols = new List<Color>();

	// Token: 0x0400091F RID: 2335
	public UIGeometry.OnCustomWrite onCustomWrite;

	// Token: 0x04000920 RID: 2336
	private List<Vector3> mRtpVerts = new List<Vector3>();

	// Token: 0x04000921 RID: 2337
	private Vector3 mRtpNormal;

	// Token: 0x04000922 RID: 2338
	private Vector4 mRtpTan;

	// Token: 0x0200096F RID: 2415
	// (Invoke) Token: 0x06003F2F RID: 16175
	public delegate void OnCustomWrite(List<Vector3> v, List<Vector2> u, List<Color> c, List<Vector3> n, List<Vector4> t, List<Vector4> u2);
}
