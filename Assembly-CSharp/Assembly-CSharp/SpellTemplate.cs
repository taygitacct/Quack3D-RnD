using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02000351 RID: 849
public class SpellTemplate : IUIItem
{
	// Token: 0x170003D6 RID: 982
	// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x000B3E03 File Offset: 0x000B2003
	[JsonIgnore]
	public List<SpellAction> descSpellActions
	{
		get
		{
			return this.descActions.Select(new Func<int, SpellAction>(this.GetActionById)).ToList<SpellAction>();
		}
	}

	// Token: 0x06001CE1 RID: 7393 RVA: 0x000B3E21 File Offset: 0x000B2021
	public int GetResourceCost(Entity entity)
	{
		if (entity is NPC)
		{
			return 0;
		}
		return Mathf.RoundToInt((float)this.resourceCost + this.resourceCostPercent * (float)CombatSolver.GetBaseResourceAmount(entity.resource));
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x000B3E4D File Offset: 0x000B204D
	public float GetChargeTime(Entity caster)
	{
		return this.chargeTime;
	}

	// Token: 0x06001CE3 RID: 7395 RVA: 0x000B3E55 File Offset: 0x000B2055
	public float GetCooldown()
	{
		if (this.isUlt)
		{
			return 0f;
		}
		return this.cooldown;
	}

	// Token: 0x06001CE4 RID: 7396 RVA: 0x000B3E6B File Offset: 0x000B206B
	public int GetAnimationPriority()
	{
		if (!this.isAA)
		{
			return 10;
		}
		return 10;
	}

	// Token: 0x170003D7 RID: 983
	// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x000B3E7A File Offset: 0x000B207A
	[JsonIgnore]
	public bool isHarmful
	{
		get
		{
			return this.GetStartingActions().All((SpellAction a) => a.isHarmful);
		}
	}

	// Token: 0x170003D8 RID: 984
	// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x000B3EA6 File Offset: 0x000B20A6
	[JsonIgnore]
	public bool isFriendly
	{
		get
		{
			return this.GetStartingActions().All((SpellAction a) => !a.isHarmful);
		}
	}

	// Token: 0x170003D9 RID: 985
	// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x000B3ED2 File Offset: 0x000B20D2
	public string Icon
	{
		get
		{
			return this.icon;
		}
	}

	// Token: 0x170003DA RID: 986
	// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x000B3EDC File Offset: 0x000B20DC
	[JsonIgnore]
	public string ToolTipText
	{
		get
		{
			int scaledClassRank = Entities.Instance.me.ScaledClassRank;
			int equippedClassID = Entities.Instance.me.EquippedClassID;
			int combo = Entities.Instance.me.comboState.Get(this.ID);
			if (scaledClassRank < this.reqClassRank)
			{
				return this.GetLockedDescription();
			}
			string text = this.GetBaseSpellDescription();
			foreach (SpellTemplate spellTemplate in SpellTemplates.GetOverrideSpells(this.ID, scaledClassRank, equippedClassID, combo))
			{
				text += spellTemplate.GetOverrideDescription();
			}
			if (Entities.Instance.me.effects.Any((Effect e) => e.template.ID == 100))
			{
				text = text.ToUpperInvariant();
				text = text.Replace(". ", "!! ");
				text = text.Replace(".[-]\n", "!![-]\n");
			}
			return text;
		}
	}

	// Token: 0x06001CE9 RID: 7401 RVA: 0x000B3FF4 File Offset: 0x000B21F4
	public string GetDescriptionForItem(int level)
	{
		string text = this.GetBaseSpellInfo();
		foreach (SpellEffect spellEffect in this.descSpellActions.SelectMany((SpellAction action) => action.spellEffects))
		{
			text += spellEffect.effectT.GetBaseEffectInfo(level);
		}
		return text;
	}

	// Token: 0x06001CEA RID: 7402 RVA: 0x000B407C File Offset: 0x000B227C
	public string GetDescriptionForItemWithoutBaseSpellInfo(int level)
	{
		string text = "";
		foreach (SpellEffect spellEffect in this.descSpellActions.SelectMany((SpellAction action) => action.spellEffects))
		{
			text += spellEffect.effectT.GetBaseEffectInfo(level);
		}
		return text;
	}

	// Token: 0x06001CEB RID: 7403 RVA: 0x000B4100 File Offset: 0x000B2300
	public bool IsAoeHarmful(SpellAction aoeAction)
	{
		if (aoeAction.makesAura)
		{
			return aoeAction.aura.actionIDs.All((int id) => this.GetActionById(id).isHarmful);
		}
		return aoeAction.isHarmful;
	}

	// Token: 0x06001CEC RID: 7404 RVA: 0x000B4130 File Offset: 0x000B2330
	private string GetLockedDescription()
	{
		string text = "[892800]" + this.name + "[-]";
		text = text + "\n[000000]" + this.desc + "[-]";
		return string.Concat(new string[]
		{
			text,
			"\n[FF0707]Unlocked at ",
			Entities.Instance.me.CombatClass.Name,
			" Rank ",
			this.reqClassRank.ToString(),
			"[-]"
		});
	}

	// Token: 0x06001CED RID: 7405 RVA: 0x000B41B8 File Offset: 0x000B23B8
	private string GetBaseSpellDescription()
	{
		int scaledClassRank = Entities.Instance.me.ScaledClassRank;
		int equippedClassID = Entities.Instance.me.EquippedClassID;
		int combo = Entities.Instance.me.comboState.Get(this.ID);
		SpellTemplate spellTemplate = SpellTemplates.Get(this.ID, null, scaledClassRank, equippedClassID, combo);
		string text = "[892800]" + spellTemplate.name + "[-]";
		text = text + "\n[000000]" + spellTemplate.desc + "[-]";
		text += this.GetBaseSpellInfo();
		List<SpellAction> overrideActions = this.GetOverrideActions(scaledClassRank);
		foreach (SpellAction spellAction in this.descSpellActions.Except(overrideActions))
		{
			foreach (SpellEffect effect in spellAction.spellEffects)
			{
				text += this.GetSpellEffectDescription(effect);
			}
		}
		return text;
	}

	// Token: 0x06001CEE RID: 7406 RVA: 0x000B42EC File Offset: 0x000B24EC
	private string GetBaseSpellInfo()
	{
		string text = "";
		List<SpellAction> list = this.baseActions.Intersect(this.descSpellActions).ToList<SpellAction>();
		switch (this.descType)
		{
		case SpellTemplate.DescriptionType.Sum:
		{
			float damageMult = list.Sum(new Func<SpellAction, float>(this.GetDamageMult));
			bool isHarmful = true;
			if (list.Count > 0)
			{
				isHarmful = (list[0].makesAura ? this.GetActionById(list[0].aura.actionIDs.First<int>()).isHarmful : list[0].isHarmful);
			}
			text += this.GetPowerDescription(damageMult, isHarmful);
			goto IL_11B;
		}
		case SpellTemplate.DescriptionType.Separate:
			using (List<SpellAction>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SpellAction spellAction = enumerator.Current;
					text += this.GetPowerDescription(this.GetDamageMult(spellAction), spellAction.isHarmful);
				}
				goto IL_11B;
			}
			break;
		case SpellTemplate.DescriptionType.First:
			break;
		default:
			goto IL_11B;
		}
		SpellAction spellAction2 = list.First<SpellAction>();
		text += this.GetPowerDescription(this.GetDamageMult(spellAction2), spellAction2.isHarmful);
		IL_11B:
		Entity me = Entities.Instance.me;
		SpellAction spellAction3 = list.FirstOrDefault((SpellAction a) => a.aura != null);
		if (spellAction3 != null)
		{
			text = text + "\n[892800]Duration: [-][D73D00]" + ArtixString.FormatDuration(spellAction3.aura.duration) + "[-]";
		}
		SpellAction spellAction4 = list.FirstOrDefault((SpellAction a) => a.channel != null);
		if (spellAction4 != null)
		{
			text = text + "\n[892800]Duration: [-][D73D00]" + spellAction4.channel.duration.ToString() + "s[-]";
		}
		int num = this.GetResourceCost(me);
		if (num > 0)
		{
			string resourceString = me.CombatClass.GetResourceString(num);
			string text2 = InterfaceColors.Resource.GetTextColor(me.resource).ToBBCode();
			text = string.Concat(new string[]
			{
				text,
				"\n[892800]Cost: [-]",
				text2,
				num.ToString(),
				" ",
				resourceString,
				"[-]"
			});
		}
		if (this.chargeTime > 0f && !this.hideCastBar)
		{
			string str = (this.chargeTime * me.CastSpeed).ToString("0.##");
			text = text + "\n[892800]Cast Time: [-][D73D00]" + str + "s[-]";
		}
		if (this.GetCooldown() > 0f)
		{
			float seconds = this.isAA ? (this.GetCooldown() * me.AASpeed) : this.GetCooldown();
			text = text + "\n[892800]Cooldown: [-][D73D00]" + ArtixString.FormatDuration(seconds) + "[-]";
		}
		return text;
	}

