using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Scripts.Game;
using StatCurves;

// Token: 0x020002F1 RID: 753
public class EffectTemplate
{
	// Token: 0x170002CA RID: 714
	// (get) Token: 0x060016B5 RID: 5813 RVA: 0x0008D4FC File Offset: 0x0008B6FC
	public bool onlyAffectsHealth
	{
		get
		{
			if (this.statMods.Count != 0)
			{
				return this.statMods.All((StatMod mod) => mod.stat == Stat.Health);
			}
			return true;
		}
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x0008D537 File Offset: 0x0008B737
	public int GetUpgradeID()
	{
		EffectUpgrade effectUpgrade = this.effectUpgrades.FirstOrDefault((EffectUpgrade u) => u.reqPassiveClassRank == 0);
		if (effectUpgrade == null)
		{
			return 0;
		}
		return effectUpgrade.ID;
	}

	// Token: 0x170002CB RID: 715
	// (get) Token: 0x060016B7 RID: 5815 RVA: 0x0008D56E File Offset: 0x0008B76E
	public string ToolTipText
	{
		get
		{
			return this.GetDescription();
		}
	}

	// Token: 0x060016B8 RID: 5816 RVA: 0x0008D578 File Offset: 0x0008B778
	public string GetDescription()
	{
		return "" + (this.isHarmful ? "[FF0707]" : "[077007]") + this.name + "[-]" + "\n[000000]" + this.desc + "[-]" + this.GetBaseEffectInfo(Entities.Instance.me.Level);
	}

	// Token: 0x060016B9 RID: 5817 RVA: 0x0008D5E4 File Offset: 0x0008B7E4
	public string GetBaseEffectInfo(int level)
	{
		string text = this.GetPowerDescription();
		text += this.GetStatModDescriptions(level);
		text += this.GetDamageModDescription();
		if (this.duration > 0f)
		{
			text = text + "\n[892800]Duration: [-][D73D00]" + ArtixString.FormatDuration(this.duration) + "[-]";
			if (this.type == EffectTemplate.EffectType.Perma)
			{
				text += "[D73D00](Continues offline)[-]";
			}
			else if (this.type == EffectTemplate.EffectType.PermaOnline)
			{
				text += "[D73D00](Paused when offline)[-]";
			}
		}
		if (this.maxStack > 1)
		{
			text = text + "\n[892800]Max Stacks: [-][D73D00]" + this.maxStack.ToString() + "[-]";
		}
		return text;
	}

	// Token: 0x060016BA RID: 5818 RVA: 0x0008D690 File Offset: 0x0008B890
	private string GetStatModDescriptions(int level)
	{
		string text = "";
		foreach (StatMod statMod in from mod in this.statMods
		where !mod.hideDesc
		select mod)
		{
			if (statMod.percent != 0f || statMod.flat != 0f)
			{
				text += "\n";
				if (statMod.percent != 0f)
				{
					float num = statMod.percent * 100f;
					string str = "%";
					if (statMod.type == StatMod.ModType.Expected)
					{
						num = (float)((int)((float)Entities.Instance.me.GetExpectedStatAt(level) * statMod.percent));
						str = "";
					}
					string str2;
					if (Stats.IsBuffWhenNegative(statMod.stat))
					{
						str2 = ((statMod.percent < 0f) ? "[077007]+" : "[FF0707]");
						num *= -1f;
					}
					else
					{
						str2 = ((statMod.percent > 0f) ? "[077007]+" : "[FF0707]");
					}
					text = text + str2 + num.ToString() + str;
				}
				if (statMod.flat != 0f)
				{
					float num2 = Stats.IsStatBonus(statMod.stat) ? (statMod.flat * 100f) : statMod.flat;
					string str3;
					if (Stats.IsBuffWhenNegative(statMod.stat))
					{
						str3 = ((statMod.flat < 0f) ? "[077007]+" : "[FF0707]");
						num2 *= -1f;
					}
					else
					{
						str3 = ((statMod.flat > 0f) ? "[077007]+" : "[FF0707]");
					}
					string str4 = Stats.AlwaysShowPercent(statMod.stat) ? "%" : "";
					text = text + str3 + num2.ToString() + str4;
				}
				text = text + " " + Stats.GetStatString(statMod.stat) + "[-]";
			}
		}
		return text;
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x0008D8B8 File Offset: 0x0008BAB8
	private string GetDamageModDescription()
	{
		if (this.damageMod == null)
		{
			return "";
		}
		if (this.damageMod.requirements != null && this.damageMod.requirements.Count > 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder("\n");
		if (this.damageMod.multiplier >= 0f)
		{
			stringBuilder.Append("[077007]");
			stringBuilder.Append('+');
		}
		else
		{
			stringBuilder.Append("[FF0707]");
		}
		stringBuilder.Append(this.damageMod.multiplier * 100f);
		stringBuilder.Append("% ");
		stringBuilder.Append(this.damageMod.direction);
		stringBuilder.Append(' ');
		if (this.damageMod.source != CombatSolver.DamageSource.All && this.damageMod.source != CombatSolver.DamageSource.Spell)
		{
			stringBuilder.Append(this.damageMod.source);
			stringBuilder.Append(' ');
		}
		stringBuilder.Append(this.damageMod.type);
		stringBuilder.Append("[-]");
		return stringBuilder.ToString();
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x0008D9E4 File Offset: 0x0008BBE4
	private string GetPowerDescription()
	{
		string text = "";
		if (this.damageMult > 0f && this.damageModel == CombatSolver.DamageModel.DoT)
		{
			text = text + "\n[892800]Attack Power: [-][D73D00]" + (this.damageMult * 100f).ToString() + "%[-]";
		}
		else if (this.damageMult > 0f && this.damageModel == CombatSolver.DamageModel.HoT)
		{
			text = text + "\n[892800]Heal Power: [-][077007]" + (this.damageMult * 100f).ToString() + "%[-]";
		}
		return text;
	}

	// Token: 0x0400114A RID: 4426
	public const string Debuff_Color = "[FF0707]";

	// Token: 0x0400114B RID: 4427
	public const string Helpful_Color = "[077007]";

	// Token: 0x0400114C RID: 4428
	public int ID;

	// Token: 0x0400114D RID: 4429
	public string name;

	// Token: 0x0400114E RID: 4430
	public string desc = "";

	// Token: 0x0400114F RID: 4431
	public string icon;

	// Token: 0x04001150 RID: 4432
	public float duration = -1f;

	// Token: 0x04001151 RID: 4433
	public List<EffectUpgrade> effectUpgrades = new List<EffectUpgrade>();

	// Token: 0x04001152 RID: 4434
	public EffectTemplate.EffectType type;

	// Token: 0x04001153 RID: 4435
	public EffectTemplate.EffectGroup effectGroup;

	// Token: 0x04001154 RID: 4436
	public bool isHarmful;

	// Token: 0x04001155 RID: 4437
	public Hashtable shaderFX;

	// Token: 0x04001156 RID: 4438
	public string particleFX;

	// Token: 0x04001157 RID: 4439
	public string stackFX;

	// Token: 0x04001158 RID: 4440
	public int spellHighlightID = -1;

	// Token: 0x04001159 RID: 4441
	public int grantedSpellID;

	// Token: 0x0400115A RID: 4442
	public CombatSolver.DamageModel damageModel;

	// Token: 0x0400115B RID: 4443
	public float damageMult;

	// Token: 0x0400115C RID: 4444
	public bool showDamageToCaster;

	// Token: 0x0400115D RID: 4445
	public bool applyImmediately;

	// Token: 0x0400115E RID: 4446
	public bool hideIcon;

	// Token: 0x0400115F RID: 4447
	public bool hideText;

	// Token: 0x04001160 RID: 4448
	public bool hideInList;

	// Token: 0x04001161 RID: 4449
	public Entity.StatusType status;

	// Token: 0x04001162 RID: 4450
	public DamageMod damageMod;

	// Token: 0x04001163 RID: 4451
	public List<StatMod> statMods = new List<StatMod>();

	// Token: 0x04001164 RID: 4452
	public int maxStack = 1;

	// Token: 0x04001165 RID: 4453
	public bool isTravelForm;

	// Token: 0x04001166 RID: 4454
	public bool randomizeBones;

	// Token: 0x04001167 RID: 4455
	public float entityScaleFactor;

	// Token: 0x04001168 RID: 4456
	public bool isWeaponSheathed;

	// Token: 0x04001169 RID: 4457
	public EffectDurationEnd durationEnd;

	// Token: 0x02000A9F RID: 2719
	public enum Uniqueness
	{
		// Token: 0x040042CB RID: 17099
		Once,
		// Token: 0x040042CC RID: 17100
		PerUser
	}

	// Token: 0x02000AA0 RID: 2720
	public enum EffectType
	{
		// Token: 0x040042CE RID: 17102
		Combat,
		// Token: 0x040042CF RID: 17103
		User,
		// Token: 0x040042D0 RID: 17104
		Proc,
		// Token: 0x040042D1 RID: 17105
		Passive,
		// Token: 0x040042D2 RID: 17106
		Map,
		// Token: 0x040042D3 RID: 17107
		Event,
		// Token: 0x040042D4 RID: 17108
		Perma,
		// Token: 0x040042D5 RID: 17109
		PermaOnline,
		// Token: 0x040042D6 RID: 17110
		Session,
		// Token: 0x040042D7 RID: 17111
		Pvp,
		// Token: 0x040042D8 RID: 17112
		Guild
	}

	// Token: 0x02000AA1 RID: 2721
	public enum EffectGroup
	{
		// Token: 0x040042DA RID: 17114
		None,
		// Token: 0x040042DB RID: 17115
		Food,
		// Token: 0x040042DC RID: 17116
		Visual,
		// Token: 0x040042DD RID: 17117
		GuildXP,
		// Token: 0x040042DE RID: 17118
		GuildGold,
		// Token: 0x040042DF RID: 17119
		GuildAtk,
		// Token: 0x040042E0 RID: 17120
		GuildDef
	}

	// Token: 0x02000AA2 RID: 2722
	public enum ShaderFxType
	{
		// Token: 0x040042E2 RID: 17122
		None,
		// Token: 0x040042E3 RID: 17123
		Ghost
	}
}
