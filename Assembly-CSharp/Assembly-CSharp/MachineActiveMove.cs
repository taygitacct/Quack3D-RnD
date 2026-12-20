using System;
using StatCurves;
using UnityEngine;

// Token: 0x02000169 RID: 361
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Move")]
public class MachineActiveMove : MachineActiveNonStatic
{
	// Token: 0x06000559 RID: 1369 RVA: 0x00018048 File Offset: 0x00016248
	private void Start()
	{
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
		this.OnMachineActiveUpdate(this.InteractiveObject.IsActive);
	}

	// Token: 0x0600055A RID: 1370 RVA: 0x00018072 File Offset: 0x00016272
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x0600055B RID: 1371 RVA: 0x0001808C File Offset: 0x0001628C
	private void Update()
	{
		if (this.rate != Vector3.zero)
		{
			if (this.SpaceType == Interpolator.SpaceType.Global)
			{
				base.Target.position += this.rate * Time.deltaTime;
				return;
			}
			base.Target.localPosition += this.rate * Time.deltaTime;
		}
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x00018101 File Offset: 0x00016301
	private void OnMachineActiveUpdate(bool active)
	{
		this.SetRate(active);
		this.Interpolate();
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x00018110 File Offset: 0x00016310
	private void SetRate(bool active)
	{
		if (active)
		{
			this.rate = this.Translation;
			return;
		}
		this.rate = Vector3.zero;
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x00018130 File Offset: 0x00016330
	private void Interpolate()
	{
		if (this.InteractiveObject is BaseMachine)
		{
			float d = GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			if (this.SpaceType == Interpolator.SpaceType.Global)
			{
				base.Target.position += this.rate * d;
				return;
			}
			base.Target.localPosition += this.rate * d;
		}
	}

	// Token: 0x04000486 RID: 1158
	public Vector3 Translation;

	// Token: 0x04000487 RID: 1159
	public Interpolator.SpaceType SpaceType;

	// Token: 0x04000488 RID: 1160
	private Vector3 rate;
}
