using System;
using UnityEngine;

// Token: 0x0200011B RID: 283
[AddComponentMenu("Interactivity/Requirements/IA Spawn Interact Required")]
public class IASpawnInteractRequired : InteractionRequirement
{
	// Token: 0x060004B3 RID: 1203 RVA: 0x000167B4 File Offset: 0x000149B4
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
		if (npc2 != null && npc2.SpawnID == this.SpawnID)
		{
			return !this.Not;
		}
		return this.Not;
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x00016800 File Offset: 0x00014A00
	private void OnEnable()
	{
		Session.MyPlayerData.InteractingNPCUpdated += this.OnNPCInteractUpdated;
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x00016818 File Offset: 0x00014A18
	private void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.InteractingNPCUpdated -= this.OnNPCInteractUpdated;
		}
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x00016837 File Offset: 0x00014A37
	private void OnNPCInteractUpdated(NPC npc)
	{
		if (npc == null || npc.SpawnID == this.SpawnID)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x0400038F RID: 911
	public int SpawnID;

	// Token: 0x04000390 RID: 912
	public bool Not;
}
