using System;
using UnityEngine;

// Token: 0x02000017 RID: 23
[Serializable]
public class BoneFrame
{
	// Token: 0x04000094 RID: 148
	public string boneName;

	// Token: 0x04000095 RID: 149
	[HideInInspector]
	public Transform boneTransform;

	// Token: 0x04000096 RID: 150
	public bool usePos;

	// Token: 0x04000097 RID: 151
	public Vector3 minPos;

	// Token: 0x04000098 RID: 152
	public Vector3 maxPos;

	// Token: 0x04000099 RID: 153
	public bool useScale;

	// Token: 0x0400009A RID: 154
	public Vector3 minScale;

	// Token: 0x0400009B RID: 155
	public Vector3 maxScale;

	// Token: 0x0400009C RID: 156
	public bool useRot;

	// Token: 0x0400009D RID: 157
	public Vector3 minRot;

	// Token: 0x0400009E RID: 158
	public Vector3 maxRot;
}
