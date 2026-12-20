using System;
using UnityEngine;

// Token: 0x02000263 RID: 611
public class PrebuildNPCAssetController : NPCAssetController
{
	// Token: 0x0600105A RID: 4186 RVA: 0x0005FBAD File Offset: 0x0005DDAD
	protected override void OnAssetUpdated(GameObject go)
	{
		this.IsAssetLoadComplete = true;
	}
}
