using System;
using UnityEngine;

// Token: 0x020002CC RID: 716
public class WaterSampler : MonoBehaviour
{
	// Token: 0x04001015 RID: 4117
	[HideInInspector]
	public FogMode fogMode = FogMode.Linear;

	// Token: 0x04001016 RID: 4118
	[HideInInspector]
	public Color fogColor;

	// Token: 0x04001017 RID: 4119
	[HideInInspector]
	public float fogDensity = 0.01f;

	// Token: 0x04001018 RID: 4120
	[HideInInspector]
	public float fogNearDistance = -40f;

	// Token: 0x04001019 RID: 4121
	[HideInInspector]
	public float fogFarDistance = 75f;
}