	// Token: 0x06001CEF RID: 7407 RVA: 0x000B45BC File Offset: 0x000B27BC
	private string GetPowerDescription(float damageMult, bool isHarmful)
	{
		string text = "";
		if (damageMult > 0f)
		{
			if (isHarmful)
			{
				text = text + "\n[892800]Attack Power: [-][D73D00]" + (damageMult * 100f).ToString() + "%[-]";
			}
			else
			{
				text = text + "\n[892800]Heal Power: [-][077007]" + (damageMult * 100f).ToString() + "%[-]";
			}
		}
		return text;
	}

	// Token: 0x06001CF0 RID: 7408 RVA: 0x000B4620 File Offset: 0x000B2820
	private float GetDamageMult(SpellAction action)
	{
		float num = 0f;
		AuraTemplate auraThatTriggersAction = this.GetAuraThatTriggersAction(action);
		int channelTicksWithAction = this.GetChannelTicksWithAction(action);
		if (auraThatTriggersAction != null)
		{
			num += action.damageMult * (float)auraThatTriggersAction.tickCount;
		}
		else if (channelTicksWithAction > 0)
		{
			num += action.damageMult * (float)channelTicksWithAction;
		}
		else
		{
			num = action.damageMult;
		}
		return num;
	}

	// Token: 0x06001CF1 RID: 7409 RVA: 0x000B4674 File Offset: 0x000B2874
	private AuraTemplate GetAuraThatTriggersAction(SpellAction action)
	{
		SpellAction spellAction = this.spellActions.FirstOrDefault((SpellAction a) => a.aura != null && a.aura.actionIDs.Contains(action.ID));
		if (spellAction == null)
		{
			return null;
		}
		return spellAction.aura;
	}

