using System;

// Token: 0x020004A7 RID: 1191
public class ResponseAddNPC : Response
{
	// Token: 0x0600213C RID: 8508 RVA: 0x000CA508 File Offset: 0x000C8708
	public ResponseAddNPC(int SpawnListNpcID, int SpawnID, int NpcID, string Name, int Level, int Reaction, float Rate)
	{
		this.type = 46;
		this.cmd = 15;
		this.SpawnListNpcID = SpawnListNpcID;
		this.SpawnID = SpawnID;
		this.NpcID = NpcID;
		this.Name = Name;
		this.Level = Level;
		this.Reaction = Reaction;
		this.Rate = Rate;
	}

	// Token: 0x04001CD7 RID: 7383
	public int SpawnListNpcID;

	// Token: 0x04001CD8 RID: 7384
	public int SpawnID;

	// Token: 0x04001CD9 RID: 7385
	public int NpcID;

	// Token: 0x04001CDA RID: 7386
	public string Name;

	// Token: 0x04001CDB RID: 7387
	public int Level;

	// Token: 0x04001CDC RID: 7388
	public int Reaction;

	// Token: 0x04001CDD RID: 7389
	public float Rate;
}
