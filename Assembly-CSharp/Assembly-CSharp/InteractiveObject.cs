using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000125 RID: 293
[DisallowMultipleComponent]
public class InteractiveObject : MonoBehaviour, ITrackable
{
	// Token: 0x14000006 RID: 6
	// (add) Token: 0x060004D7 RID: 1239 RVA: 0x00016D80 File Offset: 0x00014F80
	// (remove) Token: 0x060004D8 RID: 1240 RVA: 0x00016DB8 File Offset: 0x00014FB8
	public event Action<bool> ActiveUpdated;

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x060004D9 RID: 1241 RVA: 0x00016DF0 File Offset: 0x00014FF0
	// (remove) Token: 0x060004DA RID: 1242 RVA: 0x00016E28 File Offset: 0x00015028
	public event Action<byte> StateUpdated;

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x060004DB RID: 1243 RVA: 0x00016E60 File Offset: 0x00015060
	// (remove) Token: 0x060004DC RID: 1244 RVA: 0x00016E98 File Offset: 0x00015098
	public event Action<byte> Initialized;

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060004DD RID: 1245 RVA: 0x00016ECD File Offset: 0x000150CD
	// (set) Token: 0x060004DE RID: 1246 RVA: 0x00016ED5 File Offset: 0x000150D5
	public bool IsActive
	{
		get
		{
			return this.isActive;
		}
		set
		{
			if (this.isActive != value)
			{
				this.isActive = value;
				this.OnActiveUpdated(this.isActive);
			}
			this.UpdateCollider();
		}
	}

