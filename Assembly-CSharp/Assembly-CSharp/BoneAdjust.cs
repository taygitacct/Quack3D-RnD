using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200001A RID: 26
[Serializable]
public class BoneAdjust
{
	// Token: 0x040000A5 RID: 165
	public string name;

	// Token: 0x040000A6 RID: 166
	[Range(0f, 1f)]
	public float amount;

	// Token: 0x040000A7 RID: 167
	public List<BoneFrame> boneFrames;
}
