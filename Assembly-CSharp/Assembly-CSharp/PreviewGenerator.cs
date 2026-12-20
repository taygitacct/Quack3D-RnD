using System;
using StatCurves;
using UnityEngine;

// Token: 0x0200057E RID: 1406
public class PreviewGenerator : MonoBehaviour
{
	// Token: 0x06002265 RID: 8805 RVA: 0x000CCC87 File Offset: 0x000CAE87
	public void ShowWithMarkers(EntityAsset assetdata, bool isPetOrTravelform = false, Item previewItem = null)
	{
		this.Init(assetdata, this.BottomLeftMarker, this.TopRightMarker, isPetOrTravelform, previewItem);
	}

	// Token: 0x06002266 RID: 8806 RVA: 0x000CCCA0 File Offset: 0x000CAEA0
	private void Init(EntityAsset assetdata, Transform BottomLeft, Transform TopRight, bool isPetOrTravelform, Item previewItem = null)
	{
		this.IsPetOrTravelForm = isPetOrTravelform;
		this.PreviewItem = previewItem;
		if (this._cam != null)
		{
			Camera component = UICamera.currentCamera.GetComponent<Camera>();
			Vector3 vector = component.WorldToViewportPoint(BottomLeft.position);
			Vector3 vector2 = component.WorldToViewportPoint(TopRight.position);
			Rect rect = default(Rect);
			rect.x = vector.x;
			rect.width = vector2.x - vector.x;
			rect.y = vector.y;
			rect.height = vector2.y - vector.y;
			this._cam.rect = rect;
			this._cam.depth = 150f;
		}
		this.createplayer(assetdata);
	}

	// Token: 0x06002267 RID: 8807 RVA: 0x000CCD60 File Offset: 0x000CAF60
	private void createplayer(EntityAsset assetdata)
	{
		if (this.GO != null)
		{
			UnityEngine.Object.Destroy(this.GO);
		}
		this.GO = new GameObject();
		this.GO.layer = LayerMask.NameToLayer("NGUI");
		this.GO.transform.SetParent(this.GOPosition, false);
		this.GO.transform.localPosition = Vector3.zero;
		this.assetController = ((assetdata.gender == "N") ? this.GO.AddComponent<NPCAssetController>() : this.GO.AddComponent<PlayerAssetController>());
		NPCAssetController npcassetController = this.assetController as NPCAssetController;
		if (npcassetController != null && this.PreviewItem != null)
		{
			npcassetController.IsRaw = this.PreviewItem.IsRaw;
			npcassetController.BodyItem = this.PreviewItem;
			if (this.PreviewItem.Type == ItemType.Mount)
			{
				npcassetController.MountPreviewItem = this.PreviewItem;
				npcassetController.PreviewRiderAssetController = this.GO.AddComponent<PlayerAssetController>();
				npcassetController.PreviewRiderAssetController.MountPreviewItem = this.PreviewItem;
			}
		}
		this.assetController.Init(assetdata, null);
		this.assetController.Load();
		this.assetController.AssetUpdated += this.AssetReady;
	}

	// Token: 0x06002268 RID: 8808 RVA: 0x000CCEA8 File Offset: 0x000CB0A8
	private void AssetReady(GameObject go)
	{
		this.assetController.AssetUpdated -= this.AssetReady;
		Renderer[] componentsInChildren = this.GO.GetComponentsInChildren<Renderer>();
		Bounds bounds = default(Bounds);
		foreach (Renderer renderer in componentsInChildren)
		{
			bounds.Encapsulate(renderer.bounds);
			int num = renderer.sharedMaterials.Length;
			for (int j = 0; j < num; j++)
			{
				RendererPropertyBlock.SetFloat(renderer, j, PreviewGenerator.ProbeId, 0f);
			}
			renderer.gameObject.layer = Layers.NGUI;
		}
		EntityCollisionTriggerSFX componentInChildren = base.GetComponentInChildren<EntityCollisionTriggerSFX>();
		if (componentInChildren != null)
		{
			componentInChildren.PlayPreviewSound();
		}
		float d = 1f;
		if (this.IsPetOrTravelForm)
		{
			d = 0.6f;
			if ((bounds.center.x + bounds.center.y + bounds.center.z) / 3f > 1.8f)
			{
				base.transform.GetChild(1).position = new Vector3(base.transform.GetChild(1).position.x, base.transform.GetChild(1).position.y - 0.5f, base.transform.GetChild(1).position.z);
			}
		}
		this.assetController.transform.parent.localScale *= d;
	}

	// Token: 0x06002269 RID: 8809 RVA: 0x000CD01B File Offset: 0x000CB21B
	public void TweenScaleFrom(Vector3 scale, float time)
	{
		iTween.ScaleFrom(this.assetController.transform.parent.gameObject, scale, time);
	}

	// Token: 0x04001FAB RID: 8107
	public PreviewGenerator.TweenEffect tweenEffect;

	// Token: 0x04001FAC RID: 8108
	public Transform GOPosition;

	// Token: 0x04001FAD RID: 8109
	public GameObject GO;

	// Token: 0x04001FAE RID: 8110
	public Transform BottomLeftMarker;

	// Token: 0x04001FAF RID: 8111
	public Transform TopRightMarker;

	// Token: 0x04001FB0 RID: 8112
	public Camera _cam;

	// Token: 0x04001FB1 RID: 8113
	private bool IsPetOrTravelForm;

	// Token: 0x04001FB2 RID: 8114
	private Item PreviewItem;

	// Token: 0x04001FB3 RID: 8115
	private AssetController assetController;

	// Token: 0x04001FB4 RID: 8116
	private static readonly int ProbeId = Shader.PropertyToID("_Probe");

	// Token: 0x02000B83 RID: 2947
	public enum TweenEffect
	{
		// Token: 0x0400479C RID: 18332
		NONE,
		// Token: 0x0400479D RID: 18333
		SCALEFROM
	}
}
