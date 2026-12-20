using System;
using System.Collections.Generic;
using StatCurves;
using UnityEngine;

// Token: 0x02000337 RID: 823
public class ResourceNode : MonoBehaviour
{
	// Token: 0x06001C20 RID: 7200 RVA: 0x000AFEAC File Offset: 0x000AE0AC
	public void Init(ResourceMachine machine, int usagesTotal, int usages)
	{
		this.machine = machine;
		this.tradeSkill = machine.tradeSkillType;
		this.slot = machine.equipItemSlot;
		this.level = machine.tradeSkillLevel;
		this.power = machine.power;
		this.usagesTotal = usagesTotal;
		this.usages = usages;
		this.reqBitFlags = machine.reqBitFlags;
		this.reqEquippedItems = machine.reqEquippedItems;
		this.reqItems = machine.reqItems;
		this.reqLevels = machine.reqLevels;
		this.reqQuests = machine.reqQuests;
		this.reqWarProgress = machine.reqWars;
		if (this.tradeSkillRing != null)
		{
			this.module = this.sparklesColored.main;
			this.startColor = this.module.startColor;
			this.ringEnabled = this.tradeSkillRing.material;
			Entities.Instance.me.LevelUpdated += this.OnAction;
			Entities.Instance.me.TradeSkillLevelUpdated += this.OnTradeSkillLevelUp;
			Session.MyPlayerData.BitFlagUpdated += this.OnBitFlagUpdated;
			Session.MyPlayerData.ItemAdded += this.OnItem;
			Session.MyPlayerData.ItemEquipped += this.OnItem;
			Session.MyPlayerData.ItemRemoved += this.OnItem;
			Session.MyPlayerData.ItemUnequipped += this.OnItem;
			Session.MyPlayerData.ItemUpdated += this.OnItem;
			Session.MyPlayerData.QuestAdded += this.OnQuest;
			Session.MyPlayerData.QuestObjectiveUpdated += this.OnQuestUpdated;
			Session.MyPlayerData.QuestRemoved += this.OnQuest;
			Session.MyPlayerData.QuestStringUpdated += this.OnQuestUpdated;
			Session.MyPlayerData.QuestTurnedIn += this.OnQuest;
			Wars.WarsUpdated += this.OnAction;
			this.SetVisualState();
		}
	}

	// Token: 0x06001C21 RID: 7201 RVA: 0x000B00C9 File Offset: 0x000AE2C9
	public void Interact()
	{
		if (this.machine != null)
		{
			this.machine.Trigger(true);
		}
	}

	// Token: 0x06001C22 RID: 7202 RVA: 0x000B00E5 File Offset: 0x000AE2E5
	public void UpdateUsage(int remainingUsages)
	{
		this.usages = remainingUsages;
		Action usageUpdate = this.UsageUpdate;
		if (usageUpdate == null)
		{
			return;
		}
		usageUpdate();
	}

	// Token: 0x06001C23 RID: 7203 RVA: 0x000B0100 File Offset: 0x000AE300
	public void Destroy()
	{
		if (this.tradeSkillRing != null)
		{
			Entities.Instance.me.LevelUpdated -= this.OnAction;
			Entities.Instance.me.TradeSkillLevelUpdated -= this.OnTradeSkillLevelUp;
			Session.MyPlayerData.BitFlagUpdated -= this.OnBitFlagUpdated;
			Session.MyPlayerData.ItemAdded -= this.OnItem;
			Session.MyPlayerData.ItemEquipped -= this.OnItem;
			Session.MyPlayerData.ItemRemoved -= this.OnItem;
			Session.MyPlayerData.ItemUnequipped -= this.OnItem;
			Session.MyPlayerData.ItemUpdated -= this.OnItem;
			Session.MyPlayerData.QuestAdded -= this.OnQuest;
			Session.MyPlayerData.QuestObjectiveUpdated -= this.OnQuestUpdated;
			Session.MyPlayerData.QuestRemoved -= this.OnQuest;
			Session.MyPlayerData.QuestStringUpdated -= this.OnQuestUpdated;
			Session.MyPlayerData.QuestTurnedIn -= this.OnQuest;
			Wars.WarsUpdated -= this.OnAction;
		}
	}

	// Token: 0x06001C24 RID: 7204 RVA: 0x000B0258 File Offset: 0x000AE458
	public bool InCameraView()
	{
		Vector3 vector = Game.Instance.cam.WorldToViewportPoint(base.transform.position);
		return vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f;
	}

	// Token: 0x06001C25 RID: 7205 RVA: 0x000B02C3 File Offset: 0x000AE4C3
	private void OnAction()
	{
		this.SetVisualState();
	}

	// Token: 0x06001C26 RID: 7206 RVA: 0x000B02CB File Offset: 0x000AE4CB
	private void OnBitFlagUpdated(string name, byte value, bool set)
	{
		this.SetVisualState();
	}

	// Token: 0x06001C27 RID: 7207 RVA: 0x000B02D3 File Offset: 0x000AE4D3
	private void OnItem(InventoryItem item)
	{
		this.SetVisualState();
	}

	// Token: 0x06001C28 RID: 7208 RVA: 0x000B02DB File Offset: 0x000AE4DB
	private void OnQuestUpdated(int questIID, int questObjectiveID)
	{
		this.SetVisualState();
	}

	// Token: 0x06001C29 RID: 7209 RVA: 0x000B02E3 File Offset: 0x000AE4E3
	private void OnQuest(int id)
	{
		this.SetVisualState();
	}

