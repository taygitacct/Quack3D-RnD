using System;

// Token: 0x020004A6 RID: 1190
public class ResponseAddMapEntity : Response
{
	// Token: 0x0600213B RID: 8507 RVA: 0x000CA4DF File Offset: 0x000C86DF
	public ResponseAddMapEntity(ComMapEntity Entity, ComMachine comMachine)
	{
		this.type = 46;
		this.cmd = 26;
		this.Entity = Entity;
		this.comMachine = comMachine;
	}

	// Token: 0x04001CD5 RID: 7381
	public ComMapEntity Entity;

	// Token: 0x04001CD6 RID: 7382
	public ComMachine comMachine;
}
