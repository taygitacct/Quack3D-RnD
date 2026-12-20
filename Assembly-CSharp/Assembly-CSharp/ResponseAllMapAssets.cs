using System;
using System.Collections.Generic;

// Token: 0x020004AD RID: 1197
public class ResponseAllMapAssets : Response
{
	// Token: 0x06002143 RID: 8515 RVA: 0x000CA613 File Offset: 0x000C8813
	public ResponseAllMapAssets(List<MapAsset> mapAssets)
	{
		this.type = 46;
		this.cmd = 40;
		this.mapAssets = mapAssets;
	}

	// Token: 0x04001CE7 RID: 7399
	public List<MapAsset> mapAssets;
}
