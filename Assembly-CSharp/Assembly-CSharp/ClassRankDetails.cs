using System;
using System.Linq;
using Assets.Scripts.Game;

// Token: 0x020003D5 RID: 981
public class ClassRankDetails
{
	// Token: 0x17000410 RID: 1040
	// (get) Token: 0x0600201C RID: 8220 RVA: 0x000C7F61 File Offset: 0x000C6161
	public bool IsPassive
	{
		get
		{
			return this.SpellSlot == 0;
		}
	}

	// Token: 0x17000411 RID: 1041
	// (get) Token: 0x0600201D RID: 8221 RVA: 0x000C7F6C File Offset: 0x000C616C
	public CombatClass CombatClass
	{
		get
		{
			return Session.MyPlayerData.combatClassList.FirstOrDefault((CombatClass x) => x.ID == this.ClassID);
		}
	}

	// Token: 0x17000412 RID: 1042
	// (get) Token: 0x0600201E RID: 8222 RVA: 0x000C7F8C File Offset: 0x000C618C
	public string Icon
	{
		get
		{
			if (this.RewardType == 2)
			{
				Item item = Items.Get(this.RewardID);
				return ((item != null) ? item.Icon : null) ?? "";
			}
			if (this.RewardType == 3)
			{
				return "Icon_Badge_Rank_100";
			}
			if (this.IsPassive)
			{
				return "Icon-Passive";
			}
			SpellTemplate spell = this.Spell;
			return ((spell != null) ? spell.icon : null) ?? "";
		}
	}

	// Token: 0x17000413 RID: 1043
	// (get) Token: 0x0600201F RID: 8223 RVA: 0x000C7FFC File Offset: 0x000C61FC
	public int SpellID
	{
		get
		{
			if (this.IsPassive)
			{
				return this.CombatClass.PassiveEffectID;
			}
			int num = this.SpellSlot - 1;
			if (num > 0 && num < this.CombatClass.Spells.Count<int>())
			{
				return this.CombatClass.Spells[num];
			}
			return 0;
		}
	}

	// Token: 0x17000414 RID: 1044
	// (get) Token: 0x06002020 RID: 8224 RVA: 0x000C8050 File Offset: 0x000C6250
	public SpellTemplate Spell
	{
		get
		{
			if (!this.IsPassive)
			{
				return SpellTemplates.Get(this.SpellID, null, this.ClassRank, this.ClassID, 0);
			}
			return null;
		}
	}

	// Token: 0x17000415 RID: 1045
	// (get) Token: 0x06002021 RID: 8225 RVA: 0x000C8078 File Offset: 0x000C6278
	public EffectTemplate Passive
	{
		get
		{
			int passiveEffectID = this.CombatClass.PassiveEffectID;
			if (!this.IsPassive)
			{
				return null;
			}
			return EffectTemplates.GetBaseEffect(passiveEffectID);
		}
	}

	// Token: 0x06002022 RID: 8226 RVA: 0x000C80A4 File Offset: 0x000C62A4
	public string GetDescription(bool usePastTense = false)
	{
		string text = usePastTense ? "Unlocked " : "Unlock the ";
		if (this.RewardType == 2)
		{
			text += Items.Get(this.RewardID).Name;
		}
		else if (this.RewardType == 3)
		{
			text = text + Badges.Get(this.RewardID).Title + " Title";
		}
		else if (this.IsPassive)
		{
			text = text + this.Passive.name + " passive ability";
		}
		else
		{
			if (this.Spell == null)
			{
				return "";
			}
			if (this.IsUnlock)
			{
				if (this.Spell.isUlt)
				{
					text = text + this.Spell.name + " Ultimate skill";
				}
				else if (this.Spell.ID == this.CombatClass.CrossSkillID)
				{
					text = text + this.Spell.name + " Cross Skill";
				}
				else
				{
					text = text + this.Spell.name + " skill";
				}
			}
			else if (usePastTense)
			{
				text = "Upgraded " + this.Spell.name;
			}
			else
			{
				text = this.Spell.name + " - " + this.Description;
			}
		}
		if (usePastTense)
		{
			text += "!";
		}
		return text;
	}

	// Token: 0x040018FA RID: 6394
	public int ClassID;

	// Token: 0x040018FB RID: 6395
	public int ClassRank;

	// Token: 0x040018FC RID: 6396
	public string Description;

	// Token: 0x040018FD RID: 6397
	public int SpellSlot;

	// Token: 0x040018FE RID: 6398
	public bool IsUnlock;

	// Token: 0x040018FF RID: 6399
	public int RewardID;

	// Token: 0x04001900 RID: 6400
	public int RewardType;
}
