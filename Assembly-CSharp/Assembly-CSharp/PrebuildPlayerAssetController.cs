using System;
using UnityEngine;

// Token: 0x02000262 RID: 610
public class PrebuildPlayerAssetController : PlayerAssetController
{
	// Token: 0x06001058 RID: 4184 RVA: 0x0005FB9C File Offset: 0x0005DD9C
	protected override void OnAssetUpdated(GameObject go)
	{
		this.IsAssetLoadComplete = true;
	}
}
