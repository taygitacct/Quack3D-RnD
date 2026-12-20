using System;
using System.Collections;
using System.Collections.Generic;
using StatCurves;
using UnityEngine;

// Token: 0x02000261 RID: 609
public static class NPCAssetPreloader
{
	// Token: 0x0600103C RID: 4156 RVA: 0x0005EC44 File Offset: 0x0005CE44
	public static void Preload(int areaID, List<EntityAsset> assets)
	{
		if (areaID != NPCAssetPreloader.pinnedAreaID)
		{
			NPCAssetPreloader.Release();
			NPCAssetPreloader.pinnedAreaID = areaID;
		}
		if (assets == null || assets.Count == 0)
		{
			NPCAssetPreloader.Trace("area " + areaID.ToString() + ": no preload assets");
			return;
		}
		foreach (EntityAsset entityAsset in assets)
		{
			if (entityAsset != null)
			{
				NPCAssetPreloader.PreloadMain(entityAsset);
				if (entityAsset.equips != null)
				{
					foreach (EquipItem equipItem in entityAsset.equips.Values)
					{
						NPCAssetPreloader.PinBundle((equipItem != null) ? equipItem.bundle : null);
					}
				}
				if (entityAsset.npcEquips != null)
				{
					foreach (EquipItem equipItem2 in entityAsset.npcEquips)
					{
						NPCAssetPreloader.PinBundle((equipItem2 != null) ? equipItem2.bundle : null);
					}
				}
			}
		}
		NPCAssetPreloader.EnsureRoot();
		NPCAssetPreloader.PrebuildRunner prebuildRunner = NPCAssetPreloader.prototypeRoot.GetComponent<NPCAssetPreloader.PrebuildRunner>();
		if (prebuildRunner == null)
		{
			prebuildRunner = NPCAssetPreloader.prototypeRoot.AddComponent<NPCAssetPreloader.PrebuildRunner>();
		}
		prebuildRunner.StartCoroutine(NPCAssetPreloader.DeferredBuildPrototypes(assets));
		NPCAssetPreloader.Trace(string.Concat(new string[]
		{
			"area ",
			areaID.ToString(),
			": pinned/warmed ",
			assets.Count.ToString(),
			" preload assets"
		}));
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x0005EE00 File Offset: 0x0005D000
	private static IEnumerator DeferredBuildPrototypes(List<EntityAsset> assets)
	{
		int num;
		for (int i = 0; i < 5; i = num + 1)
		{
			yield return null;
			num = i;
		}
		foreach (EntityAsset entityAsset in assets)
		{
			if (entityAsset != null)
			{
				NPCAssetPreloader.BuildPrototypes(entityAsset);
			}
		}
		NPCAssetPreloader.Trace(NPCAssetPreloader.prototypes.Count.ToString() + " prototype copies after prebuild");
		yield break;
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x0005EE10 File Offset: 0x0005D010
	private static void PreloadMain(EntityAsset asset)
	{
		if (asset.bundle == null || string.IsNullOrEmpty(asset.bundle.FileName))
		{
			return;
		}
		string prefabCsv = asset.prefab;
		string fileName = asset.bundle.FileName;
		AssetBundleLoader assetBundleLoader;
		if (NPCAssetPreloader.pins.TryGetValue(fileName, out assetBundleLoader))
		{
			if (assetBundleLoader.Asset != null)
			{
				NPCAssetPreloader.WarmPrefabs(assetBundleLoader.Asset, fileName, prefabCsv);
				return;
			}
			if (!assetBundleLoader.isDone)
			{
				AssetBundleLoader assetBundleLoader2 = assetBundleLoader;
				assetBundleLoader2.OnComplete = (Action<AssetBundle>)Delegate.Combine(assetBundleLoader2.OnComplete, new Action<AssetBundle>(delegate(AssetBundle bundle)
				{
					NPCAssetPreloader.WarmPrefabs(bundle, fileName, prefabCsv);
				}));
				return;
			}
			NPCAssetPreloader.pins.Remove(fileName);
		}
		NPCAssetPreloader.AddPin(asset.bundle, delegate(AssetBundle bundle)
		{
			NPCAssetPreloader.WarmPrefabs(bundle, fileName, prefabCsv);
		});
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x0005EEE8 File Offset: 0x0005D0E8
	private static void WarmPrefabs(AssetBundle bundle, string fileName, string prefabCsv)
	{
		if (bundle == null || string.IsNullOrEmpty(prefabCsv))
		{
			return;
		}
		if (!NPCAssetPreloader.warmed.Add(fileName + "|" + prefabCsv))
		{
			return;
		}
		foreach (string text in prefabCsv.Split(',', StringSplitOptions.None))
		{
			if (!string.IsNullOrEmpty(text))
			{
				bundle.LoadAssetAsync<GameObject>(text);
			}
		}
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x0005EF4C File Offset: 0x0005D14C
	private static void PinBundle(BundleInfo bundle)
	{
		if (bundle == null || string.IsNullOrEmpty(bundle.FileName))
		{
			return;
		}
		AssetBundleLoader assetBundleLoader;
		if (NPCAssetPreloader.pins.TryGetValue(bundle.FileName, out assetBundleLoader))
		{
			if (!assetBundleLoader.isError)
			{
				return;
			}
			NPCAssetPreloader.pins.Remove(bundle.FileName);
		}
		NPCAssetPreloader.AddPin(bundle, null);
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x0005EFA0 File Offset: 0x0005D1A0
	private static void AddPin(BundleInfo bundle, Action<AssetBundle> onComplete)
	{
		string fileName = bundle.FileName;
		AssetBundleLoader created = AssetBundleManager.LoadAssetBundle(bundle, onComplete);
		NPCAssetPreloader.pins[fileName] = created;
		AssetBundleLoader created2 = created;
		created2.OnComplete = (Action<AssetBundle>)Delegate.Combine(created2.OnComplete, new Action<AssetBundle>(delegate(AssetBundle bundle_)
		{
			AssetBundleLoader assetBundleLoader;
			if (bundle_ == null && NPCAssetPreloader.pins.TryGetValue(fileName, out assetBundleLoader) && assetBundleLoader == created)
			{
				NPCAssetPreloader.pins.Remove(fileName);
			}
		}));
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x0005F00C File Offset: 0x0005D20C
	private static void BuildPrototypes(EntityAsset asset)
	{
		if (!(asset.gender == "N"))
		{
			if ((asset.gender == "M" || asset.gender == "F") && asset.NPCID > 0)
			{
				string key = NPCAssetPreloader.HumanoidKey(asset.NPCID, asset.gender);
				if (NPCAssetPreloader.HasLivePrototype(key))
				{
					return;
				}
				NPCAssetPreloader.Prebuild(key, NPCAssetPreloader.CloneForVariant(asset, asset.prefab), true);
			}
			return;
		}
		if (asset.bundle == null || string.IsNullOrEmpty(asset.bundle.FileName) || string.IsNullOrEmpty(asset.prefab))
		{
			return;
		}
		foreach (string text in asset.prefab.Split(',', StringSplitOptions.None))
		{
			if (!string.IsNullOrEmpty(text))
			{
				string key2 = NPCAssetPreloader.PrototypeKey(asset.bundle.FileName, text, asset.NPCID);
				if (!NPCAssetPreloader.HasLivePrototype(key2))
				{
					NPCAssetPreloader.Prebuild(key2, NPCAssetPreloader.CloneForVariant(asset, text), false);
				}
			}
		}
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x0005F10C File Offset: 0x0005D30C
	private static bool HasLivePrototype(string key)
	{
		NPCAssetPreloader.PrototypeNPC prototypeNPC;
		return NPCAssetPreloader.prototypes.TryGetValue(key, out prototypeNPC) && prototypeNPC.host != null;
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x0005F138 File Offset: 0x0005D338
	private static void Prebuild(string key, EntityAsset recipe, bool humanoid)
	{
		NPCAssetPreloader.PrototypeNPC prototypeNPC;
		if (NPCAssetPreloader.prototypes.TryGetValue(key, out prototypeNPC))
		{
			if (prototypeNPC.host != null)
			{
				return;
			}
			NPCAssetPreloader.prototypes.Remove(key);
		}
		NPCAssetPreloader.EnsureRoot();
		NPCAssetPreloader.PrototypeNPC prototypeNPC2 = new NPCAssetPreloader.PrototypeNPC();
		prototypeNPC2.key = key;
		prototypeNPC2.recipe = recipe;
		prototypeNPC2.host = new GameObject("proto_" + key);
		prototypeNPC2.host.transform.SetParent(NPCAssetPreloader.prototypeRoot.transform, false);
		prototypeNPC2.controller = (humanoid ? prototypeNPC2.host.AddComponent<PrebuildPlayerAssetController>() : prototypeNPC2.host.AddComponent<PrebuildNPCAssetController>());
		prototypeNPC2.controller.showorb = false;
		prototypeNPC2.controller.Init(prototypeNPC2.recipe, null);
		prototypeNPC2.controller.Load();
		NPCAssetPreloader.prototypes[key] = prototypeNPC2;
		prototypeNPC2.controller.StartCoroutine(NPCAssetPreloader.FinishPrototype(prototypeNPC2));
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x0005F224 File Offset: 0x0005D424
	private static void EnsureRoot()
	{
		if (NPCAssetPreloader.prototypeRoot != null)
		{
			return;
		}
		NPCAssetPreloader.prototypeRoot = new GameObject("NPCPrototypePool");
		NPCAssetPreloader.prototypeRoot.transform.position = new Vector3(0f, -5000f, 0f);
		UnityEngine.Object.DontDestroyOnLoad(NPCAssetPreloader.prototypeRoot);
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x0005F27B File Offset: 0x0005D47B
	private static IEnumerator FinishPrototype(NPCAssetPreloader.PrototypeNPC proto)
	{
		float deadline = Time.realtimeSinceStartup + 60f;
		while (!proto.controller.IsAssetLoadComplete)
		{
			if (Time.realtimeSinceStartup > deadline)
			{
				Debug.LogWarning("[NPCAssetPreloader] prototype build TIMED OUT for " + proto.key + " — normal loads for this template until the next cell join");
				NPCAssetPreloader.RemovePrototypeIfCurrent(proto);
				UnityEngine.Object.Destroy(proto.host);
				yield break;
			}
			yield return null;
		}
		if (!string.IsNullOrEmpty(proto.controller.Error) || proto.controller.currentAsset == null)
		{
			Debug.LogWarning("[NPCAssetPreloader] prototype build FAILED for " + proto.key + ": " + proto.controller.Error);
			NPCAssetPreloader.RemovePrototypeIfCurrent(proto);
			UnityEngine.Object.Destroy(proto.host);
			yield break;
		}
		yield return null;
		proto.ready = true;
		proto.host.SetActive(false);
		NPCAssetPreloader.Trace("prototype ready: " + proto.key);
		yield break;
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x0005F28C File Offset: 0x0005D48C
	private static void RemovePrototypeIfCurrent(NPCAssetPreloader.PrototypeNPC proto)
	{
		NPCAssetPreloader.PrototypeNPC prototypeNPC;
		if (NPCAssetPreloader.prototypes.TryGetValue(proto.key, out prototypeNPC) && prototypeNPC == proto)
		{
			NPCAssetPreloader.prototypes.Remove(proto.key);
		}
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x0005F2C4 File Offset: 0x0005D4C4
	public static AssetController GetPrototype(EntityAsset spawnAsset)
	{
		if (spawnAsset == null)
		{
			return null;
		}
		string text;
		if (spawnAsset.gender == "N")
		{
			if (spawnAsset.bundle == null || string.IsNullOrEmpty(spawnAsset.bundle.FileName) || string.IsNullOrEmpty(spawnAsset.prefab))
			{
				return null;
			}
			text = NPCAssetPreloader.PrototypeKey(spawnAsset.bundle.FileName, spawnAsset.prefab, spawnAsset.NPCID);
		}
		else
		{
			if (spawnAsset.NPCID <= 0)
			{
				NPCAssetPreloader.Trace("humanoid npc spawn has NPCID 0 (gender " + spawnAsset.gender + ") — ComSync stamp missing? normal load");
				return null;
			}
			text = NPCAssetPreloader.HumanoidKey(spawnAsset.NPCID, spawnAsset.gender);
		}
		NPCAssetPreloader.PrototypeNPC prototypeNPC;
		if (!NPCAssetPreloader.prototypes.TryGetValue(text, out prototypeNPC))
		{
			if (spawnAsset.gender != "N")
			{
				NPCAssetPreloader.Trace("no prototype for " + text + " — pad not flagged, or the server build predates humanoid preload entries");
			}
			return null;
		}
		if (!prototypeNPC.ready)
		{
			NPCAssetPreloader.Trace("prototype for " + text + " still building — normal load");
			return null;
		}
		if (prototypeNPC.host == null || prototypeNPC.controller == null || prototypeNPC.controller.currentAsset == null)
		{
			Debug.LogWarning("[NPCAssetPreloader] prototype for " + text + " was destroyed unexpectedly — normal load until the next cell join rebuilds it");
			NPCAssetPreloader.prototypes.Remove(text);
			return null;
		}
		if (!NPCAssetPreloader.RecipeMatches(spawnAsset, prototypeNPC.recipe))
		{
			Debug.LogWarning("[NPCAssetPreloader] prototype for " + text + " is stale (template changed?) — normal load");
			return null;
		}
		NPCAssetPreloader.Trace("cloning prototype " + text);
		return prototypeNPC.controller;
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x0005F44B File Offset: 0x0005D64B
	public static bool IsPrototypeEligible(Entity entity, EntityAsset asset, bool petLoad, Item mountPreviewItem)
	{
		return entity is NPC && asset != null && asset.CastItem == null && !petLoad && entity.LiveEventID <= 0 && mountPreviewItem == null && !NPCAssetPreloader.ColorPreviewEntities.Contains(entity);
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x0005F47F File Offset: 0x0005D67F
	private static string PrototypeKey(string bundleFile, string prefabName, int npcID)
	{
		return string.Concat(new string[]
		{
			bundleFile,
			"|",
			prefabName,
			"|",
			npcID.ToString()
		});
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x0005F4AE File Offset: 0x0005D6AE
	private static string HumanoidKey(int npcID, string gender)
	{
		return "humanoid|" + npcID.ToString() + "|" + gender;
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x0005F4C8 File Offset: 0x0005D6C8
	private static EntityAsset CloneForVariant(EntityAsset asset, string prefabName)
	{
		return new EntityAsset
		{
			gender = asset.gender,
			prefab = prefabName,
			bundle = asset.bundle,
			NPCID = asset.NPCID,
			ColorR = asset.ColorR,
			ColorG = asset.ColorG,
			ColorB = asset.ColorB,
			ColorSkinA = asset.ColorSkinA,
			ColorSkinB = asset.ColorSkinB,
			ColorHair = asset.ColorHair,
			ColorEye = asset.ColorEye,
			ColorLip = asset.ColorLip,
			ColorBrow = asset.ColorBrow,
			Hair = asset.Hair,
			Stache = asset.Stache,
			Beard = asset.Beard,
			Braid = asset.Braid,
			Face = asset.Face,
			DualWield = asset.DualWield,
			WeaponRequired = asset.WeaponRequired,
			Current = asset.Current,
			equips = asset.equips,
			npcEquips = asset.npcEquips
		};
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x0005F5EC File Offset: 0x0005D7EC
	private static bool RecipeMatches(EntityAsset spawn, EntityAsset recipe)
	{
		return spawn.gender == recipe.gender && spawn.DualWield == recipe.DualWield && spawn.WeaponRequired == recipe.WeaponRequired && NPCAssetPreloader.Same(spawn.ColorR, recipe.ColorR) && NPCAssetPreloader.Same(spawn.ColorG, recipe.ColorG) && NPCAssetPreloader.Same(spawn.ColorB, recipe.ColorB) && NPCAssetPreloader.Same(spawn.ColorSkinA, recipe.ColorSkinA) && NPCAssetPreloader.Same(spawn.ColorSkinB, recipe.ColorSkinB) && NPCAssetPreloader.Same(spawn.ColorHair, recipe.ColorHair) && NPCAssetPreloader.Same(spawn.ColorEye, recipe.ColorEye) && NPCAssetPreloader.Same(spawn.ColorLip, recipe.ColorLip) && NPCAssetPreloader.Same(spawn.ColorBrow, recipe.ColorBrow) && spawn.Hair == recipe.Hair && spawn.Stache == recipe.Stache && spawn.Beard == recipe.Beard && spawn.Braid == recipe.Braid && spawn.Face == recipe.Face && NPCAssetPreloader.EquipsMatch(spawn.equips, recipe.equips) && NPCAssetPreloader.EquipsMatch(spawn.npcEquips, recipe.npcEquips);
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x0005F760 File Offset: 0x0005D960
	private static bool EquipsMatch(Dictionary<EquipItemSlot, EquipItem> a, Dictionary<EquipItemSlot, EquipItem> b)
	{
		if (NPCAssetPreloader.CountOf(a) != NPCAssetPreloader.CountOf(b))
		{
			return false;
		}
		if (a == null || a.Count == 0)
		{
			return true;
		}
		foreach (KeyValuePair<EquipItemSlot, EquipItem> keyValuePair in a)
		{
			EquipItem b2;
			if (!b.TryGetValue(keyValuePair.Key, out b2) || !NPCAssetPreloader.SameEquip(keyValuePair.Value, b2))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x0005F7EC File Offset: 0x0005D9EC
	private static bool EquipsMatch(List<EquipItem> a, List<EquipItem> b)
	{
		if (NPCAssetPreloader.CountOf(a) != NPCAssetPreloader.CountOf(b))
		{
			return false;
		}
		if (a == null || a.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (!NPCAssetPreloader.SameEquip(a[i], b[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x0005F840 File Offset: 0x0005DA40
	private static bool SameEquip(EquipItem a, EquipItem b)
	{
		if (a == null || b == null)
		{
			return a == b;
		}
		return a.ID == b.ID && a.EquipSlot == b.EquipSlot && a.GenderBased == b.GenderBased && a.Mesh0 == b.Mesh0 && a.Mesh1 == b.Mesh1 && a.MeshF0 == b.MeshF0 && a.MeshF1 == b.MeshF1 && a.ColorType == b.ColorType && a.IsRaw == b.IsRaw && a.DisableSheathing == b.DisableSheathing && NPCAssetPreloader.Same(a.AssetName, b.AssetName) && NPCAssetPreloader.Same(a.FileCM, b.FileCM) && NPCAssetPreloader.Same(a.FileD, b.FileD) && NPCAssetPreloader.Same(a.FileC, b.FileC) && NPCAssetPreloader.Same(a.ColorR, b.ColorR) && NPCAssetPreloader.Same(a.ColorG, b.ColorG) && NPCAssetPreloader.Same(a.ColorB, b.ColorB) && a.BlendModeR == b.BlendModeR && a.BlendModeG == b.BlendModeG && a.BlendModeB == b.BlendModeB && NPCAssetPreloader.Same((a.bundle != null) ? a.bundle.FileName : null, (b.bundle != null) ? b.bundle.FileName : null);
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x0005F9F3 File Offset: 0x0005DBF3
	private static bool Same(string a, string b)
	{
		return (string.IsNullOrEmpty(a) && string.IsNullOrEmpty(b)) || a == b;
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x0005FA0E File Offset: 0x0005DC0E
	private static int CountOf(Dictionary<EquipItemSlot, EquipItem> equips)
	{
		if (equips == null)
		{
			return 0;
		}
		return equips.Count;
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x0005FA1B File Offset: 0x0005DC1B
	private static int CountOf(List<EquipItem> npcEquips)
	{
		if (npcEquips == null)
		{
			return 0;
		}
		return npcEquips.Count;
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x0005FA28 File Offset: 0x0005DC28
	private static void Trace(string message)
	{
		if (NPCAssetPreloader.DebugLog)
		{
			Debug.Log("[NPCAssetPreloader] " + message);
		}
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x0005FA44 File Offset: 0x0005DC44
	private static void Release()
	{
		foreach (AssetBundleLoader assetBundleLoader in NPCAssetPreloader.pins.Values)
		{
			assetBundleLoader.Dispose();
		}
		NPCAssetPreloader.pins.Clear();
		NPCAssetPreloader.warmed.Clear();
		if (NPCAssetPreloader.prototypeRoot != null)
		{
			UnityEngine.Object.Destroy(NPCAssetPreloader.prototypeRoot);
		}
		NPCAssetPreloader.prototypeRoot = null;
		NPCAssetPreloader.prototypes.Clear();
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x0005FAD4 File Offset: 0x0005DCD4
	public static void Clear()
	{
		foreach (AssetBundleLoader assetBundleLoader in NPCAssetPreloader.pins.Values)
		{
			assetBundleLoader.Dispose();
		}
		NPCAssetPreloader.pins.Clear();
		NPCAssetPreloader.warmed.Clear();
		NPCAssetPreloader.pinnedAreaID = -1;
		if (NPCAssetPreloader.prototypeRoot != null)
		{
			UnityEngine.Object.Destroy(NPCAssetPreloader.prototypeRoot);
		}
		NPCAssetPreloader.prototypeRoot = null;
		NPCAssetPreloader.prototypes.Clear();
	}

	// Token: 0x04000C04 RID: 3076
	private const int PrebuildDelayFrames = 5;

	// Token: 0x04000C05 RID: 3077
	private const float PrototypeBuildTimeoutSeconds = 60f;

	// Token: 0x04000C06 RID: 3078
	public static bool DebugLog;

	// Token: 0x04000C07 RID: 3079
	private static readonly Dictionary<string, AssetBundleLoader> pins = new Dictionary<string, AssetBundleLoader>();

	// Token: 0x04000C08 RID: 3080
	private static readonly Dictionary<string, NPCAssetPreloader.PrototypeNPC> prototypes = new Dictionary<string, NPCAssetPreloader.PrototypeNPC>();

	// Token: 0x04000C09 RID: 3081
	private static readonly HashSet<string> warmed = new HashSet<string>();

	// Token: 0x04000C0A RID: 3082
	private static GameObject prototypeRoot;

	// Token: 0x04000C0B RID: 3083
	private static int pinnedAreaID = -1;

	// Token: 0x04000C0C RID: 3084
	public static readonly HashSet<Entity> ColorPreviewEntities = new HashSet<Entity>();

	// Token: 0x020009BE RID: 2494
	private class PrototypeNPC
	{
		// Token: 0x04003E37 RID: 15927
		public string key;

		// Token: 0x04003E38 RID: 15928
		public EntityAsset recipe;

		// Token: 0x04003E39 RID: 15929
		public GameObject host;

		// Token: 0x04003E3A RID: 15930
		public AssetController controller;

		// Token: 0x04003E3B RID: 15931
		public bool ready;
	}

	// Token: 0x020009BF RID: 2495
	private class PrebuildRunner : MonoBehaviour
	{
	}
}
