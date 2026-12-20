using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000718 RID: 1816
public class SkinnedMeshCombiner
{
	// Token: 0x0600347F RID: 13439 RVA: 0x001711CC File Offset: 0x0016F3CC
	public static IEnumerator CombineMeshesAsync(GameObject o, List<SkinnedMeshRenderer> renderers, Action<SkinnedMeshRenderer> onComplete)
	{
		Material sharedMaterial = renderers[0].sharedMaterial;
		Transform transform = o.transform;
		Transform parent = o.transform.parent;
		Vector3 localPosition = transform.localPosition;
		Quaternion localRotation = transform.localRotation;
		Vector3 localScale = transform.localScale;
		transform.parent = null;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		List<Transform> list = new List<Transform>();
		List<BoneWeight> list2 = new List<BoneWeight>();
		List<CombineInstance> list3 = new List<CombineInstance>();
		List<Matrix4x4> list4 = new List<Matrix4x4>();
		int num = 0;
		for (int i = 0; i < renderers.Count; i++)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = renderers[i];
			if (renderers[i].gameObject.activeSelf)
			{
				foreach (BoneWeight item in skinnedMeshRenderer.sharedMesh.boneWeights)
				{
					item.boneIndex0 += num;
					item.boneIndex1 += num;
					item.boneIndex2 += num;
					item.boneIndex3 += num;
					list2.Add(item);
				}
				num += skinnedMeshRenderer.bones.Length;
				Transform[] bones = skinnedMeshRenderer.bones;
				for (int k = 0; k < bones.Length; k++)
				{
					list.Add(bones[k]);
					if (k < skinnedMeshRenderer.sharedMesh.bindposes.Length)
					{
						Matrix4x4[] bindposes = skinnedMeshRenderer.sharedMesh.bindposes;
						list4.Add(skinnedMeshRenderer.sharedMesh.bindposes[k] * skinnedMeshRenderer.transform.worldToLocalMatrix);
					}
					else
					{
						list4.Add(skinnedMeshRenderer.transform.worldToLocalMatrix * o.transform.localToWorldMatrix);
					}
				}
				CombineInstance item2 = new CombineInstance
				{
					mesh = skinnedMeshRenderer.sharedMesh,
					transform = skinnedMeshRenderer.transform.localToWorldMatrix
				};
				list3.Add(item2);
				if (!skinnedMeshRenderer.name.ToLower().Contains("head"))
				{
					Vector2[] source = new Vector2[item2.mesh.vertexCount];
					item2.mesh.SetUVs(1, source.ToList<Vector2>());
				}
				UnityEngine.Object.DestroyImmediate(skinnedMeshRenderer.gameObject);
			}
		}
		SkinnedMeshRenderer skinnedMeshRenderer2 = new GameObject("Model")
		{
			transform = 
			{
				parent = o.transform,
				localPosition = Vector3.zero,
				localRotation = Quaternion.identity
			}
		}.AddComponent<SkinnedMeshRenderer>();
		skinnedMeshRenderer2.shadowCastingMode = ShadowCastingMode.On;
		skinnedMeshRenderer2.receiveShadows = true;
		skinnedMeshRenderer2.quality = SkinQuality.Bone4;
		skinnedMeshRenderer2.material = sharedMaterial;
		Mesh mesh = new Mesh();
		mesh.CombineMeshes(list3.ToArray(), true, true);
		transform.SetParent(parent, false);
		transform.localPosition = localPosition;
		transform.localRotation = localRotation;
		transform.localScale = localScale;
		mesh.uv3 = null;
		mesh.RecalculateBounds();
		skinnedMeshRenderer2.sharedMesh = mesh;
		skinnedMeshRenderer2.bones = list.ToArray();
		skinnedMeshRenderer2.sharedMesh.boneWeights = list2.ToArray();
		skinnedMeshRenderer2.sharedMesh.bindposes = list4.ToArray();
		if (onComplete != null)
		{
			onComplete(skinnedMeshRenderer2);
		}
		yield break;
	}

	// Token: 0x06003480 RID: 13440 RVA: 0x001711EC File Offset: 0x0016F3EC
	private static bool IsApproximatelyIdentity(Matrix4x4 m)
	{
		return Mathf.Approximately(m.m00, 1f) && Mathf.Approximately(m.m11, 1f) && Mathf.Approximately(m.m22, 1f) && Mathf.Approximately(m.m33, 1f) && Mathf.Approximately(m.m01, 0f) && Mathf.Approximately(m.m02, 0f) && Mathf.Approximately(m.m03, 0f) && Mathf.Approximately(m.m10, 0f) && Mathf.Approximately(m.m12, 0f) && Mathf.Approximately(m.m13, 0f) && Mathf.Approximately(m.m20, 0f) && Mathf.Approximately(m.m21, 0f) && Mathf.Approximately(m.m23, 0f) && Mathf.Approximately(m.m30, 0f) && Mathf.Approximately(m.m31, 0f) && Mathf.Approximately(m.m32, 0f);
	}

	// Token: 0x06003481 RID: 13441 RVA: 0x00171331 File Offset: 0x0016F531
	private static IEnumerator CopyBlendShapesAsync(Mesh combinedMesh, List<Mesh> sourceMeshes, List<int> sourceVertexCounts, List<Matrix4x4> sourceTransforms)
	{
		int totalVertexCount = combinedMesh.vertexCount;
		Dictionary<string, SkinnedMeshCombiner.BlendShapeAccumulator> accumulators = new Dictionary<string, SkinnedMeshCombiner.BlendShapeAccumulator>();
		List<string> shapeOrder = new List<string>();
		Vector3[] scratchDeltaVertices = new Vector3[0];
		Vector3[] scratchDeltaNormals = new Vector3[0];
		Vector3[] scratchDeltaTangents = new Vector3[0];
		int vertexOffset = 0;
		int num;
		for (int s = 0; s < sourceMeshes.Count; s = num + 1)
		{
			Mesh sourceMesh = sourceMeshes[s];
			int vertexCount = sourceVertexCounts[s];
			Matrix4x4 localToCombined = sourceTransforms[s];
			int shapeCount = sourceMesh.blendShapeCount;
			if (shapeCount == 0)
			{
				vertexOffset += vertexCount;
			}
			else
			{
				bool hasNormals = sourceMesh.normals != null && sourceMesh.normals.Length != 0;
				bool hasTangents = sourceMesh.tangents != null && sourceMesh.tangents.Length != 0;
				bool isIdentityTransform = SkinnedMeshCombiner.IsApproximatelyIdentity(localToCombined);
				if (scratchDeltaVertices.Length != vertexCount)
				{
					scratchDeltaVertices = new Vector3[vertexCount];
					scratchDeltaNormals = new Vector3[vertexCount];
					scratchDeltaTangents = new Vector3[vertexCount];
				}
				for (int shapeIndex = 0; shapeIndex < shapeCount; shapeIndex = num + 1)
				{
					string blendShapeName = sourceMesh.GetBlendShapeName(shapeIndex);
					SkinnedMeshCombiner.BlendShapeAccumulator blendShapeAccumulator;
					if (!accumulators.TryGetValue(blendShapeName, out blendShapeAccumulator))
					{
						blendShapeAccumulator = new SkinnedMeshCombiner.BlendShapeAccumulator();
						accumulators.Add(blendShapeName, blendShapeAccumulator);
						shapeOrder.Add(blendShapeName);
					}
					int blendShapeFrameCount = sourceMesh.GetBlendShapeFrameCount(shapeIndex);
					for (int k = 0; k < blendShapeFrameCount; k++)
					{
						float blendShapeFrameWeight = sourceMesh.GetBlendShapeFrameWeight(shapeIndex, k);
						sourceMesh.GetBlendShapeFrameVertices(shapeIndex, k, scratchDeltaVertices, hasNormals ? scratchDeltaNormals : null, hasTangents ? scratchDeltaTangents : null);
						int index = blendShapeAccumulator.FindOrAddFrame(blendShapeFrameWeight, totalVertexCount);
						Vector3[] array = blendShapeAccumulator.deltaVertices[index];
						Vector3[] array2 = blendShapeAccumulator.deltaNormals[index];
						Vector3[] array3 = blendShapeAccumulator.deltaTangents[index];
						if (isIdentityTransform)
						{
							Array.Copy(scratchDeltaVertices, 0, array, vertexOffset, vertexCount);
							if (hasNormals)
							{
								Array.Copy(scratchDeltaNormals, 0, array2, vertexOffset, vertexCount);
							}
							if (hasTangents)
							{
								Array.Copy(scratchDeltaTangents, 0, array3, vertexOffset, vertexCount);
							}
						}
						else
						{
							for (int j = 0; j < vertexCount; j++)
							{
								array[vertexOffset + j] = localToCombined.MultiplyVector(scratchDeltaVertices[j]);
								if (hasNormals)
								{
									array2[vertexOffset + j] = localToCombined.MultiplyVector(scratchDeltaNormals[j]);
								}
								if (hasTangents)
								{
									array3[vertexOffset + j] = localToCombined.MultiplyVector(scratchDeltaTangents[j]);
								}
							}
						}
					}
					yield return null;
					num = shapeIndex;
				}
				vertexOffset += vertexCount;
				sourceMesh = null;
				localToCombined = default(Matrix4x4);
			}
			num = s;
		}
		using (List<string>.Enumerator enumerator = shapeOrder.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				string text = enumerator.Current;
				SkinnedMeshCombiner.BlendShapeAccumulator accumulator = accumulators[text];
				foreach (int index2 in (from i in Enumerable.Range(0, accumulator.frameWeights.Count)
				orderby accumulator.frameWeights[i]
				select i).ToList<int>())
				{
					combinedMesh.AddBlendShapeFrame(text, accumulator.frameWeights[index2], accumulator.deltaVertices[index2], accumulator.deltaNormals[index2], accumulator.deltaTangents[index2]);
				}
			}
			yield break;
		}
		yield break;
	}

	// Token: 0x02000DDD RID: 3549
	private class BlendShapeAccumulator
	{
		// Token: 0x06004D3E RID: 19774 RVA: 0x001CD474 File Offset: 0x001CB674
		public int FindOrAddFrame(float weight, int totalVertexCount)
		{
			for (int i = 0; i < this.frameWeights.Count; i++)
			{
				if (Mathf.Approximately(this.frameWeights[i], weight))
				{
					return i;
				}
			}
			this.frameWeights.Add(weight);
			this.deltaVertices.Add(new Vector3[totalVertexCount]);
			this.deltaNormals.Add(new Vector3[totalVertexCount]);
			this.deltaTangents.Add(new Vector3[totalVertexCount]);
			return this.frameWeights.Count - 1;
		}

		// Token: 0x04005282 RID: 21122
		public readonly List<float> frameWeights = new List<float>();

		// Token: 0x04005283 RID: 21123
		public readonly List<Vector3[]> deltaVertices = new List<Vector3[]>();

		// Token: 0x04005284 RID: 21124
		public readonly List<Vector3[]> deltaNormals = new List<Vector3[]>();

		// Token: 0x04005285 RID: 21125
		public readonly List<Vector3[]> deltaTangents = new List<Vector3[]>();
	}
}
