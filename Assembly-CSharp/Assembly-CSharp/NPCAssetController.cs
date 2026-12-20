using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using StatCurves;
using UnityEngine;

// Token: 0x0200028D RID: 653
public class NPCAssetController : AssetController
{
	// Token: 0x06001232 RID: 4658 RVA: 0x00069E00 File Offset: 0x00068000
	private void LateUpdate()
	{
		if (this.AnimatedRiderRoot != null)
		{
			this.AnimatedRiderRoot.localPosition += this.riderOffset;
		}
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x00069E2C File Offset: 0x0006802C
	protected override void OnAssetUpdated(GameObject go)
	{
		base.OnAssetUpdated(go);
		this.ApplyMountPhysics();
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x00069E3C File Offset: 0x0006803C
	public void ApplyMountPhysics()
	{
		if (!(this.currentAsset == null))
		{
			EntityAsset entityAsset = base.entityAsset;
			bool flag;
			if (entityAsset == null)
			{
				flag = true;
			}
			else
			{
				Item castItem = entityAsset.CastItem;
				ItemType? itemType = (castItem != null) ? new ItemType?(castItem.Type) : null;
				ItemType itemType2 = ItemType.Mount;
				flag = !(itemType.GetValueOrDefault() == itemType2 & itemType != null);
			}
			if (!flag)
			{
				if (this.mountBodies == null)
				{
					this.mountBodies = new Dictionary<Rigidbody, ValueTuple<bool, bool>>();
					foreach (Rigidbody rigidbody in this.currentAsset.GetComponentsInChildren<Rigidbody>(true))
					{
						this.mountBodies[rigidbody] = new ValueTuple<bool, bool>(rigidbody.isKinematic, rigidbody.detectCollisions);
					}
				}
				int num = SettingsManager.MountPhysics;
				bool flag2 = num == 0 || (num == 1 && this.entity != null && this.entity == Entities.Instance.me);
				foreach (KeyValuePair<Rigidbody, ValueTuple<bool, bool>> keyValuePair in this.mountBodies)
				{
					if (!(keyValuePair.Key == null))
					{
						keyValuePair.Key.isKinematic = (!flag2 || keyValuePair.Value.Item1);
						keyValuePair.Key.detectCollisions = (flag2 && keyValuePair.Value.Item2);
					}
				}
				return;
			}
		}
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x00069FBC File Offset: 0x000681BC
	protected override void Clear()
	{
		this.mountBodies = null;
		if (this.currentAsset != null)
		{
			Util.SafeDestroy(this.currentAsset);
		}
		foreach (AssetBundleLoader assetBundleLoader in this.loaders.Values)
		{
			if (!base.IsRetired(assetBundleLoader))
			{
				assetBundleLoader.Dispose();
			}
		}
		this.loaders.Clear();
		this.request = null;
		base.StopAllCoroutines();
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x0006A054 File Offset: 0x00068254
	protected void FilterMountableEquips(EntityAssetData entityAssetData)
	{
		this.equips.Clear();
		foreach (EquipItem equipItem in base.entityAsset.equips.Values)
		{
			if (equipItem.Mesh0 == 0 && ((equipItem.EquipSlot == EquipItemSlot.Weapon && entityAssetData.RightWeaponMount != null) || (equipItem.EquipSlot == EquipItemSlot.Weapon && entityAssetData.LeftWeaponMount != null) || (equipItem.EquipSlot == EquipItemSlot.Shoulders && entityAssetData.RightShoulderMount != null) || (equipItem.EquipSlot == EquipItemSlot.Shoulders && entityAssetData.LeftShoulderMount != null) || (equipItem.EquipSlot == EquipItemSlot.Helm && entityAssetData.HelmetMount != null)))
			{
				this.equips.Add(equipItem.EquipSlot, equipItem);
			}
		}
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x0006A150 File Offset: 0x00068350
	private bool OptionalPieceLoaded(AssetBundleRequest abr, EquipItem eItem)
	{
		if (abr != null && abr.asset != null)
		{
			return true;
		}
		string[] array = new string[11];
		array[0] = "NPC '";
		int num = 1;
		Entity entity = this.entity;
		array[num] = ((entity != null) ? entity.name : null);
		array[2] = "': ";
		array[3] = eItem.EquipSlot.ToString();
		array[4] = " item ";
		array[5] = eItem.ID.ToString();
		array[6] = " asset '";
		array[7] = eItem.AssetName;
		array[8] = "' not found in ";
		array[9] = ((eItem.bundle != null) ? eItem.bundle.FileName : "(no bundle)");
		array[10] = "; skipped.";
		Debug.LogWarning(string.Concat(array));
		return false;
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x0006A218 File Offset: 0x00068418
	private bool AllBundlesResident()
	{
		if (!AssetBundleManager.IsLoaded(base.entityAsset.bundle))
		{
			return false;
		}
		if (base.entityAsset.equips != null)
		{
			foreach (EquipItem equipItem in base.entityAsset.equips.Values)
			{
				if (equipItem != null && equipItem.Mesh0 == 0 && equipItem.bundle != null && !string.IsNullOrEmpty(equipItem.bundle.FileName) && !AssetBundleManager.IsLoaded(equipItem.bundle))
				{
					return false;
				}
			}
		}
		if (base.entityAsset.npcEquips != null)
		{
			foreach (EquipItem equipItem2 in base.entityAsset.npcEquips)
			{
				if (equipItem2 != null && equipItem2.bundle != null && !string.IsNullOrEmpty(equipItem2.bundle.FileName) && !AssetBundleManager.IsLoaded(equipItem2.bundle))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x0006A34C File Offset: 0x0006854C
	public override IEnumerator LoadAsset(bool disableColliders)
	{
		this.Error = "";
		this.IsAssetLoadComplete = false;
		if (this.showorb && !this.AllBundlesResident())
		{
			base.showOrb();
		}
		if (NPCAssetPreloader.IsPrototypeEligible(this.entity, base.entityAsset, disableColliders, this.MountPreviewItem))
		{
			AssetController prototype = NPCAssetPreloader.GetPrototype(base.entityAsset);
			if (prototype != null)
			{
				this.BuildFromPrototype(prototype.currentAsset);
				yield break;
			}
		}
		this.defaultPrefabName = base.entityAsset.prefab;
		this.defaultPrefabBundle = base.entityAsset.bundle;
		this.request = base.LoadAssetBundle(this.defaultPrefabBundle);
		yield return this.request;
		if (!string.IsNullOrEmpty(this.request.Error))
		{
			base.OnAssetLoadFailed(this.request.Error);
			yield break;
		}
		AssetBundleRequest abr = this.request.Asset.LoadAssetAsync<GameObject>(this.defaultPrefabName);
		yield return abr;
		if (abr.asset == null)
		{
			base.OnAssetLoadFailed(this.defaultPrefabName + " not found in " + this.defaultPrefabBundle.FileName);
			Debug.LogException(new Exception(this.defaultPrefabName + " not found in " + this.defaultPrefabBundle.FileName));
			yield break;
		}
		this.currentAsset = (UnityEngine.Object.Instantiate(abr.asset) as GameObject);
		this.currentAsset.SetActive(false);
		if (base.entityAsset.CastItem != null)
		{
			this.currentAsset.SetLayerRecursively(Layers.OTHER_PLAYERS);
			this.IsRaw = base.entityAsset.CastItem.IsRaw;
		}
		if (disableColliders)
		{
			base.entityAsset.ScaleFactor = this.currentAsset.transform.localScale.x;
		}
		MeshCombine component = this.currentAsset.GetComponent<MeshCombine>();
		if (component != null)
		{
			try
			{
				SkinnedMeshRenderer[] array;
				if (component.pieces == null || component.pieces.Count <= 0)
				{
					array = (from p in this.currentAsset.GetComponentsInChildren<SkinnedMeshRenderer>()
					where p.sharedMesh.isReadable
					select p).ToArray<SkinnedMeshRenderer>();
				}
				else
				{
					array = (from p in component.pieces
					where p != null && p.sharedMesh != null && p.sharedMesh.isReadable
					select p).ToArray<SkinnedMeshRenderer>();
				}
				SkinnedMeshRenderer[] allsmr = array;
				MeshUtil.CombineMesh(this.currentAsset, allsmr, component.RootBone, false);
			}
			catch (Exception innerException)
			{
				Debug.LogException(new Exception(string.Concat(new string[]
				{
					"AQ3DException-> [Error combining mesh: ",
					this.defaultPrefabName,
					" - ",
					this.defaultPrefabBundle.FileName,
					"]"
				}), innerException), base.gameObject);
			}
			UnityEngine.Object.Destroy(component);
		}
		this.currentAsset.name = "charGO";
		EntityAssetData entityAssetData = this.currentAsset.GetComponent<EntityAssetData>();
		Transform probeAnchor = (entityAssetData != null) ? entityAssetData.ProbeAnchor : null;
		AssetController.SetItemColors(this.currentAsset, base.entityAsset.ColorR, base.entityAsset.ColorG, base.entityAsset.ColorB, probeAnchor, this.IsRaw, base.entityAsset.ColorSkinA, base.entityAsset.ColorSkinB);
		Item item;
		if ((item = base.entityAsset.CastItem) == null)
		{
			item = (this.MountPreviewItem ?? this.BodyItem);
		}
		EquipItem equipItem = item;
		if (equipItem != null)
		{
			AssetController.SetItemBlendModes(this.currentAsset, equipItem);
		}
		if (entityAssetData != null)
		{
			this.FilterMountableEquips(entityAssetData);
			foreach (EquipItem equipItem2 in this.equips.Values)
			{
				if (equipItem2.bundle != null && !string.IsNullOrEmpty(equipItem2.bundle.FileName))
				{
					this.request = base.LoadAssetBundle(equipItem2.bundle);
					yield return base.StartCoroutine(this.request);
					if (!string.IsNullOrEmpty(this.request.Error))
					{
						base.OnAssetLoadFailed(this.request.Error);
						yield break;
					}
				}
			}
			Dictionary<EquipItemSlot, EquipItem>.ValueCollection.Enumerator enumerator = default(Dictionary<EquipItemSlot, EquipItem>.ValueCollection.Enumerator);
			foreach (EquipItem equipItem3 in base.entityAsset.npcEquips)
			{
				if (equipItem3.bundle != null && !string.IsNullOrEmpty(equipItem3.bundle.FileName))
				{
					this.request = base.LoadAssetBundle(equipItem3.bundle);
					yield return base.StartCoroutine(this.request);
					if (!string.IsNullOrEmpty(this.request.Error))
					{
						base.OnAssetLoadFailed(this.request.Error);
						yield break;
					}
				}
			}
			List<EquipItem>.Enumerator enumerator2 = default(List<EquipItem>.Enumerator);
			if (this.equips.ContainsKey(EquipItemSlot.Weapon) && (entityAssetData.RightWeaponMount != null || entityAssetData.LeftWeaponMount != null))
			{
				abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Weapon]);
				yield return abr;
				if (this.OptionalPieceLoaded(abr, this.equips[EquipItemSlot.Weapon]) && entityAssetData.RightWeaponMount != null)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
					AssetController.SetItemColors(gameObject, this.equips[EquipItemSlot.Weapon].ColorR, this.equips[EquipItemSlot.Weapon].ColorG, this.equips[EquipItemSlot.Weapon].ColorB, null, this.equips[EquipItemSlot.Weapon].IsRaw, "", "");
					AssetController.SetItemBlendModes(gameObject, this.equips[EquipItemSlot.Weapon]);
					gameObject.transform.SetParent(entityAssetData.RightWeaponMount, false);
				}
				if (abr.asset != null && entityAssetData.LeftWeaponMount != null && base.entityAsset.DualWield)
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
					AssetController.SetItemColors(gameObject2, this.equips[EquipItemSlot.Weapon].ColorR, this.equips[EquipItemSlot.Weapon].ColorG, this.equips[EquipItemSlot.Weapon].ColorB, null, this.equips[EquipItemSlot.Weapon].IsRaw, "", "");
					AssetController.SetItemBlendModes(gameObject2, this.equips[EquipItemSlot.Weapon]);
					gameObject2.transform.SetParent(entityAssetData.LeftWeaponMount, false);
				}
			}
			if (this.equips.ContainsKey(EquipItemSlot.Shoulders) && (entityAssetData.RightShoulderMount != null || entityAssetData.LeftShoulderMount != null))
			{
				abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Shoulders]);
				yield return abr;
				bool flag = this.OptionalPieceLoaded(abr, this.equips[EquipItemSlot.Shoulders]);
				if (flag && entityAssetData.RightShoulderMount != null)
				{
					GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
					AssetController.SetItemColors(gameObject3, this.equips[EquipItemSlot.Shoulders].ColorR, this.equips[EquipItemSlot.Shoulders].ColorG, this.equips[EquipItemSlot.Shoulders].ColorB, null, this.equips[EquipItemSlot.Shoulders].IsRaw, "", "");
					AssetController.SetItemBlendModes(gameObject3, this.equips[EquipItemSlot.Shoulders]);
					gameObject3.transform.SetParent(entityAssetData.RightShoulderMount, false);
				}
				if (flag && entityAssetData.LeftShoulderMount != null)
				{
					GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
					AssetController.SetItemColors(gameObject4, this.equips[EquipItemSlot.Shoulders].ColorR, this.equips[EquipItemSlot.Shoulders].ColorG, this.equips[EquipItemSlot.Shoulders].ColorB, null, this.equips[EquipItemSlot.Shoulders].IsRaw, "", "");
					AssetController.SetItemBlendModes(gameObject4, this.equips[EquipItemSlot.Shoulders]);
					gameObject4.transform.SetParent(entityAssetData.LeftShoulderMount, false);
				}
			}
			if (this.equips.ContainsKey(EquipItemSlot.Helm) && entityAssetData.HelmetMount != null)
			{
				abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Helm]);
				yield return abr;
				if (this.OptionalPieceLoaded(abr, this.equips[EquipItemSlot.Helm]))
				{
					GameObject gameObject5 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
					AssetController.SetItemColors(gameObject5, this.equips[EquipItemSlot.Helm].ColorR, this.equips[EquipItemSlot.Helm].ColorG, this.equips[EquipItemSlot.Helm].ColorB, null, this.equips[EquipItemSlot.Helm].IsRaw, "", "");
					AssetController.SetItemBlendModes(gameObject5, this.equips[EquipItemSlot.Helm]);
					gameObject5.transform.SetParent(entityAssetData.HelmetMount, false);
				}
			}
			if (base.entityAsset.npcEquips.Count > 0)
			{
				this.boneCatelog = new TransformCatelog(this.currentAsset.transform);
				List<Material> materials = new List<Material>();
				SkinnedMeshRenderer renderer = this.currentAsset.GetComponentInChildren<SkinnedMeshRenderer>(true);
				renderer.GetSharedMaterials(materials);
				List<KeyValuePair<int, EquipItem>> overlays = new List<KeyValuePair<int, EquipItem>>();
				Transform transform;
				Transform npcEquipProbeAnchor = this.boneCatelog.TryGetValue("Pelvis", out transform) ? transform : ((probeAnchor != null) ? probeAnchor : AssetController.FindPelvisLikeBone(this.currentAsset.transform));
				foreach (EquipItem npcEquipItem in base.entityAsset.npcEquips)
				{
					if (npcEquipItem.AssetName != null)
					{
						AssetBundleLoader assetBundleLoader;
						if (npcEquipItem.bundle == null || string.IsNullOrEmpty(npcEquipItem.bundle.FileName) || !this.loaders.TryGetValue(npcEquipItem.bundle.FileName, out assetBundleLoader) || assetBundleLoader.Asset == null)
						{
							string[] array2 = new string[7];
							array2[0] = "NPC '";
							int num = 1;
							Entity entity = this.entity;
							array2[num] = ((entity != null) ? entity.name : null);
							array2[2] = "': extra part ";
							array2[3] = npcEquipItem.ID.ToString();
							array2[4] = " (";
							array2[5] = npcEquipItem.AssetName;
							array2[6] = ") has no loaded bundle; skipped.";
							Debug.LogWarning(string.Concat(array2));
							continue;
						}
						abr = assetBundleLoader.Asset.LoadAssetAsync(npcEquipItem.AssetName);
						yield return abr;
						if (!this.OptionalPieceLoaded(abr, npcEquipItem))
						{
							continue;
						}
						Type type = abr.asset.GetType();
						if (type == typeof(GameObject))
						{
							GameObject gameObject6 = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
							foreach (GameObject go in InstantiateController.InstantiateAllMeshLinkBones(gameObject6, this.currentAsset.transform, this.boneCatelog))
							{
								AssetController.SetItemColors(go, npcEquipItem.ColorR, npcEquipItem.ColorG, npcEquipItem.ColorB, npcEquipProbeAnchor, npcEquipItem.IsRaw, "", "");
								AssetController.SetItemBlendModes(go, npcEquipItem);
							}
							UnityEngine.Object.Destroy(gameObject6);
						}
						else if (type == typeof(Material))
						{
							overlays.Add(new KeyValuePair<int, EquipItem>(materials.Count, npcEquipItem));
							materials.Add(abr.asset as Material);
						}
					}
					npcEquipItem = null;
				}
				enumerator2 = default(List<EquipItem>.Enumerator);
				renderer.SetMaterials(materials);
				materials.Clear();
				foreach (KeyValuePair<int, EquipItem> keyValuePair in overlays)
				{
					AssetController.SetMaterialSlotColors(renderer, keyValuePair.Key, keyValuePair.Value);
				}
				materials = null;
				renderer = null;
				overlays = null;
				npcEquipProbeAnchor = null;
			}
		}
		Vector3 localPosition = this.currentAsset.transform.localPosition;
		Quaternion localRotation = this.currentAsset.transform.localRotation;
		Vector3 localScale = this.currentAsset.transform.localScale;
		this.currentAsset.transform.parent = base.transform;
		this.currentAsset.transform.localPosition = localPosition;
		this.currentAsset.transform.localRotation = localRotation;
		this.currentAsset.transform.localScale = localScale;
		this.assetTransform = this.currentAsset.transform;
		if (this.MountPreviewItem != null)
		{
			this.PreviewRiderAssetController.Init(Entities.Instance.me.baseAsset, null);
			yield return this.PreviewRiderAssetController.LoadAsset(false);
			yield return this.mountRider(this.PreviewRiderAssetController, this.MountPreviewItem);
			this.PreviewRiderAssetController.currentAsset.SetActive(true);
		}
		if (this.entity == null || this.entity.entitycontroller == null || !this.entity.entitycontroller.IsMounting)
		{
			this.currentAsset.SetActive(true);
		}
		base.hideOrb();
		if (disableColliders)
		{
			foreach (Collider collider in this.currentAsset.GetComponentsInChildren<Collider>())
			{
				if (collider.gameObject.layer == Layers.CLICKIES)
				{
					collider.enabled = false;
				}
			}
		}
		EntityTrigger componentInChildren = base.GetComponentInChildren<EntityTrigger>();
		if (componentInChildren != null)
		{
			componentInChildren.RetrieveEntity();
		}
		this.OnAssetUpdated(this.currentAsset);
		yield break;
		yield break;
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x0006A364 File Offset: 0x00068564
	private void BuildFromPrototype(GameObject prototype)
	{
		this.defaultPrefabName = base.entityAsset.prefab;
		this.defaultPrefabBundle = base.entityAsset.bundle;
		this.request = base.LoadAssetBundle(this.defaultPrefabBundle);
		this.currentAsset = UnityEngine.Object.Instantiate<GameObject>(prototype, base.transform);
		this.currentAsset.SetActive(false);
		this.currentAsset.name = "charGO";
		EntityAssetData component = this.currentAsset.GetComponent<EntityAssetData>();
		if (component != null)
		{
			this.FilterMountableEquips(component);
			foreach (EquipItem equipItem in this.equips.Values)
			{
				if (equipItem.bundle != null && !string.IsNullOrEmpty(equipItem.bundle.FileName))
				{
					this.request = base.LoadAssetBundle(equipItem.bundle);
				}
			}
			foreach (EquipItem equipItem2 in base.entityAsset.npcEquips)
			{
				if (equipItem2.bundle != null && !string.IsNullOrEmpty(equipItem2.bundle.FileName))
				{
					this.request = base.LoadAssetBundle(equipItem2.bundle);
				}
			}
		}
		this.assetTransform = this.currentAsset.transform;
		if (this.entity == null || this.entity.entitycontroller == null || !this.entity.entitycontroller.IsMounting)
		{
			this.currentAsset.SetActive(true);
		}
		base.hideOrb();
		EntityTrigger componentInChildren = base.GetComponentInChildren<EntityTrigger>();
		if (componentInChildren != null)
		{
			componentInChildren.RetrieveEntity();
		}
		this.OnAssetUpdated(this.currentAsset);
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x0006A548 File Offset: 0x00068748
	public override IEnumerator LoadWeaponAsset()
	{
		yield return null;
		yield break;
	}

	// Token: 0x0600123C RID: 4668 RVA: 0x0006A550 File Offset: 0x00068750
	public override IEnumerator LoadToolAsset(EquipItemSlot slot)
	{
		yield return null;
		yield break;
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x0006A558 File Offset: 0x00068758
	public void DeleteDefaultRider()
	{
		if (this.currentAsset == null)
		{
			return;
		}
		Entity entity = this.entity;
		Item item;
		if (entity == null)
		{
			item = null;
		}
		else
		{
			EntityAsset currentAsset = entity.currentAsset;
			item = ((currentAsset != null) ? currentAsset.CastItem : null);
		}
		Item item2 = item;
		if (item2 == null)
		{
			item2 = this.MountPreviewItem;
		}
		if (item2 == null)
		{
			return;
		}
		foreach (object obj in this.currentAsset.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name == "Rider:Root")
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
		}
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x0006A608 File Offset: 0x00068808
	public void CleanUpRider()
	{
		if (this.RiderRoot != null)
		{
			UnityEngine.Object.Destroy(this.RiderRoot.gameObject);
		}
		this.RemoveStaticRigAdditions();
		if (this.staticRig != null)
		{
			this.staticRig.localPosition = this.staticRigLocalPosition;
			this.staticRig = null;
			this.staticRigOwn.Clear();
		}
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x0006A66C File Offset: 0x0006886C
	private void RemoveStaticRigAdditions()
	{
		if (this.staticRig == null)
		{
			return;
		}
		List<Transform> list = new List<Transform>();
		foreach (Transform transform in this.staticRigOwn)
		{
			if (!(transform == null))
			{
				foreach (object obj in transform)
				{
					Transform item = (Transform)obj;
					if (!this.staticRigOwn.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		foreach (Transform transform2 in list)
		{
			transform2.SetParent(null, false);
			transform2.gameObject.SetActive(false);
			UnityEngine.Object.Destroy(transform2.gameObject);
		}
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x0006A784 File Offset: 0x00068984
	private void RiderSetupWarning(string problem)
	{
		string text = "Mount '" + this.defaultPrefabName + "': " + problem;
		if (NPCAssetController.riderSetupLogged.Add(text))
		{
			Debug.LogWarning(text);
		}
		if (!NPCAssetController.riderSetupTold.Contains(text) && Chat.SendAdminMessage(text, "[FF0000]", Chat.FilterType.Notification))
		{
			NPCAssetController.riderSetupTold.Add(text);
		}
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x0006A7E4 File Offset: 0x000689E4
	private static Transform PosedRigUnder(Transform riderMount)
	{
		if (riderMount == null)
		{
			return null;
		}
		if (riderMount.Find("Pelvis") != null)
		{
			return riderMount;
		}
		Transform transform = riderMount.Find("Root");
		if (!(transform != null) || !(transform.Find("Pelvis") != null))
		{
			return null;
		}
		return transform;
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x0006A83C File Offset: 0x00068A3C
	private static bool HasPosedRigs(EntityAssetData entityAssetData)
	{
		return NPCAssetController.PosedRigUnder(entityAssetData.RiderMount) != null || NPCAssetController.PosedRigUnder(entityAssetData.FemaleRiderMount) != null;
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x0006A864 File Offset: 0x00068A64
	public IEnumerator mountRider(PlayerAssetController riderAssetController, Item castItem)
	{
		if (riderAssetController == null)
		{
			Debug.LogWarning("Rider asset controller is null");
			yield break;
		}
		if (this.currentAsset == null)
		{
			string[] array = new string[5];
			array[0] = "Mount asset for '";
			int num = 1;
			Entity entity = this.entity;
			array[num] = ((entity != null) ? entity.name : null);
			array[2] = "' isn't loaded";
			array[3] = (string.IsNullOrEmpty(this.Error) ? "" : (": " + this.Error));
			array[4] = "; rider not mounted";
			Debug.LogWarning(string.Concat(array));
			yield break;
		}
		EntityAssetData component = this.currentAsset.GetComponent<EntityAssetData>();
		if (component == null)
		{
			Debug.LogWarning(this.currentAsset.name + " has no EntityAssetData; rider not mounted");
			yield break;
		}
		if (castItem != null)
		{
			if (riderAssetController.entityAsset.gender == "F")
			{
				this.riderOffset = new Vector3(castItem.FemaleRiderOffsetX, castItem.FemaleRiderOffsetY, castItem.FemaleRiderOffsetZ);
			}
			else
			{
				this.riderOffset = new Vector3(castItem.MaleRiderOffsetX, castItem.MaleRiderOffsetY, castItem.MaleRiderOffsetZ);
			}
		}
		if (castItem.HideRiderWeaponRight)
		{
			Util.SafeDestroy(riderAssetController.WeaponGameobjects[0]);
		}
		if (castItem.HideRiderBack)
		{
			riderAssetController.HideBackGos();
		}
		if (castItem.HideRiderWeaponLeft && riderAssetController.entityAsset.DualWield)
		{
			Util.SafeDestroy(riderAssetController.WeaponGameobjects[1]);
		}
		Animator component2 = riderAssetController.currentAsset.GetComponent<Animator>();
		UnityEngine.Object.Destroy(riderAssetController.currentAsset.GetComponent<BoneCustomizer>());
		this.RiderRoot = (from x in riderAssetController.currentAsset.transform.GetAllChildren()
		where x.name == "Root"
		select x).FirstOrDefault<Transform>();
		if (castItem.RiderPose > 0)
		{
			component2.gameObject.SetActive(true);
			string str = string.Format("the item's RiderPose is {0} (the rider plays its own pose, seated on Rider Mount)", castItem.RiderPose);
			Transform transform = component.RiderMount;
			if (transform == null)
			{
				transform = this.currentAsset.transform;
				this.RiderSetupWarning(str + ", but Rider Mount is empty, so the rider sits on the mount's root. Fix: assign Rider Mount in the mount prefab's Entity Asset Data (Rider section).");
			}
			else if (NPCAssetController.HasPosedRigs(component))
			{
				this.RiderSetupWarning(str + ", but this mount has posed rider rigs under Rider Mount / Female Rider Mount, which that mode doesn't use. If riders should take the rigs' pose, set the item's RiderPose to -1.");
			}
			this.RiderRoot.transform.SetParent(transform);
			component2.SetInteger("RiderPose", castItem.RiderPose);
			this.AnimatedRiderRoot = this.RiderRoot;
		}
		else if (castItem.RiderPose == 0)
		{
			UnityEngine.Object.Destroy(component2);
			if (NPCAssetController.HasPosedRigs(component))
			{
				this.RiderSetupWarning("the item's RiderPose is 0 (the mount's animation drives the rider), but this mount has posed rider rigs under Rider Mount / Female Rider Mount, which that mode doesn't use. If riders should take the rigs' pose, set the item's RiderPose to -1.");
			}
			this.AnimatedRiderRoot = this.RiderRoot;
			List<Transform> riderBones = this.GetRiderBones(this.RiderRoot, null);
			foreach (Transform transform2 in riderBones)
			{
				transform2.name = "Rider:" + transform2.name;
			}
			this.RiderRoot.name = "Rider:Root";
			Vector3 localScale = Vector3.one;
			foreach (Transform transform3 in this.currentAsset.transform.GetComponentsInChildren<Transform>(true))
			{
				if (transform3.name == "Rider:Pelvis")
				{
					localScale = transform3.localScale;
				}
			}
			this.DeleteDefaultRider();
			this.RiderRoot.transform.SetParent(this.currentAsset.transform);
			foreach (Transform transform4 in riderBones)
			{
				if (transform4.name == "Rider:Pelvis")
				{
					transform4.localScale = localScale;
				}
			}
			yield return null;
			this.currentAsset.GetComponent<Animator>().Rebind();
		}
		else
		{
			bool flag = riderAssetController.entityAsset.gender == "M";
			Transform transform5 = flag ? component.RiderMount : component.FemaleRiderMount;
			string text = flag ? "Rider Mount" : "Female Rider Mount";
			if (transform5 == null)
			{
				this.RiderSetupWarning(string.Format("the item's RiderPose is {0} (static posed rig), but {1} is empty, so this rider is not mounted. Fix: give {2} a posed rig in the mount prefab's Entity Asset Data (Rider section).", castItem.RiderPose, text, text));
				yield break;
			}
			Transform x2 = NPCAssetController.PosedRigUnder(transform5);
			if (x2 != transform5)
			{
				this.RiderSetupWarning((x2 != null) ? string.Concat(new string[]
				{
					text,
					" points at '",
					transform5.name,
					"', one level above the posed rig, so the rider keeps its default pose. Fix: point ",
					text,
					" at ",
					transform5.name,
					"/Root in the mount prefab's Entity Asset Data (Rider section)."
				}) : (text + " ('" + transform5.name + "') has no posed rig under it (Pelvis has to be its direct child), so the rider keeps its default pose. Fix: give it a posed rig in the mount prefab's Entity Asset Data (Rider section)."));
			}
			Transform transform6 = (transform5 == component.RiderMount) ? component.FemaleRiderMount : component.RiderMount;
			if (transform6 != null && transform6 != transform5 && !transform5.IsChildOf(transform6))
			{
				transform6.gameObject.SetActive(false);
			}
			transform5.gameObject.SetActive(true);
			this.RemoveStaticRigAdditions();
			if (this.staticRig != transform5)
			{
				this.staticRig = transform5;
				this.staticRigLocalPosition = transform5.localPosition;
				this.staticRigOwn.Clear();
				this.staticRigOwn.UnionWith(transform5.GetComponentsInChildren<Transform>(true));
			}
			if (component2.isActiveAndEnabled)
			{
				component2.Rebind();
				component2.Update(0f);
			}
			UnityEngine.Object.Destroy(component2);
			Renderer[] componentsInChildren2 = riderAssetController.currentAsset.GetComponentsInChildren<Renderer>(true);
			Dictionary<Transform, Transform> riderToRig = new Dictionary<Transform, Transform>
			{
				{
					this.RiderRoot,
					transform5
				}
			};
			this.MoveIntoRig(this.RiderRoot, transform5, riderToRig);
			riderAssetController.RelinkBones(riderToRig, componentsInChildren2);
			this.RiderRoot.gameObject.SetActive(false);
			transform5.localPosition = this.staticRigLocalPosition + this.riderOffset;
		}
		yield break;
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x0006A884 File Offset: 0x00068A84
	private void MoveIntoRig(Transform riderBone, Transform rigBone, Dictionary<Transform, Transform> riderToRig)
	{
		bool flag = this.mountPoints.Contains(riderBone.name);
		List<Transform> list = new List<Transform>();
		foreach (object obj in riderBone)
		{
			Transform item = (Transform)obj;
			list.Add(item);
		}
		List<Transform> list2 = new List<Transform>();
		foreach (object obj2 in rigBone)
		{
			Transform item2 = (Transform)obj2;
			list2.Add(item2);
		}
		using (List<Transform>.Enumerator enumerator2 = list.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				Transform child = enumerator2.Current;
				Transform transform = null;
				if (!flag)
				{
					int num = list2.FindIndex((Transform c) => c.name == child.name);
					if (num >= 0)
					{
						transform = list2[num];
						list2.RemoveAt(num);
					}
				}
				if (transform != null)
				{
					riderToRig[child] = transform;
					this.MoveIntoRig(child, transform, riderToRig);
				}
				else
				{
					child.SetParent(rigBone, false);
				}
			}
		}
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x0006A9F8 File Offset: 0x00068BF8
	private List<Transform> GetRiderBones(Transform bone, List<Transform> boneList = null)
	{
		if (boneList == null)
		{
			boneList = new List<Transform>();
		}
		boneList.Add(bone);
		if (this.mountPoints.Contains(bone.name))
		{
			return boneList;
		}
		foreach (object obj in bone)
		{
			Transform bone2 = (Transform)obj;
			this.GetRiderBones(bone2, boneList);
		}
		return boneList;
	}

	// Token: 0x04000D73 RID: 3443
	protected TransformCatelog boneCatelog;

	// Token: 0x04000D74 RID: 3444
	public PlayerAssetController PreviewRiderAssetController;

	// Token: 0x04000D75 RID: 3445
	public Item MountPreviewItem;

	// Token: 0x04000D76 RID: 3446
	public EquipItem BodyItem;

	// Token: 0x04000D77 RID: 3447
	public bool IsRaw;

	// Token: 0x04000D78 RID: 3448
	protected AssetBundleLoader request;

	// Token: 0x04000D79 RID: 3449
	private Vector3 riderOffset;

	// Token: 0x04000D7A RID: 3450
	private Transform AnimatedRiderRoot;

	// Token: 0x04000D7B RID: 3451
	[TupleElementNames(new string[]
	{
		"isKinematic",
		"detectCollisions"
	})]
	private Dictionary<Rigidbody, ValueTuple<bool, bool>> mountBodies;

	// Token: 0x04000D7C RID: 3452
	private Transform RiderRoot;

	// Token: 0x04000D7D RID: 3453
	private Transform staticRig;

	// Token: 0x04000D7E RID: 3454
	private Vector3 staticRigLocalPosition;

	// Token: 0x04000D7F RID: 3455
	private readonly HashSet<Transform> staticRigOwn = new HashSet<Transform>();

	// Token: 0x04000D80 RID: 3456
	private static readonly HashSet<string> riderSetupLogged = new HashSet<string>();

	// Token: 0x04000D81 RID: 3457
	private static readonly HashSet<string> riderSetupTold = new HashSet<string>();

	// Token: 0x04000D82 RID: 3458
	private const string RigsNotUsed = "but this mount has posed rider rigs under Rider Mount / Female Rider Mount, which that mode doesn't use. If riders should take the rigs' pose, set the item's RiderPose to -1.";

	// Token: 0x04000D83 RID: 3459
	private string[] mountPoints = new string[]
	{
		"L_MeleeMount",
		"R_MeleeMount",
		"L_HandgunMount",
		"R_HandgunMount",
		"L_CannonMount",
		"R_CannonMount"
	};
}
