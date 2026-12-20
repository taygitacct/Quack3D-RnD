using System;

// Token: 0x02000110 RID: 272
public class IAOwnershipRequired : InteractionRequirement
{
	// Token: 0x06000488 RID: 1160 RVA: 0x0001621B File Offset: 0x0001441B
	public void Awake()
	{
		this.ownerMachine.Initialized += this.OnMachineStateUpdated;
		this.ownerMachine.StateUpdated += this.OnMachineStateUpdated;
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x0001624B File Offset: 0x0001444B
	public void OnDestroy()
	{
		this.ownerMachine.Initialized -= this.OnMachineStateUpdated;
		this.ownerMachine.StateUpdated -= this.OnMachineStateUpdated;
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x0001627B File Offset: 0x0001447B
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return Entities.Instance.me == this.ownerMachine.Owner;
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x00016297 File Offset: 0x00014497
	private void OnMachineStateUpdated(byte state)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0400037B RID: 891
	public OwnerMachine ownerMachine;
}
