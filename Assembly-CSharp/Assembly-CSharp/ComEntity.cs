using System;
using System.Collections.Generic;
using AQ3DServer.GameServer.CommClasses;
using Newtonsoft.Json;
using StatCurves;

// Token: 0x020003DC RID: 988
public class ComEntity
{
	// Token: 0x0600202E RID: 8238 RVA: 0x000C832C File Offset: 0x000C652C
	public ComEntity()
	{
		this.seq = ReceiptSequence.Next();
	}

	// Token: 0x04001946 RID: 6470
	public int ID;

	// Token: 0x04001947 RID: 6471
	public Entity.Type type;

	// Token: 0x04001948 RID: 6472
	public string name;

	// Token: 0x04001949 RID: 6473
	public int ClassID;

	// Token: 0x0400194A RID: 6474
	public int ClassXP;

	// Token: 0x0400194B RID: 6475
	public int TotalClassRank;

	// Token: 0x0400194C RID: 6476
	public long iu0;

	// Token: 0x0400194D RID: 6477
	public long iu1;

	// Token: 0x0400194E RID: 6478
	public int Level;

	// Token: 0x0400194F RID: 6479
	public int ScaledLevel;

	// Token: 0x04001950 RID: 6480
	public int XP;

	// Token: 0x04001951 RID: 6481
	public int ExpectedStat;

	// Token: 0x04001952 RID: 6482
	public int NPCID;

	// Token: 0x04001953 RID: 6483
	public string Description;

	// Token: 0x04001954 RID: 6484
	public int Portrait;

	// Token: 0x04001955 RID: 6485
	public int Title;

	// Token: 0x04001956 RID: 6486
	public string TitleName;

	// Token: 0x04001957 RID: 6487
	public int duelOpponentID;

	// Token: 0x04001958 RID: 6488
	public bool IsGuardian;

	// Token: 0x04001959 RID: 6489
	public EntityAsset baseAsset;

	// Token: 0x0400195A RID: 6490
	public EntityAsset overrideAsset;

	// Token: 0x0400195B RID: 6491
	public float combatRadius = 0.55f;

	// Token: 0x0400195C RID: 6492
	public int AccessLevel;

	// Token: 0x0400195D RID: 6493
	public Dictionary<TradeSkillType, int> tradeSkillLevel;

	// Token: 0x0400195E RID: 6494
	public int guildID;

	// Token: 0x0400195F RID: 6495
	public string guildTag;

	// Token: 0x04001960 RID: 6496
	public string guildName;

	// Token: 0x04001961 RID: 6497
	public int SpawnID;

	// Token: 0x04001962 RID: 6498
	public List<ComVector3> Path;

	// Token: 0x04001963 RID: 6499
	public float PathTS;

	// Token: 0x04001964 RID: 6500
	public float PathSpeed;

	// Token: 0x04001965 RID: 6501
	public string NodeAnimations;

	// Token: 0x04001966 RID: 6502
	public bool NodeSequentialAnimations;

	// Token: 0x04001967 RID: 6503
	public bool NodeUseRotation;

	// Token: 0x04001968 RID: 6504
	public int NodeRotationY;

	// Token: 0x04001969 RID: 6505
	public string sfxAttack;

	// Token: 0x0400196A RID: 6506
	public string sfxDeath;

	// Token: 0x0400196B RID: 6507
	public int NamePlate;

	// Token: 0x0400196C RID: 6508
	public NPCMovementBehavior MoveBehavior;

	// Token: 0x0400196D RID: 6509
	public List<int> ApopIDs;

	// Token: 0x0400196E RID: 6510
	public Dictionary<string, string> AnimationOverrides;

	// Token: 0x0400196F RID: 6511
	public bool IsBoss;

	// Token: 0x04001970 RID: 6512
	public float MaxHealthScale;

	// Token: 0x04001971 RID: 6513
	public float AttackScale;

	// Token: 0x04001972 RID: 6514
	public float ArmorScale;

	// Token: 0x04001973 RID: 6515
	public float CritScale;

	// Token: 0x04001974 RID: 6516
	public float HasteScale;

	// Token: 0x04001975 RID: 6517
	public bool ForceDynamicScaling;

	// Token: 0x04001976 RID: 6518
	public int DynamicPlayerCount;

	// Token: 0x04001977 RID: 6519
	public Dictionary<int, List<int>> questObjectiveItems;

	// Token: 0x04001978 RID: 6520
	public int areaID;

	// Token: 0x04001979 RID: 6521
	public int cellID;

	// Token: 0x0400197A RID: 6522
	public float posX;

	// Token: 0x0400197B RID: 6523
	public float posY;

	// Token: 0x0400197C RID: 6524
	public float posZ;

	// Token: 0x0400197D RID: 6525
	public float rotY;

	// Token: 0x0400197E RID: 6526
	public List<CombatSolver.Element> elements = new List<CombatSolver.Element>();

	// Token: 0x0400197F RID: 6527
	public float[] statsBaseline;

	// Token: 0x04001980 RID: 6528
	public float[] statsCurrent;

	// Token: 0x04001981 RID: 6529
	public Dictionary<CombatSolver.Element, float> resists;

	// Token: 0x04001982 RID: 6530
	public List<ComEffect> effects;

	// Token: 0x04001983 RID: 6531
	public Entity.StatusType statusMap;

	// Token: 0x04001984 RID: 6532
	public List<ComAura> auras;

	// Token: 0x04001985 RID: 6533
	public bool isPvPFlagged;

	// Token: 0x04001986 RID: 6534
	public int teamID;

	// Token: 0x04001987 RID: 6535
	public Entity.State state;

	// Token: 0x04001988 RID: 6536
	public int stateEmote;

	// Token: 0x04001989 RID: 6537
	public Entity.PhaseState phaseState;

	// Token: 0x0400198A RID: 6538
	public Entity.Reaction react;

	// Token: 0x0400198B RID: 6539
	public SpellCastData spellCastData;

	// Token: 0x0400198C RID: 6540
	public List<NpcSpell> npcSpells;

	// Token: 0x0400198D RID: 6541
	public int summonerId;

	// Token: 0x0400198E RID: 6542
	public Entity.Type summonerType;

	// Token: 0x0400198F RID: 6543
	public bool isAFK;

	// Token: 0x04001990 RID: 6544
	public bool IsTargetReticleHidden;

	// Token: 0x04001991 RID: 6545
	public bool IsSheathed;

	// Token: 0x04001992 RID: 6546
	public bool spectateLock;

	// Token: 0x04001993 RID: 6547
	public int LiveEventID;

	// Token: 0x04001994 RID: 6548
	public string SpawnAnimation = "";

	// Token: 0x04001995 RID: 6549
	public string AnimatorController = "";

	// Token: 0x04001996 RID: 6550
	public string LiveEventSpawnTag = "";

	// Token: 0x04001997 RID: 6551
	[JsonIgnore]
	public long seq;
}
