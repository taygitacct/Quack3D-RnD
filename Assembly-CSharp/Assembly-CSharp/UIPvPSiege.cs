using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000766 RID: 1894
public class UIPvPSiege : MonoBehaviour
{
	// Token: 0x06003704 RID: 14084 RVA: 0x00181644 File Offset: 0x0017F844
	public void Init()
	{
		if (Entities.Instance.me.teamID == 2)
		{
			for (int i = 0; i < this.SpawnIDs.Count; i++)
			{
				this.SiegeElements[i].spawn = Game.Instance.GetNpcSpawn(this.SpawnIDs[i]);
				this.SiegeElements[i].Init(this);
			}
			return;
		}
		for (int j = 0; j < this.SpawnIDs.Count; j++)
		{
			this.SiegeElements[j].spawn = Game.Instance.GetNpcSpawn(this.SpawnIDs[this.SpawnIDs.Count - 1 - j]);
			this.SiegeElements[j].Init(this);
		}
	}

	// Token: 0x040034E3 RID: 13539
	public List<int> SpawnIDs;

	// Token: 0x040034E4 RID: 13540
	public List<UIPvPSiegeElement> SiegeElements;

	// Token: 0x040034E5 RID: 13541
	public GameObject spriteBackground;

	// Token: 0x040034E6 RID: 13542
	public Color flashColor;

	// Token: 0x040034E7 RID: 13543
	public Color baseColor;

	// Token: 0x040034E8 RID: 13544
	public int numberFlashes;

	// Token: 0x040034E9 RID: 13545
	public GameObject spriteBackgroundFlash;

	// Token: 0x040034EA RID: 13546
	public float flashDuration;
}
