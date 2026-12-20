using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000295 RID: 661
[RequireComponent(typeof(BoxCollider))]
public class CullingVolume : MonoBehaviour
{
	// Token: 0x04000DF0 RID: 3568
	public List<Renderer> cullRenderers = new List<Renderer>();

	// Token: 0x04000DF1 RID: 3569
	public List<Light> cullLights = new List<Light>();
}