	// Token: 0x06001CF2 RID: 7410 RVA: 0x000B46B0 File Offset: 0x000B28B0
	private int GetChannelTicksWithAction(SpellAction action)
	{
		int num = 0;
		Func<int, bool> <>9__1;
		foreach (SpellAction spellAction in from a in this.descSpellActions
		where a.channel != null && a.channel.tickCount > 0
		select a)
		{
			foreach (int[] array in spellAction.channel.tickActionIDs)
			{
				int num2 = num;
				IEnumerable<int> source = array;
				Func<int, bool> predicate;
				if ((predicate = <>9__1) == null)
				{
					predicate = (<>9__1 = ((int id) => id == action.ID));
				}
				num = num2 + source.Count(predicate);
			}
		}
		return num;
	}

	// Token: 0x06001CF3 RID: 7411 RVA: 0x000B4778 File Offset: 0x000B2978
	private string GetOverrideDescription()
	{
		SpellUpgrade overrideUpgrade = this.spellUpgrades.FirstOrDefault((SpellUpgrade u) => u.isSpellOverride);
		if (overrideUpgrade == null)
		{
			return "";
		}
		SpellAction spellAction = (from a in this.spellActions
		where a.effectReq != null
		select a).FirstOrDefault((SpellAction a) => a.effectReq.effectID == overrideUpgrade.reqEffectID);
		if (spellAction == null)
		{
			return "";
		}
		Entity me = Entities.Instance.me;
		string text = "\n[000000]________________________[-]";
		text = text + "\n[892800]" + this.name + "[-]";
		text = text + "\n[000000]" + this.desc + "[-]";
		text += this.GetPowerDescription(spellAction.damageMult, spellAction.isHarmful);
		SpellTemplate baseSpell = SpellTemplates.GetBaseSpell(this.ID);
		int num = this.GetResourceCost(me);
		if (num > 0 && num != baseSpell.GetResourceCost(me))
		{
			string resourceString = me.CombatClass.GetResourceString(num);
			string text2 = InterfaceColors.Resource.GetTextColor(me.resource).ToBBCode();
			text = string.Concat(new string[]
			{
				text,
				"\n[892800]Cost: [-]",
				text2,
				num.ToString(),
				" ",
				resourceString,
				"[-]"
			});
		}
		if (this.chargeTime > 0f && !this.hideCastBar && this.chargeTime != baseSpell.chargeTime)
		{
			string str = (this.chargeTime * me.CastSpeed).ToString("0.##");
			text = text + "\n[892800]Cast Time: [-][D73D00]" + str + "s[-]";
		}
		if (this.GetCooldown() != baseSpell.GetCooldown())
		{
			float seconds = this.isAA ? (this.GetCooldown() * me.AASpeed) : this.GetCooldown();
			text = text + "\n[892800]Cooldown: [-][D73D00]" + ArtixString.FormatDuration(seconds) + "[-]";
		}
		foreach (SpellEffect effect in spellAction.spellEffects)
		{
			text += this.GetSpellEffectDescription(effect);
		}
		return text;
	}

