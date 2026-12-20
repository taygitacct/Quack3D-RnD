using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000016 RID: 22
public class BoneCustomizer : MonoBehaviour
{
	// Token: 0x06000095 RID: 149 RVA: 0x00006914 File Offset: 0x00004B14
	public void GetBonePairs()
	{
		this.bonePairs.Clear();
		foreach (Transform transform in this.rootBone.GetComponentsInChildren<Transform>())
		{
			this.bonePairs.Add(new BonePair
			{
				boneTransform = transform,
				bone = new Bone
				{
					pos = transform.localPosition,
					rot = transform.localEulerAngles,
					scale = transform.localScale
				}
			});
		}
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00006990 File Offset: 0x00004B90
	public void RestoreDefaults()
	{
		this.anim = this.rootBone.GetComponentInParent<Animator>();
		this.controller = this.anim.runtimeAnimatorController;
		this.anim.runtimeAnimatorController = null;
		this.TotalRootAdjustment = Vector3.zero;
		foreach (BonePair bonePair in this.bonePairs)
		{
			if (bonePair.boneTransform)
			{
				bonePair.boneTransform.localPosition = bonePair.bone.pos;
				bonePair.boneTransform.localEulerAngles = bonePair.bone.rot;
				bonePair.boneTransform.localScale = bonePair.bone.scale;
			}
		}
		this.anim.runtimeAnimatorController = this.controller;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00006A78 File Offset: 0x00004C78
	private void Awake()
	{
		this.anim = this.rootBone.GetComponentInParent<Animator>();
		this.controller = this.anim.runtimeAnimatorController;
		if (this.bonePairs == null || this.bonePairs.Count == 0)
		{
			if (this.rootBone)
			{
				if (this.rootBone.GetComponentInParent<Animator>())
				{
					this.anim.runtimeAnimatorController = null;
					this.GetBonePairs();
					this.anim.runtimeAnimatorController = this.controller;
				}
			}
			else
			{
				Debug.LogError("Bonepairs are not assigned and Rootbone is unavailable");
				UnityEngine.Object.Destroy(this);
			}
		}
		foreach (BonePair bonePair in this.bonePairs)
		{
			if (!this.boneDefaults.ContainsKey(bonePair.boneTransform))
			{
				this.boneDefaults.Add(bonePair.boneTransform, new Bone
				{
					pos = bonePair.boneTransform.localPosition,
					rot = bonePair.boneTransform.localEulerAngles,
					scale = bonePair.boneTransform.localScale
				});
			}
			if (bonePair.boneTransform.name != null && !this.boneDictionary.ContainsKey(bonePair.boneTransform.name) && !this.boneDictionary.ContainsValue(bonePair.boneTransform))
			{
				this.boneDictionary.Add(bonePair.boneTransform.name, bonePair.boneTransform);
			}
		}
		for (int i = 0; i < this.boneAdjustmentPresets.Count; i++)
		{
			int index = 0;
			while (i < this.boneAdjustmentPresets.Count)
			{
				if (!this.boneadjustWeightDictionary.ContainsKey(this.boneAdjustmentPresets[i].boneAdjustments[index]))
				{
					this.boneadjustWeightDictionary.Add(this.boneAdjustmentPresets[i].boneAdjustments[index], this.boneAdjustmentPresets[i].boneAdjustments[index].amount);
				}
				i++;
			}
		}
		this.boneScale_Total = new Dictionary<Transform, Vector3>();
		this.bonePosition_Total = new Dictionary<Transform, Vector3>();
		this.boneRotation_Total = new Dictionary<Transform, Vector3>();
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00006CB8 File Offset: 0x00004EB8
	private float GetBoneAdjustmentWeight(BoneAdjust boneAdjust)
	{
		if (!this.boneadjustWeightDictionary.ContainsKey(boneAdjust))
		{
			float amount = boneAdjust.amount;
			this.boneadjustWeightDictionary.Add(boneAdjust, amount);
		}
		return this.boneadjustWeightDictionary[boneAdjust];
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00006CF3 File Offset: 0x00004EF3
	public void ValueUpdate(float value, BoneAdjust boneAdjust)
	{
		this.refreshValues = true;
		this.boneadjustWeightDictionary[boneAdjust] = value;
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00006D0C File Offset: 0x00004F0C
	private void LateUpdate()
	{
		if (!this.update)
		{
			if (this.rootBone && this.TotalRootAdjustment != Vector3.zero)
			{
				this.rootBone.localPosition = this.boneDefaults[this.rootBone].pos + this.TotalRootAdjustment;
			}
			return;
		}
		if (this.boneAdjustmentPresets == null || this.boneAdjustmentPresets.Count == 0)
		{
			return;
		}
		if (this.boneDictionary == null || this.boneDictionary.Count == 0)
		{
			this.update = false;
			return;
		}
		if (this.apply)
		{
			this.anim.runtimeAnimatorController = null;
		}
		if (this.refreshValues)
		{
			this.boneScale_Total.Clear();
			this.bonePosition_Total.Clear();
			this.boneRotation_Total.Clear();
			this.TotalRootAdjustment = Vector3.zero;
			foreach (BoneAdjustmentPresets boneAdjustmentPresets in this.boneAdjustmentPresets)
			{
				foreach (BoneAdjust boneAdjust in boneAdjustmentPresets.boneAdjustments)
				{
					foreach (BoneFrame boneFrame in boneAdjust.boneFrames)
					{
						if (!string.IsNullOrEmpty(boneFrame.boneName) && this.boneDictionary.ContainsKey(boneFrame.boneName))
						{
							if (boneFrame.useScale)
							{
								if (this.boneScale_Total.ContainsKey(this.boneDictionary[boneFrame.boneName]))
								{
									Dictionary<Transform, Vector3> dictionary = this.boneScale_Total;
									Transform key = this.boneDictionary[boneFrame.boneName];
									dictionary[key] += Vector3.Lerp(boneFrame.minScale, boneFrame.maxScale, this.GetBoneAdjustmentWeight(boneAdjust));
								}
								else
								{
									this.boneScale_Total.Add(this.boneDictionary[boneFrame.boneName], Vector3.Lerp(boneFrame.minScale, boneFrame.maxScale, this.GetBoneAdjustmentWeight(boneAdjust)));
								}
							}
							if (boneFrame.usePos)
							{
								if (this.bonePosition_Total.ContainsKey(this.boneDictionary[boneFrame.boneName]))
								{
									Dictionary<Transform, Vector3> dictionary = this.bonePosition_Total;
									Transform key = this.boneDictionary[boneFrame.boneName];
									dictionary[key] += Vector3.Lerp(boneFrame.minPos, boneFrame.maxPos, this.GetBoneAdjustmentWeight(boneAdjust));
								}
								else
								{
									this.bonePosition_Total.Add(this.boneDictionary[boneFrame.boneName], Vector3.Lerp(boneFrame.minPos, boneFrame.maxPos, this.GetBoneAdjustmentWeight(boneAdjust)));
								}
								if (this.boneDictionary[boneFrame.boneName] == this.rootBone)
								{
									this.TotalRootAdjustment += Vector3.Lerp(boneFrame.minPos, boneFrame.maxPos, this.GetBoneAdjustmentWeight(boneAdjust));
								}
							}
							if (boneFrame.useRot)
							{
								if (this.boneRotation_Total.ContainsKey(this.boneDictionary[boneFrame.boneName]))
								{
									Dictionary<Transform, Vector3> dictionary = this.boneRotation_Total;
									Transform key = this.boneDictionary[boneFrame.boneName];
									dictionary[key] += Vector3.Lerp(boneFrame.minRot, boneFrame.maxRot, this.GetBoneAdjustmentWeight(boneAdjust));
								}
								else
								{
									this.boneRotation_Total.Add(this.boneDictionary[boneFrame.boneName], Vector3.Lerp(boneFrame.minRot, boneFrame.maxRot, this.GetBoneAdjustmentWeight(boneAdjust)));
								}
							}
						}
					}
				}
			}
			this.refreshValues = false;
		}
		foreach (KeyValuePair<Transform, Vector3> keyValuePair in this.boneScale_Total)
		{
			keyValuePair.Key.localScale = this.boneDefaults[keyValuePair.Key].scale + keyValuePair.Value;
		}
		foreach (KeyValuePair<Transform, Vector3> keyValuePair2 in this.bonePosition_Total)
		{
			keyValuePair2.Key.localPosition = this.boneDefaults[keyValuePair2.Key].pos + keyValuePair2.Value;
		}
		foreach (KeyValuePair<Transform, Vector3> keyValuePair3 in this.boneRotation_Total)
		{
			if (this.boneDefaults[keyValuePair3.Key].HasRotationAnims)
			{
				Quaternion rhs = Quaternion.Euler(keyValuePair3.Value);
				keyValuePair3.Key.localRotation *= rhs;
			}
			else
			{
				Vector3 localEulerAngles = this.boneDefaults[keyValuePair3.Key].rot - keyValuePair3.Value;
				keyValuePair3.Key.localEulerAngles = localEulerAngles;
			}
		}
		if (this.preserveScales != null && this.preserveScales.Count > 0)
		{
			foreach (Transform transform in this.preserveScales)
			{
				Transform parent = transform.parent;
				UnityEngine.Object obj = new GameObject(transform.name + " Dummy");
				if (this.boneScale_Total.ContainsKey(transform))
				{
					transform.localScale = this.boneDefaults[transform].scale + this.boneScale_Total[transform];
				}
				else
				{
					transform.localScale = this.boneDefaults[transform].scale;
				}
				transform.SetParent(parent);
				UnityEngine.Object.Destroy(obj);
			}
		}
		if (this.apply)
		{
			this.anim.runtimeAnimatorController = this.controller;
			this.update = false;
			this.apply = false;
		}
	}

	// Token: 0x04000084 RID: 132
	public bool update;

	// Token: 0x04000085 RID: 133
	public bool apply;

	// Token: 0x04000086 RID: 134
	public List<BoneAdjustmentPresets> boneAdjustmentPresets = new List<BoneAdjustmentPresets>();

	// Token: 0x04000087 RID: 135
	[HideInInspector]
	public bool refreshValues = true;

	// Token: 0x04000088 RID: 136
	[HideInInspector]
	public List<BonePair> bonePairs = new List<BonePair>();

	// Token: 0x04000089 RID: 137
	public Transform rootBone;

	// Token: 0x0400008A RID: 138
	public List<Transform> preserveScales = new List<Transform>();

	// Token: 0x0400008B RID: 139
	private Dictionary<Transform, Bone> boneDefaults = new Dictionary<Transform, Bone>();

	// Token: 0x0400008C RID: 140
	private Dictionary<string, Transform> boneDictionary = new Dictionary<string, Transform>();

	// Token: 0x0400008D RID: 141
	private Vector3 TotalRootAdjustment = Vector3.zero;

	// Token: 0x0400008E RID: 142
	private Dictionary<Transform, Vector3> boneScale_Total = new Dictionary<Transform, Vector3>();

	// Token: 0x0400008F RID: 143
	private Dictionary<Transform, Vector3> bonePosition_Total = new Dictionary<Transform, Vector3>();

	// Token: 0x04000090 RID: 144
	private Dictionary<Transform, Vector3> boneRotation_Total = new Dictionary<Transform, Vector3>();

	// Token: 0x04000091 RID: 145
	private Animator anim;

	// Token: 0x04000092 RID: 146
	private RuntimeAnimatorController controller;

	// Token: 0x04000093 RID: 147
	private Dictionary<BoneAdjust, float> boneadjustWeightDictionary = new Dictionary<BoneAdjust, float>();
}
