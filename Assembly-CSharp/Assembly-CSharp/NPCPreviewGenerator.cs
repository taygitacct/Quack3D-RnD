using System;
using StatCurves;
using UnityEngine;

// Token: 0x020005F9 RID: 1529
public class NPCPreviewGenerator : MonoBehaviour
{
	// Token: 0x17000471 RID: 1137
	// (get) Token: 0x0600267F RID: 9855 RVA: 0x000E319D File Offset: 0x000E139D
	// (set) Token: 0x06002680 RID: 9856 RVA: 0x000E31A5 File Offset: 0x000E13A5
	public bool Ready { get; private set; }

	// Token: 0x06002681 RID: 9857 RVA: 0x000E31AE File Offset: 0x000E13AE
	public void ShowModel(EntityAsset assetdata, Item bodyItem = null)
	{
		this.Ready = false;
		this.CreatePlayer(assetdata, bodyItem);
	}

	// Token: 0x06002682 RID: 9858 RVA: 0x000E31C0 File Offset: 0x000E13C0
	private void CreatePlayer(EntityAsset assetdata, Item bodyItem)
	{
		if (this.GO != null)
		{
			UnityEngine.Object.Destroy(this.GO);
		}
		this.GO = new GameObject("PreviewModel");
		this.GO.layer = this.TargetLayer;
		this.GO.transform.SetParent(this.GOPosition, false);
		this.GO.transform.localPosition = Vector3.zero;
		this.assetController = ((assetdata.gender == "N") ? this.GO.AddComponent<NPCAssetController>() : this.GO.AddComponent<PlayerAssetController>());
		this.assetController.showorb = false;
		NPCAssetController npcassetController = this.assetController as NPCAssetController;
		if (npcassetController != null && bodyItem != null)
		{
			npcassetController.IsRaw = bodyItem.IsRaw;
			npcassetController.BodyItem = bodyItem;
			if (bodyItem.Type == ItemType.Mount && Entities.Instance != null && Entities.Instance.me != null)
			{
				npcassetController.MountPreviewItem = bodyItem;
				npcassetController.PreviewRiderAssetController = this.GO.AddComponent<PlayerAssetController>();
				npcassetController.PreviewRiderAssetController.showorb = false;
				npcassetController.PreviewRiderAssetController.MountPreviewItem = bodyItem;
			}
		}
		this.assetController.Init(assetdata, null);
		this.assetController.Load();
		this.assetController.AssetUpdated += this.OnAssetReady;
	}

	// Token: 0x06002683 RID: 9859 RVA: 0x000E3310 File Offset: 0x000E1510
	private void OnAssetReady(GameObject go)
	{
		this.assetController.AssetUpdated -= this.OnAssetReady;
		NPCGhostFade[] componentsInChildren = this.GO.GetComponentsInChildren<NPCGhostFade>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Finish();
		}
		foreach (Renderer renderer in this.GO.GetComponentsInChildren<Renderer>())
		{
			int num = renderer.sharedMaterials.Length;
			for (int j = 0; j < num; j++)
			{
				RendererPropertyBlock.SetFloat(renderer, j, NPCPreviewGenerator.ProbeId, 0f);
			}
		}
		NPCPreviewGenerator.SetLayerRecursive(this.GO, this.TargetLayer);
		SkinnedMeshRenderer[] componentsInChildren3 = this.GO.GetComponentsInChildren<SkinnedMeshRenderer>();
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].updateWhenOffscreen = true;
		}
		this.Ready = true;
	}

	// Token: 0x06002684 RID: 9860 RVA: 0x000E33E0 File Offset: 0x000E15E0
	private static void SetLayerRecursive(GameObject go, int layer)
	{
		go.layer = layer;
		foreach (object obj in go.transform)
		{
			NPCPreviewGenerator.SetLayerRecursive(((Transform)obj).gameObject, layer);
		}
	}

	// Token: 0x0400246B RID: 9323
	public Transform GOPosition;

	// Token: 0x0400246C RID: 9324
	public GameObject GO;

	// Token: 0x0400246D RID: 9325
	public int TargetLayer;

	// Token: 0x0400246F RID: 9327
	private AssetController assetController;

	// Token: 0x04002470 RID: 9328
	private static readonly int ProbeId = Shader.PropertyToID("_Probe");
}
