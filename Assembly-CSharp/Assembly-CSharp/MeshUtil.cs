using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200070B RID: 1803
public static class MeshUtil
{
	// Token: 0x06003442 RID: 13378 RVA: 0x0016EE8C File Offset: 0x0016D08C
	public static SkinnedMeshRenderer CombineMesh(GameObject subject, SkinnedMeshRenderer[] allsmr, Transform rootBone = null, bool destroyImmediate = false)
	{
		if (allsmr.Length == 0)
		{
			throw new Exception("Mesh List is empty");
		}
		Transform transform = subject.transform;
		Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
		Dictionary<int, List<int>> boneMap = new Dictionary<int, List<int>>();
		int num = 0;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in allsmr)
		{
			num += skinnedMeshRenderer.sharedMesh.vertexCount;
		}
		List<Transform> list = new List<Transform>();
		List<Matrix4x4> list2 = new List<Matrix4x4>();
		BoneWeight[] array = new BoneWeight[num];
		int num2 = 0;
		List<CombineInstance> list3 = new List<CombineInstance>();
		List<Material> list4 = new List<Material>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer2 in allsmr)
		{
			Transform[] bones = skinnedMeshRenderer2.bones;
			int[] array2 = new int[bones.Length];
			CombineInstance item = default(CombineInstance);
			item.mesh = skinnedMeshRenderer2.sharedMesh;
			item.transform = worldToLocalMatrix * skinnedMeshRenderer2.transform.localToWorldMatrix;
			Matrix4x4 inverse = item.transform.inverse;
			Matrix4x4[] bindposes = skinnedMeshRenderer2.sharedMesh.bindposes;
			BoneWeight[] boneWeights = skinnedMeshRenderer2.sharedMesh.boneWeights;
			bool[] array3 = null;
			bool flag = false;
			for (int j = 0; j < bones.Length; j++)
			{
				if (bones[j] == null || j >= bindposes.Length)
				{
					if (array3 == null)
					{
						array3 = MeshUtil.FindWeightedBones(boneWeights, bones.Length);
					}
					if (array3[j])
					{
						throw new Exception(string.Concat(new string[]
						{
							"'",
							skinnedMeshRenderer2.name,
							"' bone ",
							j.ToString(),
							" is missing or has no bind pose but has vertex weights"
						}));
					}
					array2[j] = -1;
					flag = true;
				}
				else
				{
					array2[j] = MeshUtil.FindOrAddBone(boneMap, list, list2, bones[j], bindposes[j] * inverse);
				}
			}
			if (flag)
			{
				for (int k = 0; k < bones.Length; k++)
				{
					if (array2[k] == -1)
					{
						array2[k] = 0;
					}
				}
			}
			foreach (BoneWeight boneWeight in boneWeights)
			{
				BoneWeight boneWeight2 = boneWeight;
				boneWeight2.boneIndex0 = array2[boneWeight.boneIndex0];
				boneWeight2.boneIndex1 = array2[boneWeight.boneIndex1];
				boneWeight2.boneIndex2 = array2[boneWeight.boneIndex2];
				boneWeight2.boneIndex3 = array2[boneWeight.boneIndex3];
				array[num2] = boneWeight2;
				num2++;
			}
			for (int m = 0; m < skinnedMeshRenderer2.sharedMesh.subMeshCount; m++)
			{
				item.subMeshIndex = m;
				list3.Add(item);
			}
			foreach (Material item2 in skinnedMeshRenderer2.sharedMaterials)
			{
				if (!list4.Contains(item2))
				{
					list4.Add(item2);
				}
			}
		}
		GameObject gameObject = new GameObject("Model");
		gameObject.transform.parent = transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.layer = subject.layer;
		SkinnedMeshRenderer skinnedMeshRenderer3 = gameObject.AddComponent<SkinnedMeshRenderer>();
		skinnedMeshRenderer3.shadowCastingMode = ShadowCastingMode.On;
		skinnedMeshRenderer3.receiveShadows = true;
		skinnedMeshRenderer3.quality = SkinQuality.Bone4;
		skinnedMeshRenderer3.sharedMesh = new Mesh();
		skinnedMeshRenderer3.sharedMesh.CombineMeshes(list3.ToArray());
		skinnedMeshRenderer3.bones = list.ToArray();
		skinnedMeshRenderer3.sharedMesh.bindposes = list2.ToArray();
		skinnedMeshRenderer3.sharedMesh.boneWeights = array;
		if (list4.Count > 0)
		{
			skinnedMeshRenderer3.sharedMaterial = list4[0];
		}
		skinnedMeshRenderer3.sharedMesh.RecalculateBounds();
		if (rootBone != null)
		{
			skinnedMeshRenderer3.rootBone = rootBone;
		}
		skinnedMeshRenderer3.localBounds = MeshUtil.BoundsFromPieces(allsmr, (rootBone != null) ? rootBone : gameObject.transform);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer4 in allsmr)
		{
			if (destroyImmediate)
			{
				UnityEngine.Object.DestroyImmediate(skinnedMeshRenderer4.gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(skinnedMeshRenderer4.gameObject);
			}
		}
		return skinnedMeshRenderer3;
	}

	// Token: 0x06003443 RID: 13379 RVA: 0x0016F2AC File Offset: 0x0016D4AC
	private static int FindOrAddBone(Dictionary<int, List<int>> boneMap, List<Transform> totalBones, List<Matrix4x4> totalBindPoses, Transform bone, Matrix4x4 bindpose)
	{
		int instanceID = bone.GetInstanceID();
		List<int> list;
		if (!boneMap.TryGetValue(instanceID, out list))
		{
			list = new List<int>();
			boneMap.Add(instanceID, list);
		}
		foreach (int num in list)
		{
			if (MeshUtil.BindposesMatch(totalBindPoses[num], bindpose))
			{
				return num;
			}
		}
		totalBones.Add(bone);
		totalBindPoses.Add(bindpose);
		list.Add(totalBones.Count - 1);
		return totalBones.Count - 1;
	}

	// Token: 0x06003444 RID: 13380 RVA: 0x0016F350 File Offset: 0x0016D550
	private static Bounds BoundsFromPieces(IEnumerable<SkinnedMeshRenderer> pieces, Transform boundsSpace)
	{
		Matrix4x4 worldToLocalMatrix = boundsSpace.worldToLocalMatrix;
		Bounds result = default(Bounds);
		bool flag = false;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in pieces)
		{
			Bounds bounds = skinnedMeshRenderer.localBounds;
			Transform transform = (skinnedMeshRenderer.rootBone != null) ? skinnedMeshRenderer.rootBone : skinnedMeshRenderer.transform;
			if (bounds.extents == Vector3.zero)
			{
				bounds = skinnedMeshRenderer.sharedMesh.bounds;
				transform = skinnedMeshRenderer.transform;
			}
			Matrix4x4 matrix4x = worldToLocalMatrix * transform.localToWorldMatrix;
			Vector3 center = bounds.center;
			Vector3 extents = bounds.extents;
			for (int i = 0; i < 8; i++)
			{
				Vector3 point = center + new Vector3(((i & 1) == 0) ? (-extents.x) : extents.x, ((i & 2) == 0) ? (-extents.y) : extents.y, ((i & 4) == 0) ? (-extents.z) : extents.z);
				Vector3 vector = matrix4x.MultiplyPoint3x4(point);
				if (flag)
				{
					result.Encapsulate(vector);
				}
				else
				{
					result = new Bounds(vector, Vector3.zero);
					flag = true;
				}
			}
		}
		float num = Mathf.Max(result.size.x, Mathf.Max(result.size.y, result.size.z));
		result.Expand(num * 0.2f);
		return result;
	}

	// Token: 0x06003445 RID: 13381 RVA: 0x0016F500 File Offset: 0x0016D700
	private static bool[] FindWeightedBones(BoneWeight[] boneWeights, int boneCount)
	{
		bool[] array = new bool[boneCount];
		foreach (BoneWeight boneWeight in boneWeights)
		{
			if (boneWeight.weight0 > 0f)
			{
				array[boneWeight.boneIndex0] = true;
			}
			if (boneWeight.weight1 > 0f)
			{
				array[boneWeight.boneIndex1] = true;
			}
			if (boneWeight.weight2 > 0f)
			{
				array[boneWeight.boneIndex2] = true;
			}
			if (boneWeight.weight3 > 0f)
			{
				array[boneWeight.boneIndex3] = true;
			}
		}
		return array;
	}

	// Token: 0x06003446 RID: 13382 RVA: 0x0016F590 File Offset: 0x0016D790
	private static bool BindposesMatch(Matrix4x4 a, Matrix4x4 b)
	{
		for (int i = 0; i < 16; i++)
		{
			if (Mathf.Abs(a[i] - b[i]) > 0.0001f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003447 RID: 13383 RVA: 0x0016F5CC File Offset: 0x0016D7CC
	public static void Bake(GameObject subject)
	{
		float time = Time.time;
		Component[] array = subject.GetComponentsInChildren<SkinnedMeshRenderer>();
		Component[] array2 = array;
		List<Component> list = new List<Component>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array2)
		{
			if (skinnedMeshRenderer.enabled)
			{
				list.Add(skinnedMeshRenderer);
			}
		}
		Matrix4x4 worldToLocalMatrix = subject.transform.worldToLocalMatrix;
		Hashtable hashtable = new Hashtable();
		int num = 0;
		int capacity = 49;
		foreach (Component component in list)
		{
			SkinnedMeshRenderer skinnedMeshRenderer2 = (SkinnedMeshRenderer)component;
			num += skinnedMeshRenderer2.sharedMesh.vertexCount;
		}
		Debug.Log(capacity.ToString() + " bones");
		Debug.Log(num.ToString() + " verts");
		List<Transform> list2 = new List<Transform>(capacity);
		List<Matrix4x4> list3 = new List<Matrix4x4>(capacity);
		BoneWeight[] array3 = new BoneWeight[num];
		int num2 = 0;
		int num3 = 0;
		List<CombineInstance> list4 = new List<CombineInstance>();
		List<Material> list5 = new List<Material>();
		for (int j = 0; j < list.Count; j++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer3 = (SkinnedMeshRenderer)list[j];
			CombineInstance item = default(CombineInstance);
			item.mesh = skinnedMeshRenderer3.sharedMesh;
			if (skinnedMeshRenderer3 != null && skinnedMeshRenderer3.enabled && item.mesh != null)
			{
				item.transform = worldToLocalMatrix * skinnedMeshRenderer3.transform.localToWorldMatrix;
				for (int k = 0; k < skinnedMeshRenderer3.bones.Length; k++)
				{
					if (!list2.Contains(skinnedMeshRenderer3.bones[k]))
					{
						list2.Add(skinnedMeshRenderer3.bones[k]);
						hashtable.Add(skinnedMeshRenderer3.bones[k].name, num2);
						list3.Add(skinnedMeshRenderer3.bones[k].worldToLocalMatrix * subject.transform.localToWorldMatrix);
						num2++;
					}
				}
				for (int l = 0; l < skinnedMeshRenderer3.sharedMesh.subMeshCount; l++)
				{
					item.subMeshIndex = l;
					list4.Add(item);
				}
				for (int m = 0; m < skinnedMeshRenderer3.sharedMesh.boneWeights.Length; m++)
				{
					array3[num3] = MeshUtil.recalculateIndexes(skinnedMeshRenderer3.sharedMesh.boneWeights[m], hashtable, skinnedMeshRenderer3.bones);
					num3++;
				}
				for (int n = 0; n < skinnedMeshRenderer3.sharedMaterials.Length; n++)
				{
					if (!list5.Contains(skinnedMeshRenderer3.sharedMaterials[n]))
					{
						list5.Add(skinnedMeshRenderer3.sharedMaterials[n]);
					}
				}
			}
		}
		SkinnedMeshRenderer[] componentsInChildren = subject.GetComponentsInChildren<SkinnedMeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			UnityEngine.Object.DestroyImmediate(componentsInChildren[i].gameObject);
		}
		GameObject gameObject = new GameObject("Baked");
		SkinnedMeshRenderer skinnedMeshRenderer4 = gameObject.AddComponent<SkinnedMeshRenderer>();
		gameObject.transform.parent = subject.transform;
		skinnedMeshRenderer4.sharedMesh = new Mesh();
		skinnedMeshRenderer4.sharedMesh.CombineMeshes(list4.ToArray());
		skinnedMeshRenderer4.shadowCastingMode = ShadowCastingMode.On;
		skinnedMeshRenderer4.receiveShadows = true;
		skinnedMeshRenderer4.bones = list2.ToArray();
		skinnedMeshRenderer4.sharedMesh.bindposes = list3.ToArray();
		skinnedMeshRenderer4.sharedMesh.boneWeights = array3;
		skinnedMeshRenderer4.sharedMaterials = list5.ToArray();
		skinnedMeshRenderer4.sharedMesh.RecalculateBounds();
		skinnedMeshRenderer4.enabled = true;
		Debug.Log("Took " + (Time.time - time).ToString() + " seconds for " + subject.name);
	}

	// Token: 0x06003448 RID: 13384 RVA: 0x0016F99C File Offset: 0x0016DB9C
	private static BoneWeight recalculateIndexes(BoneWeight bw, Hashtable boneHash, Transform[] meshBones)
	{
		BoneWeight result = bw;
		result.boneIndex0 = (int)boneHash[meshBones[bw.boneIndex0].name];
		result.boneIndex1 = (int)boneHash[meshBones[bw.boneIndex1].name];
		result.boneIndex2 = (int)boneHash[meshBones[bw.boneIndex2].name];
		result.boneIndex3 = (int)boneHash[meshBones[bw.boneIndex3].name];
		return result;
	}

	// Token: 0x06003449 RID: 13385 RVA: 0x0016FA2C File Offset: 0x0016DC2C
	public static void mirror(Mesh mesh)
	{
		Vector3[] vertices = mesh.vertices;
		Vector3[] normals = mesh.normals;
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector3 vector = vertices[i];
			vertices[i] = new Vector3(-vector.x, vector.y, vector.z);
			Vector3 vector2 = normals[i];
			normals[i] = new Vector3(-vector2.x, vector2.y, vector2.z);
		}
		int[] array = new int[mesh.triangles.Length];
		int[] triangles = mesh.triangles;
		for (int j = 0; j < triangles.Length; j++)
		{
			array[triangles.Length - j - 1] = triangles[j];
		}
		mesh.vertices = vertices;
		mesh.triangles = array;
		mesh.normals = normals;
		mesh.RecalculateBounds();
		MeshTangents.calculateMeshTangents(mesh);
	}

	// Token: 0x0600344A RID: 13386 RVA: 0x0016FB0C File Offset: 0x0016DD0C
	public static Mesh mirrorB(Mesh subjectMesh)
	{
		Vector3[] vertices = subjectMesh.vertices;
		Vector3[] normals = subjectMesh.normals;
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector3 vector = vertices[i];
			vertices[i] = new Vector3(-vector.x, vector.y, vector.z);
			Vector3 vector2 = normals[i];
			normals[i] = new Vector3(-vector2.x, vector2.y, vector2.z);
		}
		int[] array = new int[subjectMesh.triangles.Length];
		int[] triangles = subjectMesh.triangles;
		for (int j = 0; j < triangles.Length; j++)
		{
			array[triangles.Length - j - 1] = triangles[j];
		}
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.triangles = array;
		mesh.normals = normals;
		mesh.colors = subjectMesh.colors;
		mesh.uv = subjectMesh.uv;
		mesh.uv2 = subjectMesh.uv2;
		mesh.RecalculateBounds();
		MeshTangents.calculateMeshTangents(mesh);
		return mesh;
	}

	// Token: 0x0600344B RID: 13387 RVA: 0x0016FC14 File Offset: 0x0016DE14
	private static int[] reverse(int[] arr)
	{
		int num = arr.Length;
		int[] array = new int[num];
		for (int i = 0; i < arr.Length; i++)
		{
			array[num - i - 1] = arr[i];
		}
		return array;
	}
}
