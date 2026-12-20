using System;
using UnityEngine;

// Token: 0x02000103 RID: 259
[AddComponentMenu("Interactivity/Requirements/IA Machine State Required")]
public class IAMachineStateRequired : InteractionRequirement
{
	// Token: 0x0600044D RID: 1101 RVA: 0x00015778 File Offset: 0x00013978
	public void Awake()
	{
		if (this.Machine == null)
		{
			this.Machine = BaseMachine.GetMachineByID(this.MachineID);
		}
		if (this.Machine != null)
		{
			this.Machine.Initialized += this.OnMachineStateUpdated;
			this.Machine.StateUpdated += this.OnMachineStateUpdated;
		}
		else
		{
			Debug.LogError("IAMachineStateRequired.Machine is null.");
		}
		BaseMachine.MachineAdded += this.OnMachineAdded;
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x000157FD File Offset: 0x000139FD
	private void OnMachineStateUpdated(byte state)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x00015808 File Offset: 0x00013A08
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (this.Machine == null)
		{
			Debug.LogError("IAMachineStateRequired.Machine is null.");
			return false;
		}
		bool flag = this.Machine.State == this.State;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x00015854 File Offset: 0x00013A54
	public void OnDestroy()
	{
		if (this.Machine != null)
		{
			this.Machine.Initialized -= this.OnMachineStateUpdated;
			this.Machine.StateUpdated -= this.OnMachineStateUpdated;
		}
		BaseMachine.MachineAdded -= this.OnMachineAdded;
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x000158B0 File Offset: 0x00013AB0
	private void OnMachineAdded(BaseMachine newMachine)
	{
		if (this.Machine != null)
		{
			this.Machine.Initialized -= this.OnMachineStateUpdated;
			this.Machine.StateUpdated -= this.OnMachineStateUpdated;
		}
		this.Machine = newMachine;
		if (newMachine != null)
		{
			newMachine.Initialized += this.OnMachineStateUpdated;
			newMachine.StateUpdated += this.OnMachineStateUpdated;
		}
	}

	// Token: 0x04000357 RID: 855
	public BaseMachine Machine;

	// Token: 0x04000358 RID: 856
	public byte State;

	// Token: 0x04000359 RID: 857
	public bool Not;

	// Token: 0x0400035A RID: 858
	public int MachineID;
}
