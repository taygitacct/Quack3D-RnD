using System;
using PigeonCoopToolkit.Effects.Trails;
using UnityEngine;

// Token: 0x02000721 RID: 1825
public class TrailTrigger : MonoBehaviour
{
	// Token: 0x060034B4 RID: 13492 RVA: 0x00171C38 File Offset: 0x0016FE38
	private void OnEnable()
	{
		this.startTime = Time.time;
		this.lastpos = base.transform.position;
	}

	// Token: 0x060034B5 RID: 13493 RVA: 0x00171C56 File Offset: 0x0016FE56
	private void OnDisable()
	{
		this.Trail.Emit = false;
	}

	// Token: 0x060034B6 RID: 13494 RVA: 0x00171C64 File Offset: 0x0016FE64
	private void Update()
	{
		this.velocity = (base.transform.position - this.lastpos).magnitude / Time.deltaTime;
		this.lastpos = base.transform.position;
		if (this.velocity > this.threshold && Time.time > this.startTime + 0.4f)
		{
			this.Emit();
			return;
		}
		this.StopEmit();
	}

	// Token: 0x060034B7 RID: 13495 RVA: 0x00171CDA File Offset: 0x0016FEDA
	public void Emit()
	{
		if (!this.Trail.Emit)
		{
			this.Trail.Emit = true;
		}
	}

	// Token: 0x060034B8 RID: 13496 RVA: 0x00171CF5 File Offset: 0x0016FEF5
	public void StopEmit()
	{
		if (this.Trail.Emit)
		{
			this.Trail.Emit = false;
			base.enabled = false;
		}
	}

	// Token: 0x04003284 RID: 12932
	public TrailRenderer_Base Trail;

	// Token: 0x04003285 RID: 12933
	private Vector3 lastpos;

	// Token: 0x04003286 RID: 12934
	public float velocity;

	// Token: 0x04003287 RID: 12935
	public float threshold;

	// Token: 0x04003288 RID: 12936
	private float startTime;
}
