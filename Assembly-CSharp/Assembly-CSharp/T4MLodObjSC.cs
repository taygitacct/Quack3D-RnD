using System;
using UnityEngine;

// Token: 0x02000733 RID: 1843
public class T4MLodObjSC : MonoBehaviour
{
	// Token: 0x06003521 RID: 13601 RVA: 0x001742A4 File Offset: 0x001724A4
	public void ActivateLODScrpt()
	{
		if (this.Mode != 2)
		{
			return;
		}
		if (this.PlayerCamera == null)
		{
			this.PlayerCamera = Camera.main.transform;
		}
		base.InvokeRepeating("AFLODScrpt", UnityEngine.Random.Range(0f, this.Interval), this.Interval);
	}

	// Token: 0x06003522 RID: 13602 RVA: 0x001742FC File Offset: 0x001724FC
	public void ActivateLODLay()
	{
		if (this.Mode != 2)
		{
			return;
		}
		if (this.PlayerCamera == null)
		{
			this.PlayerCamera = Camera.main.transform;
		}
		base.InvokeRepeating("AFLODLay", UnityEngine.Random.Range(0f, this.Interval), this.Interval);
	}

	// Token: 0x06003523 RID: 13603 RVA: 0x00174354 File Offset: 0x00172554
	public void AFLODLay()
	{
		if (this.OldPlayerPos == this.PlayerCamera.position)
		{
			return;
		}
		this.OldPlayerPos = this.PlayerCamera.position;
		float num = Vector3.Distance(new Vector3(base.transform.position.x, this.PlayerCamera.position.y, base.transform.position.z), this.PlayerCamera.position);
		int layer = base.gameObject.layer;
		if (num <= this.PlayerCamera.GetComponent<Camera>().layerCullDistances[layer] + 5f)
		{
			if (num < this.LOD2Start && this.ObjLodStatus != 1)
			{
				this.LOD3.enabled = (this.LOD2.enabled = false);
				this.LOD1.enabled = true;
				this.ObjLodStatus = 1;
				return;
			}
			if (num >= this.LOD2Start && num < this.LOD3Start && this.ObjLodStatus != 2)
			{
				this.LOD1.enabled = (this.LOD3.enabled = false);
				this.LOD2.enabled = true;
				this.ObjLodStatus = 2;
				return;
			}
			if (num >= this.LOD3Start && this.ObjLodStatus != 3)
			{
				this.LOD1.enabled = (this.LOD2.enabled = false);
				this.LOD3.enabled = true;
				this.ObjLodStatus = 3;
			}
		}
	}

	// Token: 0x06003524 RID: 13604 RVA: 0x001744C4 File Offset: 0x001726C4
	public void AFLODScrpt()
	{
		if (this.OldPlayerPos == this.PlayerCamera.position)
		{
			return;
		}
		this.OldPlayerPos = this.PlayerCamera.position;
		float num = Vector3.Distance(new Vector3(base.transform.position.x, this.PlayerCamera.position.y, base.transform.position.z), this.PlayerCamera.position);
		if (num <= this.MaxViewDistance)
		{
			if (num < this.LOD2Start && this.ObjLodStatus != 1)
			{
				this.LOD3.enabled = (this.LOD2.enabled = false);
				this.LOD1.enabled = true;
				this.ObjLodStatus = 1;
				return;
			}
			if (num >= this.LOD2Start && num < this.LOD3Start && this.ObjLodStatus != 2)
			{
				this.LOD1.enabled = (this.LOD3.enabled = false);
				this.LOD2.enabled = true;
				this.ObjLodStatus = 2;
				return;
			}
			if (num >= this.LOD3Start && this.ObjLodStatus != 3)
			{
				this.LOD1.enabled = (this.LOD2.enabled = false);
				this.LOD3.enabled = true;
				this.ObjLodStatus = 3;
				return;
			}
		}
		else if (this.ObjLodStatus != 0)
		{
			this.LOD1.enabled = (this.LOD2.enabled = (this.LOD3.enabled = false));
			this.ObjLodStatus = 0;
		}
	}

	// Token: 0x040032C3 RID: 12995
	public Renderer LOD1;

	// Token: 0x040032C4 RID: 12996
	public Renderer LOD2;

	// Token: 0x040032C5 RID: 12997
	public Renderer LOD3;

	// Token: 0x040032C6 RID: 12998
	[HideInInspector]
	public float Interval = 0.5f;

	// Token: 0x040032C7 RID: 12999
	[HideInInspector]
	public Transform PlayerCamera;

	// Token: 0x040032C8 RID: 13000
	[HideInInspector]
	public int Mode;

	// Token: 0x040032C9 RID: 13001
	private Vector3 OldPlayerPos;

	// Token: 0x040032CA RID: 13002
	[HideInInspector]
	public int ObjLodStatus;

	// Token: 0x040032CB RID: 13003
	[HideInInspector]
	public float MaxViewDistance = 60f;

	// Token: 0x040032CC RID: 13004
	[HideInInspector]
	public float LOD2Start = 20f;

	// Token: 0x040032CD RID: 13005
	[HideInInspector]
	public float LOD3Start = 40f;
}
