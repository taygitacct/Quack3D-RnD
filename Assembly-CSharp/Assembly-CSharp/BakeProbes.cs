using System;
using UnityEngine;

// Token: 0x02000063 RID: 99
public class BakeProbes : MonoBehaviour
{
	// Token: 0x0600025D RID: 605 RVA: 0x0000FB2C File Offset: 0x0000DD2C
	private void Awake()
	{
		BakeProbes bakeProbes = UnityEngine.Object.FindObjectOfType<BakeProbes>();
		if (bakeProbes.bakedProbes != null)
		{
			LightmapSettings.lightProbes = bakeProbes.bakedProbes;
		}
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0000FB58 File Offset: 0x0000DD58
	public void ResetProbes()
	{
		LightmapSettings.lightProbes = this.bakedProbes;
	}

	// Token: 0x040001D7 RID: 471
	public LightProbes bakedProbes;
}