	// Token: 0x06001CF4 RID: 7412 RVA: 0x000B49D8 File Offset: 0x000B2BD8
	private string GetSpellEffectDescription(SpellEffect effect)
	{
		if (effect.hideDesc)
		{
			return "";
		}
		EffectTemplate effectT = effect.effectT;
		if (effectT == null)
		{
			return "";
		}
		return "\n\n" + effectT.GetDescription();
	}

	// Token: 0x06001CF5 RID: 7413 RVA: 0x000B4A14 File Offset: 0x000B2C14
	public SpellAction GetActionById(int spellActionId)
	{
		return this.spellActions.FirstOrDefault((SpellAction action) => action.ID == spellActionId);
	}

	// Token: 0x06001CF6 RID: 7414 RVA: 0x000B4A45 File Offset: 0x000B2C45
	public List<SpellAction> GetStartingActions()
	{
		return this.startActions.Distinct<int>().Select(new Func<int, SpellAction>(this.GetActionById)).ToList<SpellAction>();
	}

	// Token: 0x06001CF7 RID: 7415 RVA: 0x000B4A68 File Offset: 0x000B2C68
	public List<SpellAction> GetParentActions(SpellAction action)
	{
		return (from a in this.spellActions
		where a.chainedActionIDs.Contains(action.ID)
		select a).ToList<SpellAction>();
	}

	// Token: 0x170003DB RID: 987
	// (get) Token: 0x06001CF8 RID: 7416 RVA: 0x000B4A9E File Offset: 0x000B2C9E
	[JsonIgnore]
	public SpellAction primaryAction
	{
		get
		{
			return this.GetStartingActions().First<SpellAction>();
		}
	}

	// Token: 0x170003DC RID: 988
	// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x000B4AAC File Offset: 0x000B2CAC
	[JsonIgnore]
	public List<SpellAction> baseActions
	{
		get
		{
			List<SpellAction> list = new List<SpellAction>();
			SpellAction[] array = this.spellActions;
			for (int i = 0; i < array.Length; i++)
			{
				SpellAction action = array[i];
				if (action.effectReq == null || this.spellUpgrades.All((SpellUpgrade upgrade) => upgrade.reqEffectID != action.effectReq.effectID))
				{
					list.Add(action);
				}
			}
			return list;
		}
	}

