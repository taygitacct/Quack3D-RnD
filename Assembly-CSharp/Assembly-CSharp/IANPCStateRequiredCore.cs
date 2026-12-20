using System;

// Token: 0x0200007F RID: 127
public class IANPCStateRequiredCore : IARequiredCore
{
	// Token: 0x060002C1 RID: 705 RVA: 0x000111C9 File Offset: 0x0000F3C9
	public void SetSpawn(NPCSpawn spawn)
	{
		this.Spawn = spawn;
		this.Spawn.StateUpdated += this.Machine_StateUpdated;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x000111E9 File Offset: 0x0000F3E9
	private void Machine_StateUpdated(byte obj)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x000111F4 File Offset: 0x0000F3F4
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = this.Spawn.State == this.State;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x00011224 File Offset: 0x0000F424
	~IANPCStateRequiredCore()
	{
		this.Spawn.StateUpdated -= this.Machine_StateUpdated;
	}

	// Token: 0x04000237 RID: 567
	public NPCSpawn Spawn;

	// Token: 0x04000238 RID: 568
	public byte State;

	// Token: 0x04000239 RID: 569
	public bool Not;

	// Token: 0x0400023A RID: 570
	public int NPCSpawnID;
}
