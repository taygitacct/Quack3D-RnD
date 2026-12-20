using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001AF RID: 431
public class UniqueID : MonoBehaviour
{
	// Token: 0x0600072F RID: 1839 RVA: 0x000232FD File Offset: 0x000214FD
	private void Awake()
	{
		if (!UniqueID.map.ContainsKey(this.UniqueId))
		{
			UniqueID.map.Add(this.UniqueId, base.gameObject);
		}
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x00023327 File Offset: 0x00021527
	private void OnDestroy()
	{
		if (UniqueID.map.ContainsKey(this.UniqueId))
		{
			UniqueID.map.Remove(this.UniqueId);
		}
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x0002334C File Offset: 0x0002154C
	public static GameObject Get(string id)
	{
		if (UniqueID.map.ContainsKey(id))
		{
			return UniqueID.map[id];
		}
		return null;
	}

	// Token: 0x040005F5 RID: 1525
	[ReadOnly]
	public string UniqueId;

	// Token: 0x040005F6 RID: 1526
	private static Dictionary<string, GameObject> map = new Dictionary<string, GameObject>();
}
