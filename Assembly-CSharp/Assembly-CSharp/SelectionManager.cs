using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200033A RID: 826
public class SelectionManager
{
	// Token: 0x170003BE RID: 958
	// (get) Token: 0x06001C4A RID: 7242 RVA: 0x000B0A96 File Offset: 0x000AEC96
	public static SelectionManager Instance
	{
		get
		{
			if (SelectionManager.instance != null)
			{
				return SelectionManager.instance;
			}
			return SelectionManager.instance = new SelectionManager();
		}
	}

	// Token: 0x06001C4B RID: 7243 RVA: 0x000B0AB0 File Offset: 0x000AECB0
	public void Select(Transform t)
	{
		if (this.selection.Contains(t))
		{
			return;
		}
		this.Select(new Transform[]
		{
			t
		});
	}

	// Token: 0x06001C4C RID: 7244 RVA: 0x000B0AD4 File Offset: 0x000AECD4
	public void Deselect(Transform t)
	{
		this.selection.Remove(t);
		foreach (ValueTuple<Transform, GameObject, int> valueTuple in (from x in this.prevLayers
		where x.Item1 == t
		select x).ToList<ValueTuple<Transform, GameObject, int>>())
		{
			valueTuple.Item2.layer = valueTuple.Item3;
			this.prevLayers.Remove(valueTuple);
		}
	}

	// Token: 0x06001C4D RID: 7245 RVA: 0x000B0B74 File Offset: 0x000AED74
	private void SetLayers(Transform t, Transform parentT)
	{
		foreach (object obj in t)
		{
			Transform t2 = (Transform)obj;
			this.SetLayers(t2, parentT);
		}
		if (t.gameObject.layer == Layers.TRIGGERS)
		{
			return;
		}
		this.prevLayers.Add(new ValueTuple<Transform, GameObject, int>(parentT, t.gameObject, t.gameObject.layer));
		t.gameObject.layer = this.SELECTION_LAYER;
	}

	// Token: 0x06001C4E RID: 7246 RVA: 0x000B0C10 File Offset: 0x000AEE10
	public void Select(IEnumerable<Transform> ts)
	{
		foreach (Transform transform in ts)
		{
			this.SetLayers(transform, transform);
		}
		this.selection.AddRange(ts);
	}

	// Token: 0x06001C4F RID: 7247 RVA: 0x000B0C68 File Offset: 0x000AEE68
	public void DeselectAll()
	{
		foreach (ValueTuple<Transform, GameObject, int> valueTuple in this.prevLayers)
		{
			if (valueTuple.Item2 != null)
			{
				valueTuple.Item2.layer = valueTuple.Item3;
			}
		}
		this.prevLayers.Clear();
		this.selection.Clear();
	}

	// Token: 0x06001C50 RID: 7248 RVA: 0x000B0CEC File Offset: 0x000AEEEC
	public IEnumerable<Transform> GetSelection()
	{
		return this.selection.AsEnumerable<Transform>();
	}

	// Token: 0x04001577 RID: 5495
	private readonly int SELECTION_LAYER = Layers.SELECTIONCAMERA;

	// Token: 0x04001578 RID: 5496
	private static SelectionManager instance;

	// Token: 0x04001579 RID: 5497
	private List<ValueTuple<Transform, GameObject, int>> prevLayers = new List<ValueTuple<Transform, GameObject, int>>();

	// Token: 0x0400157A RID: 5498
	private List<Transform> selection = new List<Transform>();
}
