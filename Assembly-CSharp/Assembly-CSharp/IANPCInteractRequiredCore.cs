using System;

// Token: 0x0200007D RID: 125
public class IANPCInteractRequiredCore : IARequiredCore
{
	// Token: 0x060002BB RID: 699 RVA: 0x000110F0 File Offset: 0x0000F2F0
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

	// Token: 0x060002BC RID: 700 RVA: 0x0001113C File Offset: 0x0000F33C
	public IANPCInteractRequiredCore()
	{
		Session.MyPlayerData.InteractingNPCUpdated += this.OnNPCInteractUpdated;
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0001115C File Offset: 0x0000F35C
	~IANPCInteractRequiredCore()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.InteractingNPCUpdated -= this.OnNPCInteractUpdated;
		}
	}

	// Token: 0x060002BE RID: 702 RVA: 0x000111A0 File Offset: 0x0000F3A0
	private void OnNPCInteractUpdated(NPC npc)
	{
		if (npc == null || npc.NPCID == this.NPCID)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x04000232 RID: 562
	public int NPCID;

	// Token: 0x04000233 RID: 563
	public bool Not;
}
