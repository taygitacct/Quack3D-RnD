using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005EC RID: 1516
public class GenColliderMarker : MonoBehaviour
{
	// Token: 0x04002407 RID: 9223
	public List<Collider> generated = new List<Collider>();

	// Token: 0x04002408 RID: 9224
	public List<GameObject> children = new List<GameObject>();

	// Token: 0x04002409 RID: 9225
	public List<GameObject> visualizers = new List<GameObject>();

	// Token: 0x0400240A RID: 9226
	public Collider primary;
}
