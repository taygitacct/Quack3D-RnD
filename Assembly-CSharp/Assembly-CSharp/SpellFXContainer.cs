using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x02000350 RID: 848
public class SpellFXContainer : MonoBehaviour
{
	// Token: 0x170003D3 RID: 979
	// (get) Token: 0x06001CC7 RID: 7367 RVA: 0x000B2FD4 File Offset: 0x000B11D4
	public bool IsReady
	{
		get
		{
			return this.isReady;
		}
	}

	// Token: 0x06001CC8 RID: 7368 RVA: 0x000B2FDC File Offset: 0x000B11DC
	public void AddSpellParticleOverride(string originalParticleName, string newParticleName)
	{
		this.hasAddedSpellParticleOverrides = true;
		if (this.spellParticleOverrides.ContainsKey(originalParticleName))
		{
			this.spellParticleOverrides[originalParticleName] = newParticleName;
			return;
		}
		this.spellParticleOverrides.Add(originalParticleName, newParticleName);
	}

	// Token: 0x06001CC9 RID: 7369 RVA: 0x000B300E File Offset: 0x000B120E
	public void ClearSpellParticleOverrides()
	{
		this.spellParticleOverrides.Clear();
	}

	// Token: 0x06001CCA RID: 7370 RVA: 0x000B301C File Offset: 0x000B121C
	public string CheckForSpellFxParticleOverrides(string assetName)
	{
		string result;
		if (this.spellParticleOverrides.Keys.Count > 1 && (Main.ClientID == 1 || this.hasAddedSpellParticleOverrides) && this.spellParticleOverrides.TryGetValue(assetName, out result))
		{
			return result;
		}
		return assetName;
	}

	// Token: 0x06001CCB RID: 7371 RVA: 0x000B305F File Offset: 0x000B125F
	private void Awake()
	{
		SpellFXContainer.mInstance = this;
		Game instance = Game.Instance;
		this.mainCamera = ((instance != null) ? instance.cam : null);
		base.StartCoroutine(this.Init());
	}

	// Token: 0x06001CCC RID: 7372 RVA: 0x000B308B File Offset: 0x000B128B
	private IEnumerator Init()
	{
		this.abl = AssetBundleManager.LoadAssetBundle(Session.Account.Characters_Bundle, null);
		yield return this.abl;
		this.LoadStandardImpact();
		this.isReady = true;
		yield break;
	}

	// Token: 0x06001CCD RID: 7373 RVA: 0x000B309C File Offset: 0x000B129C
	public GameObject LoadAsset(string assetName)
	{
		assetName = this.CheckForSpellFxParticleOverrides(assetName);
		GameObject gameObject = null;
		if (SettingsManager.ParticleQuality == 1 && this.abl.Asset.Contains(assetName + "_HD"))
		{
			gameObject = this.abl.Asset.LoadAsset<GameObject>(assetName + "_HD");
		}
		if (gameObject == null)
		{
			gameObject = this.abl.Asset.LoadAsset<GameObject>(assetName);
		}
		return gameObject;
	}

