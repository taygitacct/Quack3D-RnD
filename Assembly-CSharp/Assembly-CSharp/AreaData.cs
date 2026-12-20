using System;
using System.Collections.Generic;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x020002D8 RID: 728
public class AreaData
{
	// Token: 0x060015E0 RID: 5600 RVA: 0x00087124 File Offset: 0x00085324
	public AreaData()
	{
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x000871D4 File Offset: 0x000853D4
	public AreaData(ComAreaData comAreaData)
	{
		this.id = comAreaData.id;
		this.name = comAreaData.name;
		this.displayName = comAreaData.displayName;
		this.maxusers = comAreaData.maxusers;
		this.isScaling = comAreaData.isScaling;
		this.isDungeon = comAreaData.isDungeon;
		this.isChallenge = comAreaData.isChallenge;
		this.spectateOnDeath = comAreaData.spectateOnDeath;
		this.isSeasonal = comAreaData.isSeasonal;
		this.invertDynamicScaling = comAreaData.invertDynamicScaling;
		this.isLegacyDynamicScaling = comAreaData.isLegacyDynamicScaling;
		this.dynamicScalingAmount = comAreaData.dynamicScalingAmount;
		this.bossDynScalingAmount = comAreaData.bossDynScalingAmount;
		this.SagaID = comAreaData.SagaID;
		this.cellMap = comAreaData.cellMap;
		this.quests = (comAreaData.quests ?? new List<int>());
		this.UnlockBitFlagName = comAreaData.UnlockBitFlagName;
		this.UnlockBitFlagIndex = comAreaData.UnlockBitFlagIndex;
		this.PvpType = comAreaData.PvpType;
		this.SetupTime = comAreaData.SetupTime;
		this.ExpireTime = comAreaData.ExpireTime;
		this.MatchState = comAreaData.MatchState;
		this.SetupTS = comAreaData.SetupTS;
		this.MinScalingLevel = comAreaData.MinScalingLevel;
		this.MaxScalingLevel = comAreaData.MaxScalingLevel;
		this.SagaQuest = comAreaData.SagaQuest;
		this.HouseJoinData = comAreaData.HouseJoinData;
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x060015E2 RID: 5602 RVA: 0x000873D1 File Offset: 0x000855D1
	public bool IsInstance
	{
		get
		{
			return this.isDungeon || this.HasPvp;
		}
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x060015E3 RID: 5603 RVA: 0x000873E3 File Offset: 0x000855E3
	public bool IsDynamicScaling
	{
		get
		{
			return (this.isDungeon && !this.invertDynamicScaling) || (!this.isDungeon && this.invertDynamicScaling);
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x060015E4 RID: 5604 RVA: 0x00087407 File Offset: 0x00085607
	public bool DoRewardsScale
	{
		get
		{
			return this.isScaling && (!this.isDungeon || this.isSeasonal);
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x060015E5 RID: 5605 RVA: 0x00087423 File Offset: 0x00085623
	public bool HasPvp
	{
		get
		{
			return this.PvpType != PvpType.None && this.PvpType != PvpType.Lobby;
		}
	}

	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x060015E6 RID: 5606 RVA: 0x0008743B File Offset: 0x0008563B
	public bool IsPvpLobby
	{
		get
		{
			return this.PvpType == PvpType.Lobby;
		}
	}

	// Token: 0x0400107E RID: 4222
	public int id = -1;

	// Token: 0x0400107F RID: 4223
	public int regionID;

	// Token: 0x04001080 RID: 4224
	public string name = "Default";

	// Token: 0x04001081 RID: 4225
	public string displayName = "";

	// Token: 0x04001082 RID: 4226
	public int maxusers;

	// Token: 0x04001083 RID: 4227
	public float soloDifficultyFactor;

	// Token: 0x04001084 RID: 4228
	public bool isScaling;

	// Token: 0x04001085 RID: 4229
	public bool isDungeon;

	// Token: 0x04001086 RID: 4230
	public bool isChallenge;

	// Token: 0x04001087 RID: 4231
	public bool spectateOnDeath;

	// Token: 0x04001088 RID: 4232
	public bool isSeasonal;

	// Token: 0x04001089 RID: 4233
	public bool invertDynamicScaling;

	// Token: 0x0400108A RID: 4234
	public bool isLegacyDynamicScaling;

	// Token: 0x0400108B RID: 4235
	public float dynamicScalingAmount;

	// Token: 0x0400108C RID: 4236
	public float bossDynScalingAmount;

	// Token: 0x0400108D RID: 4237
	public int SagaID;

	// Token: 0x0400108E RID: 4238
	public Dictionary<int, CellData> cellMap;

	// Token: 0x0400108F RID: 4239
	public int SoundTrackID;

	// Token: 0x04001090 RID: 4240
	public int currentCellID = -1;

	// Token: 0x04001091 RID: 4241
	public List<int> quests;

	// Token: 0x04001092 RID: 4242
	public Dictionary<int, Quest> cutsceneQuests;

	// Token: 0x04001093 RID: 4243
	public Dictionary<int, List<int>> NpcSpawnInfos = new Dictionary<int, List<int>>();

	// Token: 0x04001094 RID: 4244
	public List<KeyValuePair<string, string>> areaFlags = new List<KeyValuePair<string, string>>();

	// Token: 0x04001095 RID: 4245
	public string UnlockBitFlagName;

	// Token: 0x04001096 RID: 4246
	public int UnlockBitFlagIndex;

	// Token: 0x04001097 RID: 4247
	public PvpType PvpType;

	// Token: 0x04001098 RID: 4248
	public int SetupTime;

	// Token: 0x04001099 RID: 4249
	public int ExpireTime;

	// Token: 0x0400109A RID: 4250
	public MatchState MatchState;

	// Token: 0x0400109B RID: 4251
	public float SetupTS;

	// Token: 0x0400109C RID: 4252
	public List<ComSpawnMeta> spawnMetas = new List<ComSpawnMeta>();

	// Token: 0x0400109D RID: 4253
	public Dictionary<GameObject, int> npcPathNodes = new Dictionary<GameObject, int>();

	// Token: 0x0400109E RID: 4254
	public GameObject dbSpawns;

	// Token: 0x0400109F RID: 4255
	public Dictionary<int, string> spawnReqs = new Dictionary<int, string>();

	// Token: 0x040010A0 RID: 4256
	public List<ComMapEntity> mapEntityPlayerSpawners = new List<ComMapEntity>();

	// Token: 0x040010A1 RID: 4257
	public List<ComMapEntity> mapEntityTransferPads = new List<ComMapEntity>();

	// Token: 0x040010A2 RID: 4258
	public List<ComMapEntity> mapEntityMachines = new List<ComMapEntity>();

	// Token: 0x040010A3 RID: 4259
	public float cellTimerDuration;

	// Token: 0x040010A4 RID: 4260
	public string cellTimerDescription;

	// Token: 0x040010A5 RID: 4261
	public bool isCellTimerPaused;

	// Token: 0x040010A6 RID: 4262
	public int MinScalingLevel;

	// Token: 0x040010A7 RID: 4263
	public int MaxScalingLevel;

	// Token: 0x040010A8 RID: 4264
	public Dictionary<int, List<string>> NpcSfxGreetings = new Dictionary<int, List<string>>();

	// Token: 0x040010A9 RID: 4265
	public Dictionary<int, List<string>> NpcSfxFarewells = new Dictionary<int, List<string>>();

	// Token: 0x040010AA RID: 4266
	public ResponseLiveEventData LiveEventData;

	// Token: 0x040010AB RID: 4267
	public List<ResponseLiveEventPlay> LiveEventPlayers = new List<ResponseLiveEventPlay>();

	// Token: 0x040010AC RID: 4268
	public int JoinDialogue;

	// Token: 0x040010AD RID: 4269
	public Quest SagaQuest;

	// Token: 0x040010AE RID: 4270
	public bool IsHouse;

	// Token: 0x040010AF RID: 4271
	public ComHouseData HouseJoinData;
}
