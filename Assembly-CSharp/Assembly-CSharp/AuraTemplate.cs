using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020002DB RID: 731
public class AuraTemplate
{
	// Token: 0x170002AA RID: 682
	// (get) Token: 0x060015EE RID: 5614 RVA: 0x000877AC File Offset: 0x000859AC
	[JsonIgnore]
	public int tickCount
	{
		get
		{
			return Mathf.FloorToInt(this.duration / this.tickRate);
		}
	}

	// Token: 0x040010B9 RID: 4281
	public List<int> actionIDs = new List<int>();

	// Token: 0x040010BA RID: 4282
	public List<AoeShape> aoes = new List<AoeShape>();

	// Token: 0x040010BB RID: 4283
	public float tickRate;

	// Token: 0x040010BC RID: 4284
	public float duration;

	// Token: 0x040010BD RID: 4285
	public int maxCount = int.MaxValue;

	// Token: 0x040010BE RID: 4286
	public int maxHits = int.MaxValue;
}
