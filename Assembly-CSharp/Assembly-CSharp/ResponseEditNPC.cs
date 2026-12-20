using System;
using System.Collections.Generic;

// Token: 0x020004D1 RID: 1233
public class ResponseEditNPC : Response
{
	// Token: 0x0600216A RID: 8554 RVA: 0x000CAB20 File Offset: 0x000C8D20
	public ResponseEditNPC(int SpawnListNpcID, int relSpawnID, int relNpcID)
	{
		this.type = 46;
		this.cmd = 17;
		this.SpawnListNpcID = SpawnListNpcID;
		this.relSpawnID = relSpawnID;
		this.relNpcID = relNpcID;
	}

	// Token: 0x04001D86 RID: 7558
	public int relSpawnID;

	// Token: 0x04001D87 RID: 7559
	public int relNpcID;

	// Token: 0x04001D88 RID: 7560
	public int SpawnID;

	// Token: 0x04001D89 RID: 7561
	public float Respawn;

	// Token: 0x04001D8A RID: 7562
	public float Despawn;

	// Token: 0x04001D8B RID: 7563
	public float Aggro;

	// Token: 0x04001D8C RID: 7564
	public float Leash;

	// Token: 0x04001D8D RID: 7565
	public bool AllowRegen;

	// Token: 0x04001D8E RID: 7566
	public bool KeepPhase;

	// Token: 0x04001D8F RID: 7567
	public bool PreloadAssets;

	// Token: 0x04001D90 RID: 7568
	public bool AutoChain;

	// Token: 0x04001D91 RID: 7569
	public bool AutoSpawn = true;

	// Token: 0x04001D92 RID: 7570
	public float Chain;

	// Token: 0x04001D93 RID: 7571
	public int MoveOverride;

	// Token: 0x04001D94 RID: 7572
	public int SpawnListNpcID;

	// Token: 0x04001D95 RID: 7573
	public int NpcID;

	// Token: 0x04001D96 RID: 7574
	public string Name;

	// Token: 0x04001D97 RID: 7575
	public int Level;

	// Token: 0x04001D98 RID: 7576
	public float Rate;

	// Token: 0x04001D99 RID: 7577
	public List<int> Apops;

	// Token: 0x04001D9A RID: 7578
	public int TeamID;

	// Token: 0x04001D9B RID: 7579
	public Dictionary<string, string> AnimationOverrides;

	// Token: 0x04001D9C RID: 7580
	public int ReactionOverride;

	// Token: 0x04001D9D RID: 7581
	public int Speed;

	// Token: 0x04001D9E RID: 7582
	public bool UseRotation;

	// Token: 0x04001D9F RID: 7583
	public string Animations;

	// Token: 0x04001DA0 RID: 7584
	public bool SequentialAnimations;

	// Token: 0x04001DA1 RID: 7585
	public float MinTime;

	// Token: 0x04001DA2 RID: 7586
	public float MaxTime;
}
