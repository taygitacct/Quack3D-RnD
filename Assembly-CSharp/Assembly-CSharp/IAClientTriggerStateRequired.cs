using System;
using UnityEngine;

// Token: 0x020000FB RID: 251
[AddComponentMenu("Interactivity/Requirements/IA Client Trigger State Required")]
public class IAClientTriggerStateRequired : InteractionRequirement
{
	// Token: 0x06000428 RID: 1064 RVA: 0x000151CE File Offset: 0x000133CE
	public void Awake()
	{
		this.ClientTrigger.StateUpdated += this.OnClientTriggerStateUpdated;
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x000151E7 File Offset: 0x000133E7
	private void OnClientTriggerStateUpdated(byte state)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x000151EF File Offset: 0x000133EF
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return this.ClientTrigger.State == this.State;
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x00015204 File Offset: 0x00013404
	public void OnDestroy()
	{
		this.ClientTrigger.StateUpdated -= this.OnClientTriggerStateUpdated;
	}

	// Token: 0x04000346 RID: 838
	public ClientTrigger ClientTrigger;

	// Token: 0x04000347 RID: 839
	public byte State;
}
