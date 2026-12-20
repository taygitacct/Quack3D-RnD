using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020001BF RID: 447
public class NPCSpawn : NPCPathNode, IClickable, IInteractable
{
	// Token: 0x0600077F RID: 1919 RVA: 0x0002599E File Offset: 0x00023B9E
	public static NPCSpawn GetSpawn(int id)
	{
		if (NPCSpawn.map.ContainsKey(id))
		{
			return NPCSpawn.map[id];
		}
		return null;
	}

	// Token: 0x06000780 RID: 1920 RVA: 0x000259BA File Offset: 0x00023BBA
	public static NPCSpawn GetInactiveSpawn(int id)
	{
		if (NPCSpawn.inactiveMap.ContainsKey(id))
		{
			return NPCSpawn.inactiveMap[id];
		}
		return null;
	}

	// Token: 0x06000781 RID: 1921 RVA: 0x000259D8 File Offset: 0x00023BD8
	public static void Init(NPCSpawn[] spawns)
	{
		NPCSpawn.map.Clear();
		NPCSpawn.inactiveMap.Clear();
		foreach (NPCSpawn npcspawn in spawns)
		{
			if (!NPCSpawn.map.ContainsKey(npcspawn.ID))
			{
				NPCSpawn.map.Add(npcspawn.ID, npcspawn);
			}
		}
	}

	// Token: 0x06000782 RID: 1922 RVA: 0x00025A30 File Offset: 0x00023C30
	public static void SwapToInactive(int id)
	{
		NPCSpawn spawn = NPCSpawn.GetSpawn(id);
		if (spawn != null)
		{
			spawn.TargetTransform.gameObject.SetActive(false);
			if (NPCSpawn.inactiveMap.ContainsKey(id))
			{
				UnityEngine.Object.Destroy(NPCSpawn.inactiveMap[id].TargetTransform.gameObject);
			}
			NPCSpawn.inactiveMap[id] = spawn;
			NPCSpawn.map.Remove(id);
		}
	}

	// Token: 0x06000783 RID: 1923 RVA: 0x00025AA0 File Offset: 0x00023CA0
	public static void SwapToActive(int id)
	{
		NPCSpawn inactiveSpawn = NPCSpawn.GetInactiveSpawn(id);
		if (inactiveSpawn != null)
		{
			inactiveSpawn.TargetTransform.gameObject.SetActive(true);
			if (NPCSpawn.map.ContainsKey(id))
			{
				UnityEngine.Object.Destroy(NPCSpawn.map[id].TargetTransform.gameObject);
			}
			NPCSpawn.map[id] = inactiveSpawn;
			NPCSpawn.inactiveMap.Remove(id);
			return;
		}
		if (NPCSpawn.map.ContainsKey(id))
		{
			UnityEngine.Object.Destroy(NPCSpawn.map[id].TargetTransform.gameObject);
		}
		NPCSpawn.map.Remove(id);
	}

