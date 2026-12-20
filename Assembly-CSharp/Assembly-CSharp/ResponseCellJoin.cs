using System;
using System.Collections.Generic;

// Token: 0x020004B7 RID: 1207
public class ResponseCellJoin : Response
{
	// Token: 0x04001D01 RID: 7425
	public int areaID;

	// Token: 0x04001D02 RID: 7426
	public int cellID;

	// Token: 0x04001D03 RID: 7427
	public int scoreTarget;

	// Token: 0x04001D04 RID: 7428
	public Dictionary<int, int> teamScores = new Dictionary<int, int>();

	// Token: 0x04001D05 RID: 7429
	public float posX;

	// Token: 0x04001D06 RID: 7430
	public float posY;

	// Token: 0x04001D07 RID: 7431
	public float posZ;

	// Token: 0x04001D08 RID: 7432
	public float rotY;

	// Token: 0x04001D09 RID: 7433
	public Dictionary<int, List<int>> NpcSpawnInfos = new Dictionary<int, List<int>>();

	// Token: 0x04001D0A RID: 7434
	public List<ComEntity> entities = new List<ComEntity>();

	// Token: 0x04001D0B RID: 7435
	public List<ComMachine> machines = new List<ComMachine>();

	// Token: 0x04001D0C RID: 7436
	public List<ComMachineListener> listeners = new List<ComMachineListener>();

	// Token: 0x04001D0D RID: 7437
	public List<KeyValuePair<string, string>> areaFlags = new List<KeyValuePair<string, string>>();

	// Token: 0x04001D0E RID: 7438
	public List<LocatorTransfer> LocatorTransfers = new List<LocatorTransfer>();

	// Token: 0x04001D0F RID: 7439
	public List<ComLoot> lootBags = new List<ComLoot>();

	// Token: 0x04001D10 RID: 7440
	public List<ComSpawnMeta> spawnMetas = new List<ComSpawnMeta>();

	// Token: 0x04001D11 RID: 7441
	public List<ComMapEntity> mapEntities = new List<ComMapEntity>();

	// Token: 0x04001D12 RID: 7442
	public List<EntityAsset> preloadAssets = new List<EntityAsset>();

	// Token: 0x04001D13 RID: 7443
	public Dictionary<int, List<string>> NpcSfxGreetings;

	// Token: 0x04001D14 RID: 7444
	public Dictionary<int, List<string>> NpcSfxFarewells;

	// Token: 0x04001D15 RID: 7445
	public ResponseLiveEventData LiveEventData;

	// Token: 0x04001D16 RID: 7446
	public List<ResponseLiveEventPlay> LiveEventPlayers = new List<ResponseLiveEventPlay>();

	// Token: 0x04001D17 RID: 7447
	public bool isTimerPaused;

	// Token: 0x04001D18 RID: 7448
	public float timerDuration;

	// Token: 0x04001D19 RID: 7449
	public string timerDescription;

	// Token: 0x04001D1A RID: 7450
	public float timerTimeStamp;

	// Token: 0x04001D1B RID: 7451
	public int soundTrackID;
}
