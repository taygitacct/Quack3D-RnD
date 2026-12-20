using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000042 RID: 66
public class Utility
{
	// Token: 0x060001CD RID: 461 RVA: 0x0000D3AF File Offset: 0x0000B5AF
	public static IEnumerator GetTexture(string id, string url, Action<Texture> callback)
	{
		if (Utility._textures.ContainsKey(id))
		{
			callback(Utility._textures[id]);
			yield break;
		}
		UnityWebRequest www = UnityWebRequestTexture.GetTexture(url);
		yield return www.SendWebRequest();
		if (www.responseCode != 200L)
		{
			Debug.Log(www.error);
		}
		else
		{
			Texture content = DownloadHandlerTexture.GetContent(www);
			callback(content);
		}
		yield break;
	}

	// Token: 0x04000172 RID: 370
	private static Dictionary<string, Texture> _textures = new Dictionary<string, Texture>();
}
