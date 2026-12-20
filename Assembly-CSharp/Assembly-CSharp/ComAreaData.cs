using System;
using System.Collections.Generic;
using Assets.Scripts.NetworkClient.CommClasses;

// Token: 0x020003D9 RID: 985
public class ComAreaData
{
	// Token: 0x04001918 RID: 6424
	public int id = -1;

	// Token: 0x04001919 RID: 6425
	public string name = "Default";

	// Token: 0x0400191A RID: 6426
	public string displayName = "";

	// Token: 0x0400191B RID: 6427
	public int maxusers;

	// Token: 0x0400191C RID: 6428
	public bool isScaling;

	// Token: 0x0400191D RID: 6429
	public bool isDungeon;

	// Token: 0x0400191E RID: 6430
	public bool isChallenge;

	// Token: 0x0400191F RID: 6431
	public bool spectateOnDeath;

	// Token: 0x04001920 RID: 6432
	public bool isSeasonal;

	// Token: 0x04001921 RID: 6433
	public bool invertDynamicScaling;

	// Token: 0x04001922 RID: 6434
	public bool isLegacyDynamicScaling;

	// Token: 0x04001923 RID: 6435
	public float dynamicScalingAmount;

	// Token: 0x04001924 RID: 6436
	public float bossDynScalingAmount;

	// Token: 0x04001925 RID: 6437
	public int SagaID;

	// Token: 0x04001926 RID: 6438
	public int SagaCutsceneID;

	// Token: 0x04001927 RID: 6439
	public Dictionary<int, CellData> cellMap;

	// Token: 0x04001928 RID: 6440
	public List<int> quests;

	// Token: 0x04001929 RID: 6441
	public string RequirementText;

	// Token: 0x0400192A RID: 6442
	public string UnlockBitFlagName;

	// Token: 0x0400192B RID: 6443
	public int UnlockBitFlagIndex;

	// Token: 0x0400192C RID: 6444
	public PvpType PvpType;

	// Token: 0x0400192D RID: 6445
	public int SetupTime;

	// Token: 0x0400192E RID: 6446
	public int ExpireTime;

	// Token: 0x0400192F RID: 6447
	public float SetupTS;

	// Token: 0x04001930 RID: 6448
	public MatchState MatchState;

	// Token: 0x04001931 RID: 6449
	public int MinScalingLevel;

	// Token: 0x04001932 RID: 6450
	public int MaxScalingLevel;

	// Token: 0x04001933 RID: 6451
	public Quest SagaQuest;

	// Token: 0x04001934 RID: 6452
	public ComHouseData HouseJoinData;
}
