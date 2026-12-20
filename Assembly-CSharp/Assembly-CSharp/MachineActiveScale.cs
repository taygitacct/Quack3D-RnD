using System;
using UnityEngine;

// Token: 0x02000173 RID: 371
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Scale")]
public class MachineActiveScale : MachineActiveNonStatic
{
	// Token: 0x060005A1 RID: 1441 RVA: 0x00019493 File Offset: 0x00017693
	public void Start()
	{
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
		this.OnMachineActiveUpdate(this.InteractiveObject.IsActive);
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x000194BD File Offset: 0x000176BD
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x000194D6 File Offset: 0x000176D6
	private void Update()
	{
		base.TargetTransform.localScale += this.rate * Time.deltaTime;
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x000194FE File Offset: 0x000176FE
	private void OnMachineActiveUpdate(bool active)
	{
		this.SetRate(active);
		this.Interpolate();
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x0001950D File Offset: 0x0001770D
	private void SetRate(bool active)
	{
		if (active)
		{
			this.rate = this.Scale;
			return;
		}
		this.rate = -this.Scale;
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x00019530 File Offset: 0x00017730
	private void Interpolate()
	{
		if (this.InteractiveObject is BaseMachine)
		{
			float d = GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			base.Target.localScale += this.rate * d;
		}
	}

	// Token: 0x040004B0 RID: 1200
	public Vector3 Scale;

	// Token: 0x040004B1 RID: 1201
	private Vector3 rate;
}
