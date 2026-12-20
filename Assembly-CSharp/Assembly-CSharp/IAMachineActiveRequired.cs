using System;
using UnityEngine;

// Token: 0x02000102 RID: 258
[AddComponentMenu("Interactivity/Requirements/IA Machine Active Required")]
public class IAMachineActiveRequired : InteractionRequirement
{
	// Token: 0x06000448 RID: 1096 RVA: 0x00015721 File Offset: 0x00013921
	public void Awake()
	{
		this.Machine.ActiveUpdated += this.OnMachineActiveUpdated;
	}

	// Token: 0x06000449 RID: 1097 RVA: 0x0001573A File Offset: 0x0001393A
	private void OnMachineActiveUpdated(bool obj)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x00015742 File Offset: 0x00013942
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return this.Machine.IsActive == this.Active;
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x00015757 File Offset: 0x00013957
	public void OnDestroy()
	{
		this.Machine.ActiveUpdated -= this.OnMachineActiveUpdated;
	}

	// Token: 0x04000355 RID: 853
	public BaseMachine Machine;

	// Token: 0x04000356 RID: 854
	public bool Active;
}
