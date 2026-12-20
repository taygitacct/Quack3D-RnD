using System;
using UnityEngine;

// Token: 0x0200010B RID: 267
[AddComponentMenu("Interactivity/Requirements/IA NPC Interact Required")]
public class IANPCInteractRequired : InteractionRequirement
{
	// Token: 0x0600046E RID: 1134 RVA: 0x00015DB0 File Offset: 0x00013FB0
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		Entities instance = Entities.Instance;
		NPC npc;
		if (instance == null)
		{
			npc = null;
		}
		else
		{
			Player me = instance.me;
			npc = ((me != null) ? me.InteractingNPC : null);
		}
		NPC npc2 = npc;
		if (npc2 != null && npc2.NPCID == this.NPCID)
		{
			return !this.Not;
		}
		return this.Not;
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x00015DFC File Offset: 0x00013FFC
	private void OnEnable()
	{
		Session.MyPlayerData.InteractingNPCUpdated += this.OnNPCInteractUpdated;
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x00015E14 File Offset: 0x00014014
	private void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.InteractingNPCUpdated -= this.OnNPCInteractUpdated;
		}
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x00015E33 File Offset: 0x00014033
	private void OnNPCInteractUpdated(NPC npc)
	{
		if (npc == null || npc.NPCID == this.NPCID)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x0400036F RID: 879
	public int NPCID;

	// Token: 0x04000370 RID: 880
	public bool Not;
}
