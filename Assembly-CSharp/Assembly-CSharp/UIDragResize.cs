using System;
using UnityEngine;

// Token: 0x020001DB RID: 475
[AddComponentMenu("NGUI/Interaction/Drag-Resize Widget")]
public class UIDragResize : MonoBehaviour
{
	// Token: 0x06000859 RID: 2137 RVA: 0x00029FC8 File Offset: 0x000281C8
	private void OnDragStart()
	{
		if (this.target != null)
		{
			Vector3[] worldCorners = this.target.worldCorners;
			this.mPlane = new Plane(worldCorners[0], worldCorners[1], worldCorners[3]);
			Ray currentRay = UICamera.currentRay;
			float distance;
			if (this.mPlane.Raycast(currentRay, out distance))
			{
				this.mRayPos = currentRay.GetPoint(distance);
				this.mLocalPos = this.target.cachedTransform.localPosition;
				this.mWidth = this.target.width;
				this.mHeight = this.target.height;
				this.mDragging = true;
			}
		}
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x0002A078 File Offset: 0x00028278
	private void OnDrag(Vector2 delta)
	{
		if (this.mDragging && this.target != null)
		{
			Ray currentRay = UICamera.currentRay;
			float distance;
			if (this.mPlane.Raycast(currentRay, out distance))
			{
				Transform cachedTransform = this.target.cachedTransform;
				cachedTransform.localPosition = this.mLocalPos;
				this.target.width = this.mWidth;
				this.target.height = this.mHeight;
				Vector3 b = currentRay.GetPoint(distance) - this.mRayPos;
				cachedTransform.position += b;
				Vector3 vector = Quaternion.Inverse(cachedTransform.localRotation) * (cachedTransform.localPosition - this.mLocalPos);
				cachedTransform.localPosition = this.mLocalPos;
				NGUIMath.ResizeWidget(this.target, this.pivot, vector.x, vector.y, this.minWidth, this.minHeight, this.maxWidth, this.maxHeight);
				if (this.updateAnchors)
				{
					this.target.BroadcastMessage("UpdateAnchors");
				}
			}
		}
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x0002A198 File Offset: 0x00028398
	private void OnDragEnd()
	{
		this.mDragging = false;
	}

	// Token: 0x04000712 RID: 1810
	public UIWidget target;

	// Token: 0x04000713 RID: 1811
	public UIWidget.Pivot pivot = UIWidget.Pivot.BottomRight;

	// Token: 0x04000714 RID: 1812
	public int minWidth = 100;

	// Token: 0x04000715 RID: 1813
	public int minHeight = 100;

	// Token: 0x04000716 RID: 1814
	public int maxWidth = 100000;

	// Token: 0x04000717 RID: 1815
	public int maxHeight = 100000;

	// Token: 0x04000718 RID: 1816
	public bool updateAnchors;

	// Token: 0x04000719 RID: 1817
	private Plane mPlane;

	// Token: 0x0400071A RID: 1818
	private Vector3 mRayPos;

	// Token: 0x0400071B RID: 1819
	private Vector3 mLocalPos;

	// Token: 0x0400071C RID: 1820
	private int mWidth;

	// Token: 0x0400071D RID: 1821
	private int mHeight;

	// Token: 0x0400071E RID: 1822
	private bool mDragging;
}
