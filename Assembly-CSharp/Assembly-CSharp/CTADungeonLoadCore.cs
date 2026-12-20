using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000CF RID: 207
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Dungeon Load")]
public class CTADungeonLoadCore : ClientTriggerActionCore
{
	// Token: 0x0600038A RID: 906 RVA: 0x000133D2 File Offset: 0x000115D2
	protected override void OnExecute()
	{
		UIDungeons.Load(this.DungeonIDs);
	}

	// Token: 0x040002F1 RID: 753
	[HideInInspector]
	public int ID;

	// Token: 0x040002F2 RID: 754
	[ReadOnly]
	public string UniqueID;

	// Token: 0x040002F3 RID: 755
	public List<int> DungeonIDs = new List<int>();
}
