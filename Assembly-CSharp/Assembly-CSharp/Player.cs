using System;
using System.Collections.Generic;
using Assets.Scripts.Game;
using StatCurves;
using UnityEngine;

// Token: 0x02000329 RID: 809
public class Player : Entity
{
	// Token: 0x170003A7 RID: 935
	// (get) Token: 0x06001BDB RID: 7131 RVA: 0x000AE838 File Offset: 0x000ACA38
	// (set) Token: 0x06001BDC RID: 7132 RVA: 0x000AE840 File Offset: 0x000ACA40
	public NPC InteractingNPC
	{
		get
		{
			return this.interactingNPC;
		}
		set
		{
			this.interactingNPC = value;
			Session.MyPlayerData.UpdateInteractingNPC(this.interactingNPC);
		}
	}

	// Token: 0x170003A8 RID: 936
	// (get) Token: 0x06001BDD RID: 7133 RVA: 0x000AE859 File Offset: 0x000ACA59
	public bool IsInGuild
	{
		get
		{
			return this.guildID > 0;
		}
	}

	// Token: 0x1400008A RID: 138
	// (add) Token: 0x06001BDE RID: 7134 RVA: 0x000AE864 File Offset: 0x000ACA64
	// (remove) Token: 0x06001BDF RID: 7135 RVA: 0x000AE89C File Offset: 0x000ACA9C
	public event Action<TradeSkillType, int> TradeSkillLevelUpdated;

	// Token: 0x06001BE0 RID: 7136 RVA: 0x000AE8D1 File Offset: 0x000ACAD1
	public Player()
	{
	}

	// Token: 0x06001BE1 RID: 7137 RVA: 0x000AE8F8 File Offset: 0x000ACAF8
	public Player(ComEntity comEntity) : base(comEntity)
	{
		this.type = Entity.Type.Player;
		this.DuelOpponentID = comEntity.duelOpponentID;
		this.IsGuardian = comEntity.IsGuardian;
		base.CheckPvpState();
	}

	// Token: 0x06001BE2 RID: 7138 RVA: 0x000AE950 File Offset: 0x000ACB50
	public override void ComSync(ComEntity comEntity)
	{
		base.ComSync(comEntity);
		this.spectateLocked = comEntity.spectateLock;
		this.tradeSkillLevel = comEntity.tradeSkillLevel;
		this.guildID = comEntity.guildID;
		this.guildTag = comEntity.guildTag;
		this.guildName = comEntity.guildName;
	}

	// Token: 0x170003A9 RID: 937
	// (get) Token: 0x06001BE3 RID: 7139 RVA: 0x000AE9A0 File Offset: 0x000ACBA0
	public override string ClassIcon
	{
		get
		{
			if (base.CombatClass != null)
			{
				return base.CombatClass.Icon;
			}
			return "Ico_Warrior_64";
		}
	}

	// Token: 0x06001BE4 RID: 7140 RVA: 0x000AE9BC File Offset: 0x000ACBBC
	protected override string GetChargeAnimationBySpell(SpellTemplate spellT, SpellAction spellAction)
	{
		string elementOfList = ArtixRandom.GetElementOfList<string>(spellAction.chargeAnimsOverride);
		if (!string.IsNullOrEmpty(elementOfList))
		{
			return elementOfList;
		}
		string elementOfList2 = ArtixRandom.GetElementOfList<string>(spellT.chargeAnims);
		if (!string.IsNullOrEmpty(elementOfList2))
		{
			return elementOfList2;
		}
		return "2H_ChargeLong";
	}

	// Token: 0x06001BE5 RID: 7141 RVA: 0x000AE9FC File Offset: 0x000ACBFC
	protected override List<string> GetSpellAnimations(SpellTemplate spellT, SpellAction spellAction)
	{
		string[] collection;
		if (spellAction.animsOverride.Length != 0)
		{
			collection = spellAction.animsOverride;
		}
		else if (base.ShouldSpellUseRepeatAnim(spellT))
		{
			collection = spellT.animsRepeat;
		}
		else
		{
			collection = (base.ShouldSpellUseAltAnim(spellT) ? spellT.animsAlt : spellT.anims);
		}
		return new List<string>(collection);
	}

