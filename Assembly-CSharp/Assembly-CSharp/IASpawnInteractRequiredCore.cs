using System;

// Token: 0x0200008B RID: 139
public class IASpawnInteractRequiredCore : IARequiredCore
{
	// Token: 0x060002E8 RID: 744 RVA: 0x00011858 File Offset: 0x0000FA58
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

	// Token: 0x060002E9 RID: 745 RVA: 0x000118A4 File Offset: 0x0000FAA4
	public IASpawnInteractRequiredCore()
	{
		Session.MyPlayerData.InteractingNPCUpdated += this.OnNPCInteractUpdated;
	}

	// Token: 0x060002EA RID: 746 RVA: 0x000118C4 File Offset: 0x0000FAC4
	~IASpawnInteractRequiredCore()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.InteractingNPCUpdated -= this.OnNPCInteractUpdated;
		}
	}

	// Token: 0x060002EB RID: 747 RVA: 0x00011908 File Offset: 0x0000FB08
	private void OnNPCInteractUpdated(NPC npc)
	{
		if (npc == null || npc.SpawnID == this.SpawnID)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x04000251 RID: 593
	public int SpawnID;

	// Token: 0x04000252 RID: 594
	public bool Not;
}
