using System;
using UnityEngine;

// Token: 0x02000168 RID: 360
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Material Swap")]
public class MachineActiveMaterialSwap : MachineActive
{
	// Token: 0x06000552 RID: 1362 RVA: 0x00017ED0 File Offset: 0x000160D0
	private void Start()
	{
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdated;
		this.TargetGO = Entities.Instance.me.wrapper.transform;
		base.enabled = (this.TargetGO == null);
		this.OnMachineActiveUpdated(this.InteractiveObject.IsActive);
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x00017F31 File Offset: 0x00016131
	private void OnMachineActiveUpdated(bool active)
	{
		if (!this.InteractiveObject.IsActive)
		{
			this.Highlighted = false;
		}
		base.enabled = this.InteractiveObject.IsActive;
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x00017F58 File Offset: 0x00016158
	public void Update()
	{
		try
		{
			if ((base.TargetTransform.position - this.TargetGO.position).magnitude <= this.Distance)
			{
				this.Highlighted = true;
			}
			else
			{
				this.Highlighted = false;
			}
		}
		catch (Exception innerException)
		{
			Debug.LogException(new Exception("AQ3DException-> [GameObject:" + this.GetPath() + "]", innerException));
			base.enabled = false;
		}
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x06000555 RID: 1365 RVA: 0x00017FDC File Offset: 0x000161DC
	// (set) Token: 0x06000556 RID: 1366 RVA: 0x00017FE4 File Offset: 0x000161E4
	public bool Highlighted
	{
		get
		{
			return this.highlighted;
		}
		set
		{
			if (this.highlighted != value)
			{
				this.highlighted = value;
				base.TargetTransform.GetComponent<Renderer>().sharedMaterial = (this.highlighted ? this.MatEnable : this.MatCurrent);
			}
		}
	}

	// Token: 0x06000557 RID: 1367 RVA: 0x0001801C File Offset: 0x0001621C
	public void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdated;
	}

	// Token: 0x04000481 RID: 1153
	public Material MatEnable;

	// Token: 0x04000482 RID: 1154
	public Material MatCurrent;

	// Token: 0x04000483 RID: 1155
	public Transform TargetGO;

	// Token: 0x04000484 RID: 1156
	public float Distance = 12f;

	// Token: 0x04000485 RID: 1157
	private bool highlighted;
}
