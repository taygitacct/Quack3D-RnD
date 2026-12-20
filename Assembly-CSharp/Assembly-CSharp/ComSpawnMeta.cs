using System;
using System.Collections.Generic;

// Token: 0x020003E8 RID: 1000
public class ComSpawnMeta
{
	// Token: 0x06002040 RID: 8256 RVA: 0x000C850C File Offset: 0x000C670C
	public ComSpawnMeta(int SpawnID, bool IsDB)
	{
		this.SpawnID = SpawnID;
		this.IsDB = IsDB;
	}

	// Token: 0x04001A09 RID: 6665
	public List<ComNPCMeta> Spawns = new List<ComNPCMeta>();

	// Token: 0x04001A0A RID: 6666
	public int SpawnID;

	// Token: 0x04001A0B RID: 6667
	public bool IsDB;

	// Token: 0x04001A0C RID: 6668
	public bool IsMapOriginal;

	// Token: 0x04001A0D RID: 6669
	public bool AllowRegeneration;

	// Token: 0x04001A0E RID: 6670
	public bool KeepPhase;

	// Token: 0x04001A0F RID: 6671
	public bool PreloadAssets;

	// Token: 0x04001A10 RID: 6672
	public float RespawnTime = 30f;

	// Token: 0x04001A11 RID: 6673
	public float DespawnTime = 6f;

	// Token: 0x04001A12 RID: 6674
	public float AggroRadius = 6f;

	// Token: 0x04001A13 RID: 6675
	public float LeashRadius = 40f;

	// Token: 0x04001A14 RID: 6676
	public bool AutoSpawn = true;

	// Token: 0x04001A15 RID: 6677
	public bool AutoChain;

	// Token: 0x04001A16 RID: 6678
	public float ChainRadius = 60f;

	// Token: 0x04001A17 RID: 6679
	public int MoveOverride;

	// Token: 0x04001A18 RID: 6680
	public int Speed;

	// Token: 0x04001A19 RID: 6681
	public bool UseRotation;

	// Token: 0x04001A1A RID: 6682
	public string Animations;

	// Token: 0x04001A1B RID: 6683
	public bool SequentialAnimations;

	// Token: 0x04001A1C RID: 6684
	public float MinTime = 10f;

	// Token: 0x04001A1D RID: 6685
	public float MaxTime = 25f;

	// Token: 0x04001A1E RID: 6686
	public string Requirements;

	// Token: 0x04001A1F RID: 6687
	public string Events;

	// Token: 0x04001A20 RID: 6688
	public Dictionary<int, ComVector3> Path = new Dictionary<int, ComVector3>();

	// Token: 0x04001A21 RID: 6689
	public Dictionary<int, int> RotationY = new Dictionary<int, int>();
}
