using System;
using System.Collections.Generic;

// Token: 0x0200042F RID: 1071
public class RequestEditNPC : Request
{
	// Token: 0x060020A5 RID: 8357 RVA: 0x000C937C File Offset: 0x000C757C
	public RequestEditNPC(int SpawnListNpcID, int relSpawnID, int relNpcID)
	{
		this.type = 46;
		this.cmd = 8;
		this.SpawnListNpcID = SpawnListNpcID;
		this.relSpawnID = relSpawnID;
		this.relNpcID = relNpcID;
	}

	// Token: 0x04001B38 RID: 6968
	public int relSpawnID;

	// Token: 0x04001B39 RID: 6969
	public int relNpcID;

	// Token: 0x04001B3A RID: 6970
	public int SpawnID;

	// Token: 0x04001B3B RID: 6971
	public float Respawn;

	// Token: 0x04001B3C RID: 6972
	public float Despawn;

	// Token: 0x04001B3D RID: 6973
	public float Aggro;

	// Token: 0x04001B3E RID: 6974
	public float Leash;

	// Token: 0x04001B3F RID: 6975
	public bool AllowRegen;

	// Token: 0x04001B40 RID: 6976
	public bool KeepPhase;

	// Token: 0x04001B41 RID: 6977
	public bool PreloadAssets;

	// Token: 0x04001B42 RID: 6978
	public bool AutoChain;

	// Token: 0x04001B43 RID: 6979
	public float Chain;

	// Token: 0x04001B44 RID: 6980
	public int MoveOverride;

	// Token: 0x04001B45 RID: 6981
	public bool AutoSpawn;

	// Token: 0x04001B46 RID: 6982
	public int SpawnListNpcID;

	// Token: 0x04001B47 RID: 6983
	public int NpcID;

	// Token: 0x04001B48 RID: 6984
	public string Name;

	// Token: 0x04001B49 RID: 6985
	public int Level;

	// Token: 0x04001B4A RID: 6986
	public float Rate;

	// Token: 0x04001B4B RID: 6987
	public List<int> Apops;

	// Token: 0x04001B4C RID: 6988
	public int TeamID;

	// Token: 0x04001B4D RID: 6989
	public Dictionary<string, string> AnimationOverrides;

	// Token: 0x04001B4E RID: 6990
	public int ReactionOverride;

	// Token: 0x04001B4F RID: 6991
	public int Speed;

	// Token: 0x04001B50 RID: 6992
	public bool UseRotation;

	// Token: 0x04001B51 RID: 6993
	public string Animations;

	// Token: 0x04001B52 RID: 6994
	public bool SequentialAnimations;

	// Token: 0x04001B53 RID: 6995
	public float MinTime;

	// Token: 0x04001B54 RID: 6996
	public float MaxTime;
}
