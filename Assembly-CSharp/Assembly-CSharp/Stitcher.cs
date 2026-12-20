using System;
using UnityEngine;

// Token: 0x0200071A RID: 1818
public class Stitcher
{
	// Token: 0x06003484 RID: 13444 RVA: 0x00171368 File Offset: 0x0016F568
	public GameObject Stitch(GameObject sourceClothing, GameObject targetAvatar)
	{
		TransformCatelog transformCatelog = new TransformCatelog(targetAvatar.transform);
		SkinnedMeshRenderer[] componentsInChildren = sourceClothing.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		GameObject gameObject = this.AddChild(sourceClothing, targetAvatar.transform);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			this.AddSkinnedMeshRenderer(skinnedMeshRenderer, gameObject).bones = this.TranslateTransforms(skinnedMeshRenderer.bones, transformCatelog);
		}
		return gameObject;
	}

	// Token: 0x06003485 RID: 13445 RVA: 0x001713C8 File Offset: 0x0016F5C8
	private GameObject AddChild(GameObject source, Transform parent)
	{
		return new GameObject(source.name)
		{
			transform = 
			{
				parent = parent,
				localPosition = source.transform.localPosition,
				localRotation = source.transform.localRotation,
				localScale = source.transform.localScale,
				localRotation = Quaternion.Euler(-90f, 0f, 0f)
			},
			layer = source.layer
		};
	}

	// Token: 0x06003486 RID: 13446 RVA: 0x00171459 File Offset: 0x0016F659
	private SkinnedMeshRenderer AddSkinnedMeshRenderer(SkinnedMeshRenderer source, GameObject parent)
	{
		SkinnedMeshRenderer skinnedMeshRenderer = parent.AddComponent<SkinnedMeshRenderer>();
		skinnedMeshRenderer.sharedMesh = source.sharedMesh;
		skinnedMeshRenderer.materials = source.sharedMaterials;
		return skinnedMeshRenderer;
	}

	// Token: 0x06003487 RID: 13447 RVA: 0x0017147C File Offset: 0x0016F67C
	private Transform[] TranslateTransforms(Transform[] sources, TransformCatelog transformCatelog)
	{
		Transform[] array = new Transform[sources.Length];
		for (int i = 0; i < sources.Length; i++)
		{
			array[i] = transformCatelog.Find(sources[i].name);
		}
		return array;
	}
}
