using System;
using UnityEngine;

// Token: 0x0200010D RID: 269
[AddComponentMenu("Interactivity/Requirements/IA NPC State Required")]
public class IANPCStateRequired : InteractionRequirement
{
	// Token: 0x06000478 RID: 1144 RVA: 0x00015EFA File Offset: 0x000140FA
	public void Awake()
	{
		if (this.Spawn != null)
		{
			this.Spawn.StateUpdated += this.Machine_StateUpdated;
		}
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x00015F21 File Offset: 0x00014121
	public void OnDestroy()
	{
		if (this.Spawn != null)
		{
			this.Spawn.StateUpdated -= this.Machine_StateUpdated;
		}
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x00015F48 File Offset: 0x00014148
	private void Machine_StateUpdated(byte obj)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x00015F50 File Offset: 0x00014150
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (this.Spawn == null)
		{
			return false;
		}
		bool flag = this.Spawn.State == this.State;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x04000374 RID: 884
	public NPCSpawn Spawn;

	// Token: 0x04000375 RID: 885
	public int NPCSpawnID;

	// Token: 0x04000376 RID: 886
	public byte State;

	// Token: 0x04000377 RID: 887
	public bool Not;
}
