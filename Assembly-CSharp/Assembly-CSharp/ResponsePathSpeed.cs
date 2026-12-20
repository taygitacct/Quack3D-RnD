using System;

// Token: 0x0200053C RID: 1340
public class ResponsePathSpeed : Response
{
	// Token: 0x060021FF RID: 8703 RVA: 0x000CBA81 File Offset: 0x000C9C81
	public ResponsePathSpeed()
	{
	}

	// Token: 0x06002200 RID: 8704 RVA: 0x000CBA89 File Offset: 0x000C9C89
	public ResponsePathSpeed(int id, float speed)
	{
		this.type = 2;
		this.cmd = 2;
		this.ID = id;
		this.Speed = speed;
	}

	// Token: 0x04001F0D RID: 7949
	public int ID;

	// Token: 0x04001F0E RID: 7950
	public float Speed;
}
