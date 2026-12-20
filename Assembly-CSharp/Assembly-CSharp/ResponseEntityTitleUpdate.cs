using System;

// Token: 0x020004DE RID: 1246
public class ResponseEntityTitleUpdate : Response
{
	// Token: 0x0600217D RID: 8573 RVA: 0x000CADC0 File Offset: 0x000C8FC0
	public ResponseEntityTitleUpdate()
	{
		this.type = 17;
		this.cmd = 17;
	}

	// Token: 0x0600217E RID: 8574 RVA: 0x000CADD8 File Offset: 0x000C8FD8
	public ResponseEntityTitleUpdate(int entityID, int title, string titleName)
	{
		this.type = 17;
		this.cmd = 17;
		this.EntityID = entityID;
		this.Title = title;
		this.TitleName = titleName;
	}

	// Token: 0x04001DD6 RID: 7638
	public int EntityID;

	// Token: 0x04001DD7 RID: 7639
	public int Title;

	// Token: 0x04001DD8 RID: 7640
	public string TitleName;
}
