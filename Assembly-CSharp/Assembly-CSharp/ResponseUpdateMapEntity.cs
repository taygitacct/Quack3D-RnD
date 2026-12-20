using System;

// Token: 0x02000570 RID: 1392
public class ResponseUpdateMapEntity : Response
{
	// Token: 0x06002243 RID: 8771 RVA: 0x000CC078 File Offset: 0x000CA278
	public ResponseUpdateMapEntity(ComMapEntity Entity)
	{
		this.type = 46;
		this.cmd = 30;
		this.Entity = Entity;
	}

	// Token: 0x04001F90 RID: 8080
	public ComMapEntity Entity;
}
