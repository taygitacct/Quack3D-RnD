using System;
using StatCurves;

// Token: 0x02000500 RID: 1280
public class ResponseItemLog : Response
{
	// Token: 0x060021B3 RID: 8627 RVA: 0x000CB26A File Offset: 0x000C946A
	public ResponseItemLog()
	{
		this.type = 10;
		this.cmd = 15;
	}

	// Token: 0x060021B4 RID: 8628 RVA: 0x000CB282 File Offset: 0x000C9482
	public ResponseItemLog(string start, RarityType rarity, string name, int count, string end)
	{
		this.type = 10;
		this.cmd = 15;
		this.start = start;
		this.rarity = rarity;
		this.name = name;
		this.count = count;
		this.end = end;
	}

	// Token: 0x04001E35 RID: 7733
	public string start;

	// Token: 0x04001E36 RID: 7734
	public string end;

	// Token: 0x04001E37 RID: 7735
	public string name;

	// Token: 0x04001E38 RID: 7736
	public RarityType rarity;

	// Token: 0x04001E39 RID: 7737
	public int count;
}
