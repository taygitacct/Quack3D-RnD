using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000294 RID: 660
public class CullingManager : MonoBehaviour
{
	// Token: 0x0600130C RID: 4876 RVA: 0x0006F611 File Offset: 0x0006D811
	private void Start()
	{
		this.FindCamera();
		this.MergeStart();
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x0006F61F File Offset: 0x0006D81F
	private void FindCamera()
	{
		if (this.playerCamera == null)
		{
			this.playerCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
		}
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x0006F644 File Offset: 0x0006D844
	private void Initialize()
	{
		if (this.parentGameObject != null)
		{
			this.volumes = (CullingVolume[])UnityEngine.Object.FindObjectsOfType(typeof(CullingVolume));
			Renderer[] componentsInChildren = this.parentGameObject.GetComponentsInChildren<Renderer>();
			Light[] componentsInChildren2 = this.parentGameObject.GetComponentsInChildren<Light>();
			this.totalNumberOfVolumes = this.volumes.Length;
			foreach (CullingVolume cullingVolume in this.volumes)
			{
				foreach (Renderer renderer in componentsInChildren)
				{
					if (cullingVolume.GetComponent<BoxCollider>().bounds.Intersects(renderer.bounds))
					{
						cullingVolume.cullRenderers.Add(renderer);
					}
				}
				foreach (Light light in componentsInChildren2)
				{
					if ((cullingVolume.GetComponent<BoxCollider>().bounds.Contains(light.transform.position) && light.type == LightType.Point) || light.type == LightType.Spot)
					{
						cullingVolume.cullLights.Add(light);
					}
				}
			}
		}
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x0006F76C File Offset: 0x0006D96C
	private void CheckDistance()
	{
		Vector3 position = this.playerCamera.transform.position;
		foreach (CullingVolume cullingVolume in this.volumes)
		{
			float num = Vector3.Distance(position, cullingVolume.transform.position);
			if (!this.currentVolumes.Contains(cullingVolume))
			{
				if (num <= this.checkDistance && num <= this.volumeDistance)
				{
					this.currentVolumes.Add(cullingVolume);
				}
			}
			else if (this.currentVolumes.Contains(cullingVolume))
			{
				if (num > this.checkDistance)
				{
					this.currentVolumes.Remove(cullingVolume);
				}
				else if (num <= this.checkDistance && num > this.volumeDistance)
				{
					this.currentVolumes.Remove(cullingVolume);
				}
			}
		}
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x0006F834 File Offset: 0x0006DA34
	private void LateUpdate()
	{
		if (this.playerCamera == null)
		{
			this.FindCamera();
		}
		if (this.playerCamera != null && this.parentGameObject != null)
		{
			this.CheckDistance();
			foreach (CullingVolume cullingVolume in this.volumes)
			{
				if (this.currentVolumes.Contains(cullingVolume))
				{
					foreach (Renderer renderer in cullingVolume.cullRenderers)
					{
						if (!renderer.enabled)
						{
							renderer.enabled = true;
						}
					}
					foreach (Light light in cullingVolume.cullLights)
					{
						if (!light.enabled)
						{
							light.enabled = true;
						}
					}
				}
				if (!this.currentVolumes.Contains(cullingVolume))
				{
					foreach (Renderer renderer2 in cullingVolume.cullRenderers)
					{
						if (renderer2.enabled)
						{
							renderer2.enabled = false;
						}
					}
					foreach (Light light2 in cullingVolume.cullLights)
					{
						if (light2.enabled)
						{
							light2.enabled = false;
						}
					}
				}
			}
		}
	}

	// Token: 0x06001311 RID: 4881 RVA: 0x0006F9F8 File Offset: 0x0006DBF8
	private void MergeStart()
	{
		this.mergeVolumes = (CullingVolume[])UnityEngine.Object.FindObjectsOfType(typeof(CullingVolume));
		MeshRenderer[] componentsInChildren = this.parentGameObject.GetComponentsInChildren<MeshRenderer>();
		foreach (CullingVolume cullingVolume in this.mergeVolumes)
		{
			List<MeshRenderer> list = new List<MeshRenderer>();
			Dictionary<Material, List<GameObject>> dictionary = new Dictionary<Material, List<GameObject>>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				if (meshRenderer != null && cullingVolume.GetComponent<BoxCollider>().bounds.Contains(meshRenderer.transform.position))
				{
					list.Add(meshRenderer);
				}
			}
			foreach (MeshRenderer meshRenderer2 in list)
			{
				if (meshRenderer2 != null && meshRenderer2.sharedMaterials.Length < 2 && (meshRenderer2.gameObject.GetComponent<Animation>() == null || (meshRenderer2.gameObject.GetComponent<Animation>() && meshRenderer2.gameObject.GetComponent<Animation>().clip == null)))
				{
					Material key = meshRenderer2.sharedMaterials[0];
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = new List<GameObject>();
					}
					dictionary[key].Add(meshRenderer2.gameObject);
				}
			}
			foreach (KeyValuePair<Material, List<GameObject>> keyValuePair in dictionary)
			{
				if (keyValuePair.Value.Count >= 2)
				{
					this.MergeGameObjects(cullingVolume.gameObject, keyValuePair.Value, keyValuePair.Key.name);
				}
			}
		}
		this.Initialize();
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x0006FBEC File Offset: 0x0006DDEC
	private void MergeGameObjects(GameObject parent, List<GameObject> objectList, string name)
	{
		GameObject gameObject = new GameObject(name + " - combined");
		gameObject.transform.parent = this.parentGameObject.transform;
		CombineInstance[] array = new CombineInstance[objectList.Count];
		for (int i = 0; i < objectList.Count; i++)
		{
			array[i].mesh = objectList[i].GetComponent<MeshFilter>().sharedMesh;
			array[i].transform = objectList[i].transform.localToWorldMatrix;
		}
		gameObject.AddComponent<MeshFilter>();
		gameObject.AddComponent<MeshRenderer>();
		gameObject.GetComponent<Renderer>().sharedMaterials = objectList[0].GetComponent<Renderer>().sharedMaterials;
		gameObject.SetActive(true);
		gameObject.GetComponent<Renderer>().enabled = true;
		Mesh mesh = new Mesh();
		mesh.CombineMeshes(array, true, true);
		mesh.RecalculateBounds();
		mesh.name = name + "- combined";
		if (mesh.vertexCount <= 65000)
		{
			gameObject.GetComponent<MeshFilter>().mesh = mesh;
			foreach (GameObject gameObject2 in objectList)
			{
				UnityEngine.Object.DestroyImmediate(gameObject2.GetComponent<MeshFilter>().mesh);
				UnityEngine.Object.DestroyImmediate(gameObject2.GetComponent<MeshFilter>());
				UnityEngine.Object.DestroyImmediate(gameObject2.GetComponent<MeshRenderer>());
				if (gameObject2.GetComponent<Animator>())
				{
					UnityEngine.Object.DestroyImmediate(gameObject2.GetComponent<Animator>());
				}
				if (gameObject2.GetComponent<Animation>())
				{
					UnityEngine.Object.DestroyImmediate(gameObject2.GetComponent<Animation>());
				}
			}
			Debug.Log("Time to merge: " + (GameTime.realtimeSinceServerStartup - this.startTime).ToString());
			return;
		}
		Debug.Log("Could not merge " + name);
		UnityEngine.Object.DestroyImmediate(gameObject);
		UnityEngine.Object.DestroyImmediate(mesh);
	}

	// Token: 0x04000DE7 RID: 3559
	public Camera playerCamera;

	// Token: 0x04000DE8 RID: 3560
	public GameObject parentGameObject;

	// Token: 0x04000DE9 RID: 3561
	public float volumeDistance = 100f;

	// Token: 0x04000DEA RID: 3562
	public float checkDistance = 150f;

	// Token: 0x04000DEB RID: 3563
	public int totalNumberOfVolumes;

	// Token: 0x04000DEC RID: 3564
	private CullingVolume[] volumes;

	// Token: 0x04000DED RID: 3565
	private CullingVolume[] mergeVolumes;

	// Token: 0x04000DEE RID: 3566
	public List<CullingVolume> currentVolumes = new List<CullingVolume>();

	// Token: 0x04000DEF RID: 3567
	private float startTime;
}
