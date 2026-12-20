using System;

// Token: 0x02000492 RID: 1170
public class RequestSheathing : Request
{
	// Token: 0x06002121 RID: 8481 RVA: 0x000CA13A File Offset: 0x000C833A
	public RequestSheathing()
	{
		this.type = 48;
	}

	// Token: 0x04001C9D RID: 7325
	public bool sheathe;

	// Token: 0x04001C9E RID: 7326
	public bool autoResheathe;
}
