using System;

// Token: 0x02000077 RID: 119
public class IAMachineStateRequiredCore : IARequiredCore
{
	// Token: 0x060002AF RID: 687 RVA: 0x00010F18 File Offset: 0x0000F118
	public void SetMachine(BaseMachine machine)
	{
		this.Machine = machine;
		this.Machine.Initialized += this.OnMachineStateUpdated;
		this.Machine.StateUpdated += this.OnMachineStateUpdated;
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x00010F4F File Offset: 0x0000F14F
	private void OnMachineStateUpdated(byte state)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x00010F58 File Offset: 0x0000F158
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = this.Machine.State == this.State;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x00010F88 File Offset: 0x0000F188
	~IAMachineStateRequiredCore()
	{
		this.Machine.Initialized -= this.OnMachineStateUpdated;
		this.Machine.StateUpdated -= this.OnMachineStateUpdated;
	}

	// Token: 0x0400021F RID: 543
	public BaseMachine Machine;

	// Token: 0x04000220 RID: 544
	public byte State;

	// Token: 0x04000221 RID: 545
	public bool Not;

	// Token: 0x04000222 RID: 546
	public int MachineID;
}
