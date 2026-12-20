using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020002D0 RID: 720
public class AggroDebugRenderer : MonoBehaviour
{
	// Token: 0x06001595 RID: 5525 RVA: 0x00082B8C File Offset: 0x00080D8C
	private void LateUpdate()
	{
		this.linesUsed = 0;
		this.circlesUsed = 0;
		this.labels.Clear();
		AggroDebug.PollIfDue();
		Entities instance = Entities.Instance;
		if (instance == null || instance.me == null || instance.me.wrapper == null)
		{
			this.HideUnused();
			return;
		}
		Entity me = instance.me;
		float num = 10000f;
		foreach (Entity entity in instance.AllEntities)
		{
			NPC npc = entity as NPC;
			if (npc != null && !(npc.wrapper == null) && npc.serverState != Entity.State.Dead && (npc.position - me.position).sqrMagnitude <= num)
			{
				this.DrawNpc(npc, me);
			}
		}
		this.HideUnused();
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x00082C78 File Offset: 0x00080E78
	private void DrawNpc(NPC npc, Entity me)
	{
		Vector3 position = npc.position;
		Vector3 vector = position + Vector3.up * 1.5f;
		ComSpawnMeta comSpawnMeta = AggroDebug.FindMeta(npc);
		Entity target = npc.Target;
		if (target != null && target.wrapper != null)
		{
			Color color = (target == me) ? AggroDebug.Target_Me_Color : AggroDebug.Target_Other_Color;
			Vector3 to = target.position + Vector3.up * 1.5f;
			this.Segment(vector, to, color, 0.07f);
			this.Arrowhead(vector, to, color, 0.07f);
		}
		if (comSpawnMeta == null)
		{
			this.AddLabel(vector, npc.name + "\n<no spawn meta>", AggroDebug.Warn_Color);
			return;
		}
		this.Circle(position, comSpawnMeta.AggroRadius + npc.combatRadius, AggroDebug.Aggro_Color);
		if (comSpawnMeta.ChainRadius > 0f)
		{
			this.Circle(position, comSpawnMeta.ChainRadius, AggroDebug.Chain_Color);
		}
		ComAggroDebugNpc serverData = AggroDebug.GetServerData(npc.ID);
		Vector3 vector2;
		float num;
		bool flag;
		if (serverData != null)
		{
			vector2 = new Vector3(serverData.ChainCenterX, serverData.ChainCenterY, serverData.ChainCenterZ);
			num = serverData.LeashCutoff;
			flag = true;
		}
		else
		{
			flag = AggroDebug.TryGetLeashAnchor(comSpawnMeta, out vector2);
			num = AggroDebug.LeashCutoff(comSpawnMeta);
		}
		if (flag)
		{
			this.Circle(vector2, num, AggroDebug.Leash_Color);
			this.Segment(vector, vector2, AggroDebug.Anchor_Color, 0.035f);
			this.Cross(vector2, 0.6f, AggroDebug.Anchor_Color, 0.035f);
			float num2 = Vector3.Distance(me.position, vector2);
			bool flag2 = num2 >= num;
			bool flag3 = !flag2 && num2 >= num * 0.85f;
			string text = flag2 ? "  OUT OF LEASH" : (flag3 ? "  (close)" : "");
			Color color2 = flag2 ? AggroDebug.Warn_Color : (flag3 ? new Color(1f, 0.8f, 0.2f, 1f) : AggroDebug.Anchor_Color);
			string text2;
			if (serverData != null)
			{
				text2 = string.Concat(new string[]
				{
					"\nleash ",
					serverData.ChainedLeashRadius.ToString("0.#"),
					" + minSpell ",
					serverData.MinSpellDistance.ToString("0.#"),
					(serverData.ChainCount > 1) ? ("  (chained x" + serverData.ChainCount.ToString() + ")") : ""
				});
			}
			else
			{
				text2 = "\nAUTHORED GUESS - waiting for server";
			}
			this.AddLabel(vector2 + Vector3.up * 0.8f, string.Concat(new string[]
			{
				"leash anchor\nyou ",
				num2.ToString("0.0"),
				" / ",
				num.ToString("0.0"),
				text,
				text2
			}), (serverData != null) ? color2 : AggroDebug.Warn_Color);
		}
		else
		{
			this.AddLabel(vector + Vector3.up * 0.6f, "<no spawn point in map data>", AggroDebug.Warn_Color);
		}
		string text3 = (target == null) ? "none" : ((target == me) ? "YOU" : target.name);
		string text4 = string.Concat(new string[]
		{
			npc.name,
			"  (spawn ",
			npc.SpawnID.ToString(),
			")\ntarget: ",
			text3,
			"\naggro ",
			comSpawnMeta.AggroRadius.ToString("0.#"),
			"  leash ",
			comSpawnMeta.LeashRadius.ToString("0.#"),
			"  chain ",
			comSpawnMeta.ChainRadius.ToString("0.#")
		});
		if (comSpawnMeta.AggroRadius > comSpawnMeta.LeashRadius)
		{
			text4 = text4 + "\naggro > leash: leash forced to " + num.ToString("0.0");
		}
		this.AddLabel(vector + Vector3.up * 1.2f, text4, Color.white);
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x00083078 File Offset: 0x00081278
	private void Circle(Vector3 center, float radius, Color color)
	{
		if (radius <= 0.05f)
		{
			return;
		}
		Projector projector = this.AcquireCircle();
		if (projector == null || projector.material == null)
		{
			return;
		}
		projector.orthographicSize = radius;
		projector.transform.position = center + Vector3.up * 75f;
		projector.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		projector.material.SetColor("_Color", color);
		projector.material.SetColor("_OutlineColor", color);
		projector.material.SetFloat("_InnerRadius", Mathf.Clamp01(1f - 0.75f / radius));
		projector.enabled = true;
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x00083140 File Offset: 0x00081340
	private void Arrowhead(Vector3 from, Vector3 to, Color color, float width)
	{
		Vector3 vector = to - from;
		if (vector.sqrMagnitude < 0.0001f)
		{
			return;
		}
		vector.Normalize();
		Vector3 a = Vector3.Cross(vector, Vector3.up);
		if (a.sqrMagnitude < 0.0001f)
		{
			a = Vector3.right;
		}
		a.Normalize();
		Vector3 a2 = to - vector * 1.1f;
		this.Segment(to, a2 + a * 0.495f, color, width);
		this.Segment(to, a2 - a * 0.495f, color, width);
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x000831DC File Offset: 0x000813DC
	private void Cross(Vector3 center, float size, Color color, float width)
	{
		this.Segment(center + Vector3.left * size, center + Vector3.right * size, color, width);
		this.Segment(center + Vector3.up * size, center + Vector3.down * size, color, width);
		this.Segment(center + Vector3.forward * size, center + Vector3.back * size, color, width);
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x0008326A File Offset: 0x0008146A
	private void Segment(Vector3 from, Vector3 to, Color color, float width)
	{
		LineRenderer lineRenderer = this.AcquireLine();
		lineRenderer.startColor = color;
		lineRenderer.endColor = color;
		lineRenderer.startWidth = width;
		lineRenderer.endWidth = width;
		lineRenderer.SetPosition(0, from);
		lineRenderer.SetPosition(1, to);
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x000832A0 File Offset: 0x000814A0
	private void AddLabel(Vector3 worldPosition, string text, Color color)
	{
		AggroDebugRenderer.Label item = default(AggroDebugRenderer.Label);
		item.worldPosition = worldPosition;
		item.text = text;
		item.color = color;
		this.labels.Add(item);
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x000832DC File Offset: 0x000814DC
	private LineRenderer AcquireLine()
	{
		if (this.linesUsed < this.linePool.Count)
		{
			LineRenderer lineRenderer = this.linePool[this.linesUsed];
			lineRenderer.enabled = true;
			this.linesUsed++;
			return lineRenderer;
		}
		GameObject gameObject = new GameObject("AggroLine");
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		gameObject.transform.SetParent(base.transform, false);
		LineRenderer lineRenderer2 = gameObject.AddComponent<LineRenderer>();
		lineRenderer2.material = AggroDebug.LineMaterial;
		lineRenderer2.useWorldSpace = true;
		lineRenderer2.positionCount = 2;
		lineRenderer2.numCapVertices = 0;
		lineRenderer2.numCornerVertices = 0;
		lineRenderer2.receiveShadows = false;
		lineRenderer2.shadowCastingMode = ShadowCastingMode.Off;
		lineRenderer2.alignment = LineAlignment.View;
		this.linePool.Add(lineRenderer2);
		this.linesUsed++;
		return lineRenderer2;
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x000833A4 File Offset: 0x000815A4
	private Projector AcquireCircle()
	{
		if (this.circlesUsed < this.circlePool.Count)
		{
			Projector result = this.circlePool[this.circlesUsed];
			this.circlesUsed++;
			return result;
		}
		GameObject gameObject = new GameObject("AggroCircle");
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		gameObject.transform.SetParent(base.transform, false);
		Projector projector = gameObject.AddComponent<Projector>();
		projector.enabled = false;
		projector.orthographic = true;
		projector.aspectRatio = 1f;
		projector.nearClipPlane = 0.05f;
		projector.farClipPlane = 150f;
		projector.orthographicSize = 1f;
		projector.ignoreLayers = ~(1 << Layers.DEFAULT | 1 << Layers.WATER | 1 << Layers.TERRAIN | 1 << Layers.CLOSE | 1 << Layers.MIDDLE | 1 << Layers.MIDDLEFAR | 1 << Layers.FAR | 1 << Layers.SNOW | 1 << Layers.BG);
		Material material = ResourceCache.Load<Material>("Materials/Spell_CircleTelegraph_Material");
		if (material != null)
		{
			projector.material = new Material(material);
			projector.material.hideFlags = HideFlags.HideAndDontSave;
			projector.material.SetFloat("_Hardness", 4.5f);
			projector.material.SetFloat("_ConeAngle", 360f);
			projector.material.SetFloat("_FillTime", 0f);
		}
		this.circlePool.Add(projector);
		this.circlesUsed++;
		return projector;
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x00083538 File Offset: 0x00081738
	private void HideUnused()
	{
		for (int i = this.linesUsed; i < this.linePool.Count; i++)
		{
			if (this.linePool[i] != null)
			{
				this.linePool[i].enabled = false;
			}
		}
		for (int j = this.circlesUsed; j < this.circlePool.Count; j++)
		{
			if (this.circlePool[j] != null)
			{
				this.circlePool[j].enabled = false;
			}
		}
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x000835C8 File Offset: 0x000817C8
	private void OnDestroy()
	{
		for (int i = 0; i < this.circlePool.Count; i++)
		{
			if (this.circlePool[i] != null && this.circlePool[i].material != null)
			{
				UnityEngine.Object.Destroy(this.circlePool[i].material);
			}
		}
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x00083630 File Offset: 0x00081830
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
				Rect position = new Rect(vector.x - 130f, (float)Screen.height - vector.y - 12f, 260f, 68f);
				Color color = GUI.color;
				GUI.color = new Color(0f, 0f, 0f, 0.75f);
				GUI.Label(new Rect(position.x + 1f, position.y + 1f, position.width, position.height), this.labels[i].text, this.labelStyle);
				GUI.color = this.labels[i].color;
				GUI.Label(position, this.labels[i].text, this.labelStyle);
				GUI.color = color;
			}
		}
	}

	// Token: 0x04001043 RID: 4163
	private const float Line_Width = 0.07f;

	// Token: 0x04001044 RID: 4164
	private const float Anchor_Line_Width = 0.035f;

	// Token: 0x04001045 RID: 4165
	private const float Arrow_Size = 1.1f;

	// Token: 0x04001046 RID: 4166
	private const float Chest_Height = 1.5f;

	// Token: 0x04001047 RID: 4167
	private const float Ring_Thickness = 0.75f;

	// Token: 0x04001048 RID: 4168
	private readonly List<LineRenderer> linePool = new List<LineRenderer>();

	// Token: 0x04001049 RID: 4169
	private readonly List<Projector> circlePool = new List<Projector>();

	// Token: 0x0400104A RID: 4170
	private readonly List<AggroDebugRenderer.Label> labels = new List<AggroDebugRenderer.Label>();

	// Token: 0x0400104B RID: 4171
	private int linesUsed;

	// Token: 0x0400104C RID: 4172
	private int circlesUsed;

	// Token: 0x0400104D RID: 4173
	private GUIStyle labelStyle;

	// Token: 0x02000A7B RID: 2683
	private struct Label
	{
		// Token: 0x04004207 RID: 16903
		public Vector3 worldPosition;

		// Token: 0x04004208 RID: 16904
		public string text;

		// Token: 0x04004209 RID: 16905
		public Color color;
	}
}
