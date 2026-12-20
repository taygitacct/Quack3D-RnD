using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020002B1 RID: 689
[RequireComponent(typeof(LineRenderer))]
public class NPCBezierCurveLineRenderer : MonoBehaviour
{
	// Token: 0x06001518 RID: 5400 RVA: 0x0007FF98 File Offset: 0x0007E198
	public void Start()
	{
		this.lineRenderer = base.GetComponent<LineRenderer>();
		this.transforms = new List<Transform>();
		foreach (Transform transform in this.lineRendererPoints)
		{
			if (transform && !this.transforms.Contains(transform))
			{
				this.transforms.Add(transform);
			}
		}
		this.npcSpawn.StateUpdated += this.OnNPCStateUpdated;
		this.OnNPCStateUpdated(this.npcSpawn.State);
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x00080048 File Offset: 0x0007E248
	private void Update()
	{
		if (!this.active || this.transforms == null || this.transforms.Count <= 0 || this.vertexCount < 2)
		{
			this.lineRenderer.positionCount = 0;
			this.lineRenderer.SetPositions(new Vector3[]
			{
				Vector3.zero
			});
			return;
		}
		List<Vector3> list = new List<Vector3>();
		for (float num = 0f; num <= 1f; num += 1f / (float)this.vertexCount)
		{
			Vector3 item = this.CalculateBezierPoint(num, from point in this.transforms
			select point.position);
			list.Add(item);
		}
		if (list.Count != this.vertexCount)
		{
			this.lineRenderer.positionCount = list.Count;
		}
		this.lineRenderer.SetPositions(list.ToArray());
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x00080135 File Offset: 0x0007E335
	public void OnDestroy()
	{
		this.npcSpawn.StateUpdated -= this.OnNPCStateUpdated;
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x00080150 File Offset: 0x0007E350
	private Vector3 CalculateBezierPoint(float ratio, IEnumerable<Vector3> points)
	{
		if (points.Count<Vector3>() == 1)
		{
			return points.First<Vector3>();
		}
		List<Vector3> list = new List<Vector3>();
		Vector3? vector = null;
		foreach (Vector3 vector2 in points)
		{
			if (vector == null)
			{
				vector = new Vector3?(vector2);
			}
			else
			{
				list.Add(Vector3.Lerp(vector.Value, vector2, ratio));
				vector = new Vector3?(vector2);
			}
		}
		return this.CalculateBezierPoint(ratio, list);
	}

	// Token: 0x0600151C RID: 5404 RVA: 0x000801E4 File Offset: 0x0007E3E4
	public void OnNPCStateUpdated(byte state)
	{
		this.active = (state == 1);
		this.transforms.RemoveAll((Transform i) => i == null);
		if (this.active)
		{
			NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.npcSpawn.ID);
			if (npcBySpawnId != null)
			{
				npcBySpawnId.assetController.AssetUpdated += this.OnAssetUpdated;
			}
		}
	}

	// Token: 0x0600151D RID: 5405 RVA: 0x00080260 File Offset: 0x0007E460
	public void OnAssetUpdated(GameObject go)
	{
		NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.npcSpawn.ID);
		if (npcBySpawnId != null)
		{
			npcBySpawnId.assetController.AssetUpdated -= this.OnAssetUpdated;
			if (this.setToEnd)
			{
				this.transforms.Add(npcBySpawnId.HitSpot);
				return;
			}
			this.transforms.Insert(0, npcBySpawnId.HitSpot);
		}
	}

	// Token: 0x04000F5B RID: 3931
	public NPCSpawn npcSpawn;

	// Token: 0x04000F5C RID: 3932
	public List<Transform> lineRendererPoints = new List<Transform>();

	// Token: 0x04000F5D RID: 3933
	public int vertexCount = 12;

	// Token: 0x04000F5E RID: 3934
	public bool setToEnd = true;

	// Token: 0x04000F5F RID: 3935
	private List<Transform> transforms;

	// Token: 0x04000F60 RID: 3936
	private bool active;

	// Token: 0x04000F61 RID: 3937
	private LineRenderer lineRenderer;
}
