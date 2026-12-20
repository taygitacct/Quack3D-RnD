using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200027F RID: 639
public class InstantiateController
{
	// Token: 0x060011D5 RID: 4565 RVA: 0x00067E90 File Offset: 0x00066090
	public static Transform[] TranslateTransforms(Transform[] sources, TransformCatelog transformCatelog, Mesh sharedMesh = null)
	{
		Transform[] array = new Transform[sources.Length];
		bool[] array2 = null;
		for (int i = 0; i < sources.Length; i++)
		{
			if (!(sources[i] == null))
			{
				array[i] = transformCatelog.Find(sources[i].name);
				if (array[i] == null && sharedMesh != null && sharedMesh.isReadable)
				{
					if (array2 == null)
					{
						array2 = InstantiateController.FindWeightedBones(sharedMesh.boneWeights, sources.Length);
					}
					if (array2[i])
					{
						array[i] = InstantiateController.CopyBone(sources[i], transformCatelog);
					}
				}
			}
		}
		return array;
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x00067F14 File Offset: 0x00066114
	private static Transform CopyBone(Transform source, TransformCatelog transformCatelog)
	{
		List<Transform> list = new List<Transform>();
		Transform transform = null;
		Transform transform2 = source;
		while (transform2 != null)
		{
			transform = transformCatelog.Find(transform2.name);
			if (transform != null)
			{
				break;
			}
			list.Add(transform2);
			transform2 = transform2.parent;
		}
		if (transform == null)
		{
			return null;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			Transform transform3 = list[i];
			Transform transform4 = new GameObject(transform3.name).transform;
			transform4.SetParent(transform, false);
			transform4.localPosition = transform3.localPosition;
			transform4.localRotation = transform3.localRotation;
			transform4.localScale = transform3.localScale;
			transformCatelog[transform3.name] = transform4;
			transform = transform4;
		}
		return transform;
	}

	// Token: 0x060011D7 RID: 4567 RVA: 0x00067FDC File Offset: 0x000661DC
	private static bool[] FindWeightedBones(BoneWeight[] boneWeights, int boneCount)
	{
		bool[] array = new bool[boneCount];
		foreach (BoneWeight boneWeight in boneWeights)
		{
			if (boneWeight.weight0 > 0f && boneWeight.boneIndex0 < boneCount)
			{
				array[boneWeight.boneIndex0] = true;
			}
			if (boneWeight.weight1 > 0f && boneWeight.boneIndex1 < boneCount)
			{
				array[boneWeight.boneIndex1] = true;
			}
			if (boneWeight.weight2 > 0f && boneWeight.boneIndex2 < boneCount)
			{
				array[boneWeight.boneIndex2] = true;
			}
			if (boneWeight.weight3 > 0f && boneWeight.boneIndex3 < boneCount)
			{
				array[boneWeight.boneIndex3] = true;
			}
		}
		return array;
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x00068098 File Offset: 0x00066298
	public static GameObject InstantiateMeshLinkBones(GameObject source, Transform currentAsset, TransformCatelog boneCatelog)
	{
		SkinnedMeshRenderer skinnedMeshRenderer = source.GetComponentsInChildren<SkinnedMeshRenderer>(true)[0];
		GameObject gameObject = new GameObject(skinnedMeshRenderer.name);
		gameObject.transform.localRotation = skinnedMeshRenderer.transform.localRotation;
		gameObject.transform.SetParent(currentAsset, false);
		SkinnedMeshRenderer skinnedMeshRenderer2 = gameObject.AddComponent<SkinnedMeshRenderer>();
		skinnedMeshRenderer2.sharedMesh = skinnedMeshRenderer.sharedMesh;
		skinnedMeshRenderer2.materials = skinnedMeshRenderer.sharedMaterials;
		skinnedMeshRenderer2.bones = InstantiateController.TranslateTransforms(skinnedMeshRenderer.bones, boneCatelog, skinnedMeshRenderer.sharedMesh);
		return gameObject;
	}

	// Token: 0x060011D9 RID: 4569 RVA: 0x00068114 File Offset: 0x00066314
	public static GameObject[] InstantiateAllMeshLinkBones(GameObject source, Transform currentAsset, TransformCatelog boneCatelog)
	{
		SkinnedMeshRenderer[] componentsInChildren = source.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		GameObject[] array = new GameObject[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			GameObject gameObject = new GameObject(componentsInChildren[i].name);
			gameObject.transform.localRotation = componentsInChildren[i].transform.localRotation;
			gameObject.transform.SetParent(currentAsset, false);
			SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			skinnedMeshRenderer.sharedMesh = componentsInChildren[i].sharedMesh;
			skinnedMeshRenderer.materials = componentsInChildren[i].sharedMaterials;
			skinnedMeshRenderer.bones = InstantiateController.TranslateTransforms(componentsInChildren[i].bones, boneCatelog, componentsInChildren[i].sharedMesh);
			skinnedMeshRenderer.rootBone = skinnedMeshRenderer.transform.parent;
			array[i] = gameObject;
		}
		return array;
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x000681CC File Offset: 0x000663CC
	public static GameObject[] InstantiateWithChildrenAndLinkBones(GameObject source, Transform parent, TransformCatelog boneCatelog)
	{
		Renderer[] componentsInChildren = source.GetComponentsInChildren<Renderer>(true);
		GameObject[] array = new GameObject[componentsInChildren.Length];
		List<string> list = new List<string>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Renderer renderer = componentsInChildren[i];
			if (renderer.GetType() != typeof(SkinnedMeshRenderer))
			{
				if (boneCatelog.ContainsKey(renderer.transform.parent.name))
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(renderer.gameObject);
					gameObject.transform.SetParent(boneCatelog[renderer.transform.parent.name], false);
					array[i] = gameObject;
				}
			}
			else if (!list.Contains(renderer.gameObject.name))
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(renderer.gameObject);
				SkinnedMeshRenderer component = gameObject2.GetComponent<SkinnedMeshRenderer>();
				component.bones = InstantiateController.TranslateTransforms(component.bones, boneCatelog, component.sharedMesh);
				component.updateWhenOffscreen = false;
				if (component.rootBone == null)
				{
					component.rootBone = parent;
				}
				else
				{
					component.rootBone = boneCatelog.Find(component.rootBone.name);
				}
				component.transform.SetParent(parent, false);
				component.quality = SkinQuality.Bone4;
				foreach (Renderer renderer2 in gameObject2.GetComponentsInChildren<Renderer>())
				{
					if (renderer2 != component)
					{
						renderer2.transform.localPosition = Vector3.zero;
						renderer2.transform.localRotation = Quaternion.identity;
						list.Add(renderer2.name);
					}
				}
				array[i] = component.gameObject;
			}
		}
		return array;
	}
}