	// Token: 0x17000042 RID: 66
	// (get) Token: 0x060004DF RID: 1247 RVA: 0x00016EF9 File Offset: 0x000150F9
	public Transform TrackedTransform
	{
		get
		{
			return base.transform;
		}
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x00016F04 File Offset: 0x00015104
	public virtual void Awake()
	{
		this.waypoint = base.transform.Find("Waypoint");
		if (InteractiveObject.beamPrefab == null)
		{
			InteractiveObject.beamPrefab = (Resources.Load("Particles/IndicatorBeam_HD") as GameObject);
		}
		if (InteractiveObject.sparklesPrefab == null)
		{
			InteractiveObject.sparklesPrefab = (Resources.Load("Particles/IndicatorSparkles") as GameObject);
		}
		this.myPlayerData = Session.MyPlayerData;
		this.RegisterRequirementListeners();
		this.iaCollider = ((this.preferredInteractionCollider != null) ? this.preferredInteractionCollider : base.GetComponent<Collider>());
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x00016F9C File Offset: 0x0001519C
	public void RefreshColliderCache()
	{
		this.iaCollider = ((this.preferredInteractionCollider != null) ? this.preferredInteractionCollider : base.GetComponent<Collider>());
		this.UpdateCollider();
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x00016FC8 File Offset: 0x000151C8
	public void RegisterRequirementListeners()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated -= this.CheckRequirements;
		}
		foreach (InteractionRequirement interactionRequirement2 in this.Requirements)
		{
			interactionRequirement2.Updated += this.CheckRequirements;
		}
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x00017070 File Offset: 0x00015270
	public virtual void OnDestroy()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated -= this.CheckRequirements;
		}
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x000170CC File Offset: 0x000152CC
	protected virtual void OnActiveUpdated(bool active)
	{
		Action<bool> activeUpdated = this.ActiveUpdated;
		if (activeUpdated == null)
		{
			return;
		}
		activeUpdated(active);
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x000170DF File Offset: 0x000152DF
	protected virtual void OnInitialize(byte state)
	{
		Action<byte> initialized = this.Initialized;
		if (initialized == null)
		{
			return;
		}
		initialized(state);
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x000170F2 File Offset: 0x000152F2
	protected void OnStateUpdated(byte state)
	{
		Action<byte> stateUpdated = this.StateUpdated;
		if (stateUpdated == null)
		{
			return;
		}
		stateUpdated(state);
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x00017105 File Offset: 0x00015305
	public virtual void Init(ComMachine comMachine)
	{
		this.State = comMachine.State;
		this.IsActive = this.IsInteractive();
		this.OnInitialize(this.State);
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x0001712B File Offset: 0x0001532B
	public virtual void SetState(byte state, int entityId)
	{
		this.State = state;
		this.IsActive = this.IsInteractive();
		this.OnStateUpdated(state);
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x00017147 File Offset: 0x00015347
	public virtual void Trigger(bool checkRequirements)
	{
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x0001714C File Offset: 0x0001534C
	protected virtual bool CanInteract()
	{
		if (Entities.Instance.me.visualState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot interact while dead", 3f);
			return false;
		}
		if (this.CombatBlocked && Entities.Instance.me.serverState == Entity.State.InCombat)
		{
			Notification.ShowText("Cannot interact while in combat", 3f);
			return false;
		}
		return true;
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x000171A8 File Offset: 0x000153A8
	protected virtual bool IsRequirementMet()
	{
		using (List<InteractionRequirement>.Enumerator enumerator = this.Requirements.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.IsRequirementMet(this.myPlayerData))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x00017208 File Offset: 0x00015408
	protected virtual bool IsInteractive()
	{
		return this.IsRequirementMet() && this.State == 1;
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x0001721D File Offset: 0x0001541D
	public void Track(IndicatorFX indicatorFX)
	{
		this.UpdateState(true, indicatorFX);
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x00017227 File Offset: 0x00015427
	public void Untrack()
	{
		this.UpdateState(false, IndicatorFX.None);
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x00017231 File Offset: 0x00015431
	private void CheckRequirements()
	{
		this.IsActive = this.IsInteractive();
		this.UpdateCollider();
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x00017245 File Offset: 0x00015445
	private void UpdateCollider()
	{
		if (this.iaCollider != null)
		{
			this.iaCollider.enabled = this.IsActive;
		}
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x00017268 File Offset: 0x00015468
	private void UpdateState(bool active, IndicatorFX indicatorFX = IndicatorFX.None)
	{
		if (active)
		{
			if (this.waypointGameObject == null)
			{
				Vector3 position = (this.waypoint == null) ? base.transform.position : this.waypoint.position;
				switch (indicatorFX)
				{
				case IndicatorFX.None:
					return;
				case IndicatorFX.Beam:
					this.waypointGameObject = UnityEngine.Object.Instantiate<GameObject>(InteractiveObject.beamPrefab, position, Quaternion.identity);
					break;
				case IndicatorFX.Sparkles:
					this.waypointGameObject = UnityEngine.Object.Instantiate<GameObject>(InteractiveObject.sparklesPrefab, position, Quaternion.identity);
					break;
				case IndicatorFX.BeamAndSparkles:
					this.waypointGameObject = new GameObject();
					this.waypointGameObject.transform.position = position;
					this.waypointGameObject.transform.rotation = Quaternion.identity;
					UnityEngine.Object.Instantiate<GameObject>(InteractiveObject.beamPrefab, position, Quaternion.identity, this.waypointGameObject.transform);
					UnityEngine.Object.Instantiate<GameObject>(InteractiveObject.sparklesPrefab, position, Quaternion.identity, this.waypointGameObject.transform);
					break;
				}
				this.waypointParticles = this.waypointGameObject.GetComponentsInChildren<ParticleSystem>();
				this.waypointGameObject.transform.SetParent(base.transform);
				this.waypointGameObject.SetLayerRecursively(Layers.CLICKIES);
				ParticleSystem[] array = this.waypointParticles;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Play();
				}
				return;
			}
		}
		else if (this.waypointGameObject != null)
		{
			UnityEngine.Object.Destroy(this.waypointGameObject);
		}
	}

	// Token: 0x040003B8 RID: 952
	public bool HasError;

	// Token: 0x040003B9 RID: 953
	public int ID = -1;

	// Token: 0x040003BA RID: 954
	public bool lockID;

	// Token: 0x040003BB RID: 955
	public bool IsSingleUse;

	// Token: 0x040003BC RID: 956
	public string Animation;

	// Token: 0x040003BD RID: 957
	public string SfxTrigger;

	// Token: 0x040003BE RID: 958
	public AudioSource TriggerAudioSource;

	// Token: 0x040003BF RID: 959
	public List<InteractionRequirement> Requirements = new List<InteractionRequirement>();

	// Token: 0x040003C0 RID: 960
	public float Distance = 7f;

	// Token: 0x040003C2 RID: 962
	public bool CombatBlocked;

	// Token: 0x040003C3 RID: 963
	public byte State = 1;

	// Token: 0x040003C4 RID: 964
	public int RespawnTime;

	// Token: 0x040003C5 RID: 965
	public bool ChangeState;

	// Token: 0x040003C8 RID: 968
	private Collider iaCollider;

	// Token: 0x040003C9 RID: 969
	public Collider preferredInteractionCollider;

	// Token: 0x040003CA RID: 970
	private MyPlayerData myPlayerData;

	// Token: 0x040003CB RID: 971
	private bool isActive;

	// Token: 0x040003CC RID: 972
	public List<int> Areas = new List<int>();

	// Token: 0x040003CD RID: 973
	private Transform waypoint;

	// Token: 0x040003CE RID: 974
	private static GameObject beamPrefab;

	// Token: 0x040003CF RID: 975
	private static GameObject sparklesPrefab;

	// Token: 0x040003D0 RID: 976
	private GameObject waypointGameObject;

	// Token: 0x040003D1 RID: 977
	private ParticleSystem[] waypointParticles;
}
