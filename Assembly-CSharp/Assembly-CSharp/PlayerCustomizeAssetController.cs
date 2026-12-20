using System;
using System.Collections;
using System.Collections.Generic;
using StatCurves;
using UnityEngine;

// Token: 0x02000292 RID: 658
public class PlayerCustomizeAssetController : PlayerAssetController
{
	// Token: 0x17000268 RID: 616
	// (get) Token: 0x060012ED RID: 4845 RVA: 0x0006EFAD File Offset: 0x0006D1AD
	// (set) Token: 0x060012EE RID: 4846 RVA: 0x0006EFB5 File Offset: 0x0006D1B5
	private List<GameObject> HelmetGameobjects { get; set; }

	// Token: 0x060012EF RID: 4847 RVA: 0x0006EFBE File Offset: 0x0006D1BE
	public override void Awake()
	{
		base.Awake();
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x0006EFC8 File Offset: 0x0006D1C8
	public override void InitializeMainTexture()
	{
		base.InitializeMainTexture();
		if (this.hairTex != null)
		{
			this.oldHairTex = this.hairTex;
		}
		if (this.armorMaskTex != null)
		{
			this.oldArmorMaskTex = this.armorMaskTex;
		}
		if (this.skinTex != null)
		{
			this.oldSkinTex = this.skinTex;
		}
		this.hairTex = new Texture2D(1024, 1024, TextureFormat.ARGB32, true);
		this.armorMaskTex = new Texture2D(1024, 1024, TextureFormat.ARGB32, true);
		this.skinTex = new Texture2D(1024, 1024, TextureFormat.ARGB32, true);
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x0006F070 File Offset: 0x0006D270
	public override void AssignTexturesToMaterial()
	{
		base.AssignTexturesToMaterial();
		if (this.matMain == null)
		{
			return;
		}
		this.matMain.SetTexture("_HairTex", this.hairTex);
		this.matMain.SetTexture("_SkinTex", this.skinTex);
		this.matMain.SetTexture("_ArmorMaskTex", this.armorMaskTex);
		UnityEngine.Object.Destroy(this.oldHairTex);
		UnityEngine.Object.Destroy(this.oldSkinTex);
		UnityEngine.Object.Destroy(this.oldArmorMaskTex);
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x0006F0F8 File Offset: 0x0006D2F8
	protected override void Destroy()
	{
		UnityEngine.Object.Destroy(this.hairTex);
		UnityEngine.Object.Destroy(this.armorMaskTex);
		UnityEngine.Object.Destroy(this.skinTex);
		if (this.HelmetGameobjects != null && this.HelmetGameobjects.Count > 0)
		{
			this.HelmetGameobjects.Clear();
		}
		UnityEngine.Object.Destroy(this.BlitCompositor);
		base.Destroy();
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x0006F158 File Offset: 0x0006D358
	protected override IEnumerator Instantiate()
	{
		AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(this.defaultPrefabName);
		yield return abr;
		base.SetCurrentAsset(this.defaultPrefabName, this.defaultPrefabBundle.FileName, abr.asset as GameObject);
		this.currentAsset.SetActive(false);
		string prefix = (base.entityAsset.gender == "F") ? "Female_" : "Male_";
		string a = PlayerAssetController.LegsMeshes[(int)this.equips[EquipItemSlot.Armor].GetMeshType1(base.entityAsset.gender)];
		string a2 = PlayerAssetController.ShirtMeshes[(int)this.equips[EquipItemSlot.Armor].GetMeshType0(base.entityAsset.gender)];
		bool isRobeEquipped = false;
		bool isGloveOverride = false;
		bool isHeadOverride = false;
		if (string.IsNullOrEmpty(this.equips[EquipItemSlot.Armor].AssetName))
		{
			isRobeEquipped = (a == "Legs_Robe" || a == "Legs_Pants" || a == "Legs_TatteredRobe");
			isGloveOverride = (a2 == "Shirt_Robe" || a2 == "Shirt_Jacket" || a2 == "Shirt_Jacket02" || a2 == "Shirt_Jacket03" || a2 == "Shirt_Jacket04" || a2 == "Shirt_ComboLongCoat" || a2 == "Shirt_TatteredRobe");
			abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(prefix + PlayerAssetController.ShirtMeshes[(int)this.equips[EquipItemSlot.Armor].GetMeshType0(base.entityAsset.gender)]);
			yield return abr;
			GameObject gameObject = abr.asset as GameObject;
			base.InstantiateWithChildrenAndLinkBones(gameObject, this.currentAsset.transform);
			this.matMain = new Material(gameObject.GetComponentsInChildren<SkinnedMeshRenderer>()[0].sharedMaterial);
			abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(prefix + PlayerAssetController.LegsMeshes[(int)this.equips[EquipItemSlot.Armor].GetMeshType1(base.entityAsset.gender)]);
			yield return abr;
			base.InstantiateWithChildrenAndLinkBones(abr.asset as GameObject, this.currentAsset.transform);
		}
		else
		{
			abr = this.loaders[this.equips[EquipItemSlot.Armor].bundle.FileName].Asset.LoadAssetAsync<GameObject>(base.entityAsset.gender + "_" + this.equips[EquipItemSlot.Armor].AssetName);
			yield return abr;
			GameObject gameObject2 = abr.asset as GameObject;
			if (gameObject2.GetComponent<EquipHelper>())
			{
				EquipHelper component = gameObject2.GetComponent<EquipHelper>();
				for (int i = 0; i < component.equipTags.Count; i++)
				{
					if (component.equipTags[i].equipTag.ToLower() == "head" && component.equipTags[i].gameObjects.Count > 0 && ((this.equips.ContainsKey(EquipItemSlot.Helm) && this.equips[EquipItemSlot.Helm].GetMeshType0(base.entityAsset.gender) != 2) || !this.equips.ContainsKey(EquipItemSlot.Helm)))
					{
						for (int j = 0; j < component.equipTags[i].gameObjects.Count; j++)
						{
							base.InstantiateWithChildrenAndLinkBones(component.equipTags[i].gameObjects[j], this.currentAsset.transform);
							isHeadOverride = true;
						}
					}
				}
			}
			base.InstantiateWithChildrenAndLinkBones(gameObject2, this.currentAsset.transform);
			this.matMain = new Material(gameObject2.GetComponentsInChildren<SkinnedMeshRenderer>()[0].sharedMaterial);
			if (this.equips[EquipItemSlot.Armor].Mesh0 == 1)
			{
				isRobeEquipped = true;
			}
			if (this.equips[EquipItemSlot.Armor].Mesh1 == 1)
			{
				isGloveOverride = true;
			}
		}
		if ((!this.equips.ContainsKey(EquipItemSlot.Helm) || this.equips[EquipItemSlot.Helm].GetMeshType0(base.entityAsset.gender) != 2) && !isHeadOverride)
		{
			abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(prefix + "Head_Human");
			yield return abr;
			base.InstantiateMeshLinkBones(abr.asset as GameObject);
		}
		int num = 0;
		if (this.equips.ContainsKey(EquipItemSlot.Boots))
		{
			if (isRobeEquipped)
			{
				num = 2;
			}
			else
			{
				num = (int)this.equips[EquipItemSlot.Boots].GetMeshType0(base.entityAsset.gender);
			}
		}
		BundleInfo bundleInfo;
		string assetName;
		if (this.equips.ContainsKey(EquipItemSlot.Boots) && !string.IsNullOrEmpty(this.equips[EquipItemSlot.Boots].AssetName) && !isRobeEquipped)
		{
			bundleInfo = this.equips[EquipItemSlot.Boots].bundle;
			assetName = base.entityAsset.gender + "_" + this.equips[EquipItemSlot.Boots].AssetName;
		}
		else
		{
			bundleInfo = this.defaultPrefabBundle;
			assetName = prefix + PlayerAssetController.BootsMeshes[num];
		}
		abr = this.loaders[bundleInfo.FileName].Asset.LoadAssetAsync<GameObject>(assetName);
		yield return abr;
		base.InstantiateAllMeshLinkBones(abr.asset as GameObject);
		int num2 = 0;
		if (this.equips.ContainsKey(EquipItemSlot.Weapon))
		{
			num2 = (int)this.equips[EquipItemSlot.Weapon].GetMeshType1(base.entityAsset.gender);
		}
		int num3 = 0;
		if (!isGloveOverride && this.equips.ContainsKey(EquipItemSlot.Gloves))
		{
			num3 = (int)this.equips[EquipItemSlot.Gloves].GetMeshType0(base.entityAsset.gender);
		}
		if (this.equips.ContainsKey(EquipItemSlot.Gloves) && !string.IsNullOrEmpty(this.equips[EquipItemSlot.Gloves].AssetName) && !isGloveOverride)
		{
			bundleInfo = this.equips[EquipItemSlot.Gloves].bundle;
			assetName = base.entityAsset.gender + "_" + this.equips[EquipItemSlot.Gloves].AssetName;
		}
		else
		{
			bundleInfo = this.defaultPrefabBundle;
			assetName = prefix + PlayerAssetController.GlovesMeshes[num3];
		}
		if (num2 == 0)
		{
			abr = this.loaders[bundleInfo.FileName].Asset.LoadAssetAsync<GameObject>(assetName + "_L");
			yield return abr;
			base.InstantiateAllMeshLinkBones(abr.asset as GameObject);
			abr = this.loaders[bundleInfo.FileName].Asset.LoadAssetAsync<GameObject>(assetName + "_R");
			yield return abr;
			base.InstantiateAllMeshLinkBones(abr.asset as GameObject);
		}
		else if (num2 == 1)
		{
			abr = this.loaders[bundleInfo.FileName].Asset.LoadAssetAsync<GameObject>(assetName + "_L");
			yield return abr;
			base.InstantiateAllMeshLinkBones(abr.asset as GameObject);
		}
		if (this.equips.ContainsKey(EquipItemSlot.Belt))
		{
			abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Belt]);
			yield return abr;
			GameObject source = abr.asset as GameObject;
			base.InstantiateAllMeshLinkBones(source);
		}
		this.currentAsset.gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
		Transform probeAnchor = this.boneCatelog["Pelvis"];
		SkinnedMeshRenderer[] componentsInChildren = this.currentAsset.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		for (int k = 0; k < componentsInChildren.Length; k++)
		{
			componentsInChildren[k].rootBone = this.boneCatelog["Pelvis"];
			componentsInChildren[k].probeAnchor = probeAnchor;
			componentsInChildren[k].material = this.matMain;
		}
		this.matMain.shader = Shader.Find("AE/AQ3D/Character (Spec) Customize");
		this.matMain.mainTexture = this.main_d;
		this.matMain.SetTexture("_HairTex", this.hairTex);
		this.matMain.SetTexture("_SkinTex", this.skinTex);
		this.matMain.SetTexture("_ArmorMaskTex", this.armorMaskTex);
		this.matMain.SetColor("_SkinColorA", StylesUtil.ParseColor(base.entityAsset.ColorSkinA));
		this.matMain.SetColor("_SkinColorB", StylesUtil.ParseColor(base.entityAsset.ColorSkinB));
		this.matMain.SetColor("_HairColor", StylesUtil.ParseColor(base.entityAsset.ColorHair));
		this.matMain.SetColor("_BrowColor", StylesUtil.ParseColor(base.entityAsset.ColorBrow));
		Color value = StylesUtil.ParseColor(base.entityAsset.ColorEye);
		Color value2 = StylesUtil.ParseColor(base.entityAsset.ColorLip);
		if (base.entityAsset.Face == 1)
		{
			this.matMain.SetTexture("_FaceTex", null);
		}
		if (this.equips[EquipItemSlot.Armor].RegionType == 1 || this.equips[EquipItemSlot.Armor].RegionType == 3)
		{
			value.a = 0f;
		}
		if (this.equips[EquipItemSlot.Armor].RegionType == 1 || this.equips[EquipItemSlot.Armor].RegionType == 2)
		{
			value2.a = 0f;
		}
		this.matMain.SetColor("_EyeColor", value);
		this.matMain.SetColor("_LipColor", value2);
		base.SetFaceOffset(this.isBlinking ? this.face_DefaultOffset : this.face_DeadOffset);
		this.currentAsset.SetActive(false);
		Transform parent = this.boneCatelog["Helmet_Mount"];
		if (this.equips.ContainsKey(EquipItemSlot.Helm))
		{
			if (this.HelmetGameobjects == null)
			{
				this.HelmetGameobjects = new List<GameObject>();
			}
			else if (this.HelmetGameobjects.Count > 0)
			{
				this.HelmetGameobjects.Clear();
			}
			abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Helm]);
			yield return abr;
			GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
			gameObject3.SetLayerRecursively(Layers.OTHER_PLAYERS);
			PlayerAssetController.SetHelmColors(gameObject3, this.equips[EquipItemSlot.Helm].ColorR, this.equips[EquipItemSlot.Helm].ColorG, this.equips[EquipItemSlot.Helm].ColorB, StylesUtil.ParseColor(base.entityAsset.ColorHair), StylesUtil.ParseColor(base.entityAsset.ColorSkinA), StylesUtil.ParseColor(base.entityAsset.ColorSkinB), StylesUtil.ParseColor(base.entityAsset.ColorEye), StylesUtil.ParseColor(base.entityAsset.ColorLip), StylesUtil.ParseColor(base.entityAsset.ColorBrow), probeAnchor, this.equips[EquipItemSlot.Helm].IsRaw);
			AssetController.SetItemBlendModes(gameObject3, this.equips[EquipItemSlot.Helm]);
			if (this.equips[EquipItemSlot.Helm].GetMeshType0(base.entityAsset.gender) != 0 && gameObject3.GetComponentInChildren<SkinnedMeshRenderer>())
			{
				this.HelmetGameobjects.AddRange(base.InstantiateWithChildrenAndLinkBones(gameObject3, parent));
				UnityEngine.Object.Destroy(gameObject3);
			}
			else
			{
				this.HelmetGameobjects.Add(gameObject3);
				gameObject3.transform.SetParent(parent, false);
			}
		}
		if (this.equips.ContainsKey(EquipItemSlot.Shoulders))
		{
			abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Shoulders]);
			yield return abr;
			GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
			gameObject4.SetLayerRecursively(Layers.OTHER_PLAYERS);
			AssetController.SetItemColors(gameObject4, this.equips[EquipItemSlot.Shoulders].ColorR, this.equips[EquipItemSlot.Shoulders].ColorG, this.equips[EquipItemSlot.Shoulders].ColorB, probeAnchor, this.equips[EquipItemSlot.Shoulders].IsRaw, "", "");
			AssetController.SetItemBlendModes(gameObject4, this.equips[EquipItemSlot.Shoulders]);
			int meshType = (int)this.equips[EquipItemSlot.Shoulders].GetMeshType0(base.entityAsset.gender);
			if (meshType == 1)
			{
				base.InstantiateWithChildrenAndLinkBones(gameObject4, this.currentAsset.transform);
			}
			else
			{
				if (meshType == 0 || meshType == 2)
				{
					gameObject4.transform.SetParent(this.boneCatelog["R_Shoulder_Mount"], false);
				}
				if (meshType == 0 || meshType == 3)
				{
					UnityEngine.Object.Instantiate<GameObject>(gameObject4).transform.SetParent(this.boneCatelog["L_Shoulder_Mount"], false);
				}
			}
			if (meshType == 1 || meshType == 3)
			{
				UnityEngine.Object.Destroy(gameObject4);
			}
		}
		if (this.equips.ContainsKey(EquipItemSlot.Weapon))
		{
			if (this.equips[EquipItemSlot.Weapon].GetMeshType0(base.entityAsset.gender) != 1)
			{
				abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Weapon]);
				yield return abr;
				GameObject gameObject5 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
				gameObject5.SetLayerRecursively(Layers.OTHER_PLAYERS);
				AssetController.SetItemColors(gameObject5, this.equips[EquipItemSlot.Weapon].ColorR, this.equips[EquipItemSlot.Weapon].ColorG, this.equips[EquipItemSlot.Weapon].ColorB, probeAnchor, this.equips[EquipItemSlot.Weapon].IsRaw, "", "");
				AssetController.SetItemBlendModes(gameObject5, this.equips[EquipItemSlot.Weapon]);
				if (base.entityAsset.WeaponRequired == EquipItemSlot.Bow)
				{
					gameObject5.transform.SetParent(this.boneCatelog["L_ArmHand_Mount"], false);
				}
				else
				{
					gameObject5.transform.SetParent(this.boneCatelog["R_ArmHand_Mount"], false);
				}
				if (base.entityAsset.DualWield || this.equips[base.entityAsset.Current].GetMeshType0(base.entityAsset.gender) == 2)
				{
					GameObject gameObject6 = UnityEngine.Object.Instantiate<GameObject>(gameObject5);
					gameObject6.transform.SetParent(this.boneCatelog["L_ArmHand_Mount"], false);
					Vector3 lossyScale = gameObject5.transform.lossyScale;
					Vector3 vector = new Vector3(1f / lossyScale.x, 1f / lossyScale.y, 1f / lossyScale.z);
					ParticleSystem[] componentsInChildren2 = gameObject6.GetComponentsInChildren<ParticleSystem>();
					if (componentsInChildren2.Length > 1)
					{
						foreach (ParticleSystem particleSystem in componentsInChildren2)
						{
							ParticleSystemRenderer component2 = particleSystem.GetComponent<ParticleSystemRenderer>();
							if (component2.alignment != ParticleSystemRenderSpace.Local)
							{
								particleSystem.main.scalingMode = ParticleSystemScalingMode.Hierarchy;
								component2.alignment = ParticleSystemRenderSpace.Facing;
								component2.pivot = new Vector3(component2.pivot.x, component2.pivot.y, component2.pivot.z * -1f);
								if (particleSystem.transform != gameObject6.transform)
								{
									particleSystem.transform.localScale = new Vector3(particleSystem.transform.localScale.x * vector.x, particleSystem.transform.localScale.y * vector.y, particleSystem.transform.localScale.z * vector.z);
								}
							}
						}
					}
					else if (componentsInChildren2 != null && componentsInChildren2.Length == 1)
					{
						ParticleSystemRenderer component3 = componentsInChildren2[0].GetComponent<ParticleSystemRenderer>();
						if (component3.alignment != ParticleSystemRenderSpace.Local)
						{
							componentsInChildren2[0].main.scalingMode = ParticleSystemScalingMode.Hierarchy;
							component3.alignment = ParticleSystemRenderSpace.Facing;
							component3.pivot = new Vector3(component3.pivot.x, component3.pivot.y, component3.pivot.z * -1f);
							if (componentsInChildren2[0].transform != gameObject6.transform)
							{
								componentsInChildren2[0].transform.localScale = new Vector3(componentsInChildren2[0].transform.localScale.x * vector.x, componentsInChildren2[0].transform.localScale.y * vector.y, componentsInChildren2[0].transform.localScale.z * vector.z);
							}
						}
					}
				}
			}
			else
			{
				if (base.entityAsset.DualWield)
				{
					EquipItem equipItem = new EquipItem(this.equips[EquipItemSlot.Weapon]);
					EquipItem equipItem2 = equipItem;
					equipItem2.AssetName += "_Dual";
					abr = base.LoadAssetFromBundle(equipItem);
					yield return abr;
					if (abr.asset == null)
					{
						abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Weapon]);
						yield return abr;
					}
				}
				else
				{
					abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Weapon]);
					yield return abr;
				}
				GameObject gameObject7 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
				gameObject7.SetLayerRecursively(Layers.OTHER_PLAYERS);
				AssetController.SetItemColors(gameObject7, this.equips[EquipItemSlot.Weapon].ColorR, this.equips[EquipItemSlot.Weapon].ColorG, this.equips[EquipItemSlot.Weapon].ColorB, probeAnchor, this.equips[EquipItemSlot.Weapon].IsRaw, "", "");
				AssetController.SetItemBlendModes(gameObject7, this.equips[EquipItemSlot.Weapon]);
				base.InstantiateWithChildrenAndLinkBones(gameObject7, this.currentAsset.transform);
				UnityEngine.Object.Destroy(gameObject7);
			}
		}
		if (this.equips.ContainsKey(EquipItemSlot.Back))
		{
			parent = this.boneCatelog["Back_Mount"];
			abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Back]);
			yield return abr;
			GameObject gameObject8 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
			gameObject8.SetLayerRecursively(Layers.OTHER_PLAYERS);
			AssetController.SetItemColors(gameObject8, this.equips[EquipItemSlot.Back].ColorR, this.equips[EquipItemSlot.Back].ColorG, this.equips[EquipItemSlot.Back].ColorB, probeAnchor, this.equips[EquipItemSlot.Back].IsRaw, "", "");
			AssetController.SetItemBlendModes(gameObject8, this.equips[EquipItemSlot.Back]);
			if (this.equips[EquipItemSlot.Back].GetMeshType0(base.entityAsset.gender) == 0)
			{
				gameObject8.transform.SetParent(parent, false);
			}
			else
			{
				base.InstantiateWithChildrenAndLinkBones(gameObject8, parent);
				UnityEngine.Object.Destroy(gameObject8);
			}
		}
		if (this.equips.ContainsKey(EquipItemSlot.BackAccessory))
		{
			parent = this.boneCatelog["Back_Mount"];
			abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.BackAccessory]);
			yield return abr;
			GameObject gameObject9 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
			gameObject9.SetLayerRecursively(Layers.OTHER_PLAYERS);
			AssetController.SetItemColors(gameObject9, this.equips[EquipItemSlot.BackAccessory].ColorR, this.equips[EquipItemSlot.BackAccessory].ColorG, this.equips[EquipItemSlot.BackAccessory].ColorB, probeAnchor, this.equips[EquipItemSlot.BackAccessory].IsRaw, "", "");
			AssetController.SetItemBlendModes(gameObject9, this.equips[EquipItemSlot.BackAccessory]);
			if (this.equips[EquipItemSlot.BackAccessory].GetMeshType0(base.entityAsset.gender) == 0)
			{
				gameObject9.transform.SetParent(parent, false);
			}
			else
			{
				base.InstantiateWithChildrenAndLinkBones(gameObject9, parent);
				UnityEngine.Object.Destroy(gameObject9);
			}
		}
		yield return this.UpdateHairCoroutine();
		yield return this.UpdateBraidCoroutine();
		yield return this.UpdateStacheCoroutine();
		yield return this.UpdateBeardCoroutine();
		base.hideOrb();
		base.StartBlink();
		this.currentAsset.SetActive(true);
		this.OnAssetUpdated(this.currentAsset);
		yield break;
	}

	// Token: 0x060012F4 RID: 4852 RVA: 0x0006F167 File Offset: 0x0006D367
	public void UpdateAll()
	{
		base.StopAllCoroutines();
		base.StartCoroutine(this.UpdateAllRoutine());
		base.StartBlink();
	}

	// Token: 0x060012F5 RID: 4853 RVA: 0x0006F184 File Offset: 0x0006D384
	private void StopControllerRoutines()
	{
		base.StopCoroutine(this.Instantiate());
		base.StopCoroutine(this.UpdateAllRoutine());
		base.StopCoroutine(this.UpdateSkinColorRoutine());
		base.StopCoroutine(this.UpdateBraidCoroutine());
		base.StopCoroutine(this.UpdateBeardCoroutine());
		base.StopCoroutine(this.UpdateStacheCoroutine());
		base.StopCoroutine(base.CompositeRoutine(null));
	}

	// Token: 0x060012F6 RID: 4854 RVA: 0x0006F1E6 File Offset: 0x0006D3E6
	private IEnumerator UpdateAllRoutine()
	{
		GameObject hair = null;
		GameObject braid = null;
		GameObject stache = null;
		GameObject beard = null;
		string text = "";
		if (!this.equips.ContainsKey(EquipItemSlot.Helm) || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) == 1 || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) == 2)
		{
			text = ((base.entityAsset.gender == "M") ? StylesUtil.HairStyles[base.entityAsset.Hair].MaleHairName : StylesUtil.HairStyles[base.entityAsset.Hair].FemaleHairName);
		}
		if (text != "")
		{
			AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(text);
			yield return abr;
			hair = (abr.asset as GameObject);
			abr = null;
		}
		if (base.entityAsset.Braid > 0)
		{
			string str = (base.entityAsset.gender == "F") ? "Female_" : "Male_";
			AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(str + StylesUtil.BraidStyles[base.entityAsset.Braid].BraidName);
			yield return abr;
			braid = (abr.asset as GameObject);
			abr = null;
		}
		if (base.entityAsset.Stache > 0 && StylesUtil.StacheStyles[base.entityAsset.Stache].Type == 0)
		{
			string str2 = (base.entityAsset.gender == "F") ? "Female_" : "Male_";
			AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(str2 + StylesUtil.StacheStyles[base.entityAsset.Stache].StacheName);
			yield return abr;
			stache = (abr.asset as GameObject);
			abr = null;
		}
		if (base.entityAsset.Beard > 0 && StylesUtil.BeardStyles[base.entityAsset.Beard].Type == 0)
		{
			string str3 = (base.entityAsset.gender == "F") ? "Female_" : "Male_";
			AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(str3 + StylesUtil.BeardStyles[base.entityAsset.Beard].BeardName);
			yield return abr;
			beard = (abr.asset as GameObject);
			abr = null;
		}
		yield return base.CompositeRoutine(this.BlitCompositor);
		UnityEngine.Object.Destroy(this.hairGO);
		UnityEngine.Object.Destroy(this.braidGO);
		UnityEngine.Object.Destroy(this.stacheGO);
		UnityEngine.Object.Destroy(this.beardGO);
		if (hair != null)
		{
			this.hairGO = base.InstantiateMeshLinkBones(hair);
			PlayerAssetController.ApplyHairColor(this.hairGO.GetComponent<Renderer>(), StylesUtil.ParseColor(base.entityAsset.ColorHair));
		}
		if ((!this.equips.ContainsKey(EquipItemSlot.Helm) || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) == 1 || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) == 2) && braid != null)
		{
			this.braidGO = base.InstantiateMeshLinkBones(braid);
			this.braidGO.GetComponent<SkinnedMeshRenderer>().sharedMaterial = this.matMain;
		}
		if (!this.equips.ContainsKey(EquipItemSlot.Helm) || this.equips[EquipItemSlot.Helm].GetMeshType0(base.entityAsset.gender) != 2 || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) > 1)
		{
			if (stache != null)
			{
				this.stacheGO = base.InstantiateMeshLinkBones(stache);
				this.stacheGO.GetComponent<SkinnedMeshRenderer>().sharedMaterial = this.matMain;
			}
			if (beard != null)
			{
				this.beardGO = base.InstantiateMeshLinkBones(beard);
				this.beardGO.GetComponent<SkinnedMeshRenderer>().sharedMaterial = this.matMain;
			}
		}
		if (this.hairGO != null)
		{
			PlayerAssetController.ApplyHairColor(this.hairGO.GetComponent<Renderer>(), StylesUtil.ParseColor(base.entityAsset.ColorHair));
		}
		if (this.matMain != null)
		{
			this.matMain.SetColor("_EyeColor", StylesUtil.ParseColor(base.entityAsset.ColorEye));
			this.matMain.SetColor("_LipColor", StylesUtil.ParseColor(base.entityAsset.ColorLip));
			this.matMain.SetColor("_HairColor", StylesUtil.ParseColor(base.entityAsset.ColorHair));
			this.matMain.SetColor("_SkinColorA", StylesUtil.ParseColor(base.entityAsset.ColorSkinA));
			this.matMain.SetColor("_SkinColorB", StylesUtil.ParseColor(base.entityAsset.ColorSkinB));
			this.matMain.SetColor("_BrowColor", StylesUtil.ParseColor(base.entityAsset.ColorBrow));
		}
		yield break;
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x0006F1F8 File Offset: 0x0006D3F8
	public void UpdateHairColor()
	{
		if (this.hairGO != null)
		{
			this.matMain.SetColor("_HairColor", StylesUtil.ParseColor(base.entityAsset.ColorHair));
			PlayerAssetController.ApplyHairColor(this.hairGO.GetComponent<Renderer>(), StylesUtil.ParseColor(base.entityAsset.ColorHair));
			this.UpdateHelmColors();
		}
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x0006F25C File Offset: 0x0006D45C
	public void UpdateSkinColor()
	{
		if (this.matMain != null)
		{
			this.matMain.SetColor("_SkinColorA", StylesUtil.ParseColor(base.entityAsset.ColorSkinA));
			this.matMain.SetColor("_SkinColorB", StylesUtil.ParseColor(base.entityAsset.ColorSkinB));
			this.UpdateHelmColors();
		}
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x0006F2BD File Offset: 0x0006D4BD
	public void UpdateHairSkinColor()
	{
		base.StopAllCoroutines();
		this.SkinColorRoutine = base.StartCoroutine(this.UpdateSkinColorRoutine());
		this.UpdateHairColor();
		this.UpdateHelmColors();
		base.StartBlink();
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x0006F2E9 File Offset: 0x0006D4E9
	private IEnumerator UpdateSkinColorRoutine()
	{
		yield return base.StartCoroutine(base.CompositeRoutine(this.BlitCompositor));
		this.SkinColorRoutine = null;
		yield break;
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x0006F2F8 File Offset: 0x0006D4F8
	public void UpdateBrowColor()
	{
		if (this.matMain != null)
		{
			this.matMain.SetColor("_BrowColor", StylesUtil.ParseColor(base.entityAsset.ColorBrow));
			this.UpdateHelmColors();
		}
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x0006F32E File Offset: 0x0006D52E
	public void UpdateLipColor()
	{
		if (this.matMain != null)
		{
			this.matMain.SetColor("_LipColor", StylesUtil.ParseColor(base.entityAsset.ColorLip));
			this.UpdateHelmColors();
		}
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x0006F364 File Offset: 0x0006D564
	public void UpdateEyeColor()
	{
		if (this.matMain != null)
		{
			this.matMain.SetColor("_EyeColor", StylesUtil.ParseColor(base.entityAsset.ColorEye));
			this.UpdateHelmColors();
		}
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x0006F39A File Offset: 0x0006D59A
	public void UpdateBraid()
	{
		base.StartCoroutine(this.UpdateBraidCoroutine());
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x0006F3A9 File Offset: 0x0006D5A9
	private IEnumerator UpdateBraidCoroutine()
	{
		if (!this.equips.ContainsKey(EquipItemSlot.Helm) || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) == 1 || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) == 2)
		{
			if (base.entityAsset.Braid > 0)
			{
				string str = (base.entityAsset.gender == "F") ? "Female_" : "Male_";
				AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(str + StylesUtil.BraidStyles[base.entityAsset.Braid].BraidName);
				yield return abr;
				UnityEngine.Object.Destroy(this.braidGO);
				this.braidGO = base.InstantiateMeshLinkBones(abr.asset as GameObject);
				this.braidGO.GetComponent<SkinnedMeshRenderer>().sharedMaterial = this.matMain;
				abr = null;
			}
			else
			{
				UnityEngine.Object.Destroy(this.braidGO);
			}
		}
		yield break;
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x0006F3B8 File Offset: 0x0006D5B8
	public void UpdateBeard()
	{
		this.UpdateHairSkinColor();
		base.StartCoroutine(this.UpdateBeardCoroutine());
	}

	// Token: 0x06001301 RID: 4865 RVA: 0x0006F3CD File Offset: 0x0006D5CD
	private IEnumerator UpdateBeardCoroutine()
	{
		if (!this.equips.ContainsKey(EquipItemSlot.Helm) || this.equips[EquipItemSlot.Helm].GetMeshType0(base.entityAsset.gender) != 2 || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) > 1)
		{
			if (base.entityAsset.Beard > 0 && StylesUtil.BeardStyles[base.entityAsset.Beard].Type == 0)
			{
				string str = (base.entityAsset.gender == "F") ? "Female_" : "Male_";
				AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(str + StylesUtil.BeardStyles[base.entityAsset.Beard].BeardName);
				yield return abr;
				UnityEngine.Object.Destroy(this.beardGO);
				this.beardGO = base.InstantiateMeshLinkBones(abr.asset as GameObject);
				this.beardGO.GetComponent<SkinnedMeshRenderer>().sharedMaterial = this.matMain;
				abr = null;
			}
			else
			{
				UnityEngine.Object.Destroy(this.beardGO);
			}
		}
		yield break;
	}

	// Token: 0x06001302 RID: 4866 RVA: 0x0006F3DC File Offset: 0x0006D5DC
	public void UpdateStache()
	{
		this.UpdateHairSkinColor();
		base.StartCoroutine(this.UpdateStacheCoroutine());
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x0006F3F1 File Offset: 0x0006D5F1
	private IEnumerator UpdateStacheCoroutine()
	{
		if (!this.equips.ContainsKey(EquipItemSlot.Helm) || this.equips[EquipItemSlot.Helm].GetMeshType0(base.entityAsset.gender) != 2 || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) > 1)
		{
			if (base.entityAsset.Stache > 0 && StylesUtil.StacheStyles[base.entityAsset.Stache].Type == 0)
			{
				string str = (base.entityAsset.gender == "F") ? "Female_" : "Male_";
				AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(str + StylesUtil.StacheStyles[base.entityAsset.Stache].StacheName);
				yield return abr;
				UnityEngine.Object.Destroy(this.stacheGO);
				this.stacheGO = base.InstantiateMeshLinkBones(abr.asset as GameObject);
				this.stacheGO.GetComponent<SkinnedMeshRenderer>().sharedMaterial = this.matMain;
				abr = null;
			}
			else
			{
				UnityEngine.Object.Destroy(this.stacheGO);
			}
		}
		yield break;
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x0006F400 File Offset: 0x0006D600
	public void UpdateHair()
	{
		base.StartCoroutine(this.UpdateHairCoroutine());
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x0006F40F File Offset: 0x0006D60F
	private IEnumerator UpdateHairCoroutine()
	{
		string text = "";
		if (!this.equips.ContainsKey(EquipItemSlot.Helm) || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) == 1 || this.equips[EquipItemSlot.Helm].GetMeshType1(base.entityAsset.gender) == 2)
		{
			text = ((base.entityAsset.gender == "M") ? StylesUtil.HairStyles[base.entityAsset.Hair].MaleHairName : StylesUtil.HairStyles[base.entityAsset.Hair].FemaleHairName);
		}
		if (text != "")
		{
			AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(text);
			yield return abr;
			GameObject source = abr.asset as GameObject;
			UnityEngine.Object.Destroy(this.hairGO);
			this.hairGO = base.InstantiateMeshLinkBones(source);
			PlayerAssetController.ApplyHairColor(this.hairGO.GetComponent<Renderer>(), StylesUtil.ParseColor(base.entityAsset.ColorHair));
			abr = null;
		}
		else
		{
			UnityEngine.Object.Destroy(this.hairGO);
		}
		yield break;
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x0006F420 File Offset: 0x0006D620
	private void UpdateHelmColors()
	{
		if (this.equips.ContainsKey(EquipItemSlot.Helm))
		{
			Transform probeAnchor = this.boneCatelog["Pelvis"];
			foreach (GameObject go in this.HelmetGameobjects)
			{
				PlayerAssetController.SetHelmColors(go, this.equips[EquipItemSlot.Helm].ColorR, this.equips[EquipItemSlot.Helm].ColorG, this.equips[EquipItemSlot.Helm].ColorB, StylesUtil.ParseColor(base.entityAsset.ColorHair), StylesUtil.ParseColor(base.entityAsset.ColorSkinA), StylesUtil.ParseColor(base.entityAsset.ColorSkinB), StylesUtil.ParseColor(base.entityAsset.ColorEye), StylesUtil.ParseColor(base.entityAsset.ColorLip), StylesUtil.ParseColor(base.entityAsset.ColorBrow), probeAnchor, this.equips[EquipItemSlot.Helm].IsRaw);
				AssetController.SetItemBlendModes(go, this.equips[EquipItemSlot.Helm]);
			}
		}
	}

	// Token: 0x04000DD9 RID: 3545
	private GameObject braidGO;

	// Token: 0x04000DDA RID: 3546
	private GameObject beardGO;

	// Token: 0x04000DDB RID: 3547
	private GameObject stacheGO;

	// Token: 0x04000DDC RID: 3548
	private GameObject hairGO;

	// Token: 0x04000DDD RID: 3549
	public Texture hairTex;

	// Token: 0x04000DDE RID: 3550
	public Texture armorMaskTex;

	// Token: 0x04000DDF RID: 3551
	public Texture skinTex;

	// Token: 0x04000DE0 RID: 3552
	public TextureCompositor BlitCompositor;

	// Token: 0x04000DE2 RID: 3554
	private Texture oldHairTex;

	// Token: 0x04000DE3 RID: 3555
	private Texture oldArmorMaskTex;

	// Token: 0x04000DE4 RID: 3556
	private Texture oldSkinTex;

	// Token: 0x04000DE5 RID: 3557
	public Coroutine SkinColorRoutine;
}
