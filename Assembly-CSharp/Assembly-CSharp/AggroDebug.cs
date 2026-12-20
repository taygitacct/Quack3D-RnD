using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020002CF RID: 719
public static class AggroDebug
{
	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06001587 RID: 5511 RVA: 0x000827A1 File Offset: 0x000809A1
	public static bool HasServerData
	{
		get
		{
			return AggroDebug.serverData.Count > 0 || AggroDebug.lastServerDataTime > -900f;
		}
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x000827C0 File Offset: 0x000809C0
	public static void OnServerData(List<ComAggroDebugNpc> npcs)
	{
		AggroDebug.serverData.Clear();
		AggroDebug.lastServerDataTime = Time.time;
		if (npcs == null)
		{
			return;
		}
		for (int i = 0; i < npcs.Count; i++)
		{
			if (npcs[i] != null)
			{
				AggroDebug.serverData[npcs[i].EntityID] = npcs[i];
			}
		}
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x0008281C File Offset: 0x00080A1C
	public static void PollIfDue()
	{
		if (Time.time < AggroDebug.nextPollTime)
		{
			return;
		}
		AggroDebug.nextPollTime = Time.time + 0.5f;
		AEC aec = AEC.getInstance();
		if (aec != null)
		{
			aec.sendRequest(new RequestAggroDebug());
		}
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x00082860 File Offset: 0x00080A60
	public static ComAggroDebugNpc GetServerData(int entityID)
	{
		ComAggroDebugNpc result;
		if (!AggroDebug.serverData.TryGetValue(entityID, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x0008287F File Offset: 0x00080A7F
	private static void ClearServerData()
	{
		AggroDebug.serverData.Clear();
		AggroDebug.lastServerDataTime = -999f;
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x0600158C RID: 5516 RVA: 0x00082895 File Offset: 0x00080A95
	public static bool Enabled
	{
		get
		{
			return AggroDebug.instance != null;
		}
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x000828A2 File Offset: 0x00080AA2
	public static bool Toggle()
	{
		AggroDebug.SetEnabled(!AggroDebug.Enabled);
		return AggroDebug.Enabled;
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x000828B8 File Offset: 0x00080AB8
	public static void SetEnabled(bool enable)
	{
		if (enable == AggroDebug.Enabled)
		{
			return;
		}
		if (enable)
		{
			AggroDebug.instance = new GameObject("~AggroDebug")
			{
				hideFlags = HideFlags.HideAndDontSave
			}.AddComponent<AggroDebugRenderer>();
		}
		else if (AggroDebug.instance != null)
		{
			UnityEngine.Object.Destroy(AggroDebug.instance.gameObject);
			AggroDebug.instance = null;
		}
		else
		{
			AggroDebug.instance = null;
		}
		AggroDebug.ClearServerData();
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x0008291E File Offset: 0x00080B1E
	public static void ForceOff()
	{
		AggroDebug.SetEnabled(false);
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06001590 RID: 5520 RVA: 0x00082928 File Offset: 0x00080B28
	public static Material LineMaterial
	{
		get
		{
			if (AggroDebug.lineMaterial == null)
			{
				Shader shader = Shader.Find("Sprites/Default");
				if (shader == null)
				{
					shader = Shader.Find("Unlit/Color");
				}
				if (shader == null)
				{
					shader = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
				}
				AggroDebug.lineMaterial = new Material(shader);
				AggroDebug.lineMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return AggroDebug.lineMaterial;
		}
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x00082994 File Offset: 0x00080B94
	public static ComSpawnMeta FindMeta(NPC npc)
	{
		if (npc == null || Game.Instance == null || Game.Instance.AreaData == null)
		{
			return null;
		}
		List<ComSpawnMeta> spawnMetas = Game.Instance.AreaData.spawnMetas;
		if (spawnMetas == null)
		{
			return null;
		}
		for (int i = 0; i < spawnMetas.Count; i++)
		{
			if (spawnMetas[i] != null && spawnMetas[i].SpawnID == npc.SpawnID)
			{
				return spawnMetas[i];
			}
		}
		return null;
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x00082A0C File Offset: 0x00080C0C
	public static bool TryGetLeashAnchor(ComSpawnMeta meta, out Vector3 anchor)
	{
		anchor = Vector3.zero;
		if (meta == null || meta.Path == null || meta.Path.Count == 0)
		{
			return false;
		}
		ComVector3 value = meta.Path.First<KeyValuePair<int, ComVector3>>().Value;
		if (value == null)
		{
			return false;
		}
		anchor = new Vector3(value.x, value.y, value.z);
		return true;
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x00082A75 File Offset: 0x00080C75
	public static float LeashCutoff(ComSpawnMeta meta)
	{
		if (meta == null)
		{
			return 0f;
		}
		return Mathf.Max(meta.LeashRadius, meta.AggroRadius) + 4f;
	}

	// Token: 0x04001033 RID: 4147
	public const float Draw_Radius = 100f;

	// Token: 0x04001034 RID: 4148
	public const float Projection_Depth = 150f;

	// Token: 0x04001035 RID: 4149
	public const float Assumed_Min_Spell_Distance = 4f;

	// Token: 0x04001036 RID: 4150
	public static readonly Color Aggro_Color = new Color(1f, 0.55f, 0.05f, 0.5f);

	// Token: 0x04001037 RID: 4151
	public static readonly Color Leash_Color = new Color(0.2f, 0.6f, 1f, 0.5f);

	// Token: 0x04001038 RID: 4152
	public static readonly Color Chain_Color = new Color(0.75f, 0.3f, 1f, 0.4f);

	// Token: 0x04001039 RID: 4153
	public static readonly Color Anchor_Color = new Color(0.2f, 0.6f, 1f, 0.85f);

	// Token: 0x0400103A RID: 4154
	public static readonly Color Target_Me_Color = new Color(1f, 0.15f, 0.1f, 1f);

	// Token: 0x0400103B RID: 4155
	public static readonly Color Target_Other_Color = new Color(1f, 0.7f, 0.15f, 1f);

	// Token: 0x0400103C RID: 4156
	public static readonly Color Warn_Color = new Color(1f, 0.35f, 0.25f, 1f);

	// Token: 0x0400103D RID: 4157
	public const float Poll_Interval = 0.5f;

	// Token: 0x0400103E RID: 4158
	private static AggroDebugRenderer instance;

	// Token: 0x0400103F RID: 4159
	private static Material lineMaterial;

	// Token: 0x04001040 RID: 4160
	private static readonly Dictionary<int, ComAggroDebugNpc> serverData = new Dictionary<int, ComAggroDebugNpc>();

	// Token: 0x04001041 RID: 4161
	private static float lastServerDataTime = -999f;

	// Token: 0x04001042 RID: 4162
	private static float nextPollTime;
}
