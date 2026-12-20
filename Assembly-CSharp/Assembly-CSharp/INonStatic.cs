using System;
using UnityEngine;

// Token: 0x020000F1 RID: 241
public interface INonStatic
{
	// Token: 0x1700003C RID: 60
	// (get) Token: 0x060003F8 RID: 1016
	// (set) Token: 0x060003F9 RID: 1017
	Transform transformParent { get; set; }

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x060003FA RID: 1018
	// (set) Token: 0x060003FB RID: 1019
	Transform parent { get; set; }

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x060003FC RID: 1020
	Transform Target { get; }
}