	// Token: 0x06001C2A RID: 7210 RVA: 0x000B02EB File Offset: 0x000AE4EB
	private void OnTradeSkillLevelUp(TradeSkillType tradeSkill, int level)
	{
		this.SetVisualState();
	}

	// Token: 0x06001C2B RID: 7211 RVA: 0x000B02F4 File Offset: 0x000AE4F4
	private void SetVisualState()
	{
		if (this.tradeSkillRing != null)
		{
			InventoryItem equippedItem = Session.MyPlayerData.GetEquippedItem(this.slot);
			if (equippedItem == null)
			{
				if (Entities.Instance.me.tradeSkillLevel[this.tradeSkill] == 1 && Session.MyPlayerData.tradeSkillXP[this.tradeSkill] == 0)
				{
					this.ShowTradeSkillFXDisabled();
					return;
				}
				this.HideTradeSkillFX();
				return;
			}
			else
			{
				if (this.AreRequirementsMet(equippedItem))
				{
					this.ShowTradeSkillFXNormal();
					return;
				}
				this.ShowTradeSkillFXDisabled();
			}
		}
	}

	// Token: 0x06001C2C RID: 7212 RVA: 0x000B037B File Offset: 0x000AE57B
	private void HideTradeSkillFX()
	{
		this.sparklesColored.Stop();
		this.sparklesWhite.Stop();
		this.tradeSkillRing.gameObject.SetActive(false);
	}

	// Token: 0x06001C2D RID: 7213 RVA: 0x000B03A4 File Offset: 0x000AE5A4
	private void ShowTradeSkillFXDisabled()
	{
		this.sparklesColored.Play(true);
		this.sparklesWhite.Play();
		this.tradeSkillRing.gameObject.SetActive(true);
		this.tradeSkillRing.material = this.ringDisabled;
		this.module.startColor = Color.red;
	}

	// Token: 0x06001C2E RID: 7214 RVA: 0x000B0400 File Offset: 0x000AE600
	private void ShowTradeSkillFXNormal()
	{
		this.sparklesColored.Play();
		this.sparklesWhite.Play();
		this.tradeSkillRing.gameObject.SetActive(true);
		this.tradeSkillRing.material = this.ringEnabled;
		this.module.startColor = this.startColor;
	}

	// Token: 0x06001C2F RID: 7215 RVA: 0x000B0456 File Offset: 0x000AE656
	private bool AreRequirementsMet(InventoryItem item)
	{
		return this.CheckRequirements() && item.GetTradeSkillPower() >= this.power;
	}

	// Token: 0x06001C30 RID: 7216 RVA: 0x000B0474 File Offset: 0x000AE674
	private bool CheckRequirements()
	{
		if (this.reqBitFlags.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData)))
		{
			return false;
		}
		if (this.reqEquippedItems.Count > 0)
		{
			if (!this.reqEquippedItems.Exists((InteractionRequirement x) => x.IsRequirementMet(Session.MyPlayerData)))
			{
				return false;
			}
		}
		if (this.reqItems.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData)))
		{
			return false;
		}
		if (this.reqLevels.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData)))
		{
			return false;
		}
		if (this.reqQuests.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData)))
		{
			return false;
		}
		return !this.reqWarProgress.Exists((InteractionRequirement x) => !x.IsRequirementMet(Session.MyPlayerData));
	}

	// Token: 0x04001550 RID: 5456
	public Renderer tradeSkillRing;

	// Token: 0x04001551 RID: 5457
	public ParticleSystem sparklesColored;

	// Token: 0x04001552 RID: 5458
	public ParticleSystem sparklesWhite;

	// Token: 0x04001553 RID: 5459
	public Material ringDisabled;

	// Token: 0x04001554 RID: 5460
	private ParticleSystem.MainModule module;

	// Token: 0x04001555 RID: 5461
	private ParticleSystem.MinMaxGradient startColor;

	// Token: 0x04001556 RID: 5462
	private Material ringEnabled;

	// Token: 0x04001557 RID: 5463
	private ResourceMachine machine;

	// Token: 0x04001558 RID: 5464
	[HideInInspector]
	public TradeSkillType tradeSkill;

	// Token: 0x04001559 RID: 5465
	[HideInInspector]
	public EquipItemSlot slot;

	// Token: 0x0400155A RID: 5466
	[HideInInspector]
	public int usagesTotal;

	// Token: 0x0400155B RID: 5467
	[HideInInspector]
	public int usages;

	// Token: 0x0400155C RID: 5468
	[HideInInspector]
	public int level;

	// Token: 0x0400155D RID: 5469
	[HideInInspector]
	public int power;

	// Token: 0x0400155E RID: 5470
	[HideInInspector]
	private List<InteractionRequirement> reqBitFlags;

	// Token: 0x0400155F RID: 5471
	[HideInInspector]
	private List<InteractionRequirement> reqEquippedItems;

	// Token: 0x04001560 RID: 5472
	[HideInInspector]
	private List<InteractionRequirement> reqItems;

	// Token: 0x04001561 RID: 5473
	[HideInInspector]
	private List<InteractionRequirement> reqLevels;

	// Token: 0x04001562 RID: 5474
	[HideInInspector]
	private List<InteractionRequirement> reqQuests;

	// Token: 0x04001563 RID: 5475
	[HideInInspector]
	private List<InteractionRequirement> reqWarProgress;

	// Token: 0x04001564 RID: 5476
	public Action UsageUpdate;
}
