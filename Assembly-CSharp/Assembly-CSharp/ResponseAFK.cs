using System;

// Token: 0x020004A3 RID: 1187
public class ResponseAFK : Response
{
	// Token: 0x06002135 RID: 8501 RVA: 0x000CA480 File Offset: 0x000C8680
	public ResponseAFK(bool afk)
	{
		this.type = 17;
		this.cmd = 22;
		this.isAFK = afk;
	}

	// Token: 0x04001CD1 RID: 7377
	public int EntityID;

	// Token: 0x04001CD2 RID: 7378
	public bool isAFK;
}