	// Token: 0x06001CFA RID: 7418 RVA: 0x000B4B18 File Offset: 0x000B2D18
	private List<SpellAction> GetOverrideActions(int classRank)
	{
		List<int> overrideEffects = SpellTemplates.GetOverrideEffectIDs(this.ID, classRank);
		if (overrideEffects.Count == 0)
		{
			return new List<SpellAction>();
		}
		return (from a in this.spellActions
		where a.effectReq != null && overrideEffects.Contains(a.effectReq.effectID)
		select a).ToList<SpellAction>();
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x000B4B6C File Offset: 0x000B2D6C
	public SpellAction GetFirstCastableAction(Entity caster)
	{
		foreach (SpellAction spellAction in this.GetStartingActions())
		{
			if (spellAction.IsCastable(caster))
			{
				return spellAction;
			}
		}
		return null;
	}

	// Token: 0x06001CFC RID: 7420 RVA: 0x000B4BC8 File Offset: 0x000B2DC8
	public List<SpellAction> GetCastableActions(Entity caster)
	{
		List<SpellAction> list = new List<SpellAction>();
		Queue<SpellAction> queue = new Queue<SpellAction>();
		using (List<SpellAction>.Enumerator enumerator = this.GetStartingActions().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SpellAction spellAction = enumerator.Current;
				if (spellAction.IsCastable(caster))
				{
					queue.Enqueue(spellAction);
					if (spellAction.stopIfReqsMet)
					{
						break;
					}
				}
			}
			goto IL_B4;
		}
		IL_55:
		SpellAction spellAction2 = queue.Dequeue();
		list.Add(spellAction2);
		foreach (SpellAction spellAction3 in this.GetChainedActions(spellAction2))
		{
			if (spellAction3.IsCastable(caster))
			{
				queue.Enqueue(spellAction3);
				if (spellAction3.stopIfReqsMet)
				{
					break;
				}
			}
		}
		IL_B4:
		if (queue.Count <= 0)
		{
			return list;
		}
		goto IL_55;
	}

	// Token: 0x06001CFD RID: 7421 RVA: 0x000B4CB0 File Offset: 0x000B2EB0
	public SpellAction GetCastableRootAction(SpellAction spellAction, Entity caster)
	{
		while (!this.GetStartingActions().Contains(spellAction))
		{
			spellAction = this.spellActions.FirstOrDefault((SpellAction a) => a.IsCastable(caster) && a.chainedActionIDs.Contains(spellAction.ID));
			if (spellAction == null)
			{
				return null;
			}
		}
		return spellAction;
	}

	// Token: 0x06001CFE RID: 7422 RVA: 0x000B4D14 File Offset: 0x000B2F14
	public SpellAction GetFirstAction(Entity caster, List<ComEntityUpdate> updates)
	{
		int num = int.MaxValue;
		foreach (ComEntityUpdate comEntityUpdate in from x in updates
		where x.SpellID == this.ID
		select x)
		{
			if (comEntityUpdate.spellActionId > 0 && comEntityUpdate.spellActionId < num)
			{
				num = comEntityUpdate.spellActionId;
			}
		}
		if (num == 2147483647)
		{
			SpellAction firstCastableAction = this.GetFirstCastableAction(caster);
			num = ((firstCastableAction != null) ? firstCastableAction.ID : this.primaryAction.ID);
		}
		return this.GetActionById(num);
	}

	// Token: 0x06001CFF RID: 7423 RVA: 0x000B4DB4 File Offset: 0x000B2FB4
	public List<SpellAction> GetChainedActions(SpellAction action)
	{
		return action.chainedActionIDs.Select(new Func<int, SpellAction>(this.GetActionById)).ToList<SpellAction>();
	}

