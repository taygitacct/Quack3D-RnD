using System;

// Token: 0x020004DB RID: 1243
internal class ResponseEntityPhaseChange : Response
{
	// Token: 0x06002178 RID: 8568 RVA: 0x000CAD4C File Offset: 0x000C8F4C
	public ResponseEntityPhaseChange()
	{
		this.type = 53;
	}

	// Token: 0x06002179 RID: 8569 RVA: 0x000CAD5C File Offset: 0x000C8F5C
	public ResponseEntityPhaseChange(int ID, int newPhase)
	{
		this.type = 53;
		this.ID = ID;
		this.newPhase = newPhase;
	}

	// Token: 0x04001DCE RID: 7630
	public int ID;

	// Token: 0x04001DCF RID: 7631
	public int newPhase;
}
