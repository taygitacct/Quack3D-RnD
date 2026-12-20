using System;

// Token: 0x0200034E RID: 846
public static class SpellEditorBridge
{
	// Token: 0x040015E6 RID: 5606
	public static Action<bool, int, string> OnSpellLoaded;

	// Token: 0x040015E7 RID: 5607
	public static Action<bool, int, string> OnSpellSaved;

	// Token: 0x040015E8 RID: 5608
	public static Action<bool, int, string> OnSpellDeleted;

	// Token: 0x040015E9 RID: 5609
	public static Action<bool, int, string> OnMachineSpellLoaded;

	// Token: 0x040015EA RID: 5610
	public static Action<bool, int, string> OnMachineSpellSaved;

	// Token: 0x040015EB RID: 5611
	public static Action<bool, int, string> OnMachineSpellDeleted;

	// Token: 0x040015EC RID: 5612
	public static Action<bool, int, string> OnEffectLoaded;

	// Token: 0x040015ED RID: 5613
	public static Action<bool, int, string> OnEffectSaved;

	// Token: 0x040015EE RID: 5614
	public static Action<bool, int, string> OnEffectDeleted;

	// Token: 0x040015EF RID: 5615
	public static Action<string, bool, int, string> OnDocValidated;

	// Token: 0x040015F0 RID: 5616
	public static Action OnMongoReloaded;

	// Token: 0x040015F1 RID: 5617
	public static int QuietSaveDepth;

	// Token: 0x040015F2 RID: 5618
	public static string LastLoadedHash;

	// Token: 0x040015F3 RID: 5619
	public static string LastWrittenHash;

	// Token: 0x040015F4 RID: 5620
	public static bool LastWriteConflict;

	// Token: 0x040015F5 RID: 5621
	public const bool ShowsOwnConflictNotice = false;

	// Token: 0x040015F6 RID: 5622
	public static Action<ResponseLogEngineRequest> OnEngineRequestLogged;

	// Token: 0x040015F7 RID: 5623
	public static Action<ResponseGetEngineRequests> OnEngineRequests;

	// Token: 0x040015F8 RID: 5624
	public static Action<string, ComMapEntity> OnMapEntityChanged;

	// Token: 0x040015F9 RID: 5625
	public static Action<int, string> OnSpawnEventsUpdated;

	// Token: 0x040015FA RID: 5626
	public static Action<int, string> OnSpawnRequirementsUpdated;

	// Token: 0x040015FB RID: 5627
	public static Action<Response> OnServerToolsResponse;

	// Token: 0x040015FC RID: 5628
	public static string WriteSource = "editor";

	// Token: 0x040015FD RID: 5629
	public static string WriteAgent = "";

	// Token: 0x040015FE RID: 5630
	public static string WriteBaseHash = "";

	// Token: 0x040015FF RID: 5631
	public static string WriteSummary = "";
}
