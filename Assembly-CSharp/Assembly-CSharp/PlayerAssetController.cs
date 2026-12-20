using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using StatCurves;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000291 RID: 657
public class PlayerAssetController : AssetController
{
	// Token: 0x17000262 RID: 610
	// (get) Token: 0x0600126F RID: 4719 RVA: 0x0006BA89 File Offset: 0x00069C89
	// (set) Token: 0x06001270 RID: 4720 RVA: 0x0006BA91 File Offset: 0x00069C91
	public List<GameObject> WeaponGameobjects { get; private set; }

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x06001271 RID: 4721 RVA: 0x0006BA9A File Offset: 0x00069C9A
	// (set) Token: 0x06001272 RID: 4722 RVA: 0x0006BAA2 File Offset: 0x00069CA2
	public GameObject weaponGO { get; private set; }

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x06001273 RID: 4723 RVA: 0x0006BAAB File Offset: 0x00069CAB
	// (set) Token: 0x06001274 RID: 4724 RVA: 0x0006BAB3 File Offset: 0x00069CB3
	public GameObject bobberGO { get; private set; }

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x06001275 RID: 4725 RVA: 0x0006BABC File Offset: 0x00069CBC
	// (remove) Token: 0x06001276 RID: 4726 RVA: 0x0006BAF4 File Offset: 0x00069CF4
	public event Action BobberDelayed;

