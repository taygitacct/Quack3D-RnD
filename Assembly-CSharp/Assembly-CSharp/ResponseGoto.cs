using System;

// Token: 0x020004F2 RID: 1266
public class ResponseGoto : Response
{
	// Token: 0x060021A0 RID: 8608 RVA: 0x000CB13D File Offset: 0x000C933D
	public ResponseGoto()
	{
		this.type = 29;
		this.cmd = 6;
	}

	// Token: 0x04001E0C RID: 7692
	public int CharID;

	// Token: 0x04001E0D RID: 7693
	public bool isDungeon;

	// Token: 0x04001E0E RID: 7694
	public string AreaName;

	// Token: 0x04001E0F RID: 7695
	public string ToPlayerName;

	// Token: 0x04001E10 RID: 7696
	public bool isPrivate;

	// Token: 0x04001E11 RID: 7697
	public string Code;
}
