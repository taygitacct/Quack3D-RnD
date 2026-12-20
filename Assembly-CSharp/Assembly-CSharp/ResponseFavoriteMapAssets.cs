using System;
using System.Collections.Generic;

// Token: 0x020004E3 RID: 1251
public class ResponseFavoriteMapAssets : Response
{
	// Token: 0x06002183 RID: 8579 RVA: 0x000CAE34 File Offset: 0x000C9034
	public ResponseFavoriteMapAssets(List<MapAsset> mapAssets)
	{
		this.type = 46;
		this.cmd = 36;
		this.mapAssets = mapAssets;
	}

	// Token: 0x04001DE7 RID: 7655
	public List<MapAsset> mapAssets;
}