	// Token: 0x06001277 RID: 4727 RVA: 0x0006BB29 File Offset: 0x00069D29
	protected void SetAttachedEquipObjects(EquipItemSlot slot, params GameObject[] objects)
	{
		this.attachedEquipObjects[slot] = objects;
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x0006BB38 File Offset: 0x00069D38
	public virtual void Awake()
	{
		this.WeaponGameobjects = new List<GameObject>();
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x0006BB45 File Offset: 0x00069D45
	public virtual void InitializeMainTexture()
	{
		if (this.main_d != null)
		{
			this.oldMainTex = this.main_d;
		}
		this.main_d = new Texture2D(1024, 1024, TextureFormat.ARGB32, true);
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x0006BB78 File Offset: 0x00069D78
	public virtual void AssignTexturesToMaterial()
	{
		if (this.matMain == null)
		{
			return;
		}
		this.matMain.mainTexture = this.main_d;
		UnityEngine.Object.Destroy(this.oldMainTex);
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x0006BBA8 File Offset: 0x00069DA8
	public void ShowGauntletGloves(bool show)
	{
		if (this.glovesR == null || this.glovesL == null)
		{
			return;
		}
		bool flag = !show && this.gloveHide > PlayerAssetController.GloveHideState.None;
		bool flag2 = !show && this.gloveHide == PlayerAssetController.GloveHideState.Both;
		foreach (GameObject gameObject in this.glovesR)
		{
			if (gameObject != null && gameObject.activeSelf == flag)
			{
				gameObject.SetActive(!flag);
			}
		}
		foreach (GameObject gameObject2 in this.glovesL)
		{
			if (gameObject2 != null && gameObject2.activeSelf == flag2)
			{
				gameObject2.SetActive(!flag2);
			}
		}
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x0006BC58 File Offset: 0x00069E58
	public void ToggleGloves(bool enabled)
	{
		GameObject[] array = this.glovesR;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(enabled);
		}
		array = this.glovesL;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(enabled);
		}
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x0006BCA4 File Offset: 0x00069EA4
	public void HideBackGos()
	{
		foreach (EquipItemSlot key in new EquipItemSlot[]
		{
			EquipItemSlot.Back,
			EquipItemSlot.BackAccessory
		})
		{
			GameObject[] array2;
			if (this.attachedEquipObjects.TryGetValue(key, out array2))
			{
				foreach (GameObject gameObject in array2)
				{
					if (gameObject != null)
					{
						gameObject.SetActive(false);
					}
				}
			}
		}
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x0006BD14 File Offset: 0x00069F14
	public void HideWeaponGos(bool enabled)
	{
		foreach (GameObject gameObject in this.WeaponGameobjects)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(enabled);
			}
		}
		switch (this.gloveHide)
		{
		case PlayerAssetController.GloveHideState.None:
			break;
		case PlayerAssetController.GloveHideState.Right:
		{
			GameObject[] array = this.glovesR;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(!enabled);
			}
			return;
		}
		case PlayerAssetController.GloveHideState.Both:
		{
			GameObject[] array = this.glovesR;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(!enabled);
			}
			array = this.glovesL;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(!enabled);
			}
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x0006BE00 File Offset: 0x0006A000
	private void ClearLoaders()
	{
		foreach (AssetBundleLoader assetBundleLoader in this.loaders.Values)
		{
			assetBundleLoader.Dispose();
		}
		this.loaders.Clear();
	}

	// Token: 0x06001280 RID: 4736 RVA: 0x0006BE60 File Offset: 0x0006A060
	public void TakeOwnMaterialAfterClone(PlayerAssetController original)
	{
		if (original == null || this.matMain == null || this.matMain != original.matMain)
		{
			return;
		}
		Material material = this.matMain;
		this.matMain = new Material(material);
		foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer.sharedMaterial == material)
			{
				renderer.sharedMaterial = this.matMain;
			}
		}
	}

	// Token: 0x06001281 RID: 4737 RVA: 0x0006BEE0 File Offset: 0x0006A0E0
	protected override void Clear()
	{
		if (this.matMain != null)
		{
			UnityEngine.Object.Destroy(this.matMain);
			this.matMain = null;
		}
		if (this.currentAsset != null)
		{
			Util.SafeDestroy(this.currentAsset);
		}
		Entity entity = this.entity;
		bool flag;
		if (entity == null)
		{
			flag = false;
		}
		else
		{
			EntityAsset currentAsset = entity.currentAsset;
			ItemType? itemType;
			if (currentAsset == null)
			{
				itemType = null;
			}
			else
			{
				Item castItem = currentAsset.CastItem;
				itemType = ((castItem != null) ? new ItemType?(castItem.Type) : null);
			}
			ItemType? itemType2 = itemType;
			ItemType itemType3 = ItemType.Mount;
			flag = (itemType2.GetValueOrDefault() == itemType3 & itemType2 != null);
		}
		if (flag)
		{
			this.entity.npcAssetController.CleanUpRider();
		}
		base.StopAllCoroutines();
		this.rebuildingInPlace = false;
		this.ResetCheckEmoteQueue();
		this.ClearLoaders();
	}

	// Token: 0x06001282 RID: 4738 RVA: 0x0006BFA6 File Offset: 0x0006A1A6
	private void BeginInPlaceRebuild()
	{
		this.IsAssetLoadComplete = false;
		this.rebuildingInPlace = true;
	}

	// Token: 0x06001283 RID: 4739 RVA: 0x0006BFB6 File Offset: 0x0006A1B6
	private void EndInPlaceRebuild()
	{
		this.rebuildingInPlace = false;
		this.IsAssetLoadComplete = true;
	}

	// Token: 0x06001284 RID: 4740 RVA: 0x0006BFC6 File Offset: 0x0006A1C6
	protected override void ApplyLook(EntityAsset look)
	{
		if (this.TryIncrementalUpdate(look))
		{
			base.Init(look, this.entity);
			return;
		}
		base.Init(look, this.entity);
		base.Load();
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06001285 RID: 4741 RVA: 0x0006BFF2 File Offset: 0x0006A1F2
	protected override bool CanSwapHand
	{
		get
		{
			return this.IsAssetLoadComplete && this.boneCatelog != null;
		}
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x0006C007 File Offset: 0x0006A207
	protected override void OnIdle()
	{
		base.ReleaseUnusedLoaders();
	}

	// Token: 0x06001287 RID: 4743 RVA: 0x0006C010 File Offset: 0x0006A210
	public void DestroyEmoteFx()
	{
		if (this.entity == null)
		{
			return;
		}
		if (this.entity.emoteFx != null)
		{
			Util.SafeDestroy(this.entity.emoteFx.gameObject);
		}
		EntityController entitycontroller = this.entity.entitycontroller;
		if (entitycontroller == null)
		{
			return;
		}
		entitycontroller.DisableDynamicCamera();
	}

	// Token: 0x06001288 RID: 4744 RVA: 0x0006C063 File Offset: 0x0006A263
	public void LoadBobber(Transform location)
	{
		this.DestroyEmoteFx();
		this.bobberLocation = location;
		this.stopBobberLoad = false;
		base.StartCoroutine(this.LoadBobberAsset(this.bobberLocation));
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x0006C08C File Offset: 0x0006A28C
	public void DestroyBobber(bool immediate)
	{
		if (this.bobberGO == null)
		{
			this.stopBobberLoad = true;
			return;
		}
		base.StartCoroutine(this.RemoveBobber(immediate));
	}

	// Token: 0x0600128A RID: 4746 RVA: 0x0006C0B2 File Offset: 0x0006A2B2
	private void DelayBobberLoad()
	{
		this.BobberDelayed -= this.DelayBobberLoad;
		base.StartCoroutine(this.LoadBobberAsset(this.bobberLocation));
	}

	// Token: 0x0600128B RID: 4747 RVA: 0x0006C0D9 File Offset: 0x0006A2D9
	public override IEnumerator LoadAsset(bool disableEntityTrigger = false)
	{
		this.Error = "";
		this.IsAssetLoadComplete = false;
		if (NPCAssetPreloader.IsPrototypeEligible(this.entity, base.entityAsset, disableEntityTrigger, this.MountPreviewItem))
		{
			PlayerAssetController playerAssetController = NPCAssetPreloader.GetPrototype(base.entityAsset) as PlayerAssetController;
			if (playerAssetController != null)
			{
				this.BuildFromPrototype(playerAssetController);
				yield break;
			}
		}
		else if (this.entity is NPC && NPCAssetPreloader.DebugLog)
		{
			Debug.Log(string.Concat(new string[]
			{
				"[NPCAssetPreloader] humanoid npc skipped the prototype check (CastItem=",
				(base.entityAsset.CastItem != null).ToString(),
				" disableTrigger=",
				disableEntityTrigger.ToString(),
				" liveEvent=",
				this.entity.LiveEventID.ToString(),
				" mountPreview=",
				(this.MountPreviewItem != null).ToString(),
				")"
			}));
		}
		if (this.showorb)
		{
			base.showOrb();
		}
		this.defaultPrefabName = ((base.entityAsset.gender == "F") ? PlayerAssetController.HUMAN_FEMALE_ASSETNAME : PlayerAssetController.HUMAN_MALE_ASSETNAME);
		this.defaultPrefabBundle = Session.Account.Characters_Bundle;
		AssetBundleLoader request = base.LoadAssetBundle(this.defaultPrefabBundle);
		yield return request;
		if (!string.IsNullOrEmpty(request.Error))
		{
			base.OnAssetLoadFailed(request.Error);
			yield break;
		}
		this.NormalizeEquipsFromAsset();
		foreach (EquipItem equipItem in this.equips.Values)
		{
			string[] array = new string[5];
			array[0] = equipItem.EquipSlot.ToString();
			array[1] = " ";
			int num = 2;
			BundleInfo bundle = equipItem.bundle;
			array[num] = ((bundle != null) ? bundle.ToString() : null);
			array[3] = " ";
			array[4] = equipItem.AssetName;
			Debug.Log(string.Concat(array));
			if (equipItem.bundle != null && !string.IsNullOrEmpty(equipItem.bundle.FileName))
			{
				AssetBundleLoader itemRequest = base.LoadAssetBundle(equipItem.bundle);
				yield return base.StartCoroutine(itemRequest);
				if (!string.IsNullOrEmpty(itemRequest.Error))
				{
					base.OnAssetLoadFailed(itemRequest.Error);
					yield break;
				}
				itemRequest = null;
			}
		}
		Dictionary<EquipItemSlot, EquipItem>.ValueCollection.Enumerator enumerator = default(Dictionary<EquipItemSlot, EquipItem>.ValueCollection.Enumerator);
		PlayerCustomizeAssetController playerCustomizeAssetController = this as PlayerCustomizeAssetController;
		if (playerCustomizeAssetController != null)
		{
			yield return base.StartCoroutine(this.CompositeRoutine(playerCustomizeAssetController.BlitCompositor));
		}
		else
		{
			yield return base.StartCoroutine(this.CompositeRoutine(null));
		}
		yield return base.StartCoroutine(this.Instantiate());
		yield break;
		yield break;
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x0006C0EF File Offset: 0x0006A2EF
	public override IEnumerator LoadWeaponAsset()
	{
		if (!this.IsAssetLoadComplete)
		{
			base.QueueHand(EquipItemSlot.Weapon);
			yield break;
		}
		this.IsAssetLoadComplete = false;
		this.defaultPrefabBundle = Session.Account.Characters_Bundle;
		AssetBundleLoader request = base.LoadAssetBundle(this.defaultPrefabBundle);
		yield return request;
		if (!string.IsNullOrEmpty(request.Error))
		{
			base.OnAssetLoadFailed(request.Error);
			yield break;
		}
		if (base.entityAsset.WeaponRequired != EquipItemSlot.Weapon && base.entityAsset.equips.ContainsKey(base.entityAsset.WeaponRequired))
		{
			this.equips[EquipItemSlot.Weapon] = base.entityAsset.equips[base.entityAsset.WeaponRequired];
			this.equips.Remove(base.entityAsset.WeaponRequired);
		}
		else
		{
			this.equips[EquipItemSlot.Weapon] = base.entityAsset.equips[EquipItemSlot.Weapon];
		}
		if (this.equips[EquipItemSlot.Weapon].bundle != null && !string.IsNullOrEmpty(this.equips[EquipItemSlot.Weapon].bundle.FileName))
		{
			AssetBundleLoader itemRequest = base.LoadAssetBundle(this.equips[EquipItemSlot.Weapon].bundle);
			yield return base.StartCoroutine(itemRequest);
			if (!string.IsNullOrEmpty(itemRequest.Error))
			{
				base.OnAssetLoadFailed(itemRequest.Error);
				yield break;
			}
			itemRequest = null;
		}
		yield return base.StartCoroutine(this.InstantiateWeapon());
		yield break;
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x0006C0FE File Offset: 0x0006A2FE
	public override IEnumerator LoadToolAsset(EquipItemSlot slot)
	{
		if (!this.IsAssetLoadComplete)
		{
			base.QueueHand(slot);
			yield break;
		}
		this.IsAssetLoadComplete = false;
		this.defaultPrefabBundle = Session.Account.Characters_Bundle;
		AssetBundleLoader request = base.LoadAssetBundle(this.defaultPrefabBundle);
		yield return request;
		if (!string.IsNullOrEmpty(request.Error))
		{
			base.OnAssetLoadFailed(request.Error);
			yield break;
		}
		this.equips[slot] = base.entityAsset.equips[slot];
		if (this.equips[slot].bundle != null && !string.IsNullOrEmpty(this.equips[slot].bundle.FileName))
		{
			AssetBundleLoader itemRequest = base.LoadAssetBundle(this.equips[slot].bundle);
			yield return base.StartCoroutine(itemRequest);
			if (!string.IsNullOrEmpty(itemRequest.Error))
			{
				base.OnAssetLoadFailed(itemRequest.Error);
				yield break;
			}
			itemRequest = null;
		}
		yield return base.StartCoroutine(this.InstantiateTool(slot));
		yield break;
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x0006C114 File Offset: 0x0006A314
	private IEnumerator LoadBobberAsset(Transform castSpot)
	{
		if (!this.IsAssetLoadComplete)
		{
			this.BobberDelayed += this.DelayBobberLoad;
			yield break;
		}
		if (this.stopBobberLoad)
		{
			this.stopBobberLoad = false;
			yield break;
		}
		if (this.bobberGO != null)
		{
			yield return base.StartCoroutine(this.RemoveBobber(true));
		}
		if (this.equips.ContainsKey(EquipItemSlot.Bobber))
		{
			AssetBundleRequest abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Bobber]);
			yield return abr;
			this.bobberGO = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
			abr = null;
		}
		else
		{
			this.bobberGO = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("TradeSkills/Prefabs/Fishing/Bobber") as GameObject);
		}
		if (this.weaponGO == null || castSpot == null)
		{
			base.StartCoroutine(this.RemoveBobber(true));
			yield break;
		}
		this.bobberGO.transform.SetParent(castSpot.gameObject.transform, false);
		LinkedLineRenderer componentInChildren = this.weaponGO.GetComponentInChildren<LinkedLineRenderer>();
		if (componentInChildren != null && componentInChildren.lineRendererPoints.Length > 1)
		{
			componentInChildren.SetFishingEndPoint(this.bobberGO.transform.GetChild(0));
		}
		yield return base.StartCoroutine(this.AddBobber());
		yield return base.StartCoroutine(this.MoveBobberToWater());
		yield break;
	}

	// Token: 0x0600128F RID: 4751 RVA: 0x0006C12A File Offset: 0x0006A32A
	private IEnumerator AddBobber()
	{
		Vector3 targetScale = this.bobberGO.transform.localScale;
		float elapsed = 0f;
		while (this.bobberGO != null && elapsed <= 0.5f)
		{
			this.bobberGO.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, elapsed / 0.5f);
			elapsed += Time.deltaTime;
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x0006C139 File Offset: 0x0006A339
	private IEnumerator RemoveBobber(bool immediate)
	{
		LinkedLineRenderer lineRenderer = null;
		if (this.weaponGO != null)
		{
			lineRenderer = this.weaponGO.GetComponentInChildren<LinkedLineRenderer>();
		}
		if (!immediate)
		{
			Vector3 pos = this.bobberGO.transform.localPosition;
			float elapsed = 0f;
			while (this.bobberGO != null && elapsed <= 1.2f)
			{
				this.bobberGO.transform.localPosition = Vector3.Lerp(pos, Vector3.zero, elapsed / 0.8f);
				elapsed += Time.deltaTime;
				yield return null;
			}
			if (lineRenderer != null && this.bobberGO != null)
			{
				Transform parent = lineRenderer.lineRendererPoints[0];
				this.bobberGO.transform.SetParent(parent, true);
				pos = this.bobberGO.transform.localPosition;
				Vector3 scale = this.bobberGO.transform.localScale;
				elapsed = 0f;
				while (this.bobberGO != null && elapsed <= 0.4f)
				{
					this.bobberGO.transform.localPosition = Vector3.Lerp(pos, Vector3.zero, elapsed / 0.4f);
					this.bobberGO.transform.localScale = Vector3.Lerp(scale, Vector3.zero, elapsed / 0.4f);
					elapsed += Time.deltaTime;
					yield return null;
				}
				scale = default(Vector3);
			}
			pos = default(Vector3);
		}
		if (lineRenderer != null)
		{
			lineRenderer.ResetFishingEndPoint();
		}
		UnityEngine.Object.Destroy(this.bobberGO);
		this.bobberGO = null;
		yield break;
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x0006C14F File Offset: 0x0006A34F
	private IEnumerator MoveBobberToWater()
	{
		yield return new WaitForSeconds(1.7f);
		if (this.bobberGO != null)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(this.bobberGO.transform.position, Vector3.up, out raycastHit, 500f, 1 << Layers.WATER, QueryTriggerInteraction.Collide))
			{
				Vector3 start = this.bobberGO.transform.position;
				Vector3 end = this.bobberGO.transform.position + new Vector3(0f, raycastHit.distance, 0f);
				float elapsed = 0f;
				while (this.bobberGO != null && elapsed <= 0.5f)
				{
					elapsed += Time.deltaTime;
					this.bobberGO.transform.position = Vector3.Lerp(start, end, elapsed / 0.5f);
					yield return null;
				}
				start = default(Vector3);
				end = default(Vector3);
			}
			else
			{
				this.DestroyBobber(true);
			}
		}
		yield break;
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x0006C15E File Offset: 0x0006A35E
	protected IEnumerator CompositeRoutine(TextureCompositor compositor = null)
	{
		this.InitializeMainTexture();
		CompositorRequest cr = null;
		PlayerCustomizeAssetController playerCustomizeAssetController = this as PlayerCustomizeAssetController;
		if (playerCustomizeAssetController != null)
		{
			cr = new CompositorRequest(this.main_d, playerCustomizeAssetController.hairTex, playerCustomizeAssetController.armorMaskTex, playerCustomizeAssetController.skinTex, false);
		}
		else
		{
			cr = new CompositorRequest(this.main_d, null, null, null, false);
		}
		string name = (base.entityAsset.gender == "F") ? "Female_Skin_D" : "Male_Skin_D";
		AssetBundle ab = this.loaders[this.defaultPrefabBundle.FileName].Asset;
		AssetBundleRequest abr = ab.LoadAssetAsync(name);
		yield return abr;
		if (abr.asset == null)
		{
			base.OnAssetLoadFailed("AssetBundleRequest.asset is null");
			yield break;
		}
		cr.tasks.Add(new CompositorTaskSkin(new Rectangle(0, 0, 1024, 1024), abr.asset as Texture2D, StylesUtil.ParseColor(base.entityAsset.ColorSkinA), StylesUtil.ParseColor(base.entityAsset.ColorSkinB)));
		EquipItem armor = this.equips[EquipItemSlot.Armor];
		string a = PlayerAssetController.LegsMeshes[(int)this.equips[EquipItemSlot.Armor].GetMeshType1(base.entityAsset.gender)];
		string a2 = PlayerAssetController.ShirtMeshes[(int)this.equips[EquipItemSlot.Armor].GetMeshType0(base.entityAsset.gender)];
		bool isRobeEquipped = false;
		bool isGloveOverride = false;
		if (this.equips.ContainsKey(EquipItemSlot.Armor))
		{
			if (string.IsNullOrEmpty(this.equips[EquipItemSlot.Armor].AssetName))
			{
				isRobeEquipped = (a == "Legs_Robe" || a == "Legs_Pants" || a == "Legs_TatteredRobe");
				isGloveOverride = (a2 == "Shirt_Robe" || a2 == "Shirt_Jacket" || a2 == "Shirt_Jacket02" || a2 == "Shirt_Jacket03" || a2 == "Shirt_Jacket04" || a2 == "Shirt_ComboLongCoat" || a2 == "Shirt_TatteredRobe");
			}
			else
			{
				if (this.equips[EquipItemSlot.Armor].Mesh0 == 1)
				{
					isRobeEquipped = true;
				}
				if (this.equips[EquipItemSlot.Armor].Mesh1 == 1)
				{
					isGloveOverride = true;
				}
			}
		}
		if (this.equips.ContainsKey(EquipItemSlot.SkinDecal))
		{
			yield return base.StartCoroutine(this.CreateCompositorTask(cr, this.equips[EquipItemSlot.SkinDecal]));
		}
		if (isRobeEquipped && this.equips.ContainsKey(EquipItemSlot.Boots))
		{
			yield return base.StartCoroutine(this.CreateCompositorTask(cr, this.equips[EquipItemSlot.Boots]));
		}
		if (isGloveOverride && this.equips.ContainsKey(EquipItemSlot.Gloves))
		{
			yield return base.StartCoroutine(this.CreateCompositorTask(cr, this.equips[EquipItemSlot.Gloves]));
		}
		if (this.equips.ContainsKey(EquipItemSlot.Armor))
		{
			yield return base.StartCoroutine(this.CreateCompositorTask(cr, armor));
		}
		if (!isRobeEquipped && this.equips.ContainsKey(EquipItemSlot.Boots))
		{
			yield return base.StartCoroutine(this.CreateCompositorTask(cr, this.equips[EquipItemSlot.Boots]));
		}
		if (!isGloveOverride && this.equips.ContainsKey(EquipItemSlot.Gloves))
		{
			yield return base.StartCoroutine(this.CreateCompositorTask(cr, this.equips[EquipItemSlot.Gloves]));
		}
		if (this.equips.ContainsKey(EquipItemSlot.Belt))
		{
			yield return base.StartCoroutine(this.CreateCompositorTask(cr, this.equips[EquipItemSlot.Belt]));
		}
		List<Texture2D> textures = new List<Texture2D>();
		List<Rectangle> vector4s = new List<Rectangle>();
		List<Color32> color32s = new List<Color32>();
		abr = ab.LoadAssetAsync<Texture2D>("Beard_Region_D");
		yield return abr;
		if (abr.asset == null)
		{
			base.OnAssetLoadFailed("AssetBundleRequest.asset is null.");
			yield break;
		}
		textures.Add(abr.asset as Texture2D);
		vector4s.Add(new Rectangle(640, 527, 384, 133));
		color32s.Add(StylesUtil.ParseColor(base.entityAsset.ColorHair));
		if (base.entityAsset.Beard > 0 && StylesUtil.BeardStyles[base.entityAsset.Beard].Type == 1)
		{
			abr = ab.LoadAssetAsync<Texture2D>(StylesUtil.BeardStyles[base.entityAsset.Beard].BeardName);
			yield return abr;
			if (abr.asset == null)
			{
				base.OnAssetLoadFailed("Beard texture, " + StylesUtil.BeardStyles[base.entityAsset.Beard].BeardName + ", is null.");
				yield break;
			}
			textures.Add(abr.asset as Texture2D);
			vector4s.Add(new Rectangle(832, 0, 192, 527));
			color32s.Add(StylesUtil.ParseColor(base.entityAsset.ColorHair));
		}
		if (base.entityAsset.Stache > 0 && StylesUtil.StacheStyles[base.entityAsset.Stache].Type == 1)
		{
			abr = ab.LoadAssetAsync<Texture2D>(StylesUtil.StacheStyles[base.entityAsset.Stache].StacheName);
			yield return abr;
			if (abr.asset == null)
			{
				base.OnAssetLoadFailed("Mustache texture, " + StylesUtil.StacheStyles[base.entityAsset.Stache].StacheName + ", is null.");
				yield break;
			}
			textures.Add(abr.asset as Texture2D);
			vector4s.Add(new Rectangle(832, 0, 192, 527));
			color32s.Add(StylesUtil.ParseColor(base.entityAsset.ColorHair));
		}
		cr.tasks.Add(new CompositorTaskColorTint(vector4s, textures, color32s));
		cr.Composite(compositor);
		yield return cr;
		Texture2D texture2D = this.main_d as Texture2D;
		if (texture2D != null)
		{
			texture2D.Compress(true);
			texture2D.Apply(true, true);
		}
		this.AssignTexturesToMaterial();
		yield break;
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x0006C174 File Offset: 0x0006A374
	private IEnumerator CreateCompositorTask(CompositorRequest cr, EquipItem eItem)
	{
		Texture2D texFileCM = null;
		Texture2D texFileDiffuse = null;
		string genderPrefix = "";
		if (eItem.GenderBased == ItemGenderBasedType.Both || eItem.GenderBased == ItemGenderBasedType.Texture)
		{
			genderPrefix = base.entityAsset.gender + "_";
		}
		bool needsColorMask = eItem.ColorType == 1 || eItem.ColorType == 2 || eItem.ColorType == 5;
		bool needsDiffuse = eItem.ColorType == 0 || eItem.ColorType == 2 || eItem.ColorType == 5;
		if (string.IsNullOrWhiteSpace(eItem.FileD) || (needsColorMask && string.IsNullOrWhiteSpace(eItem.FileCM)) || (needsDiffuse && string.IsNullOrWhiteSpace(eItem.FileC)))
		{
			base.OnAssetLoadFailed(string.Format("Item {0} ({1}, ColorType {2}) is missing a texture file name (FileD/FileCM/FileC) — can't composite it", eItem.ID, eItem.EquipSlot, eItem.ColorType));
			yield break;
		}
		AssetBundleRequest abr = this.loaders[eItem.bundle.FileName].Asset.LoadAssetAsync<Texture2D>(genderPrefix + eItem.FileD);
		yield return abr;
		Texture2D texFileBase = abr.asset as Texture2D;
		if (texFileBase == null)
		{
			base.OnAssetLoadFailed(string.Concat(new string[]
			{
				"Base Texture Not Found - ",
				genderPrefix,
				eItem.FileD,
				" not found in ",
				eItem.bundle.FileName
			}));
			yield break;
		}
		if (needsColorMask)
		{
			abr = this.loaders[eItem.bundle.FileName].Asset.LoadAssetAsync<Texture2D>(genderPrefix + eItem.FileCM);
			yield return abr;
			texFileCM = (abr.asset as Texture2D);
			if (texFileCM == null)
			{
				base.OnAssetLoadFailed(string.Concat(new string[]
				{
					"Colormask Texture Not Found - ",
					genderPrefix,
					eItem.FileCM,
					" not found in ",
					eItem.bundle.FileName
				}));
				yield break;
			}
		}
		if (needsDiffuse)
		{
			abr = this.loaders[eItem.bundle.FileName].Asset.LoadAssetAsync<Texture2D>(genderPrefix + eItem.FileC);
			yield return abr;
			texFileDiffuse = (abr.asset as Texture2D);
			if (texFileDiffuse == null)
			{
				base.OnAssetLoadFailed(string.Concat(new string[]
				{
					"Diffuse Texture Not Found - ",
					genderPrefix,
					eItem.FileC,
					" not found in ",
					eItem.bundle.FileName
				}));
				yield break;
			}
		}
		if (eItem.ColorType == 0)
		{
			cr.tasks.Add(new CompositorTaskDiffuse(eItem.Rect, texFileDiffuse, texFileBase, eItem.IsRaw));
		}
		else if (eItem.ColorType == 1)
		{
			cr.tasks.Add(new CompositorTaskColorMask(eItem.Rect, texFileCM, texFileBase, eItem.ArmorColor, (int)eItem.BlendModeR, (int)eItem.BlendModeG, (int)eItem.BlendModeB, eItem.IsRaw));
		}
		else if (eItem.ColorType == 2)
		{
			cr.tasks.Add(new CompositorTaskPartialColorMask(eItem.Rect, texFileCM, texFileBase, texFileDiffuse, eItem.ArmorColor, (int)eItem.BlendModeR, (int)eItem.BlendModeG, (int)eItem.BlendModeB, eItem.IsRaw, false));
		}
		else if (eItem.ColorType == 3)
		{
			cr.tasks.Add(new CompositorTaskColorMask(eItem.Rect, texFileCM, texFileBase, eItem.ArmorColor, (int)eItem.BlendModeR, (int)eItem.BlendModeG, (int)eItem.BlendModeB, eItem.IsRaw));
		}
		else if (eItem.ColorType == 4)
		{
			cr.tasks.Add(new CompositorTaskPartialColorMask(eItem.Rect, texFileCM, texFileBase, texFileDiffuse, eItem.ArmorColor, (int)eItem.BlendModeR, (int)eItem.BlendModeG, (int)eItem.BlendModeB, eItem.IsRaw, false));
		}
		else if (eItem.ColorType == 5)
		{
			cr.tasks.Add(new CompositorTaskPartialColorMask(eItem.Rect, texFileCM, texFileBase, texFileDiffuse, eItem.ArmorColor, (int)eItem.BlendModeR, (int)eItem.BlendModeG, (int)eItem.BlendModeB, eItem.IsRaw, true));
		}
		yield break;
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x0006C191 File Offset: 0x0006A391
	private Transform[] TranslateTransforms(Transform[] sources, TransformCatelog transformCatelog, Mesh sharedMesh)
	{
		return InstantiateController.TranslateTransforms(sources, transformCatelog, sharedMesh);
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x0006C19C File Offset: 0x0006A39C
	protected GameObject InstantiateMeshLinkBones(GameObject source)
	{
		SkinnedMeshRenderer skinnedMeshRenderer = source.GetComponentsInChildren<SkinnedMeshRenderer>(true)[0];
		GameObject gameObject = new GameObject(skinnedMeshRenderer.name);
		gameObject.transform.localRotation = skinnedMeshRenderer.transform.localRotation;
		gameObject.transform.SetParent(this.currentAsset.transform, false);
		SkinnedMeshRenderer skinnedMeshRenderer2 = gameObject.AddComponent<SkinnedMeshRenderer>();
		skinnedMeshRenderer2.sharedMesh = skinnedMeshRenderer.sharedMesh;
		skinnedMeshRenderer2.materials = skinnedMeshRenderer.sharedMaterials;
		skinnedMeshRenderer2.bones = this.TranslateTransforms(skinnedMeshRenderer.bones, this.boneCatelog, skinnedMeshRenderer.sharedMesh);
		return gameObject;
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x0006C228 File Offset: 0x0006A428
	protected GameObject[] InstantiateAllMeshLinkBones(GameObject source)
	{
		if (source == null)
		{
			return new GameObject[0];
		}
		SkinnedMeshRenderer[] componentsInChildren = source.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		GameObject[] array = new GameObject[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			GameObject gameObject = new GameObject(componentsInChildren[i].name);
			gameObject.transform.localRotation = componentsInChildren[i].transform.localRotation;
			gameObject.transform.SetParent(this.currentAsset.transform, false);
			SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			skinnedMeshRenderer.sharedMesh = componentsInChildren[i].sharedMesh;
			skinnedMeshRenderer.materials = componentsInChildren[i].sharedMaterials;
			skinnedMeshRenderer.bones = this.TranslateTransforms(componentsInChildren[i].bones, this.boneCatelog, componentsInChildren[i].sharedMesh);
			skinnedMeshRenderer.rootBone = skinnedMeshRenderer.transform.parent;
			array[i] = gameObject;
		}
		return array;
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x0006C300 File Offset: 0x0006A500
	private static void CopyPropertyBlocks(GameObject source, GameObject target)
	{
		Renderer[] componentsInChildren = source.GetComponentsInChildren<Renderer>(true);
		Renderer[] componentsInChildren2 = target.GetComponentsInChildren<Renderer>(true);
		MaterialPropertyBlock properties = new MaterialPropertyBlock();
		int num = 0;
		while (num < componentsInChildren.Length && num < componentsInChildren2.Length)
		{
			int num2 = componentsInChildren[num].sharedMaterials.Length;
			for (int i = 0; i < num2; i++)
			{
				componentsInChildren[num].GetPropertyBlock(properties, i);
				componentsInChildren2[num].SetPropertyBlock(properties, i);
			}
			num++;
		}
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x0006C36C File Offset: 0x0006A56C
	protected GameObject[] InstantiateWithChildrenAndLinkBones(GameObject source, Transform parent)
	{
		if (source == null)
		{
			return new GameObject[0];
		}
		Renderer[] componentsInChildren = source.GetComponentsInChildren<Renderer>(true);
		GameObject[] array = new GameObject[componentsInChildren.Length];
		List<string> list = new List<string>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Renderer renderer = componentsInChildren[i];
			if (renderer.GetType() != typeof(SkinnedMeshRenderer))
			{
				if (!list.Contains(renderer.gameObject.name) && renderer.transform.parent != null && this.boneCatelog.ContainsKey(renderer.transform.parent.name))
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(renderer.gameObject);
					PlayerAssetController.CopyPropertyBlocks(renderer.gameObject, gameObject);
					gameObject.transform.SetParent(this.boneCatelog[renderer.transform.parent.name], false);
					foreach (Renderer renderer2 in gameObject.GetComponentsInChildren<Renderer>(true))
					{
						if (renderer2.gameObject != gameObject)
						{
							list.Add(renderer2.gameObject.name);
						}
					}
					array[i] = gameObject;
				}
			}
			else if (!list.Contains(renderer.gameObject.name))
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(renderer.gameObject);
				PlayerAssetController.CopyPropertyBlocks(renderer.gameObject, gameObject2);
				SkinnedMeshRenderer component = gameObject2.GetComponent<SkinnedMeshRenderer>();
				component.bones = this.TranslateTransforms(component.bones, this.boneCatelog, component.sharedMesh);
				component.updateWhenOffscreen = false;
				if (component.rootBone == null)
				{
					component.rootBone = parent;
				}
				else
				{
					component.rootBone = this.boneCatelog.Find(component.rootBone.name);
				}
				component.transform.SetParent(parent, false);
				component.quality = SkinQuality.Bone4;
				foreach (Renderer renderer3 in gameObject2.GetComponentsInChildren<Renderer>())
				{
					if (renderer3 != component)
					{
						renderer3.transform.localPosition = Vector3.zero;
						renderer3.transform.localRotation = Quaternion.identity;
						list.Add(renderer3.name);
					}
				}
				array[i] = component.gameObject;
			}
		}
		return array;
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x0006C5D2 File Offset: 0x0006A7D2
	protected virtual IEnumerator Instantiate()
	{
		this.attachedEquipObjects.Clear();
		this.hairGO = null;
		this.mergedBodyRenderer = null;
		this.mergeGroupDecorativePieces = new List<GameObject>();
		AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(this.defaultPrefabName);
		yield return abr;
		this.SetCurrentAsset(this.defaultPrefabName, this.defaultPrefabBundle.FileName, abr.asset as GameObject);
		this.currentAsset.SetActive(false);
		base.entityAsset.gender == "F";
		yield return this.InstantiateMergedBodyRoutine(true);
		Transform probeAnchor = this.boneCatelog["Pelvis"];
		this.currentAsset.SetActive(false);
		yield return base.StartCoroutine(this.InstantiateGlovesRoutine());
		Transform parent = this.boneCatelog["Helmet_Mount"];
		yield return this.InstantiateHelmRoutine(parent, probeAnchor);
		yield return this.InstantiateHairRoutine(parent, probeAnchor);
		yield return this.InstantiateShouldersRoutine(probeAnchor);
		if (this.equips.ContainsKey(base.entityAsset.Current))
		{
			this.WeaponGameobjects.Clear();
			if (this.equips[base.entityAsset.Current].GetMeshType0(base.entityAsset.gender) != 1)
			{
				abr = base.LoadAssetFromBundle(this.equips[base.entityAsset.Current]);
				yield return abr;
				if (abr.asset == null)
				{
					Debug.LogError(this.equips[base.entityAsset.Current].AssetName + " could not be loaded. The asset was null!");
					yield break;
				}
				this.weaponGO = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
				this.weaponGO.SetLayerRecursively(Layers.OTHER_PLAYERS);
				AssetController.SetItemColors(this.weaponGO, this.equips[base.entityAsset.Current].ColorR, this.equips[base.entityAsset.Current].ColorG, this.equips[base.entityAsset.Current].ColorB, probeAnchor, this.equips[base.entityAsset.Current].IsRaw, "", "");
				AssetController.SetItemBlendModes(this.weaponGO, this.equips[base.entityAsset.Current]);
				if (base.entityAsset.WeaponRequired == EquipItemSlot.Bow)
				{
					this.weaponGO.transform.SetParent(this.boneCatelog["L_ArmHand_Mount"], false);
				}
				else
				{
					this.weaponGO.transform.SetParent(this.boneCatelog["R_ArmHand_Mount"], false);
				}
				this.WeaponGameobjects.Add(this.weaponGO);
				if ((!this.equips[base.entityAsset.Current].IsTool && base.entityAsset.DualWield) || this.equips[base.entityAsset.Current].GetMeshType0(base.entityAsset.gender) == 2)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.weaponGO);
					AssetController.SetItemColors(gameObject, this.equips[base.entityAsset.Current].ColorR, this.equips[base.entityAsset.Current].ColorG, this.equips[base.entityAsset.Current].ColorB, probeAnchor, this.equips[base.entityAsset.Current].IsRaw, "", "");
					AssetController.SetItemBlendModes(gameObject, this.equips[base.entityAsset.Current]);
					gameObject.transform.SetParent(this.boneCatelog["L_ArmHand_Mount"], false);
					Vector3 lossyScale = this.weaponGO.transform.lossyScale;
					Vector3 vector = new Vector3(1f / lossyScale.x, 1f / lossyScale.y, 1f / lossyScale.z);
					ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
					if (componentsInChildren.Length > 1)
					{
						foreach (ParticleSystem particleSystem in componentsInChildren)
						{
							ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
							if (component.alignment != ParticleSystemRenderSpace.Local)
							{
								particleSystem.main.scalingMode = ParticleSystemScalingMode.Hierarchy;
								component.alignment = ParticleSystemRenderSpace.Facing;
								component.pivot = new Vector3(component.pivot.x, component.pivot.y, component.pivot.z * -1f);
								if (particleSystem.transform != gameObject.transform)
								{
									particleSystem.transform.localScale = new Vector3(particleSystem.transform.localScale.x * vector.x, particleSystem.transform.localScale.y * vector.y, particleSystem.transform.localScale.z * vector.z);
								}
							}
						}
					}
					else if (componentsInChildren != null && componentsInChildren.Length == 1)
					{
						ParticleSystemRenderer component2 = componentsInChildren[0].GetComponent<ParticleSystemRenderer>();
						if (component2.alignment != ParticleSystemRenderSpace.Local)
						{
							componentsInChildren[0].main.scalingMode = ParticleSystemScalingMode.Hierarchy;
							component2.alignment = ParticleSystemRenderSpace.Facing;
							component2.pivot = new Vector3(component2.pivot.x, component2.pivot.y, component2.pivot.z * -1f);
							if (componentsInChildren[0].transform != gameObject.transform)
							{
								componentsInChildren[0].transform.localScale = new Vector3(componentsInChildren[0].transform.localScale.x * vector.x, componentsInChildren[0].transform.localScale.y * vector.y, componentsInChildren[0].transform.localScale.z * vector.z);
							}
						}
					}
					this.WeaponGameobjects.Add(gameObject);
				}
				if (this.entity != null)
				{
					this.SetWeaponsMounted(this.entity.IsSheathed);
				}
			}
			else
			{
				if (base.entityAsset.DualWield)
				{
					EquipItem equipItem = new EquipItem(this.equips[base.entityAsset.Current]);
					EquipItem equipItem2 = equipItem;
					equipItem2.AssetName += "_Dual";
					abr = base.LoadAssetFromBundle(equipItem);
					yield return abr;
					if (abr.asset == null)
					{
						abr = base.LoadAssetFromBundle(this.equips[base.entityAsset.Current]);
						yield return abr;
					}
				}
				else
				{
					abr = base.LoadAssetFromBundle(this.equips[base.entityAsset.Current]);
					yield return abr;
				}
				if (!(abr.asset != null))
				{
					Debug.LogError("This asset was null!");
					yield break;
				}
				this.weaponGO = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
				this.weaponGO.SetLayerRecursively(Layers.OTHER_PLAYERS);
				AssetController.SetItemColors(this.weaponGO, this.equips[base.entityAsset.Current].ColorR, this.equips[base.entityAsset.Current].ColorG, this.equips[base.entityAsset.Current].ColorB, probeAnchor, this.equips[base.entityAsset.Current].IsRaw, "", "");
				AssetController.SetItemBlendModes(this.weaponGO, this.equips[base.entityAsset.Current]);
				this.WeaponGameobjects.AddRange(this.InstantiateWithChildrenAndLinkBones(this.weaponGO, this.currentAsset.transform));
				UnityEngine.Object.Destroy(this.weaponGO);
			}
			base.ActiveSlot = base.entityAsset.Current;
		}
		yield return this.InstantiateBackRoutine(probeAnchor);
		yield return this.InstantiateBackAccessoryRoutine(probeAnchor);
		bool isKeytarist = false;
		if (this.entity != null && this.entity.AnimatorController == "KeytaristController")
		{
			isKeytarist = true;
			this.entity.AnimatorController = "GuitaristController";
		}
		if (this.entity != null && this.entity.LiveEventID > 0 && !string.IsNullOrEmpty(this.entity.AnimatorController))
		{
			abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<RuntimeAnimatorController>(this.entity.AnimatorController);
			yield return abr;
			RuntimeAnimatorController runtimeAnimatorController = abr.asset as RuntimeAnimatorController;
			if (runtimeAnimatorController != null)
			{
				this.currentAsset.GetComponent<Animator>().runtimeAnimatorController = runtimeAnimatorController;
			}
			if (this.entity.AnimatorController == "GuitaristController")
			{
				GameObject gameObject2 = new GameObject("Instrument");
				Transform parent2 = this.boneCatelog["Spine01"];
				gameObject2.transform.SetParent(parent2, false);
				foreach (GameObject gameObject3 in this.WeaponGameobjects)
				{
					gameObject3.transform.SetParent(gameObject2.transform, false);
					if (isKeytarist)
					{
						gameObject3.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
						gameObject3.transform.localPosition = new Vector3(0f, 0f, 0.75f);
					}
					else
					{
						gameObject3.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
						gameObject3.transform.localPosition = new Vector3(0f, 0f, -0.3861f);
					}
				}
			}
		}
		Entity entity = this.entity;
		bool flag;
		if (entity == null)
		{
			flag = false;
		}
		else
		{
			EntityAsset overrideAsset = entity.overrideAsset;
			ItemType? itemType;
			if (overrideAsset == null)
			{
				itemType = null;
			}
			else
			{
				Item castItem = overrideAsset.CastItem;
				itemType = ((castItem != null) ? new ItemType?(castItem.Type) : null);
			}
			ItemType? itemType2 = itemType;
			ItemType itemType3 = ItemType.Mount;
			flag = (itemType2.GetValueOrDefault() == itemType3 & itemType2 != null);
		}
		if (flag && !this.entity.entitycontroller.IsMounting)
		{
			NPCAssetController mount = this.entity.npcAssetController;
			while (mount != null && !mount.IsAssetLoadComplete)
			{
				yield return null;
			}
			if (mount != null)
			{
				Entity entity2 = this.entity;
				bool flag2;
				if (entity2 == null)
				{
					flag2 = false;
				}
				else
				{
					EntityAsset overrideAsset2 = entity2.overrideAsset;
					ItemType? itemType4;
					if (overrideAsset2 == null)
					{
						itemType4 = null;
					}
					else
					{
						Item castItem2 = overrideAsset2.CastItem;
						itemType4 = ((castItem2 != null) ? new ItemType?(castItem2.Type) : null);
					}
					ItemType? itemType2 = itemType4;
					ItemType itemType3 = ItemType.Mount;
					flag2 = (itemType2.GetValueOrDefault() == itemType3 & itemType2 != null);
				}
				if (flag2 && !this.entity.entitycontroller.IsMounting)
				{
					yield return mount.mountRider(this.entity.playerAssetController, this.entity.overrideAsset.CastItem);
				}
			}
			mount = null;
		}
		base.hideOrb();
		if (this.MountPreviewItem == null)
		{
			this.currentAsset.SetActive(true);
		}
		this.StartBlink();
		this.OnAssetUpdated(this.currentAsset);
		yield break;
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x0006C5E4 File Offset: 0x0006A7E4
	private void NormalizeEquipsFromAsset()
	{
		this.equips.Clear();
		foreach (EquipItem equipItem in base.entityAsset.equips.Values)
		{
			this.equips.Add(equipItem.EquipSlot, equipItem);
		}
		if (!this.equips.ContainsKey(EquipItemSlot.Armor))
		{
			this.equips.Add(EquipItemSlot.Armor, this.equips[EquipItemSlot.Class]);
		}
		this.equips.Remove(EquipItemSlot.Class);
		if (base.entityAsset.WeaponRequired != EquipItemSlot.Weapon && base.entityAsset.equips.ContainsKey(base.entityAsset.WeaponRequired))
		{
			this.equips[EquipItemSlot.Weapon] = base.entityAsset.equips[base.entityAsset.WeaponRequired];
			this.equips.Remove(base.entityAsset.WeaponRequired);
			base.entityAsset.Current = EquipItemSlot.Weapon;
		}
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x0006C704 File Offset: 0x0006A904
	private void BuildFromPrototype(PlayerAssetController proto)
	{
		this.defaultPrefabName = ((base.entityAsset.gender == "F") ? PlayerAssetController.HUMAN_FEMALE_ASSETNAME : PlayerAssetController.HUMAN_MALE_ASSETNAME);
		this.defaultPrefabBundle = Session.Account.Characters_Bundle;
		base.LoadAssetBundle(this.defaultPrefabBundle);
		this.NormalizeEquipsFromAsset();
		foreach (EquipItem equipItem in this.equips.Values)
		{
			if (equipItem.bundle != null && !string.IsNullOrEmpty(equipItem.bundle.FileName))
			{
				base.LoadAssetBundle(equipItem.bundle);
			}
		}
		this.currentAsset = UnityEngine.Object.Instantiate<GameObject>(proto.currentAsset, base.transform);
		this.currentAsset.SetActive(false);
		this.currentAsset.name = "charGO";
		PlayerAssetController.CopyPropertyBlocks(proto.currentAsset, this.currentAsset);
		this.assetTransform = this.currentAsset.transform;
		if (proto.boneCatelog != null)
		{
			this.boneCatelog = new TransformCatelog();
			using (Dictionary<string, Transform>.Enumerator enumerator2 = proto.boneCatelog.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<string, Transform> keyValuePair = enumerator2.Current;
					if (!(keyValuePair.Value == null))
					{
						GameObject gameObject = PlayerAssetController.FindCloneCounterpart(keyValuePair.Value.gameObject, proto.currentAsset.transform, this.currentAsset.transform);
						if (gameObject != null)
						{
							this.boneCatelog[keyValuePair.Key] = gameObject.transform;
						}
					}
				}
				goto IL_1AD;
			}
		}
		this.boneCatelog = new TransformCatelog(this.assetTransform);
		IL_1AD:
		if (proto.matMain != null)
		{
			this.matMain = new Material(proto.matMain);
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in this.currentAsset.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				if (skinnedMeshRenderer.sharedMaterial == proto.matMain)
				{
					skinnedMeshRenderer.sharedMaterial = this.matMain;
				}
			}
		}
		this.weaponGO = null;
		this.WeaponGameobjects.Clear();
		foreach (GameObject protoGO in proto.WeaponGameobjects)
		{
			GameObject gameObject2 = PlayerAssetController.FindCloneCounterpart(protoGO, proto.currentAsset.transform, this.currentAsset.transform);
			if (gameObject2 != null)
			{
				this.WeaponGameobjects.Add(gameObject2);
				if (this.weaponGO == null)
				{
					this.weaponGO = gameObject2;
				}
			}
		}
		this.glovesR = PlayerAssetController.FindCloneCounterparts(proto.glovesR, proto.currentAsset.transform, this.currentAsset.transform);
		this.glovesL = PlayerAssetController.FindCloneCounterparts(proto.glovesL, proto.currentAsset.transform, this.currentAsset.transform);
		this.gloveHide = proto.gloveHide;
		if (proto.mergedBodyRenderer != null)
		{
			GameObject gameObject3 = PlayerAssetController.FindCloneCounterpart(proto.mergedBodyRenderer.gameObject, proto.currentAsset.transform, this.currentAsset.transform);
			this.mergedBodyRenderer = ((gameObject3 != null) ? gameObject3.GetComponent<SkinnedMeshRenderer>() : null);
		}
		if (proto.hairGO != null)
		{
			this.hairGO = PlayerAssetController.FindCloneCounterpart(proto.hairGO, proto.currentAsset.transform, this.currentAsset.transform);
		}
		this.mergeGroupDecorativePieces = PlayerAssetController.FindCloneCounterparts(proto.mergeGroupDecorativePieces.ToArray(), proto.currentAsset.transform, this.currentAsset.transform).ToList<GameObject>();
		this.attachedEquipObjects.Clear();
		foreach (KeyValuePair<EquipItemSlot, GameObject[]> keyValuePair2 in proto.attachedEquipObjects)
		{
			GameObject[] array = PlayerAssetController.FindCloneCounterparts(keyValuePair2.Value, proto.currentAsset.transform, this.currentAsset.transform);
			if (array.Length != 0)
			{
				this.attachedEquipObjects[keyValuePair2.Key] = array;
			}
		}
		base.ActiveSlot = base.entityAsset.Current;
		if (this.entity != null && this.WeaponGameobjects.Count > 0)
		{
			this.SetWeaponsMounted(this.entity.IsSheathed);
		}
		base.hideOrb();
		this.currentAsset.SetActive(true);
		this.StartBlink();
		this.OnAssetUpdated(this.currentAsset);
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x0006CBCC File Offset: 0x0006ADCC
	private static GameObject FindCloneCounterpart(GameObject protoGO, Transform protoRoot, Transform cloneRoot)
	{
		if (protoGO == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		Transform transform = protoGO.transform;
		while (transform != null && transform != protoRoot)
		{
			list.Add(transform.GetSiblingIndex());
			transform = transform.parent;
		}
		if (transform == null)
		{
			return null;
		}
		Transform transform2 = cloneRoot;
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (list[i] >= transform2.childCount)
			{
				return null;
			}
			transform2 = transform2.GetChild(list[i]);
		}
		return transform2.gameObject;
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x0006CC60 File Offset: 0x0006AE60
	private static GameObject[] FindCloneCounterparts(GameObject[] protoGOs, Transform protoRoot, Transform cloneRoot)
	{
		List<GameObject> list = new List<GameObject>();
		if (protoGOs != null)
		{
			for (int i = 0; i < protoGOs.Length; i++)
			{
				GameObject gameObject = PlayerAssetController.FindCloneCounterpart(protoGOs[i], protoRoot, cloneRoot);
				if (gameObject != null)
				{
					list.Add(gameObject);
				}
			}
		}
		return list.ToArray();
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x0006CCA7 File Offset: 0x0006AEA7
	protected IEnumerator InstantiateWeapon()
	{
		if (this.equips.ContainsKey(EquipItemSlot.Weapon))
		{
			bool wasToolActive = base.ActiveSlot != EquipItemSlot.Weapon;
			List<GameObject> old = new List<GameObject>(this.WeaponGameobjects);
			this.WeaponGameobjects.Clear();
			AssetBundleRequest abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Weapon]);
			if (this.boneCatelog == null)
			{
				yield return base.StartCoroutine(this.Instantiate());
			}
			Transform probeAnchor = this.boneCatelog["Pelvis"];
			ValueTuple<bool, bool> oldGloveVisibility = this.GetGloveVisibility();
			int meshType = (int)this.equips[EquipItemSlot.Weapon].GetMeshType1(base.entityAsset.gender);
			if (meshType == 0)
			{
				GameObject[] array = this.glovesR;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(true);
				}
				array = this.glovesL;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(true);
				}
			}
			else if (meshType == 1)
			{
				GameObject[] array = this.glovesR;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(false);
				}
				array = this.glovesL;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(true);
				}
			}
			else if (meshType == 2)
			{
				GameObject[] array = this.glovesR;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(false);
				}
				array = this.glovesL;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(false);
				}
			}
			if (this.equips[EquipItemSlot.Weapon].GetMeshType0(base.entityAsset.gender) != 1)
			{
				yield return abr;
				if (!(abr.asset != null))
				{
					Debug.LogError("This asset was null!");
					yield break;
				}
				this.weaponGO = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
				this.weaponGO.SetLayerRecursively(Layers.OTHER_PLAYERS);
				AssetController.SetItemColors(this.weaponGO, this.equips[EquipItemSlot.Weapon].ColorR, this.equips[EquipItemSlot.Weapon].ColorG, this.equips[EquipItemSlot.Weapon].ColorB, probeAnchor, this.equips[EquipItemSlot.Weapon].IsRaw, "", "");
				AssetController.SetItemBlendModes(this.weaponGO, this.equips[EquipItemSlot.Weapon]);
				if (base.entityAsset.WeaponRequired == EquipItemSlot.Bow)
				{
					this.weaponGO.transform.SetParent(this.boneCatelog["L_ArmHand_Mount"], false);
				}
				else
				{
					this.weaponGO.transform.SetParent(this.boneCatelog["R_ArmHand_Mount"], false);
				}
				this.WeaponGameobjects.Add(this.weaponGO);
				if (base.entityAsset.DualWield || this.equips[base.entityAsset.Current].GetMeshType0(base.entityAsset.gender) == 2)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.weaponGO);
					AssetController.SetItemColors(gameObject, this.equips[EquipItemSlot.Weapon].ColorR, this.equips[EquipItemSlot.Weapon].ColorG, this.equips[EquipItemSlot.Weapon].ColorB, probeAnchor, this.equips[EquipItemSlot.Weapon].IsRaw, "", "");
					AssetController.SetItemBlendModes(gameObject, this.equips[EquipItemSlot.Weapon]);
					gameObject.transform.SetParent(this.boneCatelog["L_ArmHand_Mount"], false);
					Vector3 lossyScale = this.weaponGO.transform.lossyScale;
					Vector3 vector = new Vector3(1f / lossyScale.x, 1f / lossyScale.y, 1f / lossyScale.z);
					ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
					if (componentsInChildren.Length > 1)
					{
						foreach (ParticleSystem particleSystem in componentsInChildren)
						{
							ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
							if (component.alignment != ParticleSystemRenderSpace.Local)
							{
								particleSystem.main.scalingMode = ParticleSystemScalingMode.Hierarchy;
								component.alignment = ParticleSystemRenderSpace.Facing;
								component.pivot = new Vector3(component.pivot.x, component.pivot.y, component.pivot.z * -1f);
								if (particleSystem.transform != gameObject.transform)
								{
									particleSystem.transform.localScale = new Vector3(particleSystem.transform.localScale.x * vector.x, particleSystem.transform.localScale.y * vector.y, particleSystem.transform.localScale.z * vector.z);
								}
							}
						}
					}
					else if (componentsInChildren != null && componentsInChildren.Length == 1)
					{
						ParticleSystemRenderer component2 = componentsInChildren[0].GetComponent<ParticleSystemRenderer>();
						if (component2.alignment != ParticleSystemRenderSpace.Local)
						{
							componentsInChildren[0].main.scalingMode = ParticleSystemScalingMode.Hierarchy;
							component2.alignment = ParticleSystemRenderSpace.Facing;
							component2.pivot = new Vector3(component2.pivot.x, component2.pivot.y, component2.pivot.z * -1f);
							if (componentsInChildren[0].transform != gameObject.transform)
							{
								componentsInChildren[0].transform.localScale = new Vector3(componentsInChildren[0].transform.localScale.x * vector.x, componentsInChildren[0].transform.localScale.y * vector.y, componentsInChildren[0].transform.localScale.z * vector.z);
							}
						}
					}
					this.WeaponGameobjects.Add(gameObject);
				}
				base.ActiveSlot = EquipItemSlot.Weapon;
				if (this.entity != null)
				{
					this.SetWeaponsMounted(this.entity.IsSheathed);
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
				if (!(abr.asset != null))
				{
					Debug.LogError("This asset was null!");
					yield break;
				}
				this.weaponGO = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
				this.weaponGO.SetLayerRecursively(Layers.OTHER_PLAYERS);
				AssetController.SetItemColors(this.weaponGO, this.equips[EquipItemSlot.Weapon].ColorR, this.equips[EquipItemSlot.Weapon].ColorG, this.equips[EquipItemSlot.Weapon].ColorB, probeAnchor, this.equips[EquipItemSlot.Weapon].IsRaw, "", "");
				AssetController.SetItemBlendModes(this.weaponGO, this.equips[EquipItemSlot.Weapon]);
				this.WeaponGameobjects.AddRange(this.InstantiateWithChildrenAndLinkBones(this.weaponGO, this.currentAsset.transform));
				UnityEngine.Object.Destroy(this.weaponGO);
				base.ActiveSlot = EquipItemSlot.Weapon;
			}
			foreach (GameObject go in old)
			{
				Util.SafeDestroy(go);
			}
			this.OnAssetUpdated(this.currentAsset);
			if (!wasToolActive)
			{
				this.PlayCheckEmoteForSlot(EquipItemSlot.Weapon);
				this.PlayCheckHandsEmoteIfChanged(oldGloveVisibility, this.GetGloveVisibility());
			}
			old = null;
			abr = null;
			probeAnchor = null;
			oldGloveVisibility = default(ValueTuple<bool, bool>);
		}
		yield break;
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x0006CCB6 File Offset: 0x0006AEB6
	protected IEnumerator InstantiateTool(EquipItemSlot slot)
	{
		if (this.equips.ContainsKey(slot))
		{
			List<GameObject> old = new List<GameObject>(this.WeaponGameobjects);
			this.WeaponGameobjects.Clear();
			AssetBundleRequest abr = base.LoadAssetFromBundle(this.equips[slot]);
			if (this.boneCatelog == null)
			{
				yield return base.StartCoroutine(this.Instantiate());
			}
			Transform probeAnchor = this.boneCatelog["Pelvis"];
			GameObject[] array = this.glovesR;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(true);
			}
			array = this.glovesL;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(true);
			}
			if (this.equips[slot].GetMeshType0(base.entityAsset.gender) == 0)
			{
				yield return abr;
				if (!(abr.asset != null))
				{
					Debug.LogError("This asset was null!");
					yield break;
				}
				this.weaponGO = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
				this.weaponGO.SetLayerRecursively(Layers.OTHER_PLAYERS);
				AssetController.SetItemColors(this.weaponGO, this.equips[slot].ColorR, this.equips[slot].ColorG, this.equips[slot].ColorB, probeAnchor, this.equips[slot].IsRaw, "", "");
				AssetController.SetItemBlendModes(this.weaponGO, this.equips[slot]);
				this.weaponGO.transform.SetParent(this.boneCatelog["R_ArmHand_Mount"], false);
				this.WeaponGameobjects.Add(this.weaponGO);
			}
			else
			{
				abr = base.LoadAssetFromBundle(this.equips[slot]);
				yield return abr;
				if (!(abr.asset != null))
				{
					Debug.LogError("This asset was null!");
					yield break;
				}
				this.weaponGO = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
				this.weaponGO.SetLayerRecursively(Layers.OTHER_PLAYERS);
				AssetController.SetItemColors(this.weaponGO, this.equips[slot].ColorR, this.equips[slot].ColorG, this.equips[slot].ColorB, probeAnchor, this.equips[slot].IsRaw, "", "");
				AssetController.SetItemBlendModes(this.weaponGO, this.equips[slot]);
				this.WeaponGameobjects.AddRange(this.InstantiateWithChildrenAndLinkBones(this.weaponGO, this.currentAsset.transform));
				UnityEngine.Object.Destroy(this.weaponGO);
			}
			foreach (GameObject go in old)
			{
				Util.SafeDestroy(go);
			}
			base.ActiveSlot = slot;
			this.OnAssetUpdated(this.currentAsset);
			this.PlayCheckEmoteForSlot(slot);
			old = null;
			abr = null;
			probeAnchor = null;
		}
		yield break;
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x0006CCCC File Offset: 0x0006AECC
	private IEnumerator InstantiateHelmRoutine(Transform parent, Transform probeAnchor)
	{
		if (!this.equips.ContainsKey(EquipItemSlot.Helm))
		{
			yield break;
		}
		AssetBundleRequest abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Helm]);
		yield return abr;
		if (abr.asset != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
			gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
			PlayerAssetController.SetHelmColors(gameObject, this.equips[EquipItemSlot.Helm].ColorR, this.equips[EquipItemSlot.Helm].ColorG, this.equips[EquipItemSlot.Helm].ColorB, StylesUtil.ParseColor(base.entityAsset.ColorHair), StylesUtil.ParseColor(base.entityAsset.ColorSkinA), StylesUtil.ParseColor(base.entityAsset.ColorSkinB), StylesUtil.ParseColor(base.entityAsset.ColorEye), StylesUtil.ParseColor(base.entityAsset.ColorLip), StylesUtil.ParseColor(base.entityAsset.ColorBrow), probeAnchor, this.equips[EquipItemSlot.Helm].IsRaw);
			AssetController.SetItemBlendModes(gameObject, this.equips[EquipItemSlot.Helm]);
			if (this.equips[EquipItemSlot.Helm].GetMeshType0(base.entityAsset.gender) != 0 && gameObject.GetComponentInChildren<SkinnedMeshRenderer>())
			{
				GameObject[] objects = this.InstantiateWithChildrenAndLinkBones(gameObject, parent);
				UnityEngine.Object.Destroy(gameObject);
				this.SetAttachedEquipObjects(EquipItemSlot.Helm, objects);
			}
			else
			{
				gameObject.transform.SetParent(parent, false);
				this.SetAttachedEquipObjects(EquipItemSlot.Helm, new GameObject[]
				{
					gameObject
				});
			}
			yield break;
		}
		Debug.LogError("This asset was null!");
		yield break;
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x0006CCE9 File Offset: 0x0006AEE9
	private bool IsHairOrBraidVisible(EquipItem helm)
	{
		return helm == null || helm.GetMeshType1(base.entityAsset.gender) == 1 || helm.GetMeshType1(base.entityAsset.gender) == 2;
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x0006CD18 File Offset: 0x0006AF18
	private bool IsBeardStacheMeshVisible(EquipItem helm)
	{
		return helm == null || helm.GetMeshType0(base.entityAsset.gender) != 2 || helm.GetMeshType1(base.entityAsset.gender) > 1;
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x0006CD47 File Offset: 0x0006AF47
	private bool IsDefaultHeadVisible(EquipItem helm)
	{
		return helm == null || helm.GetMeshType0(base.entityAsset.gender) != 2;
	}

	// Token: 0x060012A4 RID: 4772 RVA: 0x0006CD68 File Offset: 0x0006AF68
	private static string GetCheckEmoteCommand(EquipItemSlot slot)
	{
		switch (slot)
		{
		case EquipItemSlot.Armor:
			return "checkarmor";
		case EquipItemSlot.Belt:
			return "checkbelt";
		case EquipItemSlot.Bracers:
			break;
		case EquipItemSlot.Gloves:
			return "checkhands";
		case EquipItemSlot.Boots:
			return "checkboots";
		case EquipItemSlot.Shoulders:
			return "checkshoulders";
		case EquipItemSlot.Back:
			return "checkcape";
		case EquipItemSlot.Helm:
			return "checkhelm";
		default:
			if (slot == EquipItemSlot.BackAccessory)
			{
				return "checkbackaccessory";
			}
			break;
		}
		if (ItemSlots.IsWeaponSlot(slot))
		{
			return "checksword";
		}
		if (ItemSlots.IsToolSlot(slot))
		{
			return "checktool";
		}
		return null;
	}

	// Token: 0x060012A5 RID: 4773 RVA: 0x0006CDF4 File Offset: 0x0006AFF4
	private void SendCheckEmote(string command)
	{
		if (command == null || this.entity == null || Entities.Instance == null || Entities.Instance.me != this.entity || this.entity.IsInTransform)
		{
			return;
		}
		Emote byCommand = Emotes.GetByCommand(command);
		if (byCommand != null)
		{
			Game.Instance.SendEmoteRequest(byCommand.ID);
		}
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x060012A6 RID: 4774 RVA: 0x0006CE4D File Offset: 0x0006B04D
	public bool IsEquipBestInProgress
	{
		get
		{
			return this.equipBestInProgress;
		}
	}

	// Token: 0x060012A7 RID: 4775 RVA: 0x0006CE55 File Offset: 0x0006B055
	public void BeginEquipBestEmote()
	{
		this.equipBestInProgress = true;
		this.equipBestSawUpdate = false;
		this.equipBestStartTime = Time.unscaledTime;
		this.equipBestLastUpdateTime = Time.unscaledTime;
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x0006CE7C File Offset: 0x0006B07C
	private void Update()
	{
		if (!this.equipBestInProgress)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (!this.equipBestSawUpdate)
		{
			if (unscaledTime - this.equipBestStartTime > 5f)
			{
				this.equipBestInProgress = false;
			}
			return;
		}
		if ((this.IsAssetLoadComplete && unscaledTime - this.equipBestLastUpdateTime >= 0.75f) || unscaledTime - this.equipBestStartTime > 20f)
		{
			this.equipBestInProgress = false;
			if (SettingsManager.ToggleCheckEquipmentAnimations && !this.SuppressCheckEmotes)
			{
				this.lastSentCheckEmote = "checkarmor";
				this.lastSentCheckEmoteTime = unscaledTime;
				this.SendCheckEmote("checkarmor");
			}
		}
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x0006CF20 File Offset: 0x0006B120
	private static int GetCheckEmotePriority(string command)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(command);
		if (num <= 1239118642U)
		{
			if (num <= 763642720U)
			{
				if (num != 148483288U)
				{
					if (num == 763642720U)
					{
						if (command == "checkcape")
						{
							return 6;
						}
					}
				}
				else if (command == "checkboots")
				{
					return 3;
				}
			}
			else if (num != 875077075U)
			{
				if (num == 1239118642U)
				{
					if (command == "checkbackaccessory")
					{
						return 4;
					}
				}
			}
			else if (command == "checkhelm")
			{
				return 7;
			}
		}
		else if (num <= 1907211223U)
		{
			if (num != 1834085974U)
			{
				if (num == 1907211223U)
				{
					if (command == "checkhands")
					{
						return 1;
					}
				}
			}
			else if (command == "checkbelt")
			{
				return 2;
			}
		}
		else if (num != 2556757326U)
		{
			if (num != 2689281952U)
			{
				if (num == 3638719540U)
				{
					if (command == "checksword")
					{
						return 8;
					}
				}
			}
			else if (command == "checkshoulders")
			{
				return 5;
			}
		}
		else if (command == "checkarmor")
		{
			return 9;
		}
		return 0;
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x0006D058 File Offset: 0x0006B258
	private void QueueCheckEmote(string command)
	{
		if (command == null)
		{
			return;
		}
		if (this.equipBestInProgress)
		{
			return;
		}
		if (this.checkEmoteBatchActive)
		{
			if (this.pendingCheckEmote == null || PlayerAssetController.GetCheckEmotePriority(command) > PlayerAssetController.GetCheckEmotePriority(this.pendingCheckEmote))
			{
				this.pendingCheckEmote = command;
			}
			return;
		}
		this.SendCheckEmoteThrottled(command);
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x0006D0A4 File Offset: 0x0006B2A4
	private void SendCheckEmoteThrottled(string command)
	{
		if (Time.unscaledTime - this.lastSentCheckEmoteTime < 1f && this.lastSentCheckEmote != null && PlayerAssetController.GetCheckEmotePriority(command) <= PlayerAssetController.GetCheckEmotePriority(this.lastSentCheckEmote))
		{
			return;
		}
		this.lastSentCheckEmote = command;
		this.lastSentCheckEmoteTime = Time.unscaledTime;
		this.SendCheckEmote(command);
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x0006D0FB File Offset: 0x0006B2FB
	private void BeginCheckEmoteBatch()
	{
		this.checkEmoteBatchActive = true;
		this.pendingCheckEmote = null;
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x0006D10C File Offset: 0x0006B30C
	private void EndCheckEmoteBatch()
	{
		this.checkEmoteBatchActive = false;
		if (this.pendingCheckEmote != null)
		{
			string command = this.pendingCheckEmote;
			this.pendingCheckEmote = null;
			this.SendCheckEmoteThrottled(command);
		}
	}

	// Token: 0x060012AE RID: 4782 RVA: 0x0006D13D File Offset: 0x0006B33D
	private void ResetCheckEmoteQueue()
	{
		this.pendingCheckEmote = null;
		this.checkEmoteBatchActive = false;
	}

	// Token: 0x060012AF RID: 4783 RVA: 0x0006D14D File Offset: 0x0006B34D
	private void PlayCheckEmoteForSlot(EquipItemSlot slot)
	{
		if (SettingsManager.ToggleCheckEquipmentAnimations && !this.SuppressCheckEmotes)
		{
			this.QueueCheckEmote(PlayerAssetController.GetCheckEmoteCommand(slot));
		}
	}

	// Token: 0x060012B0 RID: 4784 RVA: 0x0006D170 File Offset: 0x0006B370
	[return: TupleElementNames(new string[]
	{
		"right",
		"left"
	})]
	private ValueTuple<bool, bool> GetGloveVisibility()
	{
		bool item = this.glovesR != null && this.glovesR.Length != 0 && this.glovesR[0] != null && this.glovesR[0].activeSelf;
		bool item2 = this.glovesL != null && this.glovesL.Length != 0 && this.glovesL[0] != null && this.glovesL[0].activeSelf;
		return new ValueTuple<bool, bool>(item, item2);
	}

	// Token: 0x060012B1 RID: 4785 RVA: 0x0006D1E8 File Offset: 0x0006B3E8
	private void PlayCheckHandsEmoteIfChanged([TupleElementNames(new string[]
	{
		"right",
		"left"
	})] ValueTuple<bool, bool> before, [TupleElementNames(new string[]
	{
		"right",
		"left"
	})] ValueTuple<bool, bool> after)
	{
		if ((before.Item1 != after.Item1 || before.Item2 != after.Item2) && !this.SuppressCheckEmotes)
		{
			this.QueueCheckEmote("checkhands");
		}
	}

	// Token: 0x060012B2 RID: 4786 RVA: 0x0006D228 File Offset: 0x0006B428
	private void RefreshBodyMaterialColors()
	{
		this.matMain.mainTexture = this.main_d;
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
		this.matMain.SetColor("_SkinColorA", StylesUtil.ParseColor(base.entityAsset.ColorSkinA));
		this.matMain.SetColor("_SkinColorB", StylesUtil.ParseColor(base.entityAsset.ColorSkinB));
		this.matMain.SetColor("_HairColor", StylesUtil.ParseColor(base.entityAsset.ColorHair));
		this.matMain.SetColor("_BrowColor", StylesUtil.ParseColor(base.entityAsset.ColorBrow));
	}

	// Token: 0x060012B3 RID: 4787 RVA: 0x0006D394 File Offset: 0x0006B594
	protected static void ApplyHairColor(Renderer hairRenderer, Color color)
	{
		Material[] sharedMaterials = hairRenderer.sharedMaterials;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			hairRenderer.GetPropertyBlock(materialPropertyBlock, i);
			if (sharedMaterials[i] != null && sharedMaterials[i].HasProperty("_HairColor"))
			{
				materialPropertyBlock.SetColor("_HairColor", color);
			}
			if (sharedMaterials[i] != null && sharedMaterials[i].HasProperty("_Color"))
			{
				materialPropertyBlock.SetColor("_Color", color);
			}
			hairRenderer.SetPropertyBlock(materialPropertyBlock, i);
		}
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x0006D418 File Offset: 0x0006B618
	private void RefreshHelmColorsIfEquipped()
	{
		EquipItem equipItem;
		if (!this.equips.TryGetValue(EquipItemSlot.Helm, out equipItem))
		{
			return;
		}
		GameObject[] array;
		if (!this.attachedEquipObjects.TryGetValue(EquipItemSlot.Helm, out array))
		{
			return;
		}
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject == null))
			{
				PlayerAssetController.SetHelmColors(gameObject, equipItem.ColorR, equipItem.ColorG, equipItem.ColorB, StylesUtil.ParseColor(base.entityAsset.ColorHair), StylesUtil.ParseColor(base.entityAsset.ColorSkinA), StylesUtil.ParseColor(base.entityAsset.ColorSkinB), StylesUtil.ParseColor(base.entityAsset.ColorEye), StylesUtil.ParseColor(base.entityAsset.ColorLip), StylesUtil.ParseColor(base.entityAsset.ColorBrow), null, equipItem.IsRaw);
				AssetController.SetItemBlendModes(gameObject, equipItem);
			}
		}
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x0006D517 File Offset: 0x0006B717
	private IEnumerator InstantiateHairRoutine(Transform parent, Transform probeAnchor)
	{
		EquipItem helm;
		this.equips.TryGetValue(EquipItemSlot.Helm, out helm);
		string text = "";
		if (this.IsHairOrBraidVisible(helm))
		{
			text = ((base.entityAsset.gender == "M") ? StylesUtil.HairStyles[base.entityAsset.Hair].MaleHairName : StylesUtil.HairStyles[base.entityAsset.Hair].FemaleHairName);
		}
		if (text != "")
		{
			AssetBundleRequest abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(text);
			yield return abr;
			GameObject source = abr.asset as GameObject;
			GameObject gameObject = this.InstantiateMeshLinkBones(source);
			gameObject.layer = Layers.OTHER_PLAYERS;
			SkinnedMeshRenderer component = gameObject.GetComponent<SkinnedMeshRenderer>();
			component.rootBone = parent;
			component.probeAnchor = probeAnchor;
			PlayerAssetController.ApplyHairColor(component, StylesUtil.ParseColor(base.entityAsset.ColorHair));
			this.hairGO = gameObject;
			abr = null;
		}
		yield break;
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x0006D534 File Offset: 0x0006B734
	private IEnumerator InstantiateShouldersRoutine(Transform probeAnchor)
	{
		if (!this.equips.ContainsKey(EquipItemSlot.Shoulders))
		{
			yield break;
		}
		AssetBundleRequest abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Shoulders]);
		yield return abr;
		if (abr.asset != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
			gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
			AssetController.SetItemColors(gameObject, this.equips[EquipItemSlot.Shoulders].ColorR, this.equips[EquipItemSlot.Shoulders].ColorG, this.equips[EquipItemSlot.Shoulders].ColorB, probeAnchor, this.equips[EquipItemSlot.Shoulders].IsRaw, "", "");
			AssetController.SetItemBlendModes(gameObject, this.equips[EquipItemSlot.Shoulders]);
			int meshType = (int)this.equips[EquipItemSlot.Shoulders].GetMeshType0(base.entityAsset.gender);
			GameObject gameObject2 = null;
			if (meshType == 1)
			{
				GameObject[] objects = this.InstantiateWithChildrenAndLinkBones(gameObject, this.currentAsset.transform);
				this.SetAttachedEquipObjects(EquipItemSlot.Shoulders, objects);
			}
			else
			{
				if (meshType == 0 || meshType == 2)
				{
					gameObject.transform.SetParent(this.boneCatelog["R_Shoulder_Mount"], false);
				}
				if (meshType == 0 || meshType == 3)
				{
					gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
					AssetController.SetItemColors(gameObject2, this.equips[EquipItemSlot.Shoulders].ColorR, this.equips[EquipItemSlot.Shoulders].ColorG, this.equips[EquipItemSlot.Shoulders].ColorB, probeAnchor, this.equips[EquipItemSlot.Shoulders].IsRaw, "", "");
					AssetController.SetItemBlendModes(gameObject2, this.equips[EquipItemSlot.Shoulders]);
					gameObject2.transform.SetParent(this.boneCatelog["L_Shoulder_Mount"], false);
				}
			}
			if (meshType == 1 || meshType == 3)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			if (meshType == 0)
			{
				this.SetAttachedEquipObjects(EquipItemSlot.Shoulders, new GameObject[]
				{
					gameObject,
					gameObject2
				});
			}
			else if (meshType == 2)
			{
				this.SetAttachedEquipObjects(EquipItemSlot.Shoulders, new GameObject[]
				{
					gameObject
				});
			}
			else if (meshType == 3)
			{
				this.SetAttachedEquipObjects(EquipItemSlot.Shoulders, new GameObject[]
				{
					gameObject2
				});
			}
			yield break;
		}
		Debug.LogError("This asset was null!");
		yield break;
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x0006D54A File Offset: 0x0006B74A
	private IEnumerator InstantiateBackRoutine(Transform probeAnchor)
	{
		if (!this.equips.ContainsKey(EquipItemSlot.Back))
		{
			yield break;
		}
		Transform parent = this.boneCatelog["Back_Mount"];
		AssetBundleRequest abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Back]);
		yield return abr;
		if (abr.asset != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
			gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
			AssetController.SetItemColors(gameObject, this.equips[EquipItemSlot.Back].ColorR, this.equips[EquipItemSlot.Back].ColorG, this.equips[EquipItemSlot.Back].ColorB, probeAnchor, this.equips[EquipItemSlot.Back].IsRaw, "", "");
			AssetController.SetItemBlendModes(gameObject, this.equips[EquipItemSlot.Back]);
			if (this.equips[EquipItemSlot.Back].GetMeshType0(base.entityAsset.gender) == 0)
			{
				gameObject.transform.SetParent(parent, false);
				this.SetAttachedEquipObjects(EquipItemSlot.Back, new GameObject[]
				{
					gameObject
				});
			}
			else
			{
				GameObject[] objects = this.InstantiateWithChildrenAndLinkBones(gameObject, parent);
				UnityEngine.Object.Destroy(gameObject);
				this.SetAttachedEquipObjects(EquipItemSlot.Back, objects);
			}
			yield break;
		}
		Debug.LogError("This asset was null!");
		yield break;
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x0006D560 File Offset: 0x0006B760
	private IEnumerator InstantiateBackAccessoryRoutine(Transform probeAnchor)
	{
		if (!this.equips.ContainsKey(EquipItemSlot.BackAccessory))
		{
			yield break;
		}
		Transform parent = this.boneCatelog["Back_Mount"];
		AssetBundleRequest abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.BackAccessory]);
		yield return abr;
		if (abr.asset != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject);
			gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
			AssetController.SetItemColors(gameObject, this.equips[EquipItemSlot.BackAccessory].ColorR, this.equips[EquipItemSlot.BackAccessory].ColorG, this.equips[EquipItemSlot.BackAccessory].ColorB, probeAnchor, this.equips[EquipItemSlot.BackAccessory].IsRaw, "", "");
			AssetController.SetItemBlendModes(gameObject, this.equips[EquipItemSlot.BackAccessory]);
			if (this.equips[EquipItemSlot.BackAccessory].GetMeshType0(base.entityAsset.gender) == 0)
			{
				gameObject.transform.SetParent(parent, false);
				this.SetAttachedEquipObjects(EquipItemSlot.BackAccessory, new GameObject[]
				{
					gameObject
				});
			}
			else
			{
				GameObject[] objects = this.InstantiateWithChildrenAndLinkBones(gameObject, parent);
				UnityEngine.Object.Destroy(gameObject);
				this.SetAttachedEquipObjects(EquipItemSlot.BackAccessory, objects);
			}
			yield break;
		}
		Debug.LogError("This asset was null!");
		yield break;
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x0006D578 File Offset: 0x0006B778
	private bool ComputeIsGloveOverride()
	{
		if (string.IsNullOrEmpty(this.equips[EquipItemSlot.Armor].AssetName))
		{
			string a = PlayerAssetController.ShirtMeshes[(int)this.equips[EquipItemSlot.Armor].GetMeshType0(base.entityAsset.gender)];
			return a == "Shirt_Robe" || a == "Shirt_Jacket" || a == "Shirt_Jacket02" || a == "Shirt_Jacket03" || a == "Shirt_Jacket04" || a == "Shirt_ComboLongCoat" || a == "Shirt_TatteredRobe";
		}
		return this.equips[EquipItemSlot.Armor].Mesh1 == 1;
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x0006D630 File Offset: 0x0006B830
	private static void HideUntilCombined(GameObject piece)
	{
		if (piece == null)
		{
			return;
		}
		SkinnedMeshRenderer component = piece.GetComponent<SkinnedMeshRenderer>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x0006D660 File Offset: 0x0006B860
	private static void HideUntilCombined(GameObject[] pieces)
	{
		if (pieces == null)
		{
			return;
		}
		for (int i = 0; i < pieces.Length; i++)
		{
			PlayerAssetController.HideUntilCombined(pieces[i]);
		}
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x0006D68C File Offset: 0x0006B88C
	private static void ClearMergedBodyUVs(Mesh combined, int[] pieceVertexCounts, bool[] pieceKeepsUV2)
	{
		List<Vector2> list = new List<Vector2>();
		combined.GetUVs(1, list);
		if (list.Count == combined.vertexCount && pieceVertexCounts.Sum() == combined.vertexCount)
		{
			int num = 0;
			for (int i = 0; i < pieceVertexCounts.Length; i++)
			{
				if (!pieceKeepsUV2[i])
				{
					for (int j = num; j < num + pieceVertexCounts[i]; j++)
					{
						list[j] = Vector2.zero;
					}
				}
				num += pieceVertexCounts[i];
			}
			combined.SetUVs(1, list);
		}
		combined.uv3 = null;
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x0006D709 File Offset: 0x0006B909
	private IEnumerator InstantiateGlovesRoutine()
	{
		string prefix = (base.entityAsset.gender == "F") ? "Female_" : "Male_";
		int gauntletOverride = 0;
		if (this.equips.ContainsKey(EquipItemSlot.Weapon))
		{
			gauntletOverride = (int)this.equips[EquipItemSlot.Weapon].GetMeshType1(base.entityAsset.gender);
		}
		bool flag = this.ComputeIsGloveOverride();
		int num = 0;
		if (!flag && this.equips.ContainsKey(EquipItemSlot.Gloves))
		{
			num = (int)this.equips[EquipItemSlot.Gloves].GetMeshType0(base.entityAsset.gender);
		}
		BundleInfo glovesBundleInfo;
		string glovesAssetName;
		if (this.equips.ContainsKey(EquipItemSlot.Gloves) && !string.IsNullOrEmpty(this.equips[EquipItemSlot.Gloves].AssetName) && !flag)
		{
			glovesBundleInfo = this.equips[EquipItemSlot.Gloves].bundle;
			glovesAssetName = base.entityAsset.gender + "_" + this.equips[EquipItemSlot.Gloves].AssetName;
		}
		else
		{
			glovesBundleInfo = this.defaultPrefabBundle;
			glovesAssetName = prefix + PlayerAssetController.GlovesMeshes[num];
		}
		AssetBundleRequest abr = this.loaders[glovesBundleInfo.FileName].Asset.LoadAssetAsync<GameObject>(glovesAssetName + "_L");
		yield return abr;
		if (abr.asset == null)
		{
			string text = prefix + PlayerAssetController.GlovesMeshes[0];
			Debug.LogWarning(string.Concat(new string[]
			{
				"Gloves '",
				glovesAssetName,
				"_L' isn't in ",
				glovesBundleInfo.FileName,
				"; using '",
				text,
				"' instead."
			}));
			glovesBundleInfo = this.defaultPrefabBundle;
			glovesAssetName = text;
			abr = this.loaders[glovesBundleInfo.FileName].Asset.LoadAssetAsync<GameObject>(glovesAssetName + "_L");
			yield return abr;
		}
		this.glovesL = this.InstantiateAllMeshLinkBones(abr.asset as GameObject);
		abr = this.loaders[glovesBundleInfo.FileName].Asset.LoadAssetAsync<GameObject>(glovesAssetName + "_R");
		yield return abr;
		this.glovesR = this.InstantiateAllMeshLinkBones(abr.asset as GameObject);
		foreach (GameObject gameObject in this.glovesR)
		{
			SkinnedMeshRenderer component = gameObject.GetComponent<SkinnedMeshRenderer>();
			component.material = this.matMain;
			component.shadowCastingMode = ShadowCastingMode.On;
			component.receiveShadows = true;
			component.quality = SkinQuality.Bone4;
			component.rootBone = this.boneCatelog["Neck"];
			gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
			gameObject.transform.SetParent(this.boneCatelog["R_ArmHand_Mount"]);
		}
		foreach (GameObject gameObject2 in this.glovesL)
		{
			SkinnedMeshRenderer component2 = gameObject2.GetComponent<SkinnedMeshRenderer>();
			component2.material = this.matMain;
			component2.shadowCastingMode = ShadowCastingMode.On;
			component2.receiveShadows = true;
			component2.quality = SkinQuality.Bone4;
			component2.rootBone = this.boneCatelog["Neck"];
			gameObject2.SetLayerRecursively(Layers.OTHER_PLAYERS);
			gameObject2.transform.SetParent(this.boneCatelog["L_ArmHand_Mount"]);
		}
		if (gauntletOverride == 0)
		{
			GameObject[] array = this.glovesR;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(true);
			}
			array = this.glovesL;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(true);
			}
			this.gloveHide = PlayerAssetController.GloveHideState.None;
		}
		else if (gauntletOverride == 1)
		{
			GameObject[] array = this.glovesR;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
			}
			array = this.glovesL;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(true);
			}
			this.gloveHide = PlayerAssetController.GloveHideState.Right;
		}
		else
		{
			GameObject[] array = this.glovesR;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
			}
			array = this.glovesL;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(false);
			}
			this.gloveHide = PlayerAssetController.GloveHideState.Both;
		}
		yield break;
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x0006D718 File Offset: 0x0006B918
	public static string DefaultMeshPrefab(EquipItemSlot slot, int field, int index, bool female)
	{
		string[] array = null;
		string str = "";
		if ((slot == EquipItemSlot.Armor || slot == EquipItemSlot.Class) && field == 0)
		{
			array = PlayerAssetController.ShirtMeshes;
		}
		else if ((slot == EquipItemSlot.Armor || slot == EquipItemSlot.Class) && field == 1)
		{
			array = PlayerAssetController.LegsMeshes;
		}
		else if (slot == EquipItemSlot.Boots && field == 0)
		{
			array = PlayerAssetController.BootsMeshes;
		}
		else if (slot == EquipItemSlot.Gloves && field == 0)
		{
			array = PlayerAssetController.GlovesMeshes;
			str = "_L";
		}
		if (array == null || index < 0 || index >= array.Length)
		{
			return null;
		}
		return (female ? "Female_" : "Male_") + array[index] + str;
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x0006D7A0 File Offset: 0x0006B9A0
	public bool? HasCharacterPrefab(string name)
	{
		AssetBundleLoader assetBundleLoader;
		if (this.defaultPrefabBundle == null || !this.loaders.TryGetValue(this.defaultPrefabBundle.FileName, out assetBundleLoader) || assetBundleLoader.Asset == null)
		{
			return null;
		}
		if (PlayerAssetController.characterNamesFor != assetBundleLoader.Asset)
		{
			PlayerAssetController.characterNames = new HashSet<string>(from n in assetBundleLoader.Asset.GetAllAssetNames()
			select Path.GetFileNameWithoutExtension(n).ToLowerInvariant());
			PlayerAssetController.characterNamesFor = assetBundleLoader.Asset;
		}
		return new bool?(PlayerAssetController.characterNames.Contains(name.ToLowerInvariant()));
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x0006D852 File Offset: 0x0006BA52
	private IEnumerator LoadDefaultMesh(string prefix, string[] list, int index, string what)
	{
		AssetBundle ab = this.loaders[this.defaultPrefabBundle.FileName].Asset;
		string name = (index >= 0 && index < list.Length) ? (prefix + list[index]) : null;
		GameObject x = null;
		if (name != null)
		{
			AssetBundleRequest abr = ab.LoadAssetAsync<GameObject>(name);
			yield return abr;
			x = (abr.asset as GameObject);
			abr = null;
		}
		if (x == null)
		{
			string text = prefix + list[0];
			Debug.LogWarning(string.Format("{0} mesh {1} ('{2}') isn't in the characters bundle; using '{3}' instead.", new object[]
			{
				what,
				index,
				name,
				text
			}));
			AssetBundleRequest abr = ab.LoadAssetAsync<GameObject>(text);
			yield return abr;
			x = (abr.asset as GameObject);
			abr = null;
		}
		this.loadedDefaultMesh = x;
		yield break;
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x0006D87E File Offset: 0x0006BA7E
	private IEnumerator InstantiateMergedBodyRoutine(bool refreshMaterial = true)
	{
		string prefix = (base.entityAsset.gender == "F") ? "Female_" : "Male_";
		string legMeshString = PlayerAssetController.LegsMeshes[(int)this.equips[EquipItemSlot.Armor].GetMeshType1(base.entityAsset.gender)];
		string text = PlayerAssetController.ShirtMeshes[(int)this.equips[EquipItemSlot.Armor].GetMeshType0(base.entityAsset.gender)];
		bool isRobeEquipped = false;
		bool isHeadOverride = false;
		List<GameObject> mergeGroupPieces = new List<GameObject>();
		GameObject gameObject = null;
		AssetBundleRequest abr;
		if (!string.IsNullOrEmpty(this.equips[EquipItemSlot.Armor].AssetName))
		{
			EquipItem armorItem = this.equips[EquipItemSlot.Armor];
			string armorAssetName = base.entityAsset.gender + "_" + armorItem.AssetName;
			AssetBundleLoader assetBundleLoader;
			if (armorItem.bundle != null && this.loaders.TryGetValue(armorItem.bundle.FileName, out assetBundleLoader) && assetBundleLoader.Asset != null)
			{
				abr = assetBundleLoader.Asset.LoadAssetAsync<GameObject>(armorAssetName);
				yield return abr;
				gameObject = (abr.asset as GameObject);
			}
			if (gameObject == null)
			{
				string format = "Item {0} (Armor): '{1}' not found in {2}; using the default body meshes.";
				object arg = armorItem.ID;
				object arg2 = armorAssetName;
				BundleInfo bundle = armorItem.bundle;
				Debug.LogWarning(string.Format(format, arg, arg2, (bundle != null) ? bundle.FileName : null));
			}
			armorItem = null;
			armorAssetName = null;
		}
		if (gameObject == null)
		{
			isRobeEquipped = (legMeshString == "Legs_Robe" || legMeshString == "Legs_Pants" || legMeshString == "Legs_TatteredRobe");
			yield return base.StartCoroutine(this.LoadDefaultMesh(prefix, PlayerAssetController.ShirtMeshes, (int)this.equips[EquipItemSlot.Armor].GetMeshType0(base.entityAsset.gender), "Shirt"));
			GameObject gameObject2 = this.loadedDefaultMesh;
			GameObject[] array = this.InstantiateWithChildrenAndLinkBones(gameObject2, this.currentAsset.transform);
			PlayerAssetController.HideUntilCombined(array);
			mergeGroupPieces.AddRange(array);
			if (refreshMaterial)
			{
				this.matMain = new Material(gameObject2.GetComponentsInChildren<SkinnedMeshRenderer>()[0].sharedMaterial);
			}
			yield return base.StartCoroutine(this.LoadDefaultMesh(prefix, PlayerAssetController.LegsMeshes, (int)this.equips[EquipItemSlot.Armor].GetMeshType1(base.entityAsset.gender), "Legs"));
			GameObject[] array2 = this.InstantiateWithChildrenAndLinkBones(this.loadedDefaultMesh, this.currentAsset.transform);
			PlayerAssetController.HideUntilCombined(array2);
			mergeGroupPieces.AddRange(array2);
		}
		else
		{
			GameObject gameObject3 = gameObject;
			if (gameObject3.GetComponent<EquipHelper>())
			{
				EquipHelper component = gameObject3.GetComponent<EquipHelper>();
				for (int i = 0; i < component.equipTags.Count; i++)
				{
					if (component.equipTags[i].equipTag.ToLower() == "head" && component.equipTags[i].gameObjects.Count > 0 && ((this.equips.ContainsKey(EquipItemSlot.Helm) && this.equips[EquipItemSlot.Helm].GetMeshType0(base.entityAsset.gender) != 2) || !this.equips.ContainsKey(EquipItemSlot.Helm)))
					{
						for (int j = 0; j < component.equipTags[i].gameObjects.Count; j++)
						{
							GameObject[] array3 = this.InstantiateWithChildrenAndLinkBones(component.equipTags[i].gameObjects[j], this.currentAsset.transform);
							PlayerAssetController.HideUntilCombined(array3);
							mergeGroupPieces.AddRange(array3);
							isHeadOverride = true;
						}
					}
				}
			}
			GameObject[] array4 = this.InstantiateWithChildrenAndLinkBones(gameObject3, this.currentAsset.transform);
			PlayerAssetController.HideUntilCombined(array4);
			mergeGroupPieces.AddRange(array4);
			if (refreshMaterial)
			{
				this.matMain = new Material(gameObject3.GetComponentsInChildren<SkinnedMeshRenderer>()[0].sharedMaterial);
			}
			if (this.equips[EquipItemSlot.Armor].Mesh0 == 1)
			{
				isRobeEquipped = true;
			}
		}
		if ((!this.equips.ContainsKey(EquipItemSlot.Helm) || this.equips[EquipItemSlot.Helm].GetMeshType0(base.entityAsset.gender) != 2) && !isHeadOverride)
		{
			abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(prefix + "Head_Human");
			yield return abr;
			GameObject gameObject4 = this.InstantiateMeshLinkBones(abr.asset as GameObject);
			PlayerAssetController.HideUntilCombined(gameObject4);
			mergeGroupPieces.Add(gameObject4);
		}
		int bootmesh = 0;
		if (this.equips.ContainsKey(EquipItemSlot.Boots))
		{
			if (isRobeEquipped)
			{
				bootmesh = 2;
			}
			else
			{
				bootmesh = (int)this.equips[EquipItemSlot.Boots].GetMeshType0(base.entityAsset.gender);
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
			assetName = prefix + PlayerAssetController.BootsMeshes[bootmesh];
		}
		abr = this.loaders[bundleInfo.FileName].Asset.LoadAssetAsync<GameObject>(assetName);
		yield return abr;
		GameObject gameObject5 = abr.asset as GameObject;
		if (gameObject5 == null && bundleInfo != this.defaultPrefabBundle)
		{
			Debug.LogWarning(string.Format("Item {0} (Boots): '{1}' not found in {2}; using the default boots.", this.equips[EquipItemSlot.Boots].ID, assetName, bundleInfo.FileName));
			abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(prefix + PlayerAssetController.BootsMeshes[(bootmesh >= 0 && bootmesh < PlayerAssetController.BootsMeshes.Length) ? bootmesh : 0]);
			yield return abr;
			gameObject5 = (abr.asset as GameObject);
		}
		GameObject[] array5 = this.InstantiateAllMeshLinkBones(gameObject5);
		PlayerAssetController.HideUntilCombined(array5);
		mergeGroupPieces.AddRange(array5);
		if (this.equips.ContainsKey(EquipItemSlot.Belt))
		{
			abr = base.LoadAssetFromBundle(this.equips[EquipItemSlot.Belt]);
			yield return abr;
			GameObject[] array6 = this.InstantiateAllMeshLinkBones(abr.asset as GameObject);
			PlayerAssetController.HideUntilCombined(array6);
			mergeGroupPieces.AddRange(array6);
		}
		EquipItem helmForGating;
		this.equips.TryGetValue(EquipItemSlot.Helm, out helmForGating);
		if (this.IsHairOrBraidVisible(helmForGating) && base.entityAsset.Braid > 0)
		{
			abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(prefix + StylesUtil.BraidStyles[base.entityAsset.Braid].BraidName);
			yield return abr;
			GameObject source = abr.asset as GameObject;
			GameObject gameObject6 = this.InstantiateMeshLinkBones(source);
			PlayerAssetController.HideUntilCombined(gameObject6);
			mergeGroupPieces.Add(gameObject6);
		}
		if (this.IsBeardStacheMeshVisible(helmForGating))
		{
			if (base.entityAsset.Beard > 0 && StylesUtil.BeardStyles[base.entityAsset.Beard].Type == 0)
			{
				abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(prefix + StylesUtil.BeardStyles[base.entityAsset.Beard].BeardName);
				yield return abr;
				GameObject source2 = abr.asset as GameObject;
				GameObject gameObject7 = this.InstantiateMeshLinkBones(source2);
				PlayerAssetController.HideUntilCombined(gameObject7);
				mergeGroupPieces.Add(gameObject7);
			}
			if (base.entityAsset.Stache > 0 && StylesUtil.StacheStyles[base.entityAsset.Stache].Type == 0)
			{
				abr = this.loaders[this.defaultPrefabBundle.FileName].Asset.LoadAssetAsync<GameObject>(prefix + StylesUtil.StacheStyles[base.entityAsset.Stache].StacheName);
				yield return abr;
				GameObject source3 = abr.asset as GameObject;
				GameObject gameObject8 = this.InstantiateMeshLinkBones(source3);
				PlayerAssetController.HideUntilCombined(gameObject8);
				mergeGroupPieces.Add(gameObject8);
			}
		}
		List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
		List<GameObject> list2 = new List<GameObject>();
		foreach (GameObject gameObject9 in mergeGroupPieces)
		{
			if (!(gameObject9 == null))
			{
				SkinnedMeshRenderer component2 = gameObject9.GetComponent<SkinnedMeshRenderer>();
				if (component2 != null && component2.sharedMesh != null && component2.sharedMesh.isReadable)
				{
					list.Add(component2);
				}
				else
				{
					if (component2 != null)
					{
						component2.enabled = true;
					}
					list2.Add(gameObject9);
				}
			}
		}
		SkinnedMeshRenderer[] array7 = (from r in list
		where r.gameObject.activeSelf
		select r).ToArray<SkinnedMeshRenderer>();
		int[] pieceVertexCounts = (from r in array7
		select r.sharedMesh.vertexCount).ToArray<int>();
		bool[] pieceKeepsUV = (from r in array7
		select r.name.ToLower().Contains("head")).ToArray<bool>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array7)
		{
			if (skinnedMeshRenderer.sharedMesh.subMeshCount > 1)
			{
				Debug.LogWarning(string.Format("Merged body piece '{0}' has {1} submeshes; the body combine expects one.", skinnedMeshRenderer.name, skinnedMeshRenderer.sharedMesh.subMeshCount));
			}
		}
		Transform transform = this.boneCatelog["Pelvis"];
		SkinnedMeshRenderer skinnedMeshRenderer2 = MeshUtil.CombineMesh(this.currentAsset, array7, transform, true);
		PlayerAssetController.ClearMergedBodyUVs(skinnedMeshRenderer2.sharedMesh, pieceVertexCounts, pieceKeepsUV);
		skinnedMeshRenderer2.gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
		skinnedMeshRenderer2.probeAnchor = transform;
		skinnedMeshRenderer2.material = this.matMain;
		if (refreshMaterial)
		{
			this.RefreshBodyMaterialColors();
		}
		this.SetFaceOffset(this.isBlinking ? this.face_DefaultOffset : this.face_DeadOffset);
		this.mergedBodyRenderer = skinnedMeshRenderer2;
		this.mergeGroupDecorativePieces = list2;
		yield break;
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x0006D894 File Offset: 0x0006BA94
	public void RebuildMergedBody(EquipItemSlot slot, EquipItem newItem)
	{
		base.StartCoroutine(this.RebuildMergedBodyAsset(slot, newItem));
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x0006D8A5 File Offset: 0x0006BAA5
	private IEnumerator RebuildMergedBodyAsset(EquipItemSlot slot, EquipItem newItem)
	{
		if (Array.IndexOf<EquipItemSlot>(PlayerAssetController.MergeGroupSlots, slot) < 0)
		{
			Debug.LogError(string.Format("RebuildMergedBody does not support slot '{0}'.", slot));
			yield break;
		}
		if (!this.IsAssetLoadComplete || this.boneCatelog == null)
		{
			yield break;
		}
		this.BeginInPlaceRebuild();
		if (newItem != null)
		{
			this.equips[slot] = newItem;
		}
		else
		{
			this.equips.Remove(slot);
		}
		if (newItem != null && newItem.bundle != null && !string.IsNullOrEmpty(newItem.bundle.FileName))
		{
			AssetBundleLoader itemRequest = base.LoadAssetBundle(newItem.bundle);
			yield return base.StartCoroutine(itemRequest);
			if (!string.IsNullOrEmpty(itemRequest.Error))
			{
				base.OnAssetLoadFailed(itemRequest.Error);
				this.EndInPlaceRebuild();
				yield break;
			}
			itemRequest = null;
		}
		yield return base.StartCoroutine(this.RecompositeAndRebuildMergedBody(true));
		this.EndInPlaceRebuild();
		this.OnAssetUpdated(this.currentAsset);
		this.PlayCheckEmoteForSlot(slot);
		yield break;
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x0006D8C2 File Offset: 0x0006BAC2
	public void LoadGlovesEquip(EquipItem newItem)
	{
		base.RunBuild(this.LoadGlovesEquipAsset(newItem));
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x0006D8D2 File Offset: 0x0006BAD2
	private IEnumerator LoadGlovesEquipAsset(EquipItem newItem)
	{
		if (!this.IsAssetLoadComplete || this.boneCatelog == null)
		{
			yield break;
		}
		this.BeginInPlaceRebuild();
		if (newItem != null)
		{
			this.equips[EquipItemSlot.Gloves] = newItem;
		}
		else
		{
			this.equips.Remove(EquipItemSlot.Gloves);
		}
		if (newItem != null && newItem.bundle != null && !string.IsNullOrEmpty(newItem.bundle.FileName))
		{
			AssetBundleLoader itemRequest = base.LoadAssetBundle(newItem.bundle);
			yield return base.StartCoroutine(itemRequest);
			if (!string.IsNullOrEmpty(itemRequest.Error))
			{
				base.OnAssetLoadFailed(itemRequest.Error);
				this.EndInPlaceRebuild();
				yield break;
			}
			itemRequest = null;
		}
		PlayerCustomizeAssetController playerCustomizeAssetController = this as PlayerCustomizeAssetController;
		if (playerCustomizeAssetController != null)
		{
			yield return base.StartCoroutine(this.CompositeRoutine(playerCustomizeAssetController.BlitCompositor));
		}
		else
		{
			yield return base.StartCoroutine(this.CompositeRoutine(null));
		}
		GameObject[] oldGlovesL = this.glovesL;
		GameObject[] oldGlovesR = this.glovesR;
		yield return base.StartCoroutine(this.InstantiateGlovesRoutine());
		GameObject[] array = oldGlovesL;
		for (int i = 0; i < array.Length; i++)
		{
			Util.SafeDestroy(array[i]);
		}
		array = oldGlovesR;
		for (int i = 0; i < array.Length; i++)
		{
			Util.SafeDestroy(array[i]);
		}
		this.EndInPlaceRebuild();
		this.OnAssetUpdated(this.currentAsset);
		this.PlayCheckEmoteForSlot(EquipItemSlot.Gloves);
		yield break;
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x0006D8E8 File Offset: 0x0006BAE8
	private IEnumerator RecompositeAndRebuildMergedBody(bool refreshMaterial = true)
	{
		yield return base.StartCoroutine(this.RecompositeBodyTexture());
		yield return base.StartCoroutine(this.RebuildMergedBodyCore(refreshMaterial));
		yield break;
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x0006D8FE File Offset: 0x0006BAFE
	private IEnumerator RecompositeBodyTexture()
	{
		PlayerCustomizeAssetController playerCustomizeAssetController = this as PlayerCustomizeAssetController;
		if (playerCustomizeAssetController != null)
		{
			yield return base.StartCoroutine(this.CompositeRoutine(playerCustomizeAssetController.BlitCompositor));
		}
		else
		{
			yield return base.StartCoroutine(this.CompositeRoutine(null));
		}
		yield break;
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x0006D90D File Offset: 0x0006BB0D
	private IEnumerator RebuildMergedBodyCore(bool refreshMaterial = true)
	{
		ValueTuple<bool, bool> oldGloveVisibility = this.GetGloveVisibility();
		SkinnedMeshRenderer previousMergedBodyRenderer = this.mergedBodyRenderer;
		List<GameObject> previousDecorativePieces = this.mergeGroupDecorativePieces;
		Material oldMatMain = refreshMaterial ? this.matMain : null;
		yield return base.StartCoroutine(this.InstantiateMergedBodyRoutine(refreshMaterial));
		if (previousMergedBodyRenderer != null)
		{
			Mesh sharedMesh = previousMergedBodyRenderer.sharedMesh;
			Util.SafeDestroy(previousMergedBodyRenderer.gameObject);
			if (sharedMesh != null)
			{
				UnityEngine.Object.Destroy(sharedMesh);
			}
		}
		foreach (GameObject gameObject in previousDecorativePieces)
		{
			if (gameObject != null)
			{
				Util.SafeDestroy(gameObject);
			}
		}
		if (refreshMaterial)
		{
			GameObject[] oldGlovesL = this.glovesL;
			GameObject[] oldGlovesR = this.glovesR;
			yield return base.StartCoroutine(this.InstantiateGlovesRoutine());
			GameObject[] array = oldGlovesL;
			for (int i = 0; i < array.Length; i++)
			{
				Util.SafeDestroy(array[i]);
			}
			array = oldGlovesR;
			for (int i = 0; i < array.Length; i++)
			{
				Util.SafeDestroy(array[i]);
			}
			if (oldMatMain != null && oldMatMain != this.matMain)
			{
				UnityEngine.Object.Destroy(oldMatMain);
			}
			oldGlovesL = null;
			oldGlovesR = null;
		}
		this.PlayCheckHandsEmoteIfChanged(oldGloveVisibility, this.GetGloveVisibility());
		yield break;
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x0006D923 File Offset: 0x0006BB23
	public void LoadAttachOnlyEquip(EquipItemSlot slot, EquipItem newItem)
	{
		base.RunBuild(this.LoadAttachOnlyEquipAsset(slot, newItem));
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x0006D934 File Offset: 0x0006BB34
	public bool TryPreviewAttachedEquipColors(EquipItemSlot slot, EquipItem newItem)
	{
		if (newItem == null || Array.IndexOf<EquipItemSlot>(PlayerAssetController.AttachOnlyEquipSlots, slot) < 0)
		{
			return false;
		}
		if (!this.IsAssetLoadComplete || this.boneCatelog == null)
		{
			return false;
		}
		EquipItem equipItem;
		if (!this.equips.TryGetValue(slot, out equipItem) || equipItem == null || equipItem.ID != newItem.ID || equipItem.ColorType != newItem.ColorType || equipItem.IsRaw != newItem.IsRaw || equipItem.RegionType != newItem.RegionType || equipItem.Mesh0 != newItem.Mesh0 || equipItem.Mesh1 != newItem.Mesh1 || equipItem.MeshF0 != newItem.MeshF0 || equipItem.MeshF1 != newItem.MeshF1 || equipItem.AssetName != newItem.AssetName || !PlayerAssetController.BundlesEqual(equipItem.bundle, newItem.bundle))
		{
			return false;
		}
		GameObject[] array;
		if (!this.attachedEquipObjects.TryGetValue(slot, out array))
		{
			return false;
		}
		this.equips[slot] = newItem;
		if (slot == EquipItemSlot.Helm)
		{
			this.RefreshHelmColorsIfEquipped();
			return true;
		}
		foreach (GameObject gameObject in array)
		{
			if (gameObject != null)
			{
				AssetController.SetItemColors(gameObject, newItem.ColorR, newItem.ColorG, newItem.ColorB, null, newItem.IsRaw, "", "");
				AssetController.SetItemBlendModes(gameObject, newItem);
			}
		}
		return true;
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x0006DA98 File Offset: 0x0006BC98
	private IEnumerator LoadAttachOnlyEquipAsset(EquipItemSlot slot, EquipItem newItem)
	{
		if (Array.IndexOf<EquipItemSlot>(PlayerAssetController.AttachOnlyEquipSlots, slot) < 0)
		{
			Debug.LogError(string.Format("LoadAttachOnlyEquip does not support slot '{0}' — it is part of the combined body mesh, not an attach-only piece.", slot));
			yield break;
		}
		if (!this.IsAssetLoadComplete || this.boneCatelog == null)
		{
			yield break;
		}
		this.BeginInPlaceRebuild();
		EquipItem oldItemForGating;
		this.equips.TryGetValue(slot, out oldItemForGating);
		if (newItem != null)
		{
			this.equips[slot] = newItem;
		}
		else
		{
			this.equips.Remove(slot);
		}
		if (newItem != null && newItem.bundle != null && !string.IsNullOrEmpty(newItem.bundle.FileName))
		{
			AssetBundleLoader itemRequest = base.LoadAssetBundle(newItem.bundle);
			yield return base.StartCoroutine(itemRequest);
			if (!string.IsNullOrEmpty(itemRequest.Error))
			{
				base.OnAssetLoadFailed(itemRequest.Error);
				this.EndInPlaceRebuild();
				yield break;
			}
			itemRequest = null;
		}
		GameObject[] array;
		if (this.attachedEquipObjects.TryGetValue(slot, out array))
		{
			GameObject[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Util.SafeDestroy(array2[i]);
			}
			this.attachedEquipObjects.Remove(slot);
		}
		Transform probeAnchor = this.boneCatelog["Pelvis"];
		switch (slot)
		{
		case EquipItemSlot.Shoulders:
			yield return this.InstantiateShouldersRoutine(probeAnchor);
			break;
		case EquipItemSlot.Back:
			yield return this.InstantiateBackRoutine(probeAnchor);
			break;
		case EquipItemSlot.Helm:
		{
			bool oldHairOrBraidVisible = this.IsHairOrBraidVisible(oldItemForGating);
			bool oldBeardStacheMeshVisible = this.IsBeardStacheMeshVisible(oldItemForGating);
			bool oldDefaultHeadVisible = this.IsDefaultHeadVisible(oldItemForGating);
			yield return this.InstantiateHelmRoutine(this.boneCatelog["Helmet_Mount"], probeAnchor);
			EquipItem helm;
			this.equips.TryGetValue(EquipItemSlot.Helm, out helm);
			bool flag = this.IsHairOrBraidVisible(helm);
			bool newBeardStacheMeshVisible = this.IsBeardStacheMeshVisible(helm);
			bool newDefaultHeadVisible = this.IsDefaultHeadVisible(helm);
			if (oldHairOrBraidVisible != flag)
			{
				if (this.hairGO != null)
				{
					Util.SafeDestroy(this.hairGO);
					this.hairGO = null;
				}
				yield return this.InstantiateHairRoutine(this.boneCatelog["Helmet_Mount"], probeAnchor);
			}
			if (oldBeardStacheMeshVisible != newBeardStacheMeshVisible || oldDefaultHeadVisible != newDefaultHeadVisible)
			{
				yield return base.StartCoroutine(this.RebuildMergedBodyCore(false));
			}
			break;
		}
		default:
			if (slot == EquipItemSlot.BackAccessory)
			{
				yield return this.InstantiateBackAccessoryRoutine(probeAnchor);
			}
			break;
		}
		this.EndInPlaceRebuild();
		this.OnAssetUpdated(this.currentAsset);
		this.PlayCheckEmoteForSlot(slot);
		yield break;
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x0006DAB5 File Offset: 0x0006BCB5
	private static bool IsIncrementallyHandledEquipSlot(EquipItemSlot slot)
	{
		return Array.IndexOf<EquipItemSlot>(PlayerAssetController.AttachOnlyEquipSlots, slot) >= 0 || Array.IndexOf<EquipItemSlot>(PlayerAssetController.MergeGroupSlots, slot) >= 0 || slot == EquipItemSlot.Gloves || slot == EquipItemSlot.Weapon;
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x0006DADE File Offset: 0x0006BCDE
	private IEnumerator ApplyIncrementalEquipChanges([TupleElementNames(new string[]
	{
		"slot",
		"item"
	})] List<ValueTuple<EquipItemSlot, EquipItem>> changes)
	{
		this.BeginCheckEmoteBatch();
		foreach (ValueTuple<EquipItemSlot, EquipItem> valueTuple in changes)
		{
			EquipItemSlot item = valueTuple.Item1;
			EquipItem item2 = valueTuple.Item2;
			if (Array.IndexOf<EquipItemSlot>(PlayerAssetController.AttachOnlyEquipSlots, item) >= 0)
			{
				yield return base.StartCoroutine(this.LoadAttachOnlyEquipAsset(item, item2));
			}
			else if (Array.IndexOf<EquipItemSlot>(PlayerAssetController.MergeGroupSlots, item) >= 0)
			{
				yield return base.StartCoroutine(this.RebuildMergedBodyAsset(item, item2));
			}
			else if (item == EquipItemSlot.Gloves)
			{
				yield return base.StartCoroutine(this.LoadGlovesEquipAsset(item2));
			}
			else if (item == EquipItemSlot.Weapon)
			{
				yield return base.StartCoroutine(this.ApplyWeaponEquipChange(item2));
			}
		}
		List<ValueTuple<EquipItemSlot, EquipItem>>.Enumerator enumerator = default(List<ValueTuple<EquipItemSlot, EquipItem>>.Enumerator);
		this.EndCheckEmoteBatch();
		yield break;
		yield break;
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x0006DAF4 File Offset: 0x0006BCF4
	private IEnumerator ApplyWeaponEquipChange(EquipItem newItem)
	{
		if (newItem != null)
		{
			this.equips[EquipItemSlot.Weapon] = newItem;
		}
		else
		{
			this.equips.Remove(EquipItemSlot.Weapon);
		}
		if (base.entityAsset.WeaponRequired != EquipItemSlot.Weapon)
		{
			base.entityAsset.Current = EquipItemSlot.Weapon;
		}
		if (newItem != null && newItem.bundle != null && !string.IsNullOrEmpty(newItem.bundle.FileName))
		{
			AssetBundleLoader itemRequest = base.LoadAssetBundle(newItem.bundle);
			yield return base.StartCoroutine(itemRequest);
			if (!string.IsNullOrEmpty(itemRequest.Error))
			{
				base.OnAssetLoadFailed(itemRequest.Error);
				this.IsAssetLoadComplete = true;
				yield break;
			}
			itemRequest = null;
		}
		yield return base.StartCoroutine(this.InstantiateWeapon());
		yield break;
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x0006DB0C File Offset: 0x0006BD0C
	public bool TryIncrementalUpdate(EntityAsset newAsset)
	{
		if (base.IsBuilding || !this.IsAssetLoadComplete || this.boneCatelog == null || base.entityAsset == null)
		{
			return false;
		}
		if (newAsset == base.entityAsset)
		{
			return false;
		}
		if (newAsset.gender != base.entityAsset.gender)
		{
			return false;
		}
		bool flag = newAsset.ScaleFactor != base.entityAsset.ScaleFactor;
		bool flag2 = newAsset.Hair != base.entityAsset.Hair || newAsset.Braid != base.entityAsset.Braid || newAsset.Beard != base.entityAsset.Beard || newAsset.Stache != base.entityAsset.Stache || newAsset.Face != base.entityAsset.Face || newAsset.ColorHair != base.entityAsset.ColorHair || newAsset.ColorEye != base.entityAsset.ColorEye || newAsset.ColorLip != base.entityAsset.ColorLip || newAsset.ColorBrow != base.entityAsset.ColorBrow || newAsset.ColorSkinA != base.entityAsset.ColorSkinA || newAsset.ColorSkinB != base.entityAsset.ColorSkinB;
		Dictionary<EquipItemSlot, EquipItem> dictionary = PlayerAssetController.NormalizeEquips(newAsset);
		HashSet<EquipItemSlot> hashSet = new HashSet<EquipItemSlot>(this.equips.Keys);
		hashSet.UnionWith(dictionary.Keys);
		List<ValueTuple<EquipItemSlot, EquipItem>> list = new List<ValueTuple<EquipItemSlot, EquipItem>>();
		foreach (EquipItemSlot equipItemSlot in hashSet)
		{
			EquipItem a;
			this.equips.TryGetValue(equipItemSlot, out a);
			EquipItem equipItem;
			dictionary.TryGetValue(equipItemSlot, out equipItem);
			if (!PlayerAssetController.EquipItemsEqual(a, equipItem))
			{
				list.Add(new ValueTuple<EquipItemSlot, EquipItem>(equipItemSlot, equipItem));
			}
		}
		if (list.Exists(([TupleElementNames(new string[]
		{
			"slot",
			"item"
		})] ValueTuple<EquipItemSlot, EquipItem> c) => c.Item1 == EquipItemSlot.Weapon || ItemSlots.IsWeaponSlot(c.Item1)))
		{
			list.RemoveAll(([TupleElementNames(new string[]
			{
				"slot",
				"item"
			})] ValueTuple<EquipItemSlot, EquipItem> c) => c.Item1 == EquipItemSlot.Weapon || ItemSlots.IsWeaponSlot(c.Item1));
			EquipItem item;
			dictionary.TryGetValue(EquipItemSlot.Weapon, out item);
			list.Add(new ValueTuple<EquipItemSlot, EquipItem>(EquipItemSlot.Weapon, item));
		}
		bool flag3 = list.Count > 0;
		if (flag3 && flag2)
		{
			return false;
		}
		if (flag && this.currentAsset != null)
		{
			this.currentAsset.transform.localScale = Vector3.one * newAsset.ScaleFactor;
		}
		if (!flag3 && !flag2)
		{
			return true;
		}
		if (flag3)
		{
			using (List<ValueTuple<EquipItemSlot, EquipItem>>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (!PlayerAssetController.IsIncrementallyHandledEquipSlot(enumerator2.Current.Item1))
					{
						return false;
					}
				}
			}
			base.RunBuild(this.ApplyIncrementalEquipChanges(list));
			return true;
		}
		EntityAsset entityAsset = base.entityAsset;
		base.Init(newAsset, this.entity);
		return this.TryIncrementalCustomizationUpdate(entityAsset, newAsset);
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x0006DE40 File Offset: 0x0006C040
	private bool IsBeardTextureType(int beardValue)
	{
		return beardValue > 0 && StylesUtil.BeardStyles[beardValue].Type == 1;
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x0006DE5B File Offset: 0x0006C05B
	private bool IsStacheTextureType(int stacheValue)
	{
		return stacheValue > 0 && StylesUtil.StacheStyles[stacheValue].Type == 1;
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x0006DE76 File Offset: 0x0006C076
	private bool TryIncrementalCustomizationUpdate(EntityAsset oldAsset, EntityAsset newAsset)
	{
		base.RunBuild(this.CustomizationUpdateAsync(oldAsset, newAsset));
		return true;
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x0006DE88 File Offset: 0x0006C088
	private IEnumerator CustomizationUpdateAsync(EntityAsset oldAsset, EntityAsset newAsset)
	{
		if (!this.IsAssetLoadComplete || this.boneCatelog == null)
		{
			yield break;
		}
		bool colorsChanged = newAsset.ColorHair != oldAsset.ColorHair || newAsset.ColorEye != oldAsset.ColorEye || newAsset.ColorLip != oldAsset.ColorLip || newAsset.ColorBrow != oldAsset.ColorBrow || newAsset.ColorSkinA != oldAsset.ColorSkinA || newAsset.ColorSkinB != oldAsset.ColorSkinB || newAsset.Face != oldAsset.Face;
		bool hairChanged = newAsset.Hair != oldAsset.Hair;
		bool flag = newAsset.Braid != oldAsset.Braid;
		bool flag2 = newAsset.Beard != oldAsset.Beard;
		bool flag3 = newAsset.Stache != oldAsset.Stache;
		bool flag4 = newAsset.ColorHair != oldAsset.ColorHair;
		bool flag5 = newAsset.ColorSkinA != oldAsset.ColorSkinA || newAsset.ColorSkinB != oldAsset.ColorSkinB;
		bool flag6 = (flag2 || flag4) && (this.IsBeardTextureType(oldAsset.Beard) || this.IsBeardTextureType(newAsset.Beard));
		bool flag7 = (flag3 || flag4) && (this.IsStacheTextureType(oldAsset.Stache) || this.IsStacheTextureType(newAsset.Stache));
		bool meshGroupChanged = flag || flag2 || flag3;
		bool flag8 = newAsset.Braid > 0 || newAsset.Beard > 0 || newAsset.Stache > 0;
		bool hairPiecesNeedRecolor = flag4 && flag8;
		this.BeginInPlaceRebuild();
		bool fullRecomposite = flag6 || flag7 || flag5;
		if (flag4 && !fullRecomposite)
		{
			yield return base.StartCoroutine(this.RecompositeBodyTexture());
		}
		if (fullRecomposite)
		{
			yield return base.StartCoroutine(this.RecompositeAndRebuildMergedBody(true));
		}
		else if (meshGroupChanged || hairPiecesNeedRecolor)
		{
			yield return base.StartCoroutine(this.RebuildMergedBodyCore(colorsChanged));
		}
		else if (colorsChanged)
		{
			this.RefreshBodyMaterialColors();
		}
		if (hairChanged)
		{
			if (this.hairGO != null)
			{
				Util.SafeDestroy(this.hairGO);
				this.hairGO = null;
			}
			yield return this.InstantiateHairRoutine(this.boneCatelog["Helmet_Mount"], this.boneCatelog["Pelvis"]);
		}
		else if (colorsChanged && this.hairGO != null)
		{
			SkinnedMeshRenderer component = this.hairGO.GetComponent<SkinnedMeshRenderer>();
			if (component != null)
			{
				PlayerAssetController.ApplyHairColor(component, StylesUtil.ParseColor(base.entityAsset.ColorHair));
			}
		}
		if (colorsChanged)
		{
			this.RefreshHelmColorsIfEquipped();
		}
		this.EndInPlaceRebuild();
		this.OnAssetUpdated(this.currentAsset);
		yield break;
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x0006DEA8 File Offset: 0x0006C0A8
	private static Dictionary<EquipItemSlot, EquipItem> NormalizeEquips(EntityAsset asset)
	{
		Dictionary<EquipItemSlot, EquipItem> dictionary = new Dictionary<EquipItemSlot, EquipItem>();
		foreach (EquipItem equipItem in asset.equips.Values)
		{
			dictionary[equipItem.EquipSlot] = equipItem;
		}
		if (!dictionary.ContainsKey(EquipItemSlot.Armor))
		{
			dictionary.Add(EquipItemSlot.Armor, dictionary[EquipItemSlot.Class]);
		}
		dictionary.Remove(EquipItemSlot.Class);
		if (asset.WeaponRequired != EquipItemSlot.Weapon && asset.equips.ContainsKey(asset.WeaponRequired))
		{
			dictionary[EquipItemSlot.Weapon] = asset.equips[asset.WeaponRequired];
			dictionary.Remove(asset.WeaponRequired);
		}
		return dictionary;
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x0006DF70 File Offset: 0x0006C170
	internal static bool EquipItemsEqual(EquipItem a, EquipItem b)
	{
		if (a == null || b == null)
		{
			return a == b;
		}
		return a.ID == b.ID && a.GenderBased == b.GenderBased && a.RegionType == b.RegionType && a.Mesh0 == b.Mesh0 && a.Mesh1 == b.Mesh1 && a.MeshF0 == b.MeshF0 && a.MeshF1 == b.MeshF1 && a.ColorType == b.ColorType && a.AssetName == b.AssetName && a.FileCM == b.FileCM && a.FileD == b.FileD && a.FileC == b.FileC && a.ColorR == b.ColorR && a.ColorG == b.ColorG && a.ColorB == b.ColorB && a.BlendModeR == b.BlendModeR && a.BlendModeG == b.BlendModeG && a.BlendModeB == b.BlendModeB && a.IsRaw == b.IsRaw && PlayerAssetController.BundlesEqual(a.bundle, b.bundle);
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x0006E0EC File Offset: 0x0006C2EC
	private static bool BundlesEqual(BundleInfo a, BundleInfo b)
	{
		if (a == null || b == null)
		{
			return a == b;
		}
		return a.FileName == b.FileName;
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x0006E10C File Offset: 0x0006C30C
	protected void SetCurrentAsset(string newAssetName, string newAssetBundleName, GameObject newAsset)
	{
		Debug.Log(string.Concat(new string[]
		{
			"setCurrentAsset( ",
			newAssetName,
			", ",
			newAssetBundleName,
			" ) for '",
			base.name,
			"'"
		}));
		if (newAssetName == this.defaultPrefabName && this.defaultPrefab == null)
		{
			this.defaultPrefab = newAsset;
		}
		this.currentAsset = UnityEngine.Object.Instantiate<GameObject>(newAsset);
		this.currentAsset.name = "charGO";
		this.currentAsset.transform.SetParent(base.transform, false);
		this.assetTransform = this.currentAsset.transform;
		this.boneCatelog = new TransformCatelog(this.assetTransform);
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x0006E1D4 File Offset: 0x0006C3D4
	protected static void SetHelmColors(GameObject go, string r, string g, string b, Color32 haircolor, Color32 skincolorA, Color32 skincolorB, Color32 eyecolor, Color32 lipcolor, Color32 browcolor, Transform probeAnchor)
	{
		PlayerAssetController.SetHelmColors(go, r, g, b, haircolor, skincolorA, skincolorB, eyecolor, lipcolor, browcolor, probeAnchor, false);
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x0006E1FC File Offset: 0x0006C3FC
	protected static void SetHelmColors(GameObject go, string r, string g, string b, Color32 haircolor, Color32 skincolorA, Color32 skincolorB, Color32 eyecolor, Color32 lipcolor, Color32 browcolor, Transform probeAnchor, bool isRaw)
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
				materialPropertyBlock.SetColor("_HairColor", haircolor);
				materialPropertyBlock.SetColor("_R1Color", skincolorB);
				materialPropertyBlock.SetColor("_R2Color", skincolorA);
				materialPropertyBlock.SetColor("_EyeColor", eyecolor);
				materialPropertyBlock.SetColor("_LipColor", lipcolor);
				materialPropertyBlock.SetColor("_BrowColor", browcolor);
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

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x060012DA RID: 4826 RVA: 0x0006E34B File Offset: 0x0006C54B
	// (set) Token: 0x060012DB RID: 4827 RVA: 0x0006E354 File Offset: 0x0006C554
	public bool IsBlinking
	{
		get
		{
			return this.isBlinking;
		}
		set
		{
			if (this.isBlinking != value)
			{
				this.isBlinking = value;
				this.SetFaceOffset(this.isBlinking ? this.face_DefaultOffset : this.face_DeadOffset);
				if (this.isBlinking)
				{
					this.StartBlink();
					return;
				}
				this.StopBlink();
			}
		}
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x0006E3A2 File Offset: 0x0006C5A2
	public void DisableFaceAnimationCurveInfluence()
	{
		Entity entity = this.entity;
		if (entity == null)
		{
			return;
		}
		entity.entitycontroller.ToggleFaceAnimationCurveInfluenceLayer(false);
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x0006E3BA File Offset: 0x0006C5BA
	public void EnableFaceAnimationCurveInfluence()
	{
		Entity entity = this.entity;
		if (entity == null)
		{
			return;
		}
		entity.entitycontroller.ToggleFaceAnimationCurveInfluenceLayer(true);
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x0006E3D2 File Offset: 0x0006C5D2
	public Vector4 GetFaceOffset()
	{
		if (this.matMain != null && this.matMain.HasProperty("_FaceOffset"))
		{
			return this.matMain.GetVector("_FaceOffset");
		}
		return this.face_DefaultOffset;
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x0006E40B File Offset: 0x0006C60B
	public void SetFaceOffset(Vector4 face)
	{
		if (this.matMain != null && this.matMain.HasProperty("_FaceOffset"))
		{
			this.matMain.SetVector("_FaceOffset", face);
		}
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x0006E43E File Offset: 0x0006C63E
	public void StartBlink()
	{
		if (this.isBlinking)
		{
			base.StartCoroutine("Blink");
		}
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x0006E454 File Offset: 0x0006C654
	public void StopBlink()
	{
		base.StopCoroutine("Blink");
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x0006E461 File Offset: 0x0006C661
	private IEnumerator Blink()
	{
		yield return new WaitForSeconds(UnityEngine.Random.Range(1.5f, 6f));
		Vector4 initialFaceVector = this.GetFaceOffset();
		this.SetFaceOffset(new Vector4(this.face_BlinkOffset.x, this.face_BlinkOffset.y, initialFaceVector.z, initialFaceVector.w));
		yield return new WaitForSeconds(0.05f);
		this.SetFaceOffset(initialFaceVector);
		base.StartCoroutine("Blink");
		yield break;
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x0006E470 File Offset: 0x0006C670
	protected override void Destroy()
	{
		UnityEngine.Object.Destroy(this.main_d);
		UnityEngine.Object.Destroy(this.matMain);
		this.DestroyEmoteFx();
		base.Destroy();
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x0006E494 File Offset: 0x0006C694
	protected override void OnAssetUpdated(GameObject go)
	{
		if (this.equipBestInProgress)
		{
			this.equipBestSawUpdate = true;
			this.equipBestLastUpdateTime = Time.unscaledTime;
		}
		base.OnAssetUpdated(go);
		Action bobberDelayed = this.BobberDelayed;
		if (bobberDelayed == null)
		{
			return;
		}
		bobberDelayed();
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x0006E4C8 File Offset: 0x0006C6C8
	public bool CanSheathe()
	{
		EquipItem equipItem;
		if (this.equips.TryGetValue(base.entityAsset.WeaponRequired, out equipItem))
		{
			if (equipItem.DisableSheathing)
			{
				return false;
			}
			if (equipItem.GetMeshType0(base.entityAsset.gender) == 1 || equipItem.IsTool)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x0006E518 File Offset: 0x0006C718
	public void RelinkBones(Dictionary<Transform, Transform> riderToRig, Renderer[] renderers)
	{
		PlayerAssetController.<>c__DisplayClass172_0 CS$<>8__locals1;
		CS$<>8__locals1.riderToRig = riderToRig;
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer == null))
			{
				renderer.probeAnchor = PlayerAssetController.<RelinkBones>g__Relinked|172_0(renderer.probeAnchor, ref CS$<>8__locals1);
				SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
				if (skinnedMeshRenderer != null)
				{
					Transform[] bones = skinnedMeshRenderer.bones;
					bool flag = false;
					for (int j = 0; j < bones.Length; j++)
					{
						Transform transform = PlayerAssetController.<RelinkBones>g__Relinked|172_0(bones[j], ref CS$<>8__locals1);
						if (transform != bones[j])
						{
							bones[j] = transform;
							flag = true;
						}
					}
					if (flag)
					{
						skinnedMeshRenderer.bones = bones;
					}
					skinnedMeshRenderer.rootBone = PlayerAssetController.<RelinkBones>g__Relinked|172_0(skinnedMeshRenderer.rootBone, ref CS$<>8__locals1);
				}
			}
		}
		EntityAssetData entityAssetData = (this.currentAsset != null) ? this.currentAsset.GetComponent<EntityAssetData>() : null;
		if (entityAssetData != null)
		{
			entityAssetData.HeadSpot = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.HeadSpot, ref CS$<>8__locals1);
			entityAssetData.HitSpot = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.HitSpot, ref CS$<>8__locals1);
			entityAssetData.CastSpot = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.CastSpot, ref CS$<>8__locals1);
			entityAssetData.CameraSpot = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.CameraSpot, ref CS$<>8__locals1);
			entityAssetData.RightWeaponMount = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.RightWeaponMount, ref CS$<>8__locals1);
			entityAssetData.LeftWeaponMount = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.LeftWeaponMount, ref CS$<>8__locals1);
			entityAssetData.RightShoulderMount = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.RightShoulderMount, ref CS$<>8__locals1);
			entityAssetData.LeftShoulderMount = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.LeftShoulderMount, ref CS$<>8__locals1);
			entityAssetData.HelmetMount = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.HelmetMount, ref CS$<>8__locals1);
			entityAssetData.ProbeAnchor = PlayerAssetController.<RelinkBones>g__Relinked|172_0(entityAssetData.ProbeAnchor, ref CS$<>8__locals1);
		}
		if (this.boneCatelog != null)
		{
			foreach (string key in this.boneCatelog.Keys.ToList<string>())
			{
				this.boneCatelog[key] = PlayerAssetController.<RelinkBones>g__Relinked|172_0(this.boneCatelog[key], ref CS$<>8__locals1);
			}
		}
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x0006E73C File Offset: 0x0006C93C
	public Sheathing.Type GetMountingType()
	{
		Sheathing.Type result;
		try
		{
			if (base.ActiveSlot != base.entityAsset.Current)
			{
				result = Sheathing.Type.None;
			}
			else
			{
				EquipItem equipItem;
				if (this.equips.TryGetValue(base.entityAsset.WeaponRequired, out equipItem))
				{
					if (equipItem.DisableSheathing)
					{
						return Sheathing.Type.None;
					}
					if (equipItem.GetMeshType0(base.entityAsset.gender) == 1 || equipItem.IsTool)
					{
						return Sheathing.Type.None;
					}
				}
				if (base.entityAsset.WeaponRequired == EquipItemSlot.Bow)
				{
					result = Sheathing.Type.None;
				}
				else if (base.entityAsset.WeaponRequired == EquipItemSlot.Pistol)
				{
					result = Sheathing.Type.Guns;
				}
				else if (base.entityAsset.WeaponRequired == EquipItemSlot.Weapon)
				{
					if (this.WeaponGameobjects.Count > 1)
					{
						result = Sheathing.Type.DualWield;
					}
					else
					{
						result = Sheathing.Type.OneHanded;
					}
				}
				else
				{
					result = Sheathing.Type.None;
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			result = Sheathing.Type.None;
		}
		return result;
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x0006E814 File Offset: 0x0006CA14
	public void SetWeaponsMounted(bool toSheathed)
	{
		Sheathing.Type mountingType = this.GetMountingType();
		if (this.weaponGO == null || mountingType == Sheathing.Type.None)
		{
			return;
		}
		try
		{
			switch (mountingType)
			{
			case Sheathing.Type.OneHanded:
				if (toSheathed)
				{
					this.weaponGO.transform.SetParent(this.boneCatelog["R_MeleeMount"], false);
				}
				else
				{
					this.weaponGO.transform.SetParent(this.boneCatelog["R_ArmHand_Mount"], false);
				}
				break;
			case Sheathing.Type.DualWield:
				if (this.WeaponGameobjects.Count<GameObject>() == 2)
				{
					if (toSheathed)
					{
						this.WeaponGameobjects[0].transform.SetParent(this.boneCatelog["R_MeleeMount"], false);
						this.WeaponGameobjects[1].transform.SetParent(this.boneCatelog["L_MeleeMount"], false);
					}
					else
					{
						this.WeaponGameobjects[0].transform.SetParent(this.boneCatelog["R_ArmHand_Mount"], false);
						this.WeaponGameobjects[1].transform.SetParent(this.boneCatelog["L_ArmHand_Mount"], false);
					}
				}
				break;
			case Sheathing.Type.Bow:
				if (toSheathed)
				{
					this.weaponGO.transform.SetParent(this.boneCatelog["L_MeleeMount"], false);
				}
				else
				{
					this.weaponGO.transform.SetParent(this.boneCatelog["L_ArmHand_Mount"], false);
				}
				break;
			case Sheathing.Type.Guns:
				if (this.WeaponGameobjects.Count<GameObject>() == 2)
				{
					if (toSheathed)
					{
						this.WeaponGameobjects[0].transform.SetParent(this.boneCatelog["R_HandgunMount"], false);
						this.WeaponGameobjects[1].transform.SetParent(this.boneCatelog["L_HandgunMount"], false);
					}
					else
					{
						this.WeaponGameobjects[0].transform.SetParent(this.boneCatelog["R_ArmHand_Mount"], false);
						this.WeaponGameobjects[1].transform.SetParent(this.boneCatelog["L_ArmHand_Mount"], false);
					}
				}
				break;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x0006EA88 File Offset: 0x0006CC88
	public Transform GetEmoteFxParent(int propTypeID)
	{
		Transform result;
		try
		{
			EmotePropType propType = Emotes.GetPropType(propTypeID);
			if (propType.Type == "Base")
			{
				result = this.entity.wrapperTransform;
			}
			else
			{
				result = this.boneCatelog[propType.Type];
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			result = this.entity.wrapperTransform;
		}
		return result;
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x0006EB78 File Offset: 0x0006CD78
	// Note: this type is marked as 'beforefieldinit'.
	static PlayerAssetController()
	{
		EquipItemSlot[] array = new EquipItemSlot[4];
		RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.DA30EACD03F11736889CAFB54EF4849EB8E230BD23AE0FEAFE4F46F302240999).FieldHandle);
		PlayerAssetController.MergeGroupSlots = array;
		EquipItemSlot[] array2 = new EquipItemSlot[4];
		RuntimeHelpers.InitializeArray(array2, fieldof(<PrivateImplementationDetails>.A97BE5053A1E711784B5F34078EFD02E6B48166729C234460361C749F02F289D).FieldHandle);
		PlayerAssetController.AttachOnlyEquipSlots = array2;
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x0006EF84 File Offset: 0x0006D184
	[CompilerGenerated]
	internal static Transform <RelinkBones>g__Relinked|172_0(Transform t, ref PlayerAssetController.<>c__DisplayClass172_0 A_1)
	{
		Transform result;
		if (!(t != null) || !A_1.riderToRig.TryGetValue(t, out result))
		{
			return t;
		}
		return result;
	}

	// Token: 0x04000DAB RID: 3499
	protected static string[] ShirtMeshes = new string[]
	{
		"Shirt_Skin",
		"Shirt_Collar",
		"Shirt_Robe",
		"Shirt_Armor",
		"Shirt_ShortSleeves",
		"Shirt_Jacket",
		"Shirt_Jacket02",
		"Shirt_CollarBMed",
		"Shirt_CollarBShort",
		"Shirt_CollarDUp",
		"Shirt_CollarDDown",
		"Shirt_CuffedA",
		"Shirt_SleevedA",
		"Shirt_ShoulderPads",
		"Shirt_CollarC",
		"Shirt_CollarC2",
		"Shirt_Armor02",
		"Shirt_JacketVest",
		"Shirt_GiNoSleeves",
		"Shirt_GiBaggySleeves",
		"Shirt_GiOpenSleeves",
		"Shirt_ComboLongCoat",
		"Shirt_Jacket03",
		"Shirt_TatteredRobe",
		"Shirt_SkinBaggySleeves",
		"Shirt_Jacket04",
		"Shirt_PlaceHolder01",
		"Shirt_PlaceHolder02",
		"Shirt_PlaceHolder03",
		"Shirt_PlaceHolder04",
		"Shirt_PlaceHolder05"
	};

	// Token: 0x04000DAC RID: 3500
	protected static string[] LegsMeshes = new string[]
	{
		"Legs_Skin",
		"Legs_Robe",
		"Legs_Baggy",
		"Legs_WaistCoat",
		"Legs_MidSkirt",
		"Legs_LoinCloth",
		"Legs_Pants",
		"Legs_Harem",
		"Legs_WaistCoatSplit",
		"Legs_WaistCoatMid",
		"Legs_WaistCoatShort",
		"Legs_ShortSkirt",
		"Legs_LoinClothLong",
		"Legs_FancyMidRobe",
		"Legs_TrenchCoat",
		"Legs_ShortGi",
		"Legs_ShortGiSplit",
		"Legs_ComboLongCoat",
		"Legs_ComboLongCoatSplit",
		"Legs_MidGiSplit",
		"Legs_MidGi",
		"Legs_TatteredRobe",
		"Legs_PlaceHolder01",
		"Legs_PlaceHolder02",
		"Legs_PlaceHolder03",
		"Legs_PlaceHolder04",
		"Legs_PlaceHolder05"
	};

	// Token: 0x04000DAD RID: 3501
	protected static string[] BootsMeshes = new string[]
	{
		"Boots_Bare",
		"Boots_Robe",
		"Boots_Skin",
		"Boots_Long",
		"Boots_Armor",
		"Boots_Cuff",
		"Boots_Heels",
		"Boots_Armor02",
		"Boots_PegL",
		"Boots_PegR",
		"Boots_PegDouble",
		"Boots_SkinnyCuff",
		"Boots_Short",
		"Boots_CuffShort",
		"Boots_Shoes",
		"Boots_ArmorBig01",
		"Boots_Spikey01",
		"Boots_LooseCloth",
		"Boots_NinjaFlops",
		"Boots_Barbarian01",
		"Boots_DemonHunter",
		"Boots_PlaceHolder01",
		"Boots_PlaceHolder02",
		"Boots_PlaceHolder03",
		"Boots_PlaceHolder04",
		"Boots_PlaceHolder05"
	};

	// Token: 0x04000DAE RID: 3502
	protected static string[] GlovesMeshes = new string[]
	{
		"Gloves_Skin",
		"Gloves_Long",
		"Gloves_Short",
		"Gloves_CuffLong",
		"Gloves_Cuff_Short",
		"Gloves_Armor",
		"Gloves_Armor02",
		"Gloves_Bracer",
		"Gloves_ArmorBig01",
		"Gloves_Spikey01",
		"Gloves_Plated",
		"Gloves_Armor03",
		"Gloves_LooseCloth",
		"Gloves_BarbarianSpiked",
		"Gloves_DemonHunter",
		"Gloves_Armor04",
		"Gloves_PlaceHolder01",
		"Gloves_PlaceHolder02",
		"Gloves_PlaceHolder03",
		"Gloves_PlaceHolder04",
		"Gloves_PlaceHolder05"
	};

	// Token: 0x04000DAF RID: 3503
	public static string HUMAN_FEMALE_ASSETNAME = "p_female";

	// Token: 0x04000DB0 RID: 3504
	public static string HUMAN_MALE_ASSETNAME = "p_male";

	// Token: 0x04000DB1 RID: 3505
	protected Texture main_d;

	// Token: 0x04000DB2 RID: 3506
	[SerializeField]
	protected Material matMain;

	// Token: 0x04000DB3 RID: 3507
	protected TransformCatelog boneCatelog;

	// Token: 0x04000DB7 RID: 3511
	private Transform bobberLocation;

	// Token: 0x04000DB8 RID: 3512
	private bool stopBobberLoad;

	// Token: 0x04000DBA RID: 3514
	private GameObject[] glovesR;

	// Token: 0x04000DBB RID: 3515
	private GameObject[] glovesL;

	// Token: 0x04000DBC RID: 3516
	private PlayerAssetController.GloveHideState gloveHide;

	// Token: 0x04000DBD RID: 3517
	public Item MountPreviewItem;

	// Token: 0x04000DBE RID: 3518
	protected readonly Dictionary<EquipItemSlot, GameObject[]> attachedEquipObjects = new Dictionary<EquipItemSlot, GameObject[]>();

	// Token: 0x04000DBF RID: 3519
	private SkinnedMeshRenderer mergedBodyRenderer;

	// Token: 0x04000DC0 RID: 3520
	private List<GameObject> mergeGroupDecorativePieces = new List<GameObject>();

	// Token: 0x04000DC1 RID: 3521
	private GameObject hairGO;

	// Token: 0x04000DC2 RID: 3522
	private Texture oldMainTex;

	// Token: 0x04000DC3 RID: 3523
	public bool SuppressCheckEmotes;

	// Token: 0x04000DC4 RID: 3524
	private const float CheckEmoteThrottleWindow = 1f;

	// Token: 0x04000DC5 RID: 3525
	private string pendingCheckEmote;

	// Token: 0x04000DC6 RID: 3526
	private bool checkEmoteBatchActive;

	// Token: 0x04000DC7 RID: 3527
	private string lastSentCheckEmote;

	// Token: 0x04000DC8 RID: 3528
	private float lastSentCheckEmoteTime = float.NegativeInfinity;

	// Token: 0x04000DC9 RID: 3529
	private const float EquipBestSettleTime = 0.75f;

	// Token: 0x04000DCA RID: 3530
	private const float EquipBestNoChangeTimeout = 5f;

	// Token: 0x04000DCB RID: 3531
	private const float EquipBestMaxDuration = 20f;

	// Token: 0x04000DCC RID: 3532
	private bool equipBestInProgress;

	// Token: 0x04000DCD RID: 3533
	private bool equipBestSawUpdate;

	// Token: 0x04000DCE RID: 3534
	private float equipBestStartTime;

	// Token: 0x04000DCF RID: 3535
	private float equipBestLastUpdateTime;

	// Token: 0x04000DD0 RID: 3536
	private static AssetBundle characterNamesFor;

	// Token: 0x04000DD1 RID: 3537
	private static HashSet<string> characterNames;

	// Token: 0x04000DD2 RID: 3538
	private GameObject loadedDefaultMesh;

	// Token: 0x04000DD3 RID: 3539
	private static readonly EquipItemSlot[] MergeGroupSlots;

	// Token: 0x04000DD4 RID: 3540
	public static readonly EquipItemSlot[] AttachOnlyEquipSlots;

	// Token: 0x04000DD5 RID: 3541
	protected bool isBlinking = true;

	// Token: 0x04000DD6 RID: 3542
	protected Vector4 face_BlinkOffset = new Vector4(1f, 2f, 0f, 0f);

	// Token: 0x04000DD7 RID: 3543
	protected Vector4 face_DeadOffset = new Vector4(1f, 3f, 0f, 1f);

	// Token: 0x04000DD8 RID: 3544
	protected Vector4 face_DefaultOffset = Vector4.zero;

	// Token: 0x020009E7 RID: 2535
	protected enum GloveHideState
	{
		// Token: 0x04003EEA RID: 16106
		None,
		// Token: 0x04003EEB RID: 16107
		Right,
		// Token: 0x04003EEC RID: 16108
		Both
	}
}
