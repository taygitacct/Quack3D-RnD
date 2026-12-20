using System;

// Token: 0x020004D2 RID: 1234
public class ResponseEmote : Response
{
	// Token: 0x0600216B RID: 8555 RVA: 0x000CAB54 File Offset: 0x000C8D54
	public ResponseEmote()
	{
		this.type = 21;
	}

	// Token: 0x0600216C RID: 8556 RVA: 0x000CAB64 File Offset: 0x000C8D64
	public ResponseEmote(int ID, int em, bool loop = false)
	{
		this.type = 21;
		this.ID = ID;
		this.em = em;
		this.loop = loop;
	}

	// Token: 0x04001DA3 RID: 7587
	public int ID;

	// Token: 0x04001DA4 RID: 7588
	public int em;

	// Token: 0x04001DA5 RID: 7589
	public bool loop;
}
