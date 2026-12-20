using System;
using UnityEngine;

// Token: 0x020000FA RID: 250
[AddComponentMenu("Interactivity/Requirements/IA Client Trigger Active Required")]
public class IAClientTriggerActiveRequired : InteractionRequirement
{
	// Token: 0x06000423 RID: 1059 RVA: 0x00015177 File Offset: 0x00013377
	public void Awake()
	{
		this.ClientTrigger.ActiveUpdated += this.OnClientTriggerActiveUpdated;
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x00015190 File Offset: 0x00013390
	private void OnClientTriggerActiveUpdated(bool active)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x00015198 File Offset: 0x00013398
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return this.ClientTrigger.IsActive == this.Active;
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x000151AD File Offset: 0x000133AD
	public void OnDestroy()
	{
		this.ClientTrigger.ActiveUpdated -= this.OnClientTriggerActiveUpdated;
	}

	// Token: 0x04000344 RID: 836
	public ClientTrigger ClientTrigger;

	// Token: 0x04000345 RID: 837
	public bool Active;
}