	// Token: 0x06001CCE RID: 7374 RVA: 0x000B3118 File Offset: 0x000B1318
	public List<string> EffectNames()
	{
		if (this.effectNames != null || !this.isReady || this.abl == null || this.abl.Asset == null)
		{
			return this.effectNames;
		}
		this.effectNames = new List<string>();
		UnityEngine.Object[] array = this.abl.Asset.LoadAllAssets(typeof(GameObject));
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = array[i] as GameObject;
			if (gameObject != null && gameObject.GetComponentInChildren<Spellfx>() && !gameObject.GetComponentInChildren<ProjectileFX>() && !gameObject.name.EndsWith("_HD"))
			{
				this.effectNames.Add(gameObject.name);
			}
		}
		this.effectNames.Sort(StringComparer.OrdinalIgnoreCase);
		return this.effectNames;
	}

	// Token: 0x06001CCF RID: 7375 RVA: 0x000B31F0 File Offset: 0x000B13F0
	public void PrintSpellFX()
	{
		if (Entities.Instance.me.AccessLevel != 100)
		{
			return;
		}
		object[] array = this.abl.Asset.LoadAllAssets(typeof(GameObject));
		object[] array2 = array;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		TextEditor textEditor = new TextEditor();
		foreach (GameObject gameObject in array2)
		{
			if (gameObject.GetComponentInChildren<Spellfx>())
			{
				if (gameObject.GetComponentInChildren<ProjectileFX>())
				{
					list2.Add(gameObject.name);
				}
				else
				{
					list.Add(gameObject.name);
				}
			}
		}
		list.Sort();
		list2.Sort();
		textEditor.text = "Impacts and general effects: \n" + string.Join("\n", list.ToArray()) + " \n\n\n Projectiles: \n " + string.Join("\n", list2.ToArray());
		textEditor.SelectAll();
		textEditor.Copy();
	}

	// Token: 0x06001CD0 RID: 7376 RVA: 0x000B32E4 File Offset: 0x000B14E4
	public void LoadStandardImpact()
	{
		GameObject gameObject = this.LoadAsset("AnimeSmack");
		if (gameObject != null)
		{
			this.animeSmack = UnityEngine.Object.Instantiate<GameObject>(gameObject).GetComponent<ParticleSystem>();
			this.animeSmack.gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
			this.animeSmack.transform.parent = base.transform;
		}
	}

	// Token: 0x06001CD1 RID: 7377 RVA: 0x000B3342 File Offset: 0x000B1542
	public void OnDestroy()
	{
		this.abl.Dispose();
		SpellFXContainer.mInstance = null;
	}

	// Token: 0x06001CD2 RID: 7378 RVA: 0x000B3358 File Offset: 0x000B1558
	public void Reset()
	{
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform != this.animeSmack.transform)
			{
				Util.SafeDestroy(transform.gameObject);
			}
		}
	}

	// Token: 0x06001CD3 RID: 7379 RVA: 0x000B33C8 File Offset: 0x000B15C8
	public GameObject CreateCastSpotFX(Entity caster, SpellTemplate spellT, float chargeTime)
	{
		SpellAction firstCastableAction = spellT.GetFirstCastableAction(caster);
		if (!this.isReady || caster == null || caster.CastSpot == null || firstCastableAction == null || firstCastableAction.GetCastSpotFX() == "" || spellT.hideCastSpotFX)
		{
			return null;
		}
		GameObject gameObject = null;
		if (firstCastableAction.useWeaponCastPrefab)
		{
			gameObject = caster.assetController.LoadCastSpotAsset();
		}
		if (gameObject == null)
		{
			gameObject = this.LoadAsset(firstCastableAction.GetCastSpotFX());
		}
		if (gameObject == null)
		{
			return null;
		}
		Spellfx component = gameObject.GetComponent<Spellfx>();
		if (component == null)
		{
			return null;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject, caster.CastSpot);
		gameObject2.SetLayerRecursively(Layers.OTHER_PLAYERS);
		component.LifeTime = chargeTime + 1f + 0.5f;
		return gameObject2;
	}

	// Token: 0x06001CD4 RID: 7380 RVA: 0x000B3488 File Offset: 0x000B1688
	public void CreateProjectiles(Entity caster, List<Entity> targets, KeyframeSpellData spellData, GameObject castSpotFX, float statDeltaPercent)
	{
		if (!this.isReady || caster.wrapper == null)
		{
			caster.HandleProjectileImpact(spellData, statDeltaPercent);
			return;
		}
		GameObject gameObject = this.LoadAsset(spellData.spellAction.projFX);
		if (gameObject == null)
		{
			Debug.LogWarning("Projectile asset could not be loaded: " + spellData.spellAction.projFX);
			caster.HandleProjectileImpact(spellData, statDeltaPercent);
			return;
		}
		if (targets.Count == 0)
		{
			this.CreateProjectileWithoutTarget(caster, spellData, gameObject, castSpotFX);
			return;
		}
		this.CreateProjectileWithTarget(caster, targets, spellData, gameObject, castSpotFX, statDeltaPercent);
	}

	// Token: 0x06001CD5 RID: 7381 RVA: 0x000B3518 File Offset: 0x000B1718
	private void CreateProjectileWithTarget(Entity caster, List<Entity> targets, KeyframeSpellData spellData, GameObject projectilePrefab, GameObject castSpotFX, float statDeltaPercent)
	{
		for (int i = 0; i < targets.Count; i++)
		{
			Entity entity = targets[i];
			if (entity == null)
			{
				caster.HandleProjectileImpact(spellData, statDeltaPercent);
			}
			else if (entity.wrapper == null)
			{
				entity.HandleProjectileImpact(spellData, statDeltaPercent);
			}
			else if (!this.InCameraView(caster.wrapper.transform.position) && !this.InCameraView(entity.wrapper.transform.position))
			{
				entity.HandleProjectileImpact(spellData, statDeltaPercent);
			}
			else
			{
				GameObject gameObject;
				if (castSpotFX != null && i == 0 && spellData.spellAction.ShouldReuseChargeProjectile)
				{
					gameObject = castSpotFX;
					gameObject.transform.position = caster.CastSpot.position;
				}
				else
				{
					Vector3 projectileStartPosition = spellData.spellAction.GetProjectileStartPosition(caster.CastSpot.position, entity.HitSpot.position);
					gameObject = UnityEngine.Object.Instantiate<GameObject>(projectilePrefab, projectileStartPosition, Quaternion.identity);
					gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
				}
				AudioManager.PlaySfx(new AudioClipSettings(spellData.spellAction.projSFX, AudioClipSettings.CombatSfxType(caster.isMe || entity.isMe), 0f, null, gameObject.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
				gameObject.transform.parent = base.transform;
				Spellfx component = gameObject.GetComponent<Spellfx>();
				ProjectileFX componentInChildren = gameObject.GetComponentInChildren<ProjectileFX>();
				if (component == null)
				{
					Debug.LogError(new Exception("Spellfx not found on " + gameObject.name + " prefab"));
					entity.HandleProjectileImpact(spellData, statDeltaPercent);
					return;
				}
				if (componentInChildren == null)
				{
					Debug.LogError(new Exception("ParticleFX not found on " + gameObject.name + " prefab"));
					entity.HandleProjectileImpact(spellData, statDeltaPercent);
					return;
				}
				Transform attachPoint = ((spellData.spellAction.projType == CombatSolver.ProjectileType.Reverse) ? caster : entity).GetAttachPoint(component.spot);
				componentInChildren.InitWithTarget(entity, attachPoint, spellData, component, statDeltaPercent);
			}
		}
	}

	// Token: 0x06001CD6 RID: 7382 RVA: 0x000B3724 File Offset: 0x000B1924
	private void CreateProjectileWithoutTarget(Entity caster, KeyframeSpellData spellData, GameObject projectilePrefab, GameObject castSpotFX)
	{
		if (caster == null || spellData == null)
		{
			return;
		}
		Vector3 vector = caster.wrapper.transform.rotation * Vector3.forward;
		vector.y = 0f;
		float d = spellData.spellAction.range;
		float stayTime = 0f;
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(caster.CastSpot.position, vector), out raycastHit, spellData.spellAction.range, Layers.MASK_GROUNDTRACK))
		{
			d = raycastHit.distance;
			stayTime = spellData.spellAction.projStayTime;
		}
		Vector3 vector2 = (castSpotFX != null) ? castSpotFX.transform.position : caster.CastSpot.position;
		Vector3 vector3 = caster.CastSpot.position + vector * d;
		caster.HandleProjectileImpact(spellData, 0f);
		if (!this.InCameraView(vector2) && !this.InCameraView(vector3))
		{
			return;
		}
		GameObject gameObject;
		if (castSpotFX != null && spellData.spellAction.ShouldReuseChargeProjectile)
		{
			gameObject = castSpotFX;
			gameObject.transform.position = vector2;
		}
		else
		{
			vector2 = spellData.spellAction.GetProjectileStartPosition(vector2, vector3);
			gameObject = UnityEngine.Object.Instantiate<GameObject>(projectilePrefab, vector2, Quaternion.identity);
			gameObject.SetLayerRecursively(Layers.OTHER_PLAYERS);
		}
		AudioManager.PlaySfx(new AudioClipSettings(spellData.spellAction.projSFX, AudioClipSettings.CombatSfxType(caster.isMe), 0f, null, gameObject.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
		gameObject.transform.parent = base.transform;
		Spellfx component = gameObject.GetComponent<Spellfx>();
		ProjectileFX projectileFX = gameObject.GetComponent<ProjectileFX>();
		if (projectileFX == null)
		{
			projectileFX = gameObject.GetComponentInChildren<ProjectileFX>();
		}
		if (component == null)
		{
			Debug.LogError(new Exception("Spellfx not found on " + gameObject.name + " prefab"));
			return;
		}
		if (projectileFX == null)
		{
			Debug.LogError(new Exception("ParticleFX not found on " + gameObject.name + " prefab"));
			return;
		}
		if (spellData.spellAction.projType == CombatSolver.ProjectileType.Reverse)
		{
			Transform attachPoint = caster.GetAttachPoint(component.spot);
			projectileFX.InitWithTarget(caster, attachPoint, spellData, component, 0f);
			return;
		}
		projectileFX.Init(vector3, spellData, component, stayTime);
	}

	// Token: 0x06001CD7 RID: 7383 RVA: 0x000B3978 File Offset: 0x000B1B78
	private bool CanCreateSpellFx(Entity target, bool isCasterMe, SpellTemplate spellT = null)
	{
		if (!this.isReady || target == null || target.wrapper == null)
		{
			return false;
		}
		bool flag = isCasterMe || target.isMe;
		bool flag2 = spellT != null && spellT.isAA;
		bool flag3 = flag2 && Spellfx.Count < this.SpellFxAALimit;
		bool flag4 = !flag2 && Spellfx.Count < this.SpellFxLimit;
		return flag || flag3 || flag4;
	}

	// Token: 0x170003D4 RID: 980
	// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x000B39E4 File Offset: 0x000B1BE4
	private int SpellFxLimit
	{
		get
		{
			int num = SettingsManager.ParticleLimit;
			if (num != 5)
			{
				return (num + 1) * 5;
			}
			return int.MaxValue;
		}
	}

	// Token: 0x170003D5 RID: 981
	// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x000B3A0B File Offset: 0x000B1C0B
	private int SpellFxAALimit
	{
		get
		{
			return Mathf.RoundToInt((float)this.SpellFxLimit * 0.6f);
		}
	}

	// Token: 0x06001CDA RID: 7386 RVA: 0x000B3A20 File Offset: 0x000B1C20
	private bool InCameraView(Vector3 position)
	{
		if (this.mainCamera == null)
		{
			this.mainCamera = Game.Instance.cam;
		}
		float num = (float)(40 + SettingsManager.DrawDistance * 10);
		if ((position - this.mainCamera.transform.position).magnitude > num)
		{
			return false;
		}
		Vector3 vector = this.mainCamera.WorldToViewportPoint(position);
		return vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f;
	}

	// Token: 0x06001CDB RID: 7387 RVA: 0x000B3AD0 File Offset: 0x000B1CD0
	public void HandleImpactFX(Entity target, string impactFx, bool isCasterMe, KeyframeSpellData spellData = null)
	{
		if (this.CanCreateSpellFx(target, isCasterMe, (spellData != null) ? spellData.spellT : null))
		{
			this.CreateEntityFX(target, isCasterMe, impactFx, spellData, (spellData != null) ? spellData.spellT : null, (spellData != null) ? spellData.spellAction : null, true);
			return;
		}
		if (target != null && spellData != null && spellData.spellAction.usesFXImpacts)
		{
			target.HandleSpellImpact(spellData, Entity.ImpactSource.FX, 1, 1f);
		}
	}

	// Token: 0x06001CDC RID: 7388 RVA: 0x000B3B43 File Offset: 0x000B1D43
	private void ShowAnimeSmack(Vector3 position)
	{
		this.animeSmack.transform.position = position;
		this.animeSmack.Stop();
		this.animeSmack.Play();
	}

	// Token: 0x06001CDD RID: 7389 RVA: 0x000B3B6C File Offset: 0x000B1D6C
	public List<GameObject> CreateEntityFX(Entity entity, bool isCasterMe, string entityFX, KeyframeSpellData spellData = null, SpellTemplate spellT = null, SpellAction spellAction = null, bool hasTarget = true)
	{
		if (!this.CanCreateSpellFx(entity, isCasterMe, spellT))
		{
			return null;
		}
		if (!this.InCameraView(entity.wrapper.transform.position))
		{
			return null;
		}
		List<GameObject> list = new List<GameObject>();
		if (string.IsNullOrEmpty(entityFX))
		{
			return null;
		}
		if (entityFX == "AnimeSmack" && hasTarget)
		{
			this.ShowAnimeSmack(entity.GetAttachPoint(Spellfx.AttachSpot.Hit).position);
			return null;
		}
		GameObject gameObject = this.LoadAsset(entityFX);
		if (gameObject == null)
		{
			Debug.LogWarning("Asset could not be loaded: " + entityFX);
			return null;
		}
		Spellfx component = gameObject.GetComponent<Spellfx>();
		if (component == null)
		{
			return null;
		}
		Transform attachPoint = entity.GetAttachPoint(component.spot);
		Vector3 vector = attachPoint.position;
		Quaternion quaternion = component.rotateWithSpot ? attachPoint.rotation : entity.wrapper.transform.rotation;
		if (!hasTarget)
		{
			if (component.spot != Spellfx.AttachSpot.Base)
			{
				return null;
			}
			float d = (float)((spellAction != null && spellAction.range > 4f) ? 5 : 2);
			vector += entity.wrapper.transform.rotation * Vector3.forward * d;
			quaternion *= Quaternion.Euler(0f, 180f, 0f);
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, quaternion);
		gameObject2.SetLayerRecursively(Layers.OTHER_PLAYERS);
		gameObject2.transform.parent = (component.isSticky ? entity.wrapper.transform : base.transform);
		gameObject2.GetComponent<Spellfx>().Init(entity, spellData, spellAction);
		list.Add(gameObject2);
		return list;
	}

	// Token: 0x06001CDE RID: 7390 RVA: 0x000B3D10 File Offset: 0x000B1F10
	public GameObject CreateFXAtPosition(string fx, Vector3 worldPosition, Quaternion worldRotation, SpellAction spellAction)
	{
		if (string.IsNullOrEmpty(fx))
		{
			return null;
		}
		if (!this.InCameraView(worldPosition))
		{
			return null;
		}
		if (Spellfx.Count >= this.SpellFxLimit)
		{
			return null;
		}
		if (fx == "AnimeSmack")
		{
			this.ShowAnimeSmack(worldPosition);
			return null;
		}
		GameObject gameObject = this.LoadAsset(fx);
		if (gameObject == null)
		{
			return null;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject, worldPosition, worldRotation);
		gameObject2.SetLayerRecursively(Layers.OTHER_PLAYERS);
		gameObject2.transform.SetParent(base.transform, true);
		EffectEventTrigger component = gameObject2.GetComponent<EffectEventTrigger>();
		if (component != null)
		{
			float? num;
			if (spellAction == null)
			{
				num = null;
			}
			else
			{
				AuraTemplate aura = spellAction.aura;
				num = ((aura != null) ? new float?(aura.duration) : null);
			}
			float duration = num ?? 1f;
			component.Init(duration);
		}
		return gameObject2;
	}

	// Token: 0x04001603 RID: 5635
	public static SpellFXContainer mInstance;

	// Token: 0x04001604 RID: 5636
	private bool isReady;

	// Token: 0x04001605 RID: 5637
	private AssetBundleLoader abl;

	// Token: 0x04001606 RID: 5638
	private ParticleSystem animeSmack;

	// Token: 0x04001607 RID: 5639
	private Camera mainCamera;

	// Token: 0x04001608 RID: 5640
	private bool hasAddedSpellParticleOverrides;

	// Token: 0x04001609 RID: 5641
	private Dictionary<string, string> spellParticleOverrides = new Dictionary<string, string>();

	// Token: 0x0400160A RID: 5642
	private List<string> effectNames;
}
