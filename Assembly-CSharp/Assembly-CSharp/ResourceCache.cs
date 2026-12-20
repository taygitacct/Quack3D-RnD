using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000264 RID: 612
public class ResourceCache
{
	// Token: 0x0600105C RID: 4188 RVA: 0x0005FBC0 File Offset: 0x0005DDC0
	public static void InitAssets()
	{
		foreach (string text in ResourceCache.assets)
		{
			ResourceCache.map[text] = Resources.Load(text);
		}
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x0005FC1C File Offset: 0x0005DE1C
	public static T Load<T>(string asset) where T : UnityEngine.Object
	{
		if (ResourceCache.map.ContainsKey(asset))
		{
			return (T)((object)ResourceCache.map[asset]);
		}
		return default(T);
	}

	// Token: 0x04000C0D RID: 3085
	public static Dictionary<string, UnityEngine.Object> map = new Dictionary<string, UnityEngine.Object>();

	// Token: 0x04000C0E RID: 3086
	public static List<string> assets = new List<string>
	{
		"PopupIA",
		"NPCPlate",
		"Materials/Spell_CircleTelegraph_Material",
		"Materials/Spell_RectTelegraph_Material"
	};
}