	// Token: 0x06001D00 RID: 7424 RVA: 0x000B4DD4 File Offset: 0x000B2FD4
	public bool HasHybridTargets(Entity caster)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (SpellAction spellAction in this.GetStartingActions())
		{
			if (spellAction.IsCastable(caster))
			{
				if (spellAction.isHarmful)
				{
					flag = true;
				}
				else
				{
					flag2 = true;
				}
			}
		}
		return flag && flag2;
	}

	// Token: 0x06001D01 RID: 7425 RVA: 0x000B4E40 File Offset: 0x000B3040
	public Entity GetAoeSource(SpellAction spellAction, Entity caster, Entity target)
	{
		if (target == null || this.GetStartingActions().Contains(spellAction) || spellAction.casterAlwaysAoeSource)
		{
			return caster;
		}
		return target;
	}

	// Token: 0x0400160B RID: 5643
	public int ID;

	// Token: 0x0400160C RID: 5644
	public string name;

	// Token: 0x0400160D RID: 5645
	public string icon;

	// Token: 0x0400160E RID: 5646
	public bool isAA;

	// Token: 0x0400160F RID: 5647
	public bool isUlt;

	// Token: 0x04001610 RID: 5648
	public bool isPvpAction;

	// Token: 0x04001611 RID: 5649
	public bool isBaseAction;

	// Token: 0x04001612 RID: 5650
	public bool canUseInCombat = true;

	// Token: 0x04001613 RID: 5651
	public bool canUseDuringCC;

	// Token: 0x04001614 RID: 5652
	public bool requireTarget;

	// Token: 0x04001615 RID: 5653
	public bool showOnParty;

	// Token: 0x04001616 RID: 5654
	public SpellAction[] spellActions = new SpellAction[0];

	// Token: 0x04001617 RID: 5655
	public int[] startActions = new int[]
	{
		1
	};

	// Token: 0x04001618 RID: 5656
	public string desc = "No Description Available";

	// Token: 0x04001619 RID: 5657
	public int[] descActions = new int[]
	{
		1
	};

	// Token: 0x0400161A RID: 5658
	public SpellTemplate.DescriptionType descType;

	// Token: 0x0400161B RID: 5659
	public int reqClassRank;

	// Token: 0x0400161C RID: 5660
	public List<SpellUpgrade> spellUpgrades = new List<SpellUpgrade>();

	// Token: 0x0400161D RID: 5661
	public float resourceCostPercent;

	// Token: 0x0400161E RID: 5662
	public int resourceCost;

	// Token: 0x0400161F RID: 5663
	public float cooldown;

	// Token: 0x04001620 RID: 5664
	public bool isOnGCD = true;

	// Token: 0x04001621 RID: 5665
	public string[] chargeAnims = new string[0];

	// Token: 0x04001622 RID: 5666
	public string chargeFX;

	// Token: 0x04001623 RID: 5667
	public string chargeSFX;

	// Token: 0x04001624 RID: 5668
	public float chargeTime;

	// Token: 0x04001625 RID: 5669
	public bool hideCastBar;

	// Token: 0x04001626 RID: 5670
	public bool hideCastSpotFX;

	// Token: 0x04001627 RID: 5671
	public string casterFX;

	// Token: 0x04001628 RID: 5672
	public string targetFX;

	// Token: 0x04001629 RID: 5673
	public string castSFX;

	// Token: 0x0400162A RID: 5674
	public bool impactOnCast;

	// Token: 0x0400162B RID: 5675
	public string[] anims = new string[0];

	// Token: 0x0400162C RID: 5676
	public string[] animsAlt = new string[0];

	// Token: 0x0400162D RID: 5677
	public string[] animsRepeat = new string[0];

	// Token: 0x0400162E RID: 5678
	public bool blockMove;

	// Token: 0x0400162F RID: 5679
	public int heroicSkillBadgeID;

	// Token: 0x04001630 RID: 5680
	public bool castInTravelMode;

	// Token: 0x04001631 RID: 5681
	public int altSpellID;

	// Token: 0x04001632 RID: 5682
	public int reloadSpellID;

	// Token: 0x02000B22 RID: 2850
	public enum DescriptionType
	{
		// Token: 0x040044B9 RID: 17593
		Sum,
		// Token: 0x040044BA RID: 17594
		Separate,
		// Token: 0x040044BB RID: 17595
		First
	}
}
