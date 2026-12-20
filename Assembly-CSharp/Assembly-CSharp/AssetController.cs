using System;
using System.Collections;
using System.Collections.Generic;
using StatCurves;
using UnityEngine;

// Token: 0x02000270 RID: 624
public abstract class AssetController : MonoBehaviour
{
	// Token: 0x17000243 RID: 579
	// (get) Token: 0x06001081 RID: 4225 RVA: 0x000606B1 File Offset: 0x0005E8B1
	// (set) Token: 0x06001082 RID: 4226 RVA: 0x000606B9 File Offset: 0x0005E8B9
	public EntityAsset entityAsset { get; private set; }

	// Token: 0x14000016 RID: 22
	// (add) Token: 0x06001083 RID: 4227 RVA: 0x000606C4 File Offset: 0x0005E8C4
	// (remove) Token: 0x06001084 RID: 4228 RVA: 0x000606FC File Offset: 0x0005E8FC
	public event Action<GameObject> AssetUpdated;

	// Token: 0x14000017 RID: 23
	// (add) Token: 0x06001085 RID: 4229 RVA: 0x00060734 File Offset: 0x0005E934
	// (remove) Token: 0x06001086 RID: 4230 RVA: 0x0006076C File Offset: 0x0005E96C
	public event Action<GameObject> OrbCreated;

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06001087 RID: 4231 RVA: 0x000607A1 File Offset: 0x0005E9A1
	// (set) Token: 0x06001088 RID: 4232 RVA: 0x000607A9 File Offset: 0x0005E9A9
	public EquipItemSlot ActiveSlot { get; protected set; } = EquipItemSlot.Weapon;

