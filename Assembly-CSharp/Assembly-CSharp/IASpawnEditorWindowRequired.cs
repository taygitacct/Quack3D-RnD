using System;
using UnityEngine;

// Token: 0x0200011A RID: 282
[AddComponentMenu("Interactivity/Requirements/IA Spawn Editor Window Required")]
public class IASpawnEditorWindowRequired : InteractionRequirement
{
	// Token: 0x060004B1 RID: 1201 RVA: 0x0001679A File Offset: 0x0001499A
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return UINPCEditor.Instance != null;
	}
}
