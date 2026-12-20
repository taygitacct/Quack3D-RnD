using System;
using UnityEngine;

// Token: 0x0200072C RID: 1836
public class simpleBillboard : NonStatic
{
	// Token: 0x060034F7 RID: 13559 RVA: 0x00172CE4 File Offset: 0x00170EE4
	private void Start()
	{
		try
		{
			if (base.gameObject.layer == Layers.UIORTHO)
			{
				this.cam = UICamera.mainCamera.transform;
			}
			else
			{
				this.cam = Camera.main.transform;
			}
		}
		catch
		{
		}
	}

	// Token: 0x060034F8 RID: 13560 RVA: 0x00172D3C File Offset: 0x00170F3C
	private void Update()
	{
		if (!(this.cam != null))
		{
			try
			{
				if (base.gameObject.layer == Layers.UI3D)
				{
					this.cam = UICamera.mainCamera.transform;
				}
				else
				{
					this.cam = Camera.main.transform;
				}
			}
			catch
			{
			}
			return;
		}
		Vector3 vector;
		if (this.is3D)
		{
			vector = this.cam.transform.position;
		}
		else
		{
			Plane plane = new Plane(this.cam.transform.forward, this.cam.transform.position - Vector3.forward);
			vector = plane.ClosestPointOnPlane(base.transform.position);
		}
		if (this.Flip)
		{
			Vector3 eulerAngles = base.transform.rotation.eulerAngles;
			if (this.ignoreX)
			{
				Vector3 eulerAngles2 = Quaternion.LookRotation(base.transform.position - vector).eulerAngles;
				base.transform.eulerAngles = new Vector3(eulerAngles.x, eulerAngles2.y, eulerAngles2.z);
				return;
			}
			base.transform.rotation = Quaternion.LookRotation(base.transform.position - vector);
			return;
		}
		else
		{
			Vector3 eulerAngles3 = base.transform.rotation.eulerAngles;
			if (this.ignoreX)
			{
				base.transform.LookAt(vector);
				Vector3 eulerAngles4 = base.transform.rotation.eulerAngles;
				base.transform.eulerAngles = new Vector3(eulerAngles3.x, eulerAngles4.y, eulerAngles4.z);
				return;
			}
			base.transform.LookAt(vector);
			return;
		}
	}

	// Token: 0x04003299 RID: 12953
	public bool Flip;

	// Token: 0x0400329A RID: 12954
	private Transform cam;

	// Token: 0x0400329B RID: 12955
	public bool ignoreX;

	// Token: 0x0400329C RID: 12956
	public bool is3D;
}
