using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200070D RID: 1805
public class OCCam : MonoBehaviour
{
	// Token: 0x06003452 RID: 13394 RVA: 0x0016FC81 File Offset: 0x0016DE81
	private void Awake()
	{
		this.RegionMap = new Dictionary<TextureCompositor.Region, GameObject>();
		this.RegionMap[TextureCompositor.Region.Full] = this.Full;
		this.RegionMap[TextureCompositor.Region.Armor] = this.Armor;
	}

	// Token: 0x06003453 RID: 13395 RVA: 0x0016FCB2 File Offset: 0x0016DEB2
	private void Start()
	{
	}

	// Token: 0x06003454 RID: 13396 RVA: 0x0016FCB4 File Offset: 0x0016DEB4
	private void Update()
	{
	}

	// Token: 0x04003211 RID: 12817
	public GameObject Full;

	// Token: 0x04003212 RID: 12818
	public GameObject Armor;

	// Token: 0x04003213 RID: 12819
	public Dictionary<TextureCompositor.Region, GameObject> RegionMap;
}
