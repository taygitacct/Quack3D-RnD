using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001C5 RID: 453
public class TransferPadControl : MonoBehaviour, ITrackable
{
	// Token: 0x14000013 RID: 19
	// (add) Token: 0x060007AC RID: 1964 RVA: 0x000262AC File Offset: 0x000244AC
	// (remove) Token: 0x060007AD RID: 1965 RVA: 0x000262E4 File Offset: 0x000244E4
	public event TransferPadControl.onEvent onEnter;

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x060007AE RID: 1966 RVA: 0x00026319 File Offset: 0x00024519
	public Transform TrackedTransform
	{
		get
		{
			return base.transform;
		}
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x00026324 File Offset: 0x00024524
	private void Awake()
	{
		this.waypoint = base.transform.parent.Find("Waypoint");
		if (this.waypoint == null)
		{
			this.waypoint = base.transform.Find("Waypoint");
		}
		if (this.waypoint == null)
		{
			this.waypoint = base.transform.parent.Find("Marker");
		}
		if (this.waypoint == null)
		{
			this.waypoint = base.transform.Find("Marker");
		}
		this.waypointPrefab = (Resources.Load("Particles/IndicatorBeam_HD") as GameObject);
		if (!this.Areas.Contains(this.AreaID))
		{
			this.Areas.Add(this.AreaID);
		}
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x000263F8 File Offset: 0x000245F8
	public void setKillAllMonsters(bool KillAllMonsters)
	{
		this.KillAllMonsters = KillAllMonsters;
		if (KillAllMonsters)
		{
			this.secondaryRenderer = UnityEngine.Object.Instantiate<GameObject>(base.gameObject, base.transform.parent);
			UnityEngine.Object.Destroy(this.secondaryRenderer.GetComponent<BoxCollider>());
			UnityEngine.Object.Destroy(this.secondaryRenderer.GetComponent<TransferPadControl>());
			this.secondaryRenderer.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 0.25f));
			NPC.AnyNPCStateUpdated += this.CheckForAllMonstersKilledEventHandler;
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x0002649E File Offset: 0x0002469E
	private void CheckForAllMonstersKilledEventHandler()
	{
		if (this.CheckForAllMonstersKilled())
		{
			base.gameObject.SetActive(true);
			if (this.secondaryRenderer != null)
			{
				UnityEngine.Object.Destroy(this.secondaryRenderer);
			}
		}
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x000264D0 File Offset: 0x000246D0
	private bool CheckForAllMonstersKilled()
	{
		foreach (NPC npc in Entities.Instance.NpcList)
		{
			if ((npc.react == Entity.Reaction.Hostile || npc.react == Entity.Reaction.Neutral) && npc.serverState != Entity.State.Dead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x00026544 File Offset: 0x00024744
	private void OnDestroy()
	{
		NPC.AnyNPCStateUpdated -= this.CheckForAllMonstersKilledEventHandler;
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x00026557 File Offset: 0x00024757
	public void Track(IndicatorFX indicatorFX)
	{
		this.UpdateState(true);
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x00026560 File Offset: 0x00024760
	public void Untrack()
	{
		this.UpdateState(false);
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x0002656C File Offset: 0x0002476C
	private void UpdateState(bool active)
	{
		if (active)
		{
			if (this.waypoint != null && this.waypointGameObject == null)
			{
				this.waypointGameObject = UnityEngine.Object.Instantiate<GameObject>(this.waypointPrefab, this.waypoint.position, Quaternion.identity);
				this.waypointParticles = this.waypointGameObject.GetComponentInChildren<ParticleSystem>();
				this.waypointGameObject.transform.SetParent(base.transform);
				this.waypointParticles.Play();
				return;
			}
		}
		else if (this.waypointParticles != null)
		{
			this.waypointParticles.Clear();
			this.waypointParticles.Stop();
			UnityEngine.Object.Destroy(this.waypointGameObject);
		}
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x00026624 File Offset: 0x00024824
	public void OnTriggerEnter(Collider c)
	{
		if (this.KillAllMonsters && !this.CheckForAllMonstersKilled())
		{
			return;
		}
		if (this.AreaID > 0 && c.gameObject.layer == Layers.PLAYER_ME)
		{
			if (this.onEnter != null)
			{
				this.onEnter(this);
			}
			Game.Instance.SendIATransferPadRequest(this.UniqueID, this.AreaID, this.CellID, this.SpawnID);
		}
	}

	// Token: 0x0400067E RID: 1662
	[ReadOnly]
	public string UniqueID;

	// Token: 0x0400067F RID: 1663
	public int AreaID;

	// Token: 0x04000680 RID: 1664
	public int CellID;

	// Token: 0x04000681 RID: 1665
	public int SpawnID;

	// Token: 0x04000682 RID: 1666
	public bool KillAllMonsters;

	// Token: 0x04000683 RID: 1667
	public List<int> Areas = new List<int>();

	// Token: 0x04000685 RID: 1669
	public GameObject waypointPrefab;

	// Token: 0x04000686 RID: 1670
	public GameObject waypointGameObject;

	// Token: 0x04000687 RID: 1671
	public ParticleSystem waypointParticles;

	// Token: 0x04000688 RID: 1672
	private Transform waypoint;

	// Token: 0x04000689 RID: 1673
	private GameObject secondaryRenderer;

	// Token: 0x02000931 RID: 2353
	// (Invoke) Token: 0x06003EB3 RID: 16051
	public delegate void onEvent(object sender);
}
