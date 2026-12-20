using System;

// Token: 0x02000581 RID: 1409
public class ResponseSpeedrun : Response
{
	// Token: 0x0600226E RID: 8814 RVA: 0x000CD071 File Offset: 0x000CB271
	public ResponseSpeedrun(int type)
	{
		this.type = 7;
		if (type == 1)
		{
			this.cmd = 8;
			return;
		}
		this.cmd = 9;
	}
}
