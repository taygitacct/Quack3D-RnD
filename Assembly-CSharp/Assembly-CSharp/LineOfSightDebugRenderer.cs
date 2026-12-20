using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000315 RID: 789
public class LineOfSightDebugRenderer : MonoBehaviour
{
	// Token: 0x06001A12 RID: 6674 RVA: 0x000A6884 File Offset: 0x000A4A84
	private void LateUpdate()
	{
		this.used = 0;
		this.labels.Clear();
		Entities instance = Entities.Instance;
		if (instance == null || instance.me == null || instance.me.wrapper == null)
		{
			this.Hide();
			return;
		}
		Entity me = instance.me;
		foreach (Entity entity in instance.AllEntities)
		{
			if (entity != null && entity != me && !(entity.wrapper == null))
			{
				bool flag = me.Target == entity;
				if (flag || (entity.type == Entity.Type.NPC && entity.serverState != Entity.State.Dead && (entity.position - me.position).sqrMagnitude <= LineOfSightDebugRenderer.Draw_Radius_Sqr))
				{
					LineOfSightDebug.BuildProbes(me, entity, this.probes);
					for (int i = 0; i < this.probes.Count; i++)
					{
						this.DrawProbe(this.probes[i], flag);
					}
				}
			}
		}
		this.Hide();
	}

	// Token: 0x17000366 RID: 870
	// (get) Token: 0x06001A13 RID: 6675 RVA: 0x000A69B4 File Offset: 0x000A4BB4
	private static float Draw_Radius_Sqr
	{
		get
		{
			return 3600f;
		}
	}

	// Token: 0x06001A14 RID: 6676 RVA: 0x000A69BC File Offset: 0x000A4BBC
	private void DrawProbe(LineOfSightDebug.Probe probe, bool isCurrentTarget)
	{
		float width = isCurrentTarget ? 0.08f : 0.04f;
		if (!probe.blocked)
		{
			this.Segment(probe.from, probe.to, Color.green, width);
			return;
		}
		this.Segment(probe.from, probe.hitPoint, Color.green, width);
		this.Segment(probe.hitPoint, probe.to, Color.red, width);
		this.Cross(probe.hitPoint, 0.25f, Color.red, width);
		string str = (probe.blocker == null) ? "<destroyed>" : probe.blocker.name;
		int layer = (probe.blocker == null) ? -1 : probe.blocker.gameObject.layer;
		LineOfSightDebugRenderer.Label item = default(LineOfSightDebugRenderer.Label);
		item.worldPosition = probe.hitPoint;
		item.text = str + "\n[" + LineOfSightDebug.LayerName(layer) + "]";
		this.labels.Add(item);
	}

	// Token: 0x06001A15 RID: 6677 RVA: 0x000A6AC4 File Offset: 0x000A4CC4
	private void Cross(Vector3 center, float size, Color color, float width)
	{
		this.Segment(center + Vector3.left * size, center + Vector3.right * size, color, width);
		this.Segment(center + Vector3.up * size, center + Vector3.down * size, color, width);
		this.Segment(center + Vector3.forward * size, center + Vector3.back * size, color, width);
	}

	// Token: 0x06001A16 RID: 6678 RVA: 0x000A6B52 File Offset: 0x000A4D52
	private void Segment(Vector3 from, Vector3 to, Color color, float width)
	{
		LineRenderer lineRenderer = this.Acquire();
		lineRenderer.startColor = color;
		lineRenderer.endColor = color;
		lineRenderer.startWidth = width;
		lineRenderer.endWidth = width;
		lineRenderer.SetPosition(0, from);
		lineRenderer.SetPosition(1, to);
	}

	// Token: 0x06001A17 RID: 6679 RVA: 0x000A6B88 File Offset: 0x000A4D88
	private LineRenderer Acquire()
	{
		if (this.used < this.pool.Count)
		{
			LineRenderer lineRenderer = this.pool[this.used];
			lineRenderer.enabled = true;
			this.used++;
			return lineRenderer;
		}
		GameObject gameObject = new GameObject("LOSLine");
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		gameObject.transform.SetParent(base.transform, false);
		LineRenderer lineRenderer2 = gameObject.AddComponent<LineRenderer>();
		lineRenderer2.material = LineOfSightDebug.LineMaterial;
		lineRenderer2.useWorldSpace = true;
		lineRenderer2.positionCount = 2;
		lineRenderer2.numCapVertices = 0;
		lineRenderer2.numCornerVertices = 0;
		lineRenderer2.receiveShadows = false;
		lineRenderer2.shadowCastingMode = ShadowCastingMode.Off;
		lineRenderer2.alignment = LineAlignment.View;
		this.pool.Add(lineRenderer2);
		this.used++;
		return lineRenderer2;
	}

	// Token: 0x06001A18 RID: 6680 RVA: 0x000A6C50 File Offset: 0x000A4E50
	private void Hide()
	{
		for (int i = this.used; i < this.pool.Count; i++)
		{
			this.pool[i].enabled = false;
		}
	}

	// Token: 0x06001A19 RID: 6681 RVA: 0x000A6C8C File Offset: 0x000A4E8C
	private void OnGUI()
	{
		if (this.labels.Count == 0)
		{
			return;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			return;
		}
		GUIStyle guistyle = new GUIStyle(GUI.skin.label);
		guistyle.alignment = TextAnchor.UpperCenter;
		guistyle.normal.textColor = Color.red;
		guistyle.fontSize = 11;
		for (int i = 0; i < this.labels.Count; i++)
		{
			Vector3 vector = main.WorldToScreenPoint(this.labels[i].worldPosition);
			if (vector.z > 0f)
			{
				GUI.Label(new Rect(vector.x - 100f, (float)Screen.height - vector.y, 200f, 32f), this.labels[i].text, guistyle);
			}
		}
	}

	// Token: 0x06001A1A RID: 6682 RVA: 0x000A6D60 File Offset: 0x000A4F60
	private void OnDestroy()
	{
		for (int i = 0; i < this.pool.Count; i++)
		{
			if (this.pool[i] != null)
			{
				UnityEngine.Object.Destroy(this.pool[i].gameObject);
			}
		}
		this.pool.Clear();
	}

	// Token: 0x040013AC RID: 5036
	private const float Line_Width = 0.04f;

	// Token: 0x040013AD RID: 5037
	private const float Marker_Size = 0.25f;

	// Token: 0x040013AE RID: 5038
	private readonly List<LineRenderer> pool = new List<LineRenderer>();

	// Token: 0x040013AF RID: 5039
	private readonly List<LineOfSightDebug.Probe> probes = new List<LineOfSightDebug.Probe>();

	// Token: 0x040013B0 RID: 5040
	private readonly List<LineOfSightDebugRenderer.Label> labels = new List<LineOfSightDebugRenderer.Label>();

	// Token: 0x040013B1 RID: 5041
	private int used;

	// Token: 0x02000ADB RID: 2779
	private struct Label
	{
		// Token: 0x040043D6 RID: 17366
		public Vector3 worldPosition;

		// Token: 0x040043D7 RID: 17367
		public string text;
	}
}
