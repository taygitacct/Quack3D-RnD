using System;
using System.Collections.Generic;

// Token: 0x020004D7 RID: 1239
public class ResponseEntityClass : Response
{
	// Token: 0x06002171 RID: 8561 RVA: 0x000CABA9 File Offset: 0x000C8DA9
	public ResponseEntityClass()
	{
		this.type = 17;
		this.cmd = 6;
	}

	// Token: 0x06002172 RID: 8562 RVA: 0x000CABC0 File Offset: 0x000C8DC0
	public ResponseEntityClass(List<int> spells)
	{
		this.type = 17;
		this.cmd = 6;
		this.Spells = spells;
	}

	// Token: 0x04001DB7 RID: 7607
	public List<int> Spells;
}
