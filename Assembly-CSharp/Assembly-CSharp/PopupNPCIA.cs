using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020001AA RID: 426
public class PopupNPCIA : MonoBehaviour
{
	// Token: 0x0600071F RID: 1823 RVA: 0x00022FE8 File Offset: 0x000211E8
	public void Start()
	{
		if (this.Apops != null && this.Apops.Count > 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(ResourceCache.Load<GameObject>("NPCPlate"), base.transform.position, Quaternion.identity);
			gameObject.name = "npcPlate";
			gameObject.transform.parent = base.transform.parent;
			gameObject.GetComponent<NPCIATrigger>().Init((from x in this.Apops
			select x.ID).ToList<int>(), this.Title, this.CameraSpot, this.FocusSpot, 0);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040005E9 RID: 1513
	public string Title;

	// Token: 0x040005EA RID: 1514
	public Transform CameraSpot;

	// Token: 0x040005EB RID: 1515
	public Transform FocusSpot;

	// Token: 0x040005EC RID: 1516
	public List<NPCIA> Apops;
}
