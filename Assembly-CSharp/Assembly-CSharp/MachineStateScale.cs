using System;
using UnityEngine;

// Token: 0x0200018B RID: 395
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Scale")]
public class MachineStateScale : MachineStateNonStatic
{
	// Token: 0x06000645 RID: 1605 RVA: 0x0001CD07 File Offset: 0x0001AF07
	private void Start()
	{
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		this.OnMachineStateUpdate(this.InteractiveObject.State);
	}

	// Token: 0x06000646 RID: 1606 RVA: 0x0001CD31 File Offset: 0x0001AF31
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x06000647 RID: 1607 RVA: 0x0001CD4A File Offset: 0x0001AF4A
	private void Update()
	{
		base.Target.localScale += this.rate * Time.deltaTime;
	}

	// Token: 0x06000648 RID: 1608 RVA: 0x0001CD72 File Offset: 0x0001AF72
	private void OnMachineStateUpdate(byte state)
	{
		this.SetRate(state == this.State);
		this.Interpolate();
	}

	// Token: 0x06000649 RID: 1609 RVA: 0x0001CD89 File Offset: 0x0001AF89
	private void SetRate(bool active)
	{
		if (active)
		{
			this.rate = this.Scale;
			return;
		}
		this.rate = -this.Scale;
	}

	// Token: 0x0600064A RID: 1610 RVA: 0x0001CDAC File Offset: 0x0001AFAC
	private void Interpolate()
	{
		if (this.InteractiveObject is BaseMachine)
		{
			float d = GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			base.Target.localScale += this.rate * d;
		}
	}

	// Token: 0x04000521 RID: 1313
	public Vector3 Scale;

	// Token: 0x04000522 RID: 1314
	private Vector3 rate;
}