	// Token: 0x17000068 RID: 104
	// (get) Token: 0x06000784 RID: 1924 RVA: 0x00025B41 File Offset: 0x00023D41
	public static Dictionary<int, NPCSpawn> Map
	{
		get
		{
			return NPCSpawn.map;
		}
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x06000785 RID: 1925 RVA: 0x00025B48 File Offset: 0x00023D48
	public static Dictionary<int, NPCSpawn> InactiveMap
	{
		get
		{
			return NPCSpawn.inactiveMap;
		}
	}

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x06000786 RID: 1926 RVA: 0x00025B50 File Offset: 0x00023D50
	// (remove) Token: 0x06000787 RID: 1927 RVA: 0x00025B88 File Offset: 0x00023D88
	public event Action<byte> StateUpdated;

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06000788 RID: 1928 RVA: 0x00025BC0 File Offset: 0x00023DC0
	// (remove) Token: 0x06000789 RID: 1929 RVA: 0x00025BF8 File Offset: 0x00023DF8
	public event Action<bool> RequirementUpdated;

	// Token: 0x14000012 RID: 18
	// (add) Token: 0x0600078A RID: 1930 RVA: 0x00025C30 File Offset: 0x00023E30
	// (remove) Token: 0x0600078B RID: 1931 RVA: 0x00025C68 File Offset: 0x00023E68
	public event Action BaitUpdated;

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x0600078C RID: 1932 RVA: 0x00025C9D File Offset: 0x00023E9D
	public Transform TargetTransform
	{
		get
		{
			return base.transform;
		}
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x00025CA8 File Offset: 0x00023EA8
	private void Awake()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated += this.OnRequirementUpdated;
		}
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x00025D04 File Offset: 0x00023F04
	public void AddRequirement(InteractionRequirement requirement)
	{
		this.Requirements.Add(requirement);
		requirement.Updated += this.OnRequirementUpdated;
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x00025D24 File Offset: 0x00023F24
	private void Start()
	{
		base.transform.gameObject.layer = 20;
		if (Entities.Instance.me.AccessLevel > 50)
		{
			TextMesh textMesh = new GameObject("ID Label").AddComponent<TextMesh>();
			textMesh.transform.SetParent(base.transform);
			ComSpawnMeta comSpawnMeta = (from nm in Game.Instance.AreaData.spawnMetas
			where nm.SpawnID == this.ID
			select nm).FirstOrDefault<ComSpawnMeta>();
			textMesh.text = ((comSpawnMeta != null && comSpawnMeta.IsDB) ? "" : "(Map) ") + this.ID.ToString();
			textMesh.transform.localPosition = new Vector3(0f, -0.5f, 0f);
			textMesh.characterSize = 0.1f;
			textMesh.fontStyle = FontStyle.Bold;
			textMesh.fontSize = 40;
			textMesh.anchor = TextAnchor.MiddleCenter;
			textMesh.alignment = TextAlignment.Center;
			textMesh.color = new Color(1f, 0.7764706f, 0f, 1f);
			textMesh.gameObject.AddComponent<simpleBillboard>().Flip = true;
			textMesh.gameObject.layer = 20;
			BoxCollider boxCollider = base.transform.gameObject.AddComponent<BoxCollider>();
			boxCollider.size = new Vector3(2f, 0.3f, 3f);
			boxCollider.center = new Vector3(0f, 0.1f, 0.5f);
		}
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x00025E94 File Offset: 0x00024094
	private void OnDestroy()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated -= this.OnRequirementUpdated;
		}
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x00025EF0 File Offset: 0x000240F0
	public bool IsRequirementMet()
	{
		using (List<InteractionRequirement>.Enumerator enumerator = this.Requirements.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.IsRequirementMet(Session.MyPlayerData))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x00025F50 File Offset: 0x00024150
	public void SetState(byte value)
	{
		if (this.State != value)
		{
			this.State = value;
			Action<byte> stateUpdated = this.StateUpdated;
			if (stateUpdated == null)
			{
				return;
			}
			stateUpdated(this.State);
		}
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x00025F78 File Offset: 0x00024178
	public void UpdateBaitState()
	{
		Action baitUpdated = this.BaitUpdated;
		if (baitUpdated == null)
		{
			return;
		}
		baitUpdated();
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x00025F8A File Offset: 0x0002418A
	private void OnRequirementUpdated()
	{
		Action<bool> requirementUpdated = this.RequirementUpdated;
		if (requirementUpdated == null)
		{
			return;
		}
		requirementUpdated(this.IsRequirementMet());
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x00025FA2 File Offset: 0x000241A2
	public virtual void OnClick(Vector3 hitpoint)
	{
		if (UINPCEditor.Instance != null)
		{
			UINPCEditor.Instance.OpenSpawnID(this.ID);
		}
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x00025FC1 File Offset: 0x000241C1
	public void OnDoubleClick()
	{
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x00025FC3 File Offset: 0x000241C3
	public void OnHover()
	{
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x00025FC5 File Offset: 0x000241C5
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return true;
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x00025FC8 File Offset: 0x000241C8
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x00025FCB File Offset: 0x000241CB
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x00025FCD File Offset: 0x000241CD
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x0400065E RID: 1630
	private static Dictionary<int, NPCSpawn> inactiveMap = new Dictionary<int, NPCSpawn>();

	// Token: 0x0400065F RID: 1631
	private static Dictionary<int, NPCSpawn> map = new Dictionary<int, NPCSpawn>();

	// Token: 0x04000660 RID: 1632
	public int ID;

	// Token: 0x04000661 RID: 1633
	public bool AutoSpawn = true;

	// Token: 0x04000662 RID: 1634
	public bool RandomSpawn;

	// Token: 0x04000663 RID: 1635
	public float RespawnTime = 30f;

	// Token: 0x04000664 RID: 1636
	public float DespawnTime = 6f;

	// Token: 0x04000665 RID: 1637
	public float AggroRadius = 6f;

	// Token: 0x04000666 RID: 1638
	public float LeashRadius = 50f;

	// Token: 0x04000667 RID: 1639
	public NPCPathingType MoveOverride;

	// Token: 0x04000668 RID: 1640
	public List<Transform> pathList;

	// Token: 0x04000669 RID: 1641
	public List<InteractionRequirement> Requirements = new List<InteractionRequirement>();

	// Token: 0x0400066A RID: 1642
	public List<InteractiveObject> InteractiveObjects = new List<InteractiveObject>();

	// Token: 0x0400066B RID: 1643
	public byte State;

	// Token: 0x0400066C RID: 1644
	public Transform HeadSpot;

	// Token: 0x0400066D RID: 1645
	public Transform CameraSpot;

	// Token: 0x02000930 RID: 2352
	[Serializable]
	public struct AnimationOverride
	{
		// Token: 0x04003C91 RID: 15505
		public string animationName;

		// Token: 0x04003C92 RID: 15506
		public string overrideName;
	}
}