	// Token: 0x06001BE6 RID: 7142 RVA: 0x000AEA4B File Offset: 0x000ACC4B
	public void EnableControl()
	{
		if (this.entitycontroller != null)
		{
			this.entitycontroller.enabled = true;
			base.wrapper.GetComponent<CharacterController>().enabled = true;
			this.moveController.enabled = true;
		}
	}

	// Token: 0x06001BE7 RID: 7143 RVA: 0x000AEA84 File Offset: 0x000ACC84
	public void DisableControl()
	{
		base.InterruptKeyframeSpell();
		if (this.entitycontroller != null)
		{
			this.entitycontroller.ResetAnimation();
			this.entitycontroller.StopDash();
			this.entitycontroller.enabled = false;
			base.wrapper.GetComponent<CharacterController>().enabled = false;
			this.moveController.enabled = false;
		}
	}

	// Token: 0x06001BE8 RID: 7144 RVA: 0x000AEAE4 File Offset: 0x000ACCE4
	public void Respawn(ComEntity comEntity)
	{
		this.position = new Vector3(comEntity.posX, comEntity.posY, comEntity.posZ);
		this.rotation = Quaternion.Euler(new Vector3(0f, (float)((int)comEntity.rotY), 0f));
		this.statsBaseline.SetValues(comEntity.statsBaseline);
		this.statsCurrent.SetValues(comEntity.statsCurrent);
		base.MarkAllStatsSynced(comEntity.seq);
		if (comEntity.resists != null)
		{
			this.resists.SetValues(comEntity.resists);
		}
		this.isPvPFlagged = comEntity.isPvPFlagged;
		base.visualState = comEntity.state;
		base.serverState = comEntity.state;
		this.react = comEntity.react;
		this.stateEmote = comEntity.stateEmote;
		this.statusMap = comEntity.statusMap;
		this.spellCastData = comEntity.spellCastData;
		this.IsSheathed = comEntity.IsSheathed;
		base.SyncServerEffects(comEntity);
		if (this.effects != null)
		{
			for (int i = this.effects.Count - 1; i >= 0; i--)
			{
				base.RemoveEffect(this.effects[i]);
			}
		}
		if (comEntity.effects != null)
		{
			for (int j = comEntity.effects.Count - 1; j >= 0; j--)
			{
				base.AddEffect(new Effect(comEntity.effects[j]));
			}
		}
		if (base.wrapper != null)
		{
			base.wrapper.transform.SetPositionAndRotation(this.position, this.rotation);
			this.entitycontroller.ResetAnimation();
			this.entitycontroller.StopDash();
			this.moveController.Stop();
			this.moveController.enabled = true;
			AudioManager.PlaySfx(new AudioClipSettings("UI_RespawnOrTeleport", AudioClipSettings.CombatSfxType(base.isMe), 0f, null, base.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
		}
		base.OnStatUpdate();
		base.OnRespawn();
	}

	// Token: 0x06001BE9 RID: 7145 RVA: 0x000AECF4 File Offset: 0x000ACEF4
	public override Color32 GetNamePlateColor()
	{
		Player me = Entities.Instance.me;
		if (base.visualState == Entity.State.Dead)
		{
			return Color.gray;
		}
		if (this.type != Entity.Type.Player || this.CanAttack(me))
		{
			return this.GetReactionColor(me);
		}
		if (PartyManager.IsMember(this.ID))
		{
			return InterfaceColors.EntityReaction.Party;
		}
		if (Session.MyPlayerData.IsFriendsWith(this.name))
		{
			return InterfaceColors.EntityReaction.Friend;
		}
		if (!base.isMe && this.IsInGuild && this.guildID == me.guildID)
		{
			return InterfaceColors.EntityReaction.Guild;
		}
		return InterfaceColors.Names.GetColor(base.AccessLevel);
	}

	// Token: 0x06001BEA RID: 7146 RVA: 0x000AED94 File Offset: 0x000ACF94
	public string ScrubText(string str)
	{
		string text = str;
		if (!string.IsNullOrEmpty(text))
		{
			bool flag = this.baseAsset.gender == "M";
			if (text.Contains("@name"))
			{
				text = text.Replace("@name", this.name);
			}
			if (text.Contains("@NAME"))
			{
				text = text.Replace("@NAME", this.name.ToUpper());
			}
			if (text.Contains("@hers"))
			{
				text = text.Replace("@hers", flag ? "his" : "hers");
			}
			if (text.Contains("@Hers"))
			{
				text = text.Replace("@Hers", flag ? "His" : "Hers");
			}
			if (text.Contains("@he"))
			{
				text = text.Replace("@he", flag ? "he" : "she");
			}
			if (text.Contains("@He"))
			{
				text = text.Replace("@He", flag ? "He" : "She");
			}
			if (text.Contains("@him"))
			{
				text = text.Replace("@him", flag ? "him" : "her");
			}
			if (text.Contains("@Him"))
			{
				text = text.Replace("@Him", flag ? "Him" : "Her");
			}
			if (text.Contains("@his"))
			{
				text = text.Replace("@his", flag ? "his" : "her");
			}
			if (text.Contains("@His"))
			{
				text = text.Replace("@His", flag ? "His" : "Her");
			}
			if (text.Contains("@self"))
			{
				text = text.Replace("@self", flag ? "himself" : "herself");
			}
			if (text.Contains("@Self"))
			{
				text = text.Replace("@Self", flag ? "Himself" : "Herself");
			}
			if (text.Contains("@title"))
			{
				text = text.Replace("@title", this.TitleName);
			}
			if (text.Contains("@gold"))
			{
				text = text.Replace("@gold", Session.MyPlayerData.Gold.ToString("n0"));
			}
			if (text.Contains("@class"))
			{
				text = text.Replace("@class", base.CombatClass.Name);
			}
			if (text.Contains("@level"))
			{
				text = text.Replace("@level", base.Level.ToString());
			}
			if (text.Contains("@nextlevelxp"))
			{
				text = text.Replace("@nextlevelxp", Session.MyPlayerData.XPToLevel.ToString("n0"));
			}
			if (text.Contains("@xp"))
			{
				text = text.Replace("@xp", Session.MyPlayerData.XP.ToString("n0"));
			}
			if (text.Contains("@guild"))
			{
				text = text.Replace("@guild", Session.MyPlayerData.Guild.name);
			}
		}
		return text;
	}

	// Token: 0x06001BEB RID: 7147 RVA: 0x000AF0B1 File Offset: 0x000AD2B1
	public override int GetExpectedStatAt(int level)
	{
		return Mathf.CeilToInt(GameCurves.GetStatCurve((float)level));
	}

	// Token: 0x06001BEC RID: 7148 RVA: 0x000AF0C0 File Offset: 0x000AD2C0
	public override int CalculateDisplayStat(Stat stat)
	{
		if (stat == Stat.MaxResource)
		{
			return Mathf.CeilToInt(this.statsCurrent[stat]);
		}
		if (stat == Stat.Resource)
		{
			return Mathf.CeilToInt(Mathf.Clamp(this.statsCurrent[stat], 0f, (float)this.CalculateDisplayStat(Stat.MaxResource)));
		}
		if (stat == Stat.Health)
		{
			return Mathf.CeilToInt((float)this.CalculateDisplayStat(Stat.MaxHealth) * base.HealthPercent);
		}
		float expectedStatFromLevel = GameCurves.GetExpectedStatFromLevel((float)base.DisplayLevel);
		float bonusStatFromLevel = GameCurves.GetBonusStatFromLevel((float)base.DisplayLevel);
		float num = Mathf.Ceil(GameCurves.GetExpectedStatFromLevel((float)base.ScaledLevel));
		Game instance = Game.Instance;
		AreaData areaData = (instance != null) ? instance.AreaData : null;
		if (areaData == null)
		{
			return 0;
		}
		if (areaData.HasPvp)
		{
			return Mathf.RoundToInt(this.statsCurrent[stat] * GameCurves.GetStatCurve((float)base.DisplayLevel) / GameCurves.GetStatCurve((float)base.ScaledLevel));
		}
		float num3;
		float num4;
		if (areaData.isScaling && areaData.MinScalingLevel <= base.Level && base.Level <= areaData.MaxScalingLevel)
		{
			float num2 = (float)this.XP / (float)Levels.GetXPToLevel(base.Level, Session.MyPlayerData.LevelCap);
			num3 = GameCurves.GetExpectedStatFromGear((float)base.DisplayLevel + num2) / GameCurves.GetExpectedStatFromGear((float)base.ScaledLevel);
			num4 = this.statsBaseline[stat] - num;
		}
		else if (areaData.isScaling && base.Level > areaData.MaxScalingLevel)
		{
			num3 = GameCurves.GetExpectedStatFromGear((float)base.DisplayLevel) / GameCurves.GetExpectedStatFromGear((float)base.ScaledLevel);
			num4 = this.statsBaseline[stat] - num;
		}
		else
		{
			num3 = GameCurves.GetExpectedStatFromGear((float)base.DisplayLevel) / GameCurves.GetExpectedStatFromGear((float)base.ScaledLevel);
			num4 = this.statsBaseline[stat] - num - bonusStatFromLevel;
		}
		float num5 = this.statsCurrent[stat] - this.statsBaseline[stat];
		float num6 = GameCurves.GetStatCurve((float)base.DisplayLevel) / GameCurves.GetStatCurve((float)base.ScaledLevel);
		return Mathf.CeilToInt(expectedStatFromLevel + num4 * num3 + num5 * num6);
	}

	// Token: 0x06001BED RID: 7149 RVA: 0x000AF2CC File Offset: 0x000AD4CC
	public override bool CanAttack(Entity target)
	{
		if (target == null || target == this || target.react == Entity.Reaction.Passive || target.react == Entity.Reaction.PassiveAggressive)
		{
			return false;
		}
		if (this.react == Entity.Reaction.Passive || this.react == Entity.Reaction.PassiveAggressive)
		{
			return false;
		}
		if (target is Player)
		{
			if (this.isPvPFlagged && target.isPvPFlagged)
			{
				return true;
			}
			if (this.DuelOpponentID > 0 && this.DuelOpponentID == target.ID)
			{
				return true;
			}
		}
		else
		{
			NPC npc = target as NPC;
			if (npc != null && npc.summoner != null && npc.summoner.type == Entity.Type.Player)
			{
				if (npc.summoner != this && this.isPvPFlagged && npc.isPvPFlagged)
				{
					return true;
				}
				if (this.DuelOpponentID > 0 && this.DuelOpponentID == npc.summoner.ID)
				{
					return true;
				}
			}
		}
		if (this.teamID > 0 && target.teamID > 0)
		{
			return this.teamID != target.teamID;
		}
		return this.react != target.react;
	}

	// Token: 0x170003AA RID: 938
	// (get) Token: 0x06001BEE RID: 7150 RVA: 0x000AF3C9 File Offset: 0x000AD5C9
	public override bool IsInPvp
	{
		get
		{
			return Game.Instance.AreaData.HasPvp || this.DuelOpponentID > 0;
		}
	}

	// Token: 0x06001BEF RID: 7151 RVA: 0x000AF3E7 File Offset: 0x000AD5E7
	public override Color32 GetReactionColor(Entity entity)
	{
		if ((this.DuelOpponentID <= 0 || this.DuelOpponentID != entity.ID) && (!(entity is Player) || !this.isPvPFlagged || !entity.isPvPFlagged))
		{
			return base.GetReactionColor(entity);
		}
		return InterfaceColors.EntityReaction.Hostile;
	}

	// Token: 0x06001BF0 RID: 7152 RVA: 0x000AF425 File Offset: 0x000AD625
	public void EndNPCInteraction()
	{
		if (this.InteractingNPC != null)
		{
			Game.Instance.SendNPCDialogueEndRequest(this.InteractingNPC.SpawnID);
		}
	}

	// Token: 0x06001BF1 RID: 7153 RVA: 0x000AF444 File Offset: 0x000AD644
	public void OnTradeSkillLevelUpdated(TradeSkillType tradeSkill, int level)
	{
		if (this.TradeSkillLevelUpdated != null)
		{
			this.TradeSkillLevelUpdated(tradeSkill, level);
		}
	}

	// Token: 0x06001BF2 RID: 7154 RVA: 0x000AF45B File Offset: 0x000AD65B
	public void SetTradeSkillLevel(TradeSkillType tradeSkill, int level)
	{
		this.tradeSkillLevel[tradeSkill] = level;
		this.OnTradeSkillLevelUpdated(tradeSkill, level);
	}

	// Token: 0x06001BF3 RID: 7155 RVA: 0x000AF472 File Offset: 0x000AD672
	public void SpawnBobber()
	{
		if (base.assetController != null && base.CastSpot != null)
		{
			(base.assetController as PlayerAssetController).LoadBobber(base.CastSpot);
		}
	}

	// Token: 0x06001BF4 RID: 7156 RVA: 0x000AF4A6 File Offset: 0x000AD6A6
	public void DespawnBobber(bool immediate)
	{
		if (base.assetController != null && base.CastSpot != null)
		{
			(base.assetController as PlayerAssetController).DestroyBobber(immediate);
		}
	}

	// Token: 0x06001BF5 RID: 7157 RVA: 0x000AF4D5 File Offset: 0x000AD6D5
	public void UpdateGuildIDNameTag(int guildID, string guildTag, string guildName)
	{
		this.guildID = guildID;
		this.guildTag = guildTag;
		this.guildName = guildName;
		if (base.wrapper != null)
		{
			this.BuildNamePlate();
		}
	}

	// Token: 0x06001BF6 RID: 7158 RVA: 0x000AF500 File Offset: 0x000AD700
	public bool TryMove()
	{
		if (Entities.Instance.me.OwnedMachine != null && Entities.Instance.me.OwnedMachine.ConfirmToExit)
		{
			if (!Confirmation.IsOpen)
			{
				Entities.Instance.me.OwnedMachine.ShowExitConfirmation();
			}
			return false;
		}
		return true;
	}

	// Token: 0x040014BB RID: 5307
	public int DuelOpponentID = -1;

	// Token: 0x040014BC RID: 5308
	public float respawnTime = 1f;

	// Token: 0x040014BD RID: 5309
	public bool spectateLocked;

	// Token: 0x040014BE RID: 5310
	private NPC interactingNPC;

	// Token: 0x040014BF RID: 5311
	public int guildID;

	// Token: 0x040014C0 RID: 5312
	public string guildTag;

	// Token: 0x040014C1 RID: 5313
	public string guildName;

	// Token: 0x040014C2 RID: 5314
	public DateTime DisconnectTS;

	// Token: 0x040014C3 RID: 5315
	public DateTime LastLogout;

	// Token: 0x040014C4 RID: 5316
	public int LastServerID;

	// Token: 0x040014C5 RID: 5317
	public bool bDeleted;

	// Token: 0x040014C6 RID: 5318
	public bool bPlayerRecoverable;

	// Token: 0x040014C7 RID: 5319
	public bool IsGuardian;

	// Token: 0x040014C9 RID: 5321
	public Dictionary<TradeSkillType, int> tradeSkillLevel = new Dictionary<TradeSkillType, int>();

	// Token: 0x040014CA RID: 5322
	public float lastEmotePanelPosition;

	// Token: 0x040014CB RID: 5323
	public bool lastEmotePanelUsedAlphabetical;

	// Token: 0x02000B0D RID: 2829
	public enum MailSettingType
	{
		// Token: 0x0400446C RID: 17516
		FriendsGuild,
		// Token: 0x0400446D RID: 17517
		Everyone,
		// Token: 0x0400446E RID: 17518
		Noone
	}
}
