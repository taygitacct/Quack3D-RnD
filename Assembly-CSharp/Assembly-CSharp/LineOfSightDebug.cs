using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000314 RID: 788
public static class LineOfSightDebug
{
	// Token: 0x17000364 RID: 868
	// (get) Token: 0x06001A04 RID: 6660 RVA: 0x000A5FBF File Offset: 0x000A41BF
	public static bool Enabled
	{
		get
		{
			return LineOfSightDebug.instance != null;
		}
	}

	// Token: 0x06001A05 RID: 6661 RVA: 0x000A5FCC File Offset: 0x000A41CC
	public static bool Toggle()
	{
		LineOfSightDebug.SetEnabled(!LineOfSightDebug.Enabled);
		return LineOfSightDebug.Enabled;
	}

	// Token: 0x06001A06 RID: 6662 RVA: 0x000A5FE0 File Offset: 0x000A41E0
	public static void SetEnabled(bool enable)
	{
		if (enable == LineOfSightDebug.Enabled)
		{
			return;
		}
		if (enable)
		{
			GameObject gameObject = new GameObject("~LineOfSightDebug");
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			LineOfSightDebug.instance = gameObject.AddComponent<LineOfSightDebugRenderer>();
			return;
		}
		UnityEngine.Object.Destroy(LineOfSightDebug.instance.gameObject);
		LineOfSightDebug.instance = null;
	}

	// Token: 0x17000365 RID: 869
	// (get) Token: 0x06001A07 RID: 6663 RVA: 0x000A6034 File Offset: 0x000A4234
	public static Material LineMaterial
	{
		get
		{
			if (LineOfSightDebug.lineMaterial == null)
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
				LineOfSightDebug.lineMaterial = new Material(shader);
				LineOfSightDebug.lineMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return LineOfSightDebug.lineMaterial;
		}
	}

	// Token: 0x06001A08 RID: 6664 RVA: 0x000A60A0 File Offset: 0x000A42A0
	public static bool BuildProbes(Entity caster, Entity target, List<LineOfSightDebug.Probe> probes)
	{
		probes.Clear();
		if (caster == null || target == null || caster.wrapper == null || target.wrapper == null)
		{
			return false;
		}
		Vector3 from = caster.position + caster.LOSOffset;
		if (target.type == Entity.Type.NPC)
		{
			probes.Add(LineOfSightDebug.MakeProbe("HitSpot", from, LineOfSightDebug.SpotPosition(target, true), LineOfSightDebug.SpotMissing(target, true)));
			probes.Add(LineOfSightDebug.MakeProbe("HeadSpot", from, LineOfSightDebug.SpotPosition(target, false), LineOfSightDebug.SpotMissing(target, false)));
			return !probes[0].blocked || !probes[1].blocked;
		}
		probes.Add(LineOfSightDebug.MakeProbe("Body", from, target.position + target.LOSOffset, false));
		return !probes[0].blocked;
	}

	// Token: 0x06001A09 RID: 6665 RVA: 0x000A6184 File Offset: 0x000A4384
	private static LineOfSightDebug.Probe MakeProbe(string label, Vector3 from, Vector3 to, bool spotMissing)
	{
		RaycastHit raycastHit;
		LineOfSightDebug.Probe probe = new LineOfSightDebug.Probe
		{
			label = label,
			from = from,
			to = to,
			spotMissing = spotMissing,
			blocked = Physics.Linecast(from, to, out raycastHit, Layers.MASK_LOS)
		};
		if (probe.blocked)
		{
			probe.blocker = raycastHit.collider;
			probe.hitPoint = raycastHit.point;
			probe.hitDistance = raycastHit.distance;
		}
		return probe;
	}

	// Token: 0x06001A0A RID: 6666 RVA: 0x000A6204 File Offset: 0x000A4404
	private static Vector3 SpotPosition(Entity entity, bool hitSpot)
	{
		Transform transform = hitSpot ? entity.HitSpot : entity.HeadSpot;
		if (!(transform != null))
		{
			return entity.wrapper.transform.position;
		}
		return transform.position;
	}

	// Token: 0x06001A0B RID: 6667 RVA: 0x000A6243 File Offset: 0x000A4443
	private static bool SpotMissing(Entity entity, bool hitSpot)
	{
		return entity.entitySpots == null || (hitSpot ? entity.entitySpots.HitSpot : entity.entitySpots.HeadSpot) == null;
	}

	// Token: 0x06001A0C RID: 6668 RVA: 0x000A6276 File Offset: 0x000A4476
	public static void LogFailure(Entity caster, Entity target)
	{
		if (!LineOfSightDebug.Enabled)
		{
			return;
		}
		string text = LineOfSightDebug.Explain(caster, target);
		Debug.Log(text);
		Chat.Notify(text, "[FF6666]", Chat.FilterType.Notification);
	}

