using System;
using StatCurves;
using UnityEngine;

// Token: 0x02000181 RID: 385
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Move")]
public class MachineStateMove : MachineStateNonStatic
{
	// Token: 0x060005FA RID: 1530 RVA: 0x0001B83C File Offset: 0x00019A3C
	private void Start()
	{
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		this.OnMachineStateUpdate(this.InteractiveObject.State);
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x0001B866 File Offset: 0x00019A66
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x0001B880 File Offset: 0x00019A80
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

	// Token: 0x060005FD RID: 1533 RVA: 0x0001B8F5 File Offset: 0x00019AF5
	private void OnMachineStateUpdate(byte state)
	{
		this.SetRate(state == this.State);
		this.Interpolate();
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x0001B90C File Offset: 0x00019B0C
	private void SetRate(bool active)
	{
		if (active)
		{
			this.rate = this.Translation;
			return;
		}
		this.rate = Vector3.zero;
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x0001B92C File Offset: 0x00019B2C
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

	// Token: 0x040004F4 RID: 1268
	public Vector3 Translation;

	// Token: 0x040004F5 RID: 1269
	public Interpolator.SpaceType SpaceType;

	// Token: 0x040004F6 RID: 1270
	private Vector3 rate;
}
