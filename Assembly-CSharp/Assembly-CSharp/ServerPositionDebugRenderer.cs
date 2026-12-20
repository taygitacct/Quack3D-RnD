using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000341 RID: 833
public class ServerPositionDebugRenderer : MonoBehaviour
{
	// Token: 0x06001C60 RID: 7264 RVA: 0x000B0FA8 File Offset: 0x000AF1A8
	private void LateUpdate()
	{
		this.used = 0;
		this.labels.Clear();
		AggroDebug.PollIfDue();
		Entities instance = Entities.Instance;
		if (instance == null || instance.me == null || instance.me.wrapper == null)
		{
			this.Hide();
			return;
		}
		Entity me = instance.me;
		float num = 10000f;
		foreach (Entity entity in instance.AllEntities)
		{
			NPC npc = entity as NPC;
			if (npc != null && !(npc.wrapper == null) && npc.serverState != Entity.State.Dead && (npc.position - me.position).sqrMagnitude <= num)
			{
				ComAggroDebugNpc serverData = AggroDebug.GetServerData(npc.ID);
				if (serverData == null)
				{
					this.AddLabel(npc.position + Vector3.up * 2.4f, npc.name + "\nwaiting for server...", ServerPositionDebug.Link_Color);
				}
				else
				{
					this.DrawNpc(npc, serverData);
				}
			}
		}
		this.Hide();
	}

	// Token: 0x06001C61 RID: 7265 RVA: 0x000B10E4 File Offset: 0x000AF2E4
	private void DrawNpc(NPC npc, ComAggroDebugNpc live)
	{
		Vector3 vector = new Vector3(live.PosX, live.PosY, live.PosZ);
		Vector3 position = npc.position;
		float num = Vector3.Distance(vector, position);
		bool flag = num >= 1.5f;
		Color color = flag ? ServerPositionDebug.Desync_Color : ServerPositionDebug.Server_Color;
		float radius = Mathf.Max(0.35f, live.CombatRadius);
		this.Capsule(vector, radius, 2f, color);
		if (num > 0.01f)
		{
			this.Segment(vector + Vector3.up * 0.1f, position + Vector3.up * 0.1f, flag ? ServerPositionDebug.Desync_Color : ServerPositionDebug.Link_Color, 0.05f);
		}
		string text = string.Concat(new string[]
		{
			npc.name,
			"\nserver offset: ",
			num.ToString("0.00"),
			"m",
			flag ? "  DESYNC" : "",
			"\n",
			ServerPositionDebug.MoveBehaviorName(live.MoveBehavior),
			live.IsPathing ? "  PATHING" : "  not pathing",
			"  spd ",
			live.CurSpeed.ToString("0.#")
		});
		this.AddLabel(vector + Vector3.up * 2.4f, text, color);
	}

	// Token: 0x06001C62 RID: 7266 RVA: 0x000B1254 File Offset: 0x000AF454
	private void Capsule(Vector3 basePos, float radius, float height, Color color)
	{
		Vector3 vector = basePos + Vector3.up * height;
		this.Ring(basePos, radius, color);
		this.Ring(vector, radius, color);
		for (int i = 0; i < 4; i++)
		{
			float f = (float)i * 3.1415927f * 0.5f;
			Vector3 b = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * radius;
			this.Segment(basePos + b, vector + b, color, 0.05f);
		}
		this.Arc(vector, radius, Vector3.right, color);
		this.Arc(vector, radius, Vector3.forward, color);
	}

	// Token: 0x06001C63 RID: 7267 RVA: 0x000B12F8 File Offset: 0x000AF4F8
	private void Ring(Vector3 center, float radius, Color color)
	{
		LineRenderer lineRenderer = this.Acquire(25);
		lineRenderer.startColor = color;
		lineRenderer.endColor = color;
		lineRenderer.startWidth = 0.05f;
		lineRenderer.endWidth = 0.05f;
		for (int i = 0; i <= 24; i++)
		{
			float f = (float)i / 24f * 3.1415927f * 2f;
			lineRenderer.SetPosition(i, center + new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * radius);
		}
	}

	// Token: 0x06001C64 RID: 7268 RVA: 0x000B1380 File Offset: 0x000AF580
	private void Arc(Vector3 center, float radius, Vector3 axis, Color color)
	{
		LineRenderer lineRenderer = this.Acquire(13);
		lineRenderer.startColor = color;
		lineRenderer.endColor = color;
		lineRenderer.startWidth = 0.05f;
		lineRenderer.endWidth = 0.05f;
		for (int i = 0; i <= 12; i++)
		{
			float f = (float)i / 12f * 3.1415927f;
			lineRenderer.SetPosition(i, center + axis * (Mathf.Cos(f) * radius) + Vector3.up * (Mathf.Sin(f) * radius));
		}
	}