	// Token: 0x06001A0D RID: 6669 RVA: 0x000A6298 File Offset: 0x000A4498
	public static string Explain(Entity caster, Entity target)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (caster == null || target == null)
		{
			return "LOS: caster or target was null.";
		}
		if (caster.wrapper == null || target.wrapper == null)
		{
			stringBuilder.AppendLine("LOS FAIL - wrapper missing (entity not built yet), check returns false before any raycast.");
			stringBuilder.AppendLine("  caster wrapper: " + ((caster.wrapper == null) ? "NULL" : "ok"));
			stringBuilder.AppendLine("  target wrapper: " + ((target.wrapper == null) ? "NULL" : "ok"));
			return stringBuilder.ToString();
		}
		List<LineOfSightDebug.Probe> list = new List<LineOfSightDebug.Probe>();
		bool flag = LineOfSightDebug.BuildProbes(caster, target, list);
		float magnitude = (target.position - caster.position).magnitude;
		stringBuilder.AppendLine(string.Concat(new string[]
		{
			"=== LOS ",
			flag ? "PASS" : "FAIL",
			" -> ",
			target.name,
			" (id ",
			target.ID.ToString(),
			", ",
			target.type.ToString(),
			") ==="
		}));
		stringBuilder.AppendLine(string.Concat(new string[]
		{
			"  distance ",
			magnitude.ToString("F2"),
			"   combatRadius me ",
			caster.combatRadius.ToString("F2"),
			" / target ",
			target.combatRadius.ToString("F2")
		}));
		stringBuilder.AppendLine(string.Concat(new string[]
		{
			"  origin ",
			LineOfSightDebug.Fmt(caster.position + caster.LOSOffset),
			"  (my feet ",
			LineOfSightDebug.Fmt(caster.position),
			" + eye offset ",
			LineOfSightDebug.Fmt(caster.LOSOffset),
			")"
		}));
		if (target.entitySpots == null)
		{
			stringBuilder.AppendLine("  WARNING: target.entitySpots is NULL (asset not loaded / EntityAssetData missing).");
			stringBuilder.AppendLine("           HitSpot and HeadSpot both fall back to the wrapper root at ground level,");
			stringBuilder.AppendLine("           which the ground itself will usually block.");
		}
		for (int i = 0; i < list.Count; i++)
		{
			LineOfSightDebug.Probe probe = list[i];
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"  [",
				probe.label,
				"] ",
				probe.blocked ? "BLOCKED" : "clear",
				" -> ",
				LineOfSightDebug.Fmt(probe.to)
			}));
			if (probe.spotMissing)
			{
				stringBuilder.AppendLine("      NOTE: this spot transform is missing; fell back to wrapper root (ground level).");
			}
			if (probe.blocked)
			{
				Transform t = (probe.blocker != null) ? probe.blocker.transform : null;
				int layer = (probe.blocker != null) ? probe.blocker.gameObject.layer : -1;
				stringBuilder.AppendLine("      blocker : " + ((probe.blocker == null) ? "<destroyed>" : probe.blocker.name));
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"      layer   : ",
					layer.ToString(),
					" (",
					LineOfSightDebug.LayerName(layer),
					")"
				}));
				stringBuilder.AppendLine("      trigger : " + (probe.blocker != null && probe.blocker.isTrigger).ToString());
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					"      at      : ",
					LineOfSightDebug.Fmt(probe.hitPoint),
					"  ",
					probe.hitDistance.ToString("F2"),
					"u along the ray"
				}));
				stringBuilder.AppendLine("      path    : " + LineOfSightDebug.PathOf(t));
			}
		}
		if (list.Count == 2)
		{
			stringBuilder.AppendLine("  (NPC targets need only ONE of the two probes to be clear.)");
		}
		stringBuilder.AppendLine("  LOS blocking layers: " + LineOfSightDebug.DescribeMask(Layers.MASK_LOS));
		return stringBuilder.ToString();
	}

	// Token: 0x06001A0E RID: 6670 RVA: 0x000A6700 File Offset: 0x000A4900
	public static string LayerName(int layer)
	{
		if (layer < 0 || layer > 31)
		{
			return "?";
		}
		string text = LayerMask.LayerToName(layer);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return "layer" + layer.ToString();
	}

	// Token: 0x06001A0F RID: 6671 RVA: 0x000A6740 File Offset: 0x000A4940
	private static string Fmt(Vector3 v)
	{
		return string.Concat(new string[]
		{
			"(",
			v.x.ToString("F2"),
			", ",
			v.y.ToString("F2"),
			", ",
			v.z.ToString("F2"),
			")"
		});
	}

	// Token: 0x06001A10 RID: 6672 RVA: 0x000A67B4 File Offset: 0x000A49B4
	private static string PathOf(Transform t)
	{
		if (t == null)
		{
			return "<null>";
		}
		StringBuilder stringBuilder = new StringBuilder(t.name);
		Transform parent = t.parent;
		while (parent != null)
		{
			stringBuilder.Insert(0, parent.name + "/");
			parent = parent.parent;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001A11 RID: 6673 RVA: 0x000A6814 File Offset: 0x000A4A14
	private static string DescribeMask(int mask)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 32; i++)
		{
			if ((mask & 1 << i) != 0)
			{
				string value = LayerMask.LayerToName(i);
				if (string.IsNullOrEmpty(value))
				{
					value = "layer" + i.ToString();
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(value);
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x040013A9 RID: 5033
	public const float Draw_Radius = 60f;

	// Token: 0x040013AA RID: 5034
	private static LineOfSightDebugRenderer instance;

	// Token: 0x040013AB RID: 5035
	private static Material lineMaterial;

	// Token: 0x02000ADA RID: 2778
	public struct Probe
	{
		// Token: 0x040043CE RID: 17358
		public string label;

		// Token: 0x040043CF RID: 17359
		public Vector3 from;

		// Token: 0x040043D0 RID: 17360
		public Vector3 to;

		// Token: 0x040043D1 RID: 17361
		public bool blocked;

		// Token: 0x040043D2 RID: 17362
		public bool spotMissing;

		// Token: 0x040043D3 RID: 17363
		public Collider blocker;

		// Token: 0x040043D4 RID: 17364
		public Vector3 hitPoint;

		// Token: 0x040043D5 RID: 17365
		public float hitDistance;
	}
}
