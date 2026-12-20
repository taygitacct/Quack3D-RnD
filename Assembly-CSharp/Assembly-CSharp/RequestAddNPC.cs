using System;

// Token: 0x0200040F RID: 1039
public class RequestAddNPC : Request
{
	// Token: 0x0600207D RID: 8317 RVA: 0x000C8E0D File Offset: 0x000C700D
	public RequestAddNPC(int SpawnID, int NpcID, int Level, string Name, int Reaction)
	{
		this.type = 46;
		this.cmd = 6;
		this.SpawnID = SpawnID;
		this.NpcID = NpcID;
		this.Level = Level;
		this.Name = Name;
		this.Reaction = Reaction;
	}

	// Token: 0x04001AE0 RID: 6880
	public int SpawnID;

	// Token: 0x04001AE1 RID: 6881
	public int NpcID;

	// Token: 0x04001AE2 RID: 6882
	public int Level;

	// Token: 0x04001AE3 RID: 6883
	public string Name;

	// Token: 0x04001AE4 RID: 6884
	public int Reaction;
}