	// Token: 0x06001C65 RID: 7269 RVA: 0x000B140A File Offset: 0x000AF60A
	private void Segment(Vector3 from, Vector3 to, Color color, float width)
	{
		LineRenderer lineRenderer = this.Acquire(2);
		lineRenderer.startColor = color;
		lineRenderer.endColor = color;
		lineRenderer.startWidth = width;
		lineRenderer.endWidth = width;
		lineRenderer.SetPosition(0, from);
		lineRenderer.SetPosition(1, to);
	}

	// Token: 0x06001C66 RID: 7270 RVA: 0x000B1440 File Offset: 0x000AF640
	private void AddLabel(Vector3 worldPosition, string text, Color color)
	{
		ServerPositionDebugRenderer.Label item = default(ServerPositionDebugRenderer.Label);
		item.worldPosition = worldPosition;
		item.text = text;
		item.color = color;
		this.labels.Add(item);
	}

	// Token: 0x06001C67 RID: 7271 RVA: 0x000B147C File Offset: 0x000AF67C
	private LineRenderer Acquire(int positionCount)
	{
		LineRenderer lineRenderer;
		if (this.used < this.pool.Count)
		{
			lineRenderer = this.pool[this.used];
			lineRenderer.enabled = true;
		}
		else
		{
			GameObject gameObject = new GameObject("ServerPosLine");
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			gameObject.transform.SetParent(base.transform, false);
			lineRenderer = gameObject.AddComponent<LineRenderer>();
			lineRenderer.material = AggroDebug.LineMaterial;
			lineRenderer.useWorldSpace = true;
			lineRenderer.numCapVertices = 0;
			lineRenderer.numCornerVertices = 0;
			lineRenderer.receiveShadows = false;
			lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
			lineRenderer.alignment = LineAlignment.View;
			this.pool.Add(lineRenderer);
		}
		lineRenderer.positionCount = positionCount;
		this.used++;
		return lineRenderer;
	}

	// Token: 0x06001C68 RID: 7272 RVA: 0x000B1538 File Offset: 0x000AF738
	private void Hide()
	{
		for (int i = this.used; i < this.pool.Count; i++)
		{
			if (this.pool[i] != null)
			{
				this.pool[i].enabled = false;
			}
		}
	}

	// Token: 0x06001C69 RID: 7273 RVA: 0x000B1588 File Offset: 0x000AF788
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
		if (this.labelStyle == null)
		{
			this.labelStyle = new GUIStyle(GUI.skin.label);
			this.labelStyle.alignment = TextAnchor.UpperCenter;
			this.labelStyle.fontSize = 11;
			this.labelStyle.richText = false;
		}
		for (int i = 0; i < this.labels.Count; i++)
		{
			Vector3 vector = main.WorldToScreenPoint(this.labels[i].worldPosition);
			if (vector.z > 0f)
			{
				Rect position = new Rect(vector.x - 130f, (float)Screen.height - vector.y - 12f, 260f, 60f);
				Color color = GUI.color;
				GUI.color = new Color(0f, 0f, 0f, 0.75f);
				GUI.Label(new Rect(position.x + 1f, position.y + 1f, position.width, position.height), this.labels[i].text, this.labelStyle);
				GUI.color = this.labels[i].color;
				GUI.Label(position, this.labels[i].text, this.labelStyle);
				GUI.color = color;
			}
		}
	}

	// Token: 0x0400158C RID: 5516
	private const float Line_Width = 0.05f;

	// Token: 0x0400158D RID: 5517
	private const float Capsule_Height = 2f;

	// Token: 0x0400158E RID: 5518
	private const float Min_Capsule_Radius = 0.35f;

	// Token: 0x0400158F RID: 5519
	private const int Ring_Segments = 24;

	// Token: 0x04001590 RID: 5520
	private readonly List<LineRenderer> pool = new List<LineRenderer>();

	// Token: 0x04001591 RID: 5521
	private readonly List<ServerPositionDebugRenderer.Label> labels = new List<ServerPositionDebugRenderer.Label>();

	// Token: 0x04001592 RID: 5522
	private int used;

	// Token: 0x04001593 RID: 5523
	private GUIStyle labelStyle;

	// Token: 0x02000B13 RID: 2835
	private struct Label
	{
		// Token: 0x0400447D RID: 17533
		public Vector3 worldPosition;

		// Token: 0x0400447E RID: 17534
		public string text;

		// Token: 0x0400447F RID: 17535
		public Color color;
	}
}
