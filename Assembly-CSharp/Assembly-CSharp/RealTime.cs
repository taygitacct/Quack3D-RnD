using System;
using UnityEngine;

// Token: 0x02000205 RID: 517
public class RealTime : MonoBehaviour
{
	// Token: 0x170000CD RID: 205
	// (get) Token: 0x06000B2A RID: 2858 RVA: 0x0003FEFB File Offset: 0x0003E0FB
	public static float time
	{
		get
		{
			return Time.unscaledTime;
		}
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x06000B2B RID: 2859 RVA: 0x0003FF02 File Offset: 0x0003E102
	public static float deltaTime
	{
		get
		{
			return Time.unscaledDeltaTime;
		}
	}
}
