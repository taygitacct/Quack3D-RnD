using System;
using UnityEngine;

// Token: 0x0200020C RID: 524
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Snapshot Point")]
public class UISnapshotPoint : MonoBehaviour
{
	// Token: 0x06000BC2 RID: 3010 RVA: 0x00045290 File Offset: 0x00043490
	private void Start()
	{
		if (base.tag != "EditorOnly")
		{
			base.tag = "EditorOnly";
		}
	}

	// Token: 0x04000937 RID: 2359
	public bool isOrthographic = true;

	// Token: 0x04000938 RID: 2360
	public float nearClip = -100f;

	// Token: 0x04000939 RID: 2361
	public float farClip = 100f;

	// Token: 0x0400093A RID: 2362
	[Range(10f, 80f)]
	public int fieldOfView = 35;

	// Token: 0x0400093B RID: 2363
	public float orthoSize = 30f;

	// Token: 0x0400093C RID: 2364
	public Texture2D thumbnail;
}
