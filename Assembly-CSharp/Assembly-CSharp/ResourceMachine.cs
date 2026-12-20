using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x0200019E RID: 414
public class ResourceMachine : ClickMachine
{
	// Token: 0x060006CB RID: 1739 RVA: 0x00021804 File Offset: 0x0001FA04
	public override void Awake()
	{
		base.Awake();
		this.playerFish = new Dictionary<int, GameObject>();
		this.dropIDs = new List<int>();
		this.trigger = ((this.preferredInteractionCollider != null) ? this.preferredInteractionCollider : base.GetComponent<Collider>());
		if (this.trigger == null)
		{
			Debug.LogError("Resource Machine with ID " + this.ID.ToString() + " is missing a collider. Please add a collider in the map. A new sphere collider has been temporarily added.");
			this.trigger = (base.gameObject.AddComponent(typeof(SphereCollider)) as SphereCollider);
			this.trigger.isTrigger = true;
			(this.trigger as SphereCollider).radius = 5f;
			this.fallbackSphere = (this.trigger as SphereCollider);
		}
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x000218D0 File Offset: 0x0001FAD0
	public void RefreshTriggerCache()
	{
		Collider collider = (this.preferredInteractionCollider != null) ? this.preferredInteractionCollider : base.GetComponent<Collider>();
		if (collider == this.trigger)
		{
			return;
		}
		if (collider != null)
		{
			collider.enabled = (this.resourceNode != null && !this.isUsingResource);
		}
		if (this.fallbackSphere != null && collider != this.fallbackSphere)
		{
			this.fallbackSphere.enabled = false;
			UnityEngine.Object.Destroy(this.fallbackSphere);
			this.fallbackSphere = null;
		}
		this.trigger = collider;
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x00021973 File Offset: 0x0001FB73
	public override bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return !(this.resourceNode == null) && !this.isUsingResource && base.IsInteractable(raycastResult);
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x00021994 File Offset: 0x0001FB94
	public override void Init(ComMachine comMachine)
	{
		base.Init(comMachine);
		if (comMachine.HasResource)
		{
			this.SpawnNode(comMachine.TotalUsages, comMachine.Usages, comMachine.NodeID, comMachine.Rarity, comMachine.TradeSkillLevel, comMachine.JsonRequirements, comMachine.DropIDs);
		}
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x000219E0 File Offset: 0x0001FBE0
	public void Start()
	{
		if (this.resourceNode == null && this.trigger != null)
		{
			this.trigger.enabled = false;
		}
		this.me = Entities.Instance.me;
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x00021A1C File Offset: 0x0001FC1C
	public override void OnClick(Vector3 hitpoint)
	{
		if ((base.transform.position - this.me.wrapper.transform.position).magnitude <= Game.Max_Click_Distance)
		{
			this.me.TargetNode = this.resourceNode;
		}
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x00021A70 File Offset: 0x0001FC70
	public override void Trigger(bool checkRequirements)
	{
		if ((base.transform.position - this.me.wrapper.transform.position).magnitude > this.Distance)
		{
			return;
		}
		if (this.isUsingResource)
		{
			return;
		}
		if (!this.me.assetController.IsAssetLoadComplete)
		{
			this.SendMessageLoadingAsset();
			return;
		}
		this.item = Session.MyPlayerData.GetEquippedItem(this.equipItemSlot);
		if (this.item == null)
		{
			this.SendMessageIncorrectItemType();
			return;
		}
		if (this.item.GetTradeSkillPower() < this.power)
		{
			this.SendMessageItemPowerTooLow();
			return;
		}
		Effect effect = this.me.effects.FirstOrDefault((Effect p) => p.template.isTravelForm);
		if (effect != null)
		{
			Game.Instance.SendRequestEffectRemove(effect.ID);
			return;
		}
		if (!this.IsRequirementMet())
		{
			return;
		}
		AEC.getInstance().sendRequest(new RequestMachineResourceTrigger(this.ID));
		this.me.TurnTo(Vector3.Normalize(base.transform.position - Entities.Instance.me.wrapperTransform.position), 45f);
		this.isUsingResource = true;
		if (this.trigger != null)
		{
			this.trigger.enabled = false;
		}
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x00021BD4 File Offset: 0x0001FDD4
	public void DespawnNode()
	{
		if (Entities.Instance.me.TargetNode == this.resourceNode)
		{
			Entities.Instance.me.TargetNode = null;
		}
		if (this.resourceNode != null)
		{
			this.resourceNode.Destroy();
			this.resourceNode = null;
		}
		UnityEngine.Object.Destroy(this.node);
		this.node = null;
		if (this.trigger != null)
		{
			this.trigger.enabled = false;
		}
		this.dropIDs.Clear();
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x00021C64 File Offset: 0x0001FE64
	public void SpawnNode(int totalUsages, int usages, int nodeID, RarityType rarity, int tradeSkillLevel, string requirements, List<int> dropIDs)
	{
		if (this.node != null)
		{
			return;
		}
		this.tradeSkillLevel = tradeSkillLevel;
		this.power = tradeSkillLevel * 20;
		this.dropIDs.AddRange(dropIDs);
		this.LoadRequirements(requirements);
		string text;
		if (this.tradeSkillType == TradeSkillType.Fishing)
		{
			text = "TradeSkills/Prefabs/Fishing/" + Enum.GetName(typeof(RarityType), rarity);
		}
		else
		{
			text = string.Concat(new string[]
			{
				"TradeSkills/Prefabs/",
				Enum.GetName(typeof(TradeSkillType), this.tradeSkillType),
				"/Node",
				nodeID.ToString(),
				"/",
				Enum.GetName(typeof(RarityType), rarity)
			});
		}
		GameObject gameObject = Resources.Load(text) as GameObject;
		if (gameObject == null)
		{
			Debug.LogError("Resource node prefab not found! path: " + text);
			return;
		}
		this.node = base.gameObject.AddChild(gameObject);
		if (this.randomizeRotationY)
		{
			this.node.transform.rotation = this.node.transform.rotation * Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
		}
		this.resourceNode = this.node.GetComponent<ResourceNode>();
		if (this.resourceNode == null)
		{
			this.resourceNode = (this.node.AddComponent(typeof(ResourceNode)) as ResourceNode);
		}
		this.resourceNode.Init(this, totalUsages, usages);
		if (this.trigger != null)
		{
			this.trigger.enabled = true;
		}
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x00021E21 File Offset: 0x00020021
	public void CollectResource()
	{
		AEC.getInstance().sendRequest(new RequestMachineResourceCollect(this.ID, this.primaryItemID, this.rareItemID));
		base.StartCoroutine(this.StopUsingResource());
	}

	// Token: 0x060006D5 RID: 1749 RVA: 0x00021E51 File Offset: 0x00020051
	public void DropResource()
	{
		AEC.getInstance().sendRequest(new RequestMachineResourceDrop(this.ID));
		base.StartCoroutine(this.StopUsingResource());
	}

	// Token: 0x060006D6 RID: 1750 RVA: 0x00021E78 File Offset: 0x00020078
	public void Interrupt()
	{
		if (this.tradeSkillType == TradeSkillType.Fishing)
		{
			UIGame.Instance.fishing.Close();
			this.ReleaseFish(this.me.ID, true);
			this.DespawnBobber(this.me.ID, true);
		}
		TradeSkillCastBar.Instance.Hide();
		base.StartCoroutine(this.StopUsingResource());
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x00021ED7 File Offset: 0x000200D7
	public bool ContainsItem(int itemID)
	{
		return this.dropIDs.Contains(itemID);
	}

	// Token: 0x060006D8 RID: 1752 RVA: 0x00021EE5 File Offset: 0x000200E5
	public void UpdateUsage(int remainingUsages)
	{
		if (this.resourceNode != null)
		{
			this.resourceNode.UpdateUsage(remainingUsages);
		}
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x00021F01 File Offset: 0x00020101
	public void Channel(float time)
	{
		if (this.isUsingResource)
		{
			TradeSkillCastBar.Instance.Show(this.tradeSkillType, time);
		}
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x00021F1C File Offset: 0x0002011C
	public void Interact(int primaryItemID, int rareItemID, RarityType rarity)
	{
		if (this.isUsingResource)
		{
			TradeSkillCastBar.Instance.Hide();
			this.primaryItemID = primaryItemID;
			this.rareItemID = rareItemID;
			if (this.tradeSkillType == TradeSkillType.Fishing)
			{
				UIGame.Instance.fishing.Init(this, this.item.Rarity, rarity);
			}
		}
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x00021F70 File Offset: 0x00020170
	public void DespawnBobber(int playerID, bool immediate)
	{
		Player playerById = Entities.Instance.GetPlayerById(playerID);
		if (playerById != null)
		{
			playerById.DespawnBobber(immediate);
		}
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x00021F94 File Offset: 0x00020194
	public void SpawnBobber(int playerID)
	{
		Player playerById = Entities.Instance.GetPlayerById(playerID);
		if (playerById != null)
		{
			playerById.SpawnBobber();
		}
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x00021FB6 File Offset: 0x000201B6
	public void CatchFish(int playerID)
	{
		if (this.playerFish.ContainsKey(playerID))
		{
			base.StartCoroutine(this.RemoveFish(playerID, false));
			return;
		}
		this.DestroyFish(playerID);
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x00021FE0 File Offset: 0x000201E0
	public void HookFish(int playerID, RarityType rarity)
	{
		Player playerById = Entities.Instance.GetPlayerById(playerID);
		if (playerById != null)
		{
			this.DestroyFish(playerID);
			this.playerFish.Add(playerID, playerById.CastSpot.gameObject.AddChild(Resources.Load("TradeSkills/Prefabs/Fishing/" + Enum.GetName(typeof(RarityType), rarity) + "Fish") as GameObject));
			base.StartCoroutine(this.SpawnFish(playerID));
			return;
		}
		this.DestroyFish(playerID);
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x00022064 File Offset: 0x00020264
	public void ReleaseFish(int playerID, bool immediate)
	{
		if (this.playerFish.ContainsKey(playerID) && this.playerFish[playerID] != null)
		{
			this.playerFish[playerID].transform.SetParent(null);
			Animator componentInChildren = this.playerFish[playerID].GetComponentInChildren<Animator>();
			if (componentInChildren != null && componentInChildren.HasAnimatorState("fastswim"))
			{
				componentInChildren.CrossFadeInFixedTime("fastswim", 0.25f, -1, 0f);
			}
			base.StartCoroutine(this.UnhookFish(playerID));
			base.StartCoroutine(this.RemoveFish(playerID, immediate));
			return;
		}
		this.DestroyFish(playerID);
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x00022110 File Offset: 0x00020310
	private void DestroyFish(int playerID)
	{
		if (this.playerFish.ContainsKey(playerID))
		{
			UnityEngine.Object.Destroy(this.playerFish[playerID]);
			this.playerFish[playerID] = null;
			this.playerFish.Remove(playerID);
		}
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x0002214C File Offset: 0x0002034C
	protected override bool IsRequirementMet()
	{
		if (this.reqBitFlags.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData)))
		{
			Chat.Notify("You do not meet the requirements.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
			return false;
		}
		if (this.reqEquippedItems.Count > 0)
		{
			if (!this.reqEquippedItems.Exists((InteractionRequirement x) => x.IsRequirementMet(Session.MyPlayerData)))
			{
				Chat.Notify("You do not have the correct items equipped.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
				return false;
			}
		}
		if (this.reqItems.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData)))
		{
			Chat.Notify("You do not have the correct items in your inventory.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
			return false;
		}
		if (this.reqLevels.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData)))
		{
			Chat.Notify("You do not meet the level requirements.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
			return false;
		}
		if (this.reqQuests.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData)))
		{
			Chat.Notify("You do not meet the quest requirements.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
			return false;
		}
		if (this.reqWars.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData)))
		{
			Chat.Notify("The war requirements are not met yet.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
			return false;
		}
		return true;
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x000222FC File Offset: 0x000204FC
	protected override void LoadRequirements(string jsonRequirements)
	{
		base.LoadRequirements(jsonRequirements);
		this.reqBitFlags = (from x in this.Requirements
		where x is IABitFlagRequired
		select x).ToList<InteractionRequirement>();
		this.reqEquippedItems = (from x in this.Requirements
		where x is IAItemEquippedRequired
		select x).ToList<InteractionRequirement>();
		this.reqItems = (from x in this.Requirements
		where x is IAItemRequired
		select x).ToList<InteractionRequirement>();
		this.reqLevels = (from x in this.Requirements
		where x is IALevelRequired
		select x).ToList<InteractionRequirement>();
		this.reqQuests = (from x in this.Requirements
		where x is IAQuestRequired || x is IAQuestCompleted || x is IAQuestObjectiveRequired || x is IAWarProgressRequired
		select x).ToList<InteractionRequirement>();
		this.reqWars = (from x in this.Requirements
		where x is IAWarProgressRequired
		select x).ToList<InteractionRequirement>();
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x00022450 File Offset: 0x00020650
	private void SendMessageIncorrectItemType()
	{
		string text = "";
		ItemType itemType = this.itemType;
		if (itemType != ItemType.FishingRod)
		{
			if (itemType == ItemType.PickAxe)
			{
				text = "Requires a Mining Pickaxe equipped.";
			}
		}
		else
		{
			text = "Requires a Fishing Rod equipped.";
			if (Session.MyPlayerData.CurrentlyTrackedQuest != null && Session.MyPlayerData.CurrentlyTrackedQuest.ID == 4514 && !Session.MyPlayerData.HasItem(15046, 0))
			{
				text += " Talk to Reel to obtain a fishing rod!";
			}
			else if (Session.MyPlayerData.tradeSkillXP[TradeSkillType.Fishing] == 0 && Entities.Instance.me.tradeSkillLevel[TradeSkillType.Fishing] == 1)
			{
				text += " Talk to Faith in Battleon to learn how to fish!";
			}
		}
		Notification.ShowText(text, 3f);
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x00022510 File Offset: 0x00020710
	private void SendMessageItemPowerTooLow()
	{
		ItemType itemType = this.itemType;
		if (itemType == ItemType.FishingRod)
		{
			Chat.Notify("Requires a Fishing Power " + this.power.ToString() + " Rod or higher.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
			return;
		}
		if (itemType != ItemType.PickAxe)
		{
			return;
		}
		Chat.Notify("Requires a Mining Power " + this.power.ToString() + " Pickaxe or higher.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x00022584 File Offset: 0x00020784
	private void SendMessageLoadingAsset()
	{
		Chat.Notify("Your character is still loading.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x0002259B File Offset: 0x0002079B
	private IEnumerator StopUsingResource()
	{
		float elapsed = 0f;
		while (elapsed < 1.5f)
		{
			elapsed += Time.deltaTime;
			yield return null;
		}
		this.isUsingResource = false;
		if (this.trigger != null)
		{
			this.trigger.enabled = true;
		}
		yield break;
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x000225AA File Offset: 0x000207AA
	private IEnumerator RemoveFish(int playerID, bool immediate)
	{
		GameObject fish = this.playerFish[playerID];
		if (fish != null && !immediate)
		{
			fish.transform.localPosition = Vector3.zero;
			float elapsed = 0f;
			while (fish != null && elapsed < 1.825f)
			{
				elapsed += Time.deltaTime;
				yield return null;
			}
		}
		this.DestroyFish(playerID);
		yield break;
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x000225C7 File Offset: 0x000207C7
	private IEnumerator UnhookFish(int playerID)
	{
		GameObject fish = this.playerFish[playerID];
		if (fish != null)
		{
			Vector3 initialScale = fish.transform.lossyScale;
			float elapsed = 0f;
			while (fish != null && elapsed <= 1f)
			{
				fish.transform.Translate(base.transform.forward * 5f * Time.deltaTime);
				fish.transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, elapsed);
				elapsed += Time.deltaTime;
				yield return null;
			}
			if (fish == null)
			{
				this.DestroyFish(playerID);
			}
			initialScale = default(Vector3);
		}
		else
		{
			this.DestroyFish(playerID);
		}
		yield break;
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x000225DD File Offset: 0x000207DD
	private IEnumerator SpawnFish(int playerID)
	{
		GameObject fish = this.playerFish[playerID];
		if (fish != null)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(fish.transform.position, fish.transform.TransformDirection(Vector3.up), out raycastHit, 15f, 1 << Layers.WATER, QueryTriggerInteraction.Collide))
			{
				fish.transform.position += Vector3.up * (raycastHit.distance - 0.5f);
				fish.transform.localPosition += new Vector3(0f, 0f, 0.35f);
				Vector3 targetScale = fish.transform.localScale;
				float elapsed = 0f;
				while (fish != null && elapsed <= 1f)
				{
					fish.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, elapsed);
					elapsed += Time.deltaTime;
					yield return null;
				}
				if (fish == null)
				{
					this.DestroyFish(playerID);
				}
				targetScale = default(Vector3);
			}
			else
			{
				this.RemoveFish(playerID, true);
			}
		}
		else
		{
			this.DestroyFish(playerID);
		}
		yield break;
	}

	// Token: 0x04000592 RID: 1426
	private const float DegreeOfFreedom = 45f;

	// Token: 0x04000593 RID: 1427
	public bool randomizeRotationY;

	// Token: 0x04000594 RID: 1428
	public TradeSkillType tradeSkillType;

	// Token: 0x04000595 RID: 1429
	public ItemType itemType;

	// Token: 0x04000596 RID: 1430
	public int tradeSkillLevel;

	// Token: 0x04000597 RID: 1431
	public EquipItemSlot equipItemSlot;

	// Token: 0x04000598 RID: 1432
	public int power;

	// Token: 0x04000599 RID: 1433
	public int nodeID;

	// Token: 0x0400059A RID: 1434
	public List<InteractionRequirement> reqBitFlags;

	// Token: 0x0400059B RID: 1435
	public List<InteractionRequirement> reqEquippedItems;

	// Token: 0x0400059C RID: 1436
	public List<InteractionRequirement> reqItems;

	// Token: 0x0400059D RID: 1437
	public List<InteractionRequirement> reqLevels;

	// Token: 0x0400059E RID: 1438
	public List<InteractionRequirement> reqQuests;

	// Token: 0x0400059F RID: 1439
	public List<InteractionRequirement> reqWars;

	// Token: 0x040005A0 RID: 1440
	private Collider trigger;

	// Token: 0x040005A1 RID: 1441
	private SphereCollider fallbackSphere;

	// Token: 0x040005A2 RID: 1442
	private GameObject node;

	// Token: 0x040005A3 RID: 1443
	private InventoryItem item;

	// Token: 0x040005A4 RID: 1444
	private ResourceNode resourceNode;

	// Token: 0x040005A5 RID: 1445
	private bool isUsingResource;

	// Token: 0x040005A6 RID: 1446
	private int primaryItemID;

	// Token: 0x040005A7 RID: 1447
	private int rareItemID;

	// Token: 0x040005A8 RID: 1448
	private List<int> dropIDs;

	// Token: 0x040005A9 RID: 1449
	private Dictionary<int, GameObject> playerFish;

	// Token: 0x040005AA RID: 1450
	private Player me;
}
