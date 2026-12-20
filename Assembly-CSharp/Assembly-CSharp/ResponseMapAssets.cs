using System;
using System.Collections.Generic;

// Token: 0x02000522 RID: 1314
public class ResponseMapAssets : Response
{
	// Token: 0x060021E1 RID: 8673 RVA: 0x000CB829 File Offset: 0x000C9A29
	public ResponseMapAssets(List<MapAsset> mapAssets)
	{
		this.type = 46;
		this.cmd = 34;
		this.mapAssets = mapAssets;
	}

	// Token: 0x04001ED0 RID: 7888
	public List<MapAsset> mapAssets;
}
