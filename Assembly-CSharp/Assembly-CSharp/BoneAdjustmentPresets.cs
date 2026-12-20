using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000015 RID: 21
[CreateAssetMenu(fileName = "Bone Adjustment Presets")]
public class BoneAdjustmentPresets : ScriptableObject
{
	// Token: 0x04000083 RID: 131
	public List<BoneAdjust> boneAdjustments = new List<BoneAdjust>();
}