	// Token: 0x06001089 RID: 4233 RVA: 0x000607B4 File Offset: 0x0005E9B4
	protected AssetBundleLoader LoadAssetBundle(BundleInfo bundleinfo)
	{
		if (this.loaders.ContainsKey(bundleinfo.FileName))
		{
			return this.loaders[bundleinfo.FileName];
		}
		return this.loaders[bundleinfo.FileName] = AssetBundleManager.LoadAssetBundle(bundleinfo, null);
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x00060804 File Offset: 0x0005EA04
	protected AssetBundleRequest LoadAssetFromBundle(EquipItem eItem)
	{
		bool flag = eItem.GenderBased == ItemGenderBasedType.Both || eItem.GenderBased == ItemGenderBasedType.Asset;
		return this.loaders[eItem.bundle.FileName].Asset.LoadAssetAsync<GameObject>((flag ? (this.entityAsset.gender + "_") : "") + eItem.AssetName);
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x00060874 File Offset: 0x0005EA74
	public GameObject LoadCastSpotAsset()
	{
		if (!this.IsAssetLoadComplete)
		{
			return null;
		}
		EquipItem equipItem;
		if (this.equips.TryGetValue(EquipItemSlot.Weapon, out equipItem) && this.loaders.ContainsKey(equipItem.bundle.FileName))
		{
			return this.loaders[equipItem.bundle.FileName].Asset.LoadAsset<GameObject>(equipItem.AssetName + "_Cast");
		}
		return null;
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x000608E6 File Offset: 0x0005EAE6
	public Vector3 GetWeaponTipLocation()
	{
		return this.weaponTipPosition;
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x000608EE File Offset: 0x0005EAEE
	public Vector3 GetWeaponTipLastLocation()
	{
		return this.weaponTipLastPosition;
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x000608F8 File Offset: 0x0005EAF8
	public void SetEntityScaleFactor(float entityScaleFactor)
	{
		if (this.tweenName != null)
		{
			iTween.StopByName(this.tweenName);
		}
		this.tweenName = AssetController.tweenID++.ToString();
		iTween.ScaleTo(base.gameObject, iTween.Hash(new object[]
		{
			"scale",
			Vector3.one * entityScaleFactor,
			"time",
			3f,
			"easetype",
			iTween.EaseType.easeOutExpo,
			"name",
			this.tweenName
		}));
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x0006099C File Offset: 0x0005EB9C
	protected static void SetItemColors(GameObject go, string r, string g, string b, Transform probeAnchor, string skinB = "", string skinA = "")
	{
		AssetController.SetItemColors(go, r, g, b, probeAnchor, false, skinB, skinA);
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x000609B0 File Offset: 0x0005EBB0
	protected static void SetItemColors(GameObject go, string r, string g, string b, Transform probeAnchor, bool isRaw, string skinB = "", string skinA = "")
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			int num = componentsInChildren[i].sharedMaterials.Length;
			for (int j = 0; j < num; j++)
			{
				componentsInChildren[i].GetPropertyBlock(materialPropertyBlock, j);
				if (!string.IsNullOrEmpty(r) && !string.IsNullOrEmpty(g))
				{
					materialPropertyBlock.SetColor("_RColor", r.ToColor32());
					materialPropertyBlock.SetColor("_GColor", g.ToColor32());
					if (!string.IsNullOrEmpty(b))
					{
						materialPropertyBlock.SetColor("_BColor", b.ToColor32());
					}
				}
				if (!string.IsNullOrEmpty(skinA) && !string.IsNullOrEmpty(skinB))
				{
					materialPropertyBlock.SetColor("_R1Color", skinA.ToColor32());
					materialPropertyBlock.SetColor("_R2Color", skinB.ToColor32());
				}
				if (isRaw)
				{
					materialPropertyBlock.SetInt("_SetGrayscale", 1);
				}
				componentsInChildren[i].SetPropertyBlock(materialPropertyBlock, j);
			}
			if (probeAnchor != null)
			{
				componentsInChildren[i].probeAnchor = probeAnchor;
			}
		}
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00060AD4 File Offset: 0x0005ECD4
	public static bool? ItemShaderHas(int itemID, AssetController.ItemShaderFeatures feature)
	{
		AssetController.ItemShaderFeatures itemShaderFeatures;
		if (!AssetController.itemShaderFeatures.TryGetValue(itemID, out itemShaderFeatures))
		{
			return null;
		}
		return new bool?((itemShaderFeatures & feature) > AssetController.ItemShaderFeatures.None);
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00060B08 File Offset: 0x0005ED08
	protected static void SetItemBlendModes(GameObject go, EquipItem item)
	{
		if (go == null || item == null)
		{
			return;
		}
		AssetController.ItemShaderFeatures itemShaderFeatures = AssetController.ItemShaderFeatures.None;
		bool flag = item.BlendModeR != 0 || item.BlendModeG != 0 || item.BlendModeB > 0;
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				Material material = sharedMaterials[j];
				if (!(material == null))
				{
					if (material.HasProperty(AssetController.RColorID))
					{
						itemShaderFeatures |= AssetController.ItemShaderFeatures.ColorR;
					}
					if (material.HasProperty(AssetController.GColorID))
					{
						itemShaderFeatures |= AssetController.ItemShaderFeatures.ColorG;
					}
					if (material.HasProperty(AssetController.BColorID))
					{
						itemShaderFeatures |= AssetController.ItemShaderFeatures.ColorB;
					}
					if (material.HasProperty(AssetController.RBlendID))
					{
						itemShaderFeatures |= AssetController.ItemShaderFeatures.BlendModes;
						componentsInChildren[i].GetPropertyBlock(materialPropertyBlock, j);
						materialPropertyBlock.SetFloat(AssetController.RBlendID, flag ? ((float)item.BlendModeR) : material.GetFloat(AssetController.RBlendID));
						materialPropertyBlock.SetFloat(AssetController.GBlendID, flag ? ((float)item.BlendModeG) : material.GetFloat(AssetController.GBlendID));
						materialPropertyBlock.SetFloat(AssetController.BBlendID, flag ? ((float)item.BlendModeB) : material.GetFloat(AssetController.BBlendID));
						componentsInChildren[i].SetPropertyBlock(materialPropertyBlock, j);
					}
				}
			}
		}
		AssetController.ItemShaderFeatures itemShaderFeatures2;
		AssetController.itemShaderFeatures[item.ID] = ((AssetController.itemShaderFeatures.TryGetValue(item.ID, out itemShaderFeatures2) ? itemShaderFeatures2 : AssetController.ItemShaderFeatures.None) | itemShaderFeatures);
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x00060C98 File Offset: 0x0005EE98
	public static void ApplyItemTint(GameObject go, EquipItem item)
	{
		if (go == null || item == null)
		{
			return;
		}
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		string[] array = new string[]
		{
			item.ColorR,
			item.ColorG,
			item.ColorB
		};
		int[] array2 = new int[]
		{
			AssetController.RColorID,
			AssetController.GColorID,
			AssetController.BColorID
		};
		bool flag = !string.IsNullOrEmpty(item.ColorR) && !string.IsNullOrEmpty(item.ColorG);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (!(sharedMaterials[j] == null))
				{
					componentsInChildren[i].GetPropertyBlock(materialPropertyBlock, j);
					for (int k = 0; k < 3; k++)
					{
						if ((!flag || (k >= 2 && string.IsNullOrEmpty(array[k]))) && sharedMaterials[j].HasProperty(array2[k]))
						{
							materialPropertyBlock.SetColor(array2[k], sharedMaterials[j].GetColor(array2[k]));
						}
					}
					if (!item.IsRaw && sharedMaterials[j].HasProperty(AssetController.SetGrayscaleID))
					{
						materialPropertyBlock.SetInt(AssetController.SetGrayscaleID, sharedMaterials[j].GetInt(AssetController.SetGrayscaleID));
					}
					componentsInChildren[i].SetPropertyBlock(materialPropertyBlock, j);
				}
			}
		}
		AssetController.SetItemColors(go, item.ColorR, item.ColorG, item.ColorB, null, item.IsRaw, "", "");
		AssetController.SetItemBlendModes(go, item);
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x00060E3C File Offset: 0x0005F03C
	protected static void SetMaterialSlotColors(Renderer renderer, int slot, EquipItem item)
	{
		Material[] sharedMaterials = renderer.sharedMaterials;
		if (slot < 0 || slot >= sharedMaterials.Length || sharedMaterials[slot] == null)
		{
			return;
		}
		Material material = sharedMaterials[slot];
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		renderer.GetPropertyBlock(materialPropertyBlock, slot);
		if (!string.IsNullOrEmpty(item.ColorR))
		{
			materialPropertyBlock.SetColor(AssetController.RColorID, item.ColorR.ToColor32());
		}
		if (!string.IsNullOrEmpty(item.ColorG))
		{
			materialPropertyBlock.SetColor(AssetController.GColorID, item.ColorG.ToColor32());
		}
		if (!string.IsNullOrEmpty(item.ColorB))
		{
			materialPropertyBlock.SetColor(AssetController.BColorID, item.ColorB.ToColor32());
		}
		if (item.IsRaw)
		{
			materialPropertyBlock.SetInt("_SetGrayscale", 1);
		}
		AssetController.ItemShaderFeatures itemShaderFeatures = AssetController.ItemShaderFeatures.None;
		if (material.HasProperty(AssetController.RColorID))
		{
			itemShaderFeatures |= AssetController.ItemShaderFeatures.ColorR;
		}
		if (material.HasProperty(AssetController.GColorID))
		{
			itemShaderFeatures |= AssetController.ItemShaderFeatures.ColorG;
		}
		if (material.HasProperty(AssetController.BColorID))
		{
			itemShaderFeatures |= AssetController.ItemShaderFeatures.ColorB;
		}
		if (material.HasProperty(AssetController.RBlendID))
		{
			itemShaderFeatures |= AssetController.ItemShaderFeatures.BlendModes;
			bool flag = item.BlendModeR != 0 || item.BlendModeG != 0 || item.BlendModeB > 0;
			materialPropertyBlock.SetFloat(AssetController.RBlendID, flag ? ((float)item.BlendModeR) : material.GetFloat(AssetController.RBlendID));
			materialPropertyBlock.SetFloat(AssetController.GBlendID, flag ? ((float)item.BlendModeG) : material.GetFloat(AssetController.GBlendID));
			materialPropertyBlock.SetFloat(AssetController.BBlendID, flag ? ((float)item.BlendModeB) : material.GetFloat(AssetController.BBlendID));
		}
		renderer.SetPropertyBlock(materialPropertyBlock, slot);
		AssetController.ItemShaderFeatures itemShaderFeatures2;
		AssetController.itemShaderFeatures[item.ID] = ((AssetController.itemShaderFeatures.TryGetValue(item.ID, out itemShaderFeatures2) ? itemShaderFeatures2 : AssetController.ItemShaderFeatures.None) | itemShaderFeatures);
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x00061008 File Offset: 0x0005F208
	protected static Transform FindPelvisLikeBone(Transform assetRoot)
	{
		Transform transform = assetRoot.Find("Root");
		if (transform == null)
		{
			SkinnedMeshRenderer componentInChildren = assetRoot.GetComponentInChildren<SkinnedMeshRenderer>(true);
			if (componentInChildren == null || componentInChildren.rootBone == null)
			{
				return null;
			}
			transform = componentInChildren.rootBone;
			while (transform.parent != null && transform.parent != assetRoot)
			{
				transform = transform.parent;
			}
		}
		Transform transform2 = null;
		int num = 0;
		foreach (object obj in transform)
		{
			Transform transform3 = (Transform)obj;
			int num2 = transform3.GetComponentsInChildren<Transform>(true).Length;
			if (num2 > num)
			{
				transform2 = transform3;
				num = num2;
			}
		}
		if (!(transform2 != null))
		{
			return transform;
		}
		return transform2;
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x000610E8 File Offset: 0x0005F2E8
	public void Init(EntityAsset entityAsset, Entity entity = null)
	{
		this.entityAsset = entityAsset;
		if (this.entity == null)
		{
			this.entity = entity;
		}
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x00061100 File Offset: 0x0005F300
	public void Load()
	{
		this.RetireLoaders();
		this.Clear();
		this.LoadRoutine = this.RunBuild(this.LoadThenReleaseRetired(this.LoadAsset(false)));
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x00061127 File Offset: 0x0005F327
	public void LoadPet()
	{
		this.RetireLoaders();
		this.Clear();
		this.RunBuild(this.LoadThenReleaseRetired(this.LoadAsset(true)));
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06001099 RID: 4249 RVA: 0x00061149 File Offset: 0x0005F349
	// (set) Token: 0x0600109A RID: 4250 RVA: 0x00061151 File Offset: 0x0005F351
	public bool IsBuilding { get; private set; }

	// Token: 0x0600109B RID: 4251 RVA: 0x0006115A File Offset: 0x0005F35A
	protected Coroutine RunBuild(IEnumerator work)
	{
		this.IsBuilding = true;
		return base.StartCoroutine(this.BuildThenIdle(work));
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x00061170 File Offset: 0x0005F370
	private IEnumerator BuildThenIdle(IEnumerator work)
	{
		yield return work;
		this.IsBuilding = false;
		if (this.loadFailedDuringBuild)
		{
			this.loadFailedDuringBuild = false;
			this.IsAssetLoadComplete = true;
		}
		this.ApplyPending();
		yield break;
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x00061186 File Offset: 0x0005F386
	public void RequestLook(EntityAsset look)
	{
		if (this.IsBuilding)
		{
			this.pendingAsset = look;
			this.lookPending = true;
			return;
		}
		this.ApplyLook(look);
	}

	// Token: 0x0600109E RID: 4254 RVA: 0x000611A6 File Offset: 0x0005F3A6
	public void RequestHand(EquipItemSlot slot, EntityAsset look)
	{
		if (this.IsBuilding || !this.CanSwapHand)
		{
			this.pendingAsset = look;
			this.pendingHand = new EquipItemSlot?(slot);
			return;
		}
		this.Init(look, this.entity);
		this.StartHand(slot);
	}

	// Token: 0x0600109F RID: 4255 RVA: 0x000611E0 File Offset: 0x0005F3E0
	protected void QueueHand(EquipItemSlot slot)
	{
		if (this.pendingAsset == null)
		{
			this.pendingAsset = this.entityAsset;
		}
		this.pendingHand = new EquipItemSlot?(slot);
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x00061202 File Offset: 0x0005F402
	private void StartHand(EquipItemSlot slot)
	{
		this.RunBuild((slot == EquipItemSlot.Weapon) ? this.LoadWeaponAsset() : this.LoadToolAsset(slot));
	}

	// Token: 0x060010A1 RID: 4257 RVA: 0x00061220 File Offset: 0x0005F420
	private void ApplyPending()
	{
		if (this.lookPending)
		{
			this.lookPending = false;
			this.ApplyLook(this.pendingAsset);
			if (this.IsBuilding)
			{
				return;
			}
		}
		if (this.pendingHand != null && this.CanSwapHand)
		{
			EquipItemSlot value = this.pendingHand.Value;
			this.pendingHand = null;
			this.Init(this.pendingAsset, this.entity);
			this.StartHand(value);
			return;
		}
		if (this.pendingHand == null)
		{
			this.pendingAsset = null;
		}
		this.OnIdle();
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x000612B2 File Offset: 0x0005F4B2
	protected virtual void ApplyLook(EntityAsset look)
	{
		this.Init(look, this.entity);
		this.Load();
	}

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x060010A3 RID: 4259 RVA: 0x000612C7 File Offset: 0x0005F4C7
	protected virtual bool CanSwapHand
	{
		get
		{
			return this.IsAssetLoadComplete;
		}
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x000612CF File Offset: 0x0005F4CF
	protected virtual void OnIdle()
	{
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x000612D1 File Offset: 0x0005F4D1
	protected virtual void OnDisable()
	{
		if (this.IsBuilding && !base.gameObject.activeInHierarchy)
		{
			this.IsBuilding = false;
			this.rebuildingInPlace = false;
		}
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x000612F6 File Offset: 0x0005F4F6
	protected virtual void OnEnable()
	{
		if (!this.IsBuilding && (this.lookPending || this.pendingHand != null))
		{
			this.ApplyPending();
		}
	}

	// Token: 0x060010A7 RID: 4263 RVA: 0x0006131C File Offset: 0x0005F51C
	private void RetireLoaders()
	{
		foreach (AssetBundleLoader item in this.loaders.Values)
		{
			if (!this.retiredLoaders.Contains(item))
			{
				this.retiredLoaders.Add(item);
			}
		}
		this.loaders.Clear();
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x00061394 File Offset: 0x0005F594
	protected bool IsRetired(AssetBundleLoader loader)
	{
		return this.retiredLoaders.Contains(loader);
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x000613A4 File Offset: 0x0005F5A4
	protected void ReleaseRetiredLoaders()
	{
		foreach (AssetBundleLoader assetBundleLoader in this.retiredLoaders)
		{
			assetBundleLoader.Dispose();
		}
		this.retiredLoaders.Clear();
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x00061400 File Offset: 0x0005F600
	private IEnumerator LoadThenReleaseRetired(IEnumerator load)
	{
		yield return load;
		this.ReleaseRetiredLoaders();
		yield break;
	}

	// Token: 0x060010AB RID: 4267
	protected abstract void Clear();

	// Token: 0x060010AC RID: 4268 RVA: 0x00061418 File Offset: 0x0005F618
	protected void ReleaseUnusedLoaders()
	{
		List<string> list = null;
		foreach (KeyValuePair<string, AssetBundleLoader> keyValuePair in this.loaders)
		{
			if (!string.IsNullOrEmpty(keyValuePair.Value.Error) || !this.IsBundleInUse(keyValuePair.Key))
			{
				if (list == null)
				{
					list = new List<string>();
				}
				list.Add(keyValuePair.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (string key in list)
		{
			this.loaders[key].Dispose();
			this.loaders.Remove(key);
		}
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x000614FC File Offset: 0x0005F6FC
	private bool IsBundleInUse(string bundleFileName)
	{
		if (this.defaultPrefabBundle != null && this.defaultPrefabBundle.FileName == bundleFileName)
		{
			return true;
		}
		foreach (EquipItem equipItem in this.equips.Values)
		{
			if (((equipItem != null) ? equipItem.bundle : null) != null && equipItem.bundle.FileName == bundleFileName)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060010AE RID: 4270
	public abstract IEnumerator LoadAsset(bool disableColliders = false);

	// Token: 0x060010AF RID: 4271
	public abstract IEnumerator LoadWeaponAsset();

	// Token: 0x060010B0 RID: 4272
	public abstract IEnumerator LoadToolAsset(EquipItemSlot slot);

	// Token: 0x060010B1 RID: 4273 RVA: 0x00061594 File Offset: 0x0005F794
	protected virtual void OnAssetUpdated(GameObject go)
	{
		this.InitMaterialMap();
		this.ApplyShaderFx();
		this.ApplyParticleFx();
		go.SwitchLayerRecursively(Layers.OTHER_PLAYERS, base.gameObject.layer);
		go.transform.localScale = Vector3.one * this.entityAsset.ScaleFactor;
		this.IsAssetLoadComplete = true;
		this.SetRandomizedBones(this.isRandomized);
		Action<GameObject> assetUpdated = this.AssetUpdated;
		if (assetUpdated != null)
		{
			assetUpdated(go);
		}
		if (Entities.Instance.me == this.entity)
		{
			UIEmotes.ForceCloseEmotesPanel();
		}
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x00061625 File Offset: 0x0005F825
	protected void OnAssetLoadFailed(string error)
	{
		Debug.LogWarning(error);
		this.Error = error;
		if (this.IsBuilding || this.rebuildingInPlace)
		{
			this.loadFailedDuringBuild = true;
			return;
		}
		this.IsAssetLoadComplete = true;
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x00061653 File Offset: 0x0005F853
	protected void UpdateEmotesPanelIfVisible()
	{
		if (this.entity != null && this.entity == Entities.Instance.me && UIEmotes.HasInstance())
		{
			UIEmotes.Show();
		}
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x0006167C File Offset: 0x0005F87C
	protected void showOrb()
	{
		if (!this.showorb)
		{
			return;
		}
		if (this.orbGO == null)
		{
			this.orbGO = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("OrbBlueFlame"), base.transform, false);
			this.orbGO.name = "orbGO";
			this.orbGO.SwitchLayerRecursively(Layers.OTHER_PLAYERS, base.gameObject.layer);
			if (this.OrbCreated != null)
			{
				this.OrbCreated(this.orbGO);
			}
		}
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x00061700 File Offset: 0x0005F900
	protected void hideOrb()
	{
		if (this.orbGO != null)
		{
			Util.SafeDestroy(this.orbGO);
			this.orbGO = null;
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x060010B6 RID: 4278 RVA: 0x00061722 File Offset: 0x0005F922
	public bool IsOrb
	{
		get
		{
			return this.orbGO != null;
		}
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x00061730 File Offset: 0x0005F930
	protected virtual void Destroy()
	{
		foreach (GameObject go in this.particleMap.Values)
		{
			Util.SafeDestroy(go);
		}
		if (this.orbGO != null)
		{
			Util.SafeDestroy(this.orbGO);
		}
		if (this.currentAsset != null)
		{
			Util.SafeDestroy(this.currentAsset);
		}
		this.matMap.Clear();
		foreach (Material material in this.fxMats)
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
			}
		}
		this.fxMats.Clear();
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x00061818 File Offset: 0x0005FA18
	public void OnDestroy()
	{
		this.Destroy();
		this.Clear();
		this.ReleaseRetiredLoaders();
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x0006182C File Offset: 0x0005FA2C
	private void InitMaterialMap()
	{
		Dictionary<Renderer, Material> dictionary = this.matMap;
		this.matMap = new Dictionary<Renderer, Material>();
		foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
		{
			if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
			{
				Material material = renderer.sharedMaterial;
				Material material2;
				if (material != null && this.fxMats.Contains(material) && dictionary.TryGetValue(renderer, out material2))
				{
					material = material2;
				}
				this.matMap[renderer] = material;
			}
		}
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x000618B4 File Offset: 0x0005FAB4
	public void ApplyShaderFxAndParticles(Hashtable shaderFx, List<string> particleFxCollection)
	{
		EffectTemplate.ShaderFxType shaderFxType = EffectTemplate.ShaderFxType.None;
		if (shaderFx != null && shaderFx.ContainsKey("Type"))
		{
			shaderFxType = (EffectTemplate.ShaderFxType)Enum.Parse(typeof(EffectTemplate.ShaderFxType), (string)shaderFx["Type"]);
		}
		if (this.currentShaderFxType != shaderFxType)
		{
			this.currentShaderFxType = shaderFxType;
			this.currentShaderFx = shaderFx;
			this.ApplyShaderFx();
		}
		this.currentParticleFxCollection = particleFxCollection;
		this.ApplyParticleFx();
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x00061924 File Offset: 0x0005FB24
	private void ApplyParticleFx()
	{
		foreach (string text in new List<string>(this.particleMap.Keys))
		{
			if (!this.currentParticleFxCollection.Contains(text))
			{
				Util.SafeDestroy(this.particleMap[text]);
				this.particleMap.Remove(text);
			}
		}
		foreach (string text2 in this.currentParticleFxCollection)
		{
			if (!string.IsNullOrEmpty(text2) && !this.particleMap.ContainsKey(text2))
			{
				GameObject gameObject = SpellFXContainer.mInstance.LoadAsset(text2);
				if (gameObject != null)
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject, base.transform.position, base.transform.rotation);
					gameObject2.SetLayerRecursively(Layers.OTHER_PLAYERS);
					gameObject2.transform.parent = base.transform;
					this.particleMap.Add(text2, gameObject2);
				}
			}
		}
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x00061A5C File Offset: 0x0005FC5C
	private void ApplyShaderFx()
	{
		List<Material> list = new List<Material>(this.fxMats);
		this.fxMats.Clear();
		foreach (Renderer renderer in this.matMap.Keys)
		{
			Material material;
			if (!(renderer == null) && this.matMap.TryGetValue(renderer, out material) && !(material == null) && material.renderQueue < 3000)
			{
				try
				{
					if (this.currentShaderFxType == EffectTemplate.ShaderFxType.None)
					{
						renderer.sharedMaterial = material;
					}
					else if (this.currentShaderFxType == EffectTemplate.ShaderFxType.Ghost)
					{
						Material material2;
						if (material.HasProperty("_CMTex"))
						{
							material2 = new Material(Shader.Find("AE/AQ3D/Character (CM Ghost)"));
						}
						else if (material.shader.name == "AE/AQ3D/Character (Spec) Face")
						{
							material2 = new Material(Shader.Find("AE/AQ3D/Character (Player Ghost)"));
							material2.SetColor("_EyeColor", material.GetColor("_EyeColor"));
							material2.SetColor("_LipColor", material.GetColor("_LipColor"));
							material2.SetTexture("_FaceTex", material.GetTexture("_FaceTex"));
							material2.SetTexture("_MaskTex", material.GetTexture("_MaskTex"));
						}
						else
						{
							material2 = new Material(Shader.Find("AE/AQ3D/Character (Base Ghost)"));
						}
						if (material.HasProperty("_MainTex"))
						{
							material2.SetTexture("_MainTex", material.GetTexture("_MainTex"));
						}
						if (this.currentShaderFx.ContainsKey("_Col"))
						{
							material2.SetColor("_Col", ((string)this.currentShaderFx["_Col"]).ToColor32());
						}
						if (this.currentShaderFx.ContainsKey("_ACol"))
						{
							material2.SetColor("_ACol", ((string)this.currentShaderFx["_ACol"]).ToColor32());
						}
						if (this.currentShaderFx.ContainsKey("_BlackCol"))
						{
							material2.SetColor("_BlackCol", ((string)this.currentShaderFx["_BlackCol"]).ToColor32());
						}
						if (this.currentShaderFx.ContainsKey("_Max"))
						{
							material2.SetFloat("_Max", (float)((double)this.currentShaderFx["_Max"]));
						}
						if (this.currentShaderFx.ContainsKey("_Alpha"))
						{
							material2.SetFloat("_Alpha", (float)((double)this.currentShaderFx["_Alpha"]));
						}
						renderer.sharedMaterial = material2;
						this.fxMats.Add(material2);
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		foreach (Material material3 in list)
		{
			if (material3 != null)
			{
				UnityEngine.Object.Destroy(material3);
			}
		}
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x00061DBC File Offset: 0x0005FFBC
	public void SetRandomizedBones(bool isRandomized)
	{
		if (!this.isRandomized && !isRandomized)
		{
			return;
		}
		this.isRandomized = isRandomized;
		if (this.IsAssetLoadComplete)
		{
			if (isRandomized)
			{
				base.StartCoroutine(this.RandomizeBones());
				return;
			}
			this.ResetRandomBones();
		}
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x060010BE RID: 4286 RVA: 0x00061DF0 File Offset: 0x0005FFF0
	// (set) Token: 0x060010BF RID: 4287 RVA: 0x00061E18 File Offset: 0x00060018
	private static BoneAdjustmentPresets BoneRandomizerPreset
	{
		get
		{
			if (AssetController.boneRandomizerPreset == null)
			{
				AssetController.boneRandomizerPreset = (BoneAdjustmentPresets)Resources.Load("RandomBones");
			}
			return AssetController.boneRandomizerPreset;
		}
		set
		{
			AssetController.boneRandomizerPreset = value;
		}
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x00061E20 File Offset: 0x00060020
	protected IEnumerator RandomizeBones()
	{
		if (this.currentAsset.GetComponent<Animator>() && this.currentAsset.GetComponent<BoneCustomizer>())
		{
			BoneCustomizer customizer = this.currentAsset.GetComponent<BoneCustomizer>();
			if (!customizer.boneAdjustmentPresets.Contains(AssetController.BoneRandomizerPreset))
			{
				customizer.boneAdjustmentPresets.Add(AssetController.BoneRandomizerPreset);
			}
			customizer.update = true;
			float[] array = new float[]
			{
				0f,
				0.1f,
				0.2f,
				0.8f,
				0.9f,
				1f
			};
			foreach (BoneAdjust boneAdjust in AssetController.BoneRandomizerPreset.boneAdjustments)
			{
				customizer.ValueUpdate(array[UnityEngine.Random.Range(0, array.Length)], boneAdjust);
			}
			customizer.apply = true;
			while (customizer.apply)
			{
				yield return null;
			}
			customizer = null;
		}
		yield break;
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x00061E2F File Offset: 0x0006002F
	protected void ResetRandomBones()
	{
		if (this.currentAsset.GetComponent<Animator>() && this.currentAsset.GetComponent<BoneCustomizer>())
		{
			this.currentAsset.GetComponent<BoneCustomizer>().RestoreDefaults();
		}
	}

	// Token: 0x04000C3A RID: 3130
	protected Entity entity;

	// Token: 0x04000C3B RID: 3131
	protected GameObject orbGO;

	// Token: 0x04000C3C RID: 3132
	protected GameObject defaultPrefab;

	// Token: 0x04000C3D RID: 3133
	public GameObject currentAsset;

	// Token: 0x04000C3E RID: 3134
	protected Transform assetTransform;

	// Token: 0x04000C41 RID: 3137
	protected string defaultPrefabName;

	// Token: 0x04000C42 RID: 3138
	protected BundleInfo defaultPrefabBundle;

	// Token: 0x04000C43 RID: 3139
	protected Vector3 weaponTipPosition = Vector3.zero;

	// Token: 0x04000C44 RID: 3140
	protected Vector3 weaponTipLastPosition = Vector3.zero;

	// Token: 0x04000C45 RID: 3141
	private Dictionary<Renderer, Material> matMap = new Dictionary<Renderer, Material>();

	// Token: 0x04000C46 RID: 3142
	private HashSet<Material> fxMats = new HashSet<Material>();

	// Token: 0x04000C47 RID: 3143
	private EffectTemplate.ShaderFxType currentShaderFxType;

	// Token: 0x04000C48 RID: 3144
	private Hashtable currentShaderFx;

	// Token: 0x04000C49 RID: 3145
	private Dictionary<string, GameObject> particleMap = new Dictionary<string, GameObject>();

	// Token: 0x04000C4A RID: 3146
	private List<string> currentParticleFxCollection = new List<string>();

	// Token: 0x04000C4B RID: 3147
	private bool isRandomized;

	// Token: 0x04000C4C RID: 3148
	public bool showorb = true;

	// Token: 0x04000C4D RID: 3149
	public string Error;

	// Token: 0x04000C4E RID: 3150
	public bool IsAssetLoadComplete;

	// Token: 0x04000C4F RID: 3151
	protected Dictionary<EquipItemSlot, EquipItem> equips = new Dictionary<EquipItemSlot, EquipItem>();

	// Token: 0x04000C50 RID: 3152
	protected Dictionary<string, AssetBundleLoader> loaders = new Dictionary<string, AssetBundleLoader>();

	// Token: 0x04000C52 RID: 3154
	private static int tweenID = 0;

	// Token: 0x04000C53 RID: 3155
	private string tweenName;

	// Token: 0x04000C54 RID: 3156
	private static readonly int RBlendID = Shader.PropertyToID("_RBlend");

	// Token: 0x04000C55 RID: 3157
	private static readonly int GBlendID = Shader.PropertyToID("_GBlend");

	// Token: 0x04000C56 RID: 3158
	private static readonly int BBlendID = Shader.PropertyToID("_BBlend");

	// Token: 0x04000C57 RID: 3159
	private static readonly int RColorID = Shader.PropertyToID("_RColor");

	// Token: 0x04000C58 RID: 3160
	private static readonly int GColorID = Shader.PropertyToID("_GColor");

	// Token: 0x04000C59 RID: 3161
	private static readonly int BColorID = Shader.PropertyToID("_BColor");

	// Token: 0x04000C5A RID: 3162
	private static readonly Dictionary<int, AssetController.ItemShaderFeatures> itemShaderFeatures = new Dictionary<int, AssetController.ItemShaderFeatures>();

	// Token: 0x04000C5B RID: 3163
	private static readonly int SetGrayscaleID = Shader.PropertyToID("_SetGrayscale");

	// Token: 0x04000C5C RID: 3164
	public Coroutine LoadRoutine;

	// Token: 0x04000C5D RID: 3165
	private readonly List<AssetBundleLoader> retiredLoaders = new List<AssetBundleLoader>();

	// Token: 0x04000C5F RID: 3167
	private EntityAsset pendingAsset;

	// Token: 0x04000C60 RID: 3168
	private bool lookPending;

	// Token: 0x04000C61 RID: 3169
	private EquipItemSlot? pendingHand;

	// Token: 0x04000C62 RID: 3170
	private bool loadFailedDuringBuild;

	// Token: 0x04000C63 RID: 3171
	protected bool rebuildingInPlace;

	// Token: 0x04000C64 RID: 3172
	private static BoneAdjustmentPresets boneRandomizerPreset;

	// Token: 0x020009C5 RID: 2501
	[Flags]
	public enum ItemShaderFeatures
	{
		// Token: 0x04003E4D RID: 15949
		None = 0,
		// Token: 0x04003E4E RID: 15950
		ColorR = 1,
		// Token: 0x04003E4F RID: 15951
		ColorG = 2,
		// Token: 0x04003E50 RID: 15952
		ColorB = 4,
		// Token: 0x04003E51 RID: 15953
		BlendModes = 8
	}
}
