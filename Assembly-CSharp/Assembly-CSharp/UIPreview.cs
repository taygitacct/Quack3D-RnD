using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using StatCurves;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020006C0 RID: 1728
public class UIPreview : UIWindow
{
	// Token: 0x060031FB RID: 12795 RVA: 0x0015FEE0 File Offset: 0x0015E0E0
	public static void Show(Item item)
	{
		if (UIPreview.instance == null)
		{
			UIPreview.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/ItemPreview"), UIManager.Instance.transform).GetComponent<UIPreview>();
			UIPreview.instance.Init();
		}
		UIPreview.instance.Load(item);
	}

	// Token: 0x060031FC RID: 12796 RVA: 0x0015FF34 File Offset: 0x0015E134
	public void Awake()
	{
		this.modelShadow = base.transform.GetChild(0).GetChild(1).gameObject;
		this.previewCam = base.transform.GetComponentInChildren<Camera>();
		this.initShadowPosX = this.modelShadow.transform.position.x;
		this.initShadowPosY = this.modelShadow.transform.position.y;
	}

	// Token: 0x060031FD RID: 12797 RVA: 0x0015FFA5 File Offset: 0x0015E1A5
	public void Update()
	{
		this.UpdatePreviewZoom();
	}

	// Token: 0x060031FE RID: 12798 RVA: 0x0015FFB0 File Offset: 0x0015E1B0
	private void UpdatePreviewZoom()
	{
		if (UIGame.ControlScheme == ControlScheme.PC)
		{
			if (Input.mouseScrollDelta.y == 0f)
			{
				return;
			}
			this.previewCam.fieldOfView += SettingsManager.ZoomSpeed * 0.05f - Input.mouseScrollDelta.y;
			if (this.previewCam.fieldOfView < 20f)
			{
				this.previewCam.fieldOfView = 20f;
			}
			else if (this.previewCam.fieldOfView > 80f)
			{
				this.previewCam.fieldOfView = 80f;
			}
		}
		else
		{
			if (Input.touchCount < 2)
			{
				return;
			}
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			Vector2 a = touch.position - touch.deltaPosition;
			Vector2 b = touch2.position - touch2.deltaPosition;
			float magnitude = (a - b).magnitude;
			float magnitude2 = (touch.position - touch2.position).magnitude;
			float num = magnitude - magnitude2;
			this.previewCam.fieldOfView += SettingsManager.ZoomSpeed * num * 0.05f;
			if (this.previewCam.fieldOfView < 20f)
			{
				this.previewCam.fieldOfView = 20f;
			}
			else if (this.previewCam.fieldOfView > 80f)
			{
				this.previewCam.fieldOfView = 80f;
			}
		}
		this.modelShadow.transform.position = new Vector3(this.initShadowPosX * 40f / this.previewCam.fieldOfView, this.initShadowPosY * 40f / this.previewCam.fieldOfView, this.modelShadow.transform.position.z);
		this.modelShadow.transform.localScale = new Vector3(40f / this.previewCam.fieldOfView, 40f / this.previewCam.fieldOfView, this.modelShadow.transform.localScale.z);
	}

	// Token: 0x060031FF RID: 12799 RVA: 0x001601D8 File Offset: 0x0015E3D8
	public void Load(Item item)
	{
		this.itemicon.spriteName = item.Icon;
		this.itemname.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name,
			"[-]"
		});
		base.StartCoroutine(this.LoadPreview(item));
	}

	// Token: 0x06003200 RID: 12800 RVA: 0x00160244 File Offset: 0x0015E444
	public IEnumerator LoadPreview(Item item)
	{
		Player me = Entities.Instance.me;
		if (item.TravelParams != null && (item.Type == ItemType.Item || item.Type == ItemType.Consumable || item.Type == ItemType.Mount || item.Type == ItemType.TravelForm))
		{
			int npcID = ArtixRandom.GetElementOfList<int>(item.TravelParams.NpcIDPool);
			if (npcID == 0)
			{
				npcID = ((me.baseAsset.gender == "M") ? item.TravelParams.mNpcID : item.TravelParams.fNpcID);
			}
			using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetAllNPCAssetData?idtosplit=" + npcID.ToString()))
			{
				string errorTitle = "Failed to Load Travel Form";
				string friendlyMsg = "Unable to communicate with the server.";
				string customContext = "npcID: " + npcID.ToString();
				yield return www.SendWebRequest();
				customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
				if (www.isHttpError)
				{
					ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
					yield break;
				}
				if (www.isNetworkError)
				{
					ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
					yield break;
				}
				if (www.error != null)
				{
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
					yield break;
				}
				try
				{
					Dictionary<int, EntityAsset> dictionary = JsonConvert.DeserializeObject<Dictionary<int, EntityAsset>>(www.downloadHandler.text);
					if (dictionary.ContainsKey(npcID))
					{
						this.preview.ShowWithMarkers(dictionary[npcID], true, item);
					}
				}
				catch (Exception ex)
				{
					customContext = "Invalid NPC Data: " + customContext;
					friendlyMsg = "Unable to process response from the server.";
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
					yield break;
				}
				errorTitle = null;
				friendlyMsg = null;
				customContext = null;
			}
			UnityWebRequest www = null;
		}
		else if (item.Type == ItemType.Pet)
		{
			EntityAsset assetdata = new EntityAsset
			{
				prefab = item.AssetName,
				bundle = item.bundle,
				gender = "N",
				ColorR = item.ColorR,
				ColorG = item.ColorG,
				ColorB = item.ColorB
			};
			this.preview.ShowWithMarkers(assetdata, true, item);
		}
		else if (item.Type == ItemType.Bobber)
		{
			EntityAsset assetdata2 = new EntityAsset
			{
				prefab = item.AssetName,
				bundle = item.bundle,
				gender = "N"
			};
			this.preview.ShowWithMarkers(assetdata2, false, null);
		}
		else if (item.Type == ItemType.HouseItem)
		{
			EntityAsset assetdata3 = new EntityAsset
			{
				prefab = item.AssetName,
				bundle = item.bundle,
				gender = "N",
				ColorR = item.ColorR,
				ColorG = item.ColorG,
				ColorB = item.ColorB
			};
			this.preview.ShowWithMarkers(assetdata3, false, null);
		}
		else
		{
			EntityAsset entityAsset = new EntityAsset(me.baseAsset);
			if (item.IsEquipType)
			{
				entityAsset.equips[item.EquipSlot] = item;
				if (item.IsWeapon)
				{
					entityAsset.Current = item.EquipSlot;
					entityAsset.WeaponRequired = item.EquipSlot;
					entityAsset.DualWield = false;
				}
				else if (item.IsTool)
				{
					entityAsset.Current = item.EquipSlot;
					entityAsset.DualWield = false;
				}
			}
			this.preview.ShowWithMarkers(entityAsset, false, null);
		}
		yield break;
		yield break;
	}

	// Token: 0x04002FED RID: 12269
	public UISprite itemicon;

	// Token: 0x04002FEE RID: 12270
	public UILabel itemname;

	// Token: 0x04002FEF RID: 12271
	public PreviewGenerator preview;

	// Token: 0x04002FF0 RID: 12272
	public static UIPreview instance;

	// Token: 0x04002FF1 RID: 12273
	public Camera previewCam;

	// Token: 0x04002FF2 RID: 12274
	public GameObject modelShadow;

	// Token: 0x04002FF3 RID: 12275
	public float initShadowPosX;

	// Token: 0x04002FF4 RID: 12276
	public float initShadowPosY;
}
