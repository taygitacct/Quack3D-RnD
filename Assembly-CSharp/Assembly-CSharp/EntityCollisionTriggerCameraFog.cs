using System;
using UnityEngine;

// Token: 0x02000067 RID: 103
public class EntityCollisionTriggerCameraFog : EntityCollisionTrigger
{
	// Token: 0x040001E6 RID: 486
	public float LerpTime = 1f;

	// Token: 0x040001E7 RID: 487
	public bool Fog;

	// Token: 0x040001E8 RID: 488
	public FogMode FogMode;

	// Token: 0x040001E9 RID: 489
	public Color FogColor;

	// Token: 0x040001EA RID: 490
	public float FogDensity;

	// Token: 0x040001EB RID: 491
	public float FogStartDistance;

	// Token: 0x040001EC RID: 492
	public float FogEndDistance;
}
