using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000708 RID: 1800
public class MergerGOMultiMat
{
	// Token: 0x0600343B RID: 13371 RVA: 0x0016E8B8 File Offset: 0x0016CAB8
	public static void merge(GameObject go)
	{
		Dictionary<Material, List<GameObject>> dictionary = new Dictionary<Material, List<GameObject>>();
		foreach (MeshRenderer meshRenderer in go.GetComponentsInChildren<MeshRenderer>())
		{
			if (meshRenderer != null && meshRenderer.enabled && meshRenderer.sharedMaterials.Length < 2)
			{
				Material material = meshRenderer.sharedMaterials[0];
				if (material == null)
				{
					Debug.Log(meshRenderer.name);
				}
				if (!dictionary.ContainsKey(material))
				{
					dictionary[material] = new List<GameObject>();
				}
				dictionary[material].Add(meshRenderer.gameObject);
			}
		}
		foreach (KeyValuePair<Material, List<GameObject>> keyValuePair in dictionary)
		{
			if (keyValuePair.Key == null)
			{
				Debug.Log(keyValuePair.Key);
			}
			MergerGOMultiMat.mergeGOs(go, keyValuePair.Value, keyValuePair.Key.name);
		}
	}

	// Token: 0x0600343C RID: 13372 RVA: 0x0016E9BC File Offset: 0x0016CBBC
	public static void mergeGOs(GameObject parent, List<GameObject> gos, string name)
	{
		GameObject gameObject = new GameObject(name);
		gameObject.transform.parent = parent.transform;
		gameObject.layer = parent.layer;
		CombineInstance[] array = new CombineInstance[gos.Count];
		for (int i = 0; i < gos.Count; i++)
		{
			array[i].mesh = gos[i].GetComponent<MeshFilter>().sharedMesh;
			array[i].transform = gos[i].transform.localToWorldMatrix;
		}
		gameObject.AddComponent<MeshFilter>();
		gameObject.AddComponent<MeshRenderer>();
		gameObject.GetComponent<Renderer>().sharedMaterials = gos[0].GetComponent<Renderer>().sharedMaterials;
		gameObject.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
		gameObject.GetComponent<Renderer>().receiveShadows = true;
		gameObject.SetActive(true);
		gameObject.GetComponent<Renderer>().enabled = true;
		Mesh mesh = new Mesh();
		mesh.CombineMeshes(array, true, true);
		mesh.RecalculateBounds();
		gameObject.GetComponent<MeshFilter>().mesh = mesh;
		foreach (GameObject gameObject2 in gos)
		{
			UnityEngine.Object.DestroyImmediate(gameObject2.GetComponent<MeshRenderer>());
		}
	}
}
