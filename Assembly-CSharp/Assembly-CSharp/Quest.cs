using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x0200032E RID: 814
public class Quest
{
	// Token: 0x170003AB RID: 939
	// (get) Token: 0x06001BFB RID: 7163 RVA: 0x000AF613 File Offset: 0x000AD813
	public int RequiredLevel
	{
		get
		{
			return Mathf.Max(1, this.Level - 3);
		}
	}

	// Token: 0x06001BFC RID: 7164 RVA: 0x000AF624 File Offset: 0x000AD824
	public int XPReward()
	{
		int relativeLevel = Entities.Instance.me.GetRelativeLevel(Levels.GetScaledLevel(Entities.Instance.me.Level, this.MapLevel, this.MapMaxLevel), this.Level);
		if (this.IsScaling && relativeLevel > this.Level)
		{
			float num = (float)Levels.GetBaseQuestXP(relativeLevel) * this.fXP;
			if (this.IsRepeatable || (!this.HasBitFlagAwarded && !this.IsOnQuestString))
			{
				num *= 0.1f;
			}
			return Mathf.CeilToInt(num);
		}
		float num2;
		if (this.IsDaily)
		{
			num2 = Session.MyPlayerData.DailyQuestMultiplier;
		}
		else
		{
			num2 = Session.MyPlayerData.XPMultiplier;
		}
		return Mathf.CeilToInt((float)this.XP * num2);
	}

	// Token: 0x06001BFD RID: 7165 RVA: 0x000AF6E4 File Offset: 0x000AD8E4
	public int ClassXPReward(int playerLevel, int classRank)
	{
		int levelDifference = playerLevel - this.Level;
		float num = (float)ClassRanks.GetBaseQuestXP(classRank, levelDifference) * this.fClassXP * Session.MyPlayerData.CXPMultiplier;
		if (this.IsRepeatable || (!this.HasBitFlagAwarded && !this.IsOnQuestString))
		{
			num *= 0.1f;
		}
		return Mathf.CeilToInt(num);
	}

	// Token: 0x06001BFE RID: 7166 RVA: 0x000AF73C File Offset: 0x000AD93C
	public int GoldReward()
	{
		int relativeLevel = Entities.Instance.me.GetRelativeLevel(Levels.GetScaledLevel(Entities.Instance.me.Level, this.MapLevel, this.MapMaxLevel), this.Level);
		if (this.IsScaling && relativeLevel > this.Level)
		{
			int num = Mathf.CeilToInt((float)StatCurves.Gold.GetBaseQuestGold(relativeLevel) * this.fGold * Session.MyPlayerData.GoldMultiplier);
			if (this.IsRepeatable || (!this.HasBitFlagAwarded && !this.IsOnQuestString))
			{
				num = Mathf.CeilToInt((float)num * 0.1f);
			}
			return num;
		}
		return this.Gold;
	}

	// Token: 0x170003AC RID: 940
	// (get) Token: 0x06001BFF RID: 7167 RVA: 0x000AF7E0 File Offset: 0x000AD9E0
	public string DisplayName
	{
		get
		{
			if (this.IsDaily)
			{
				return this.Name + " (Daily)";
			}
			if (this.IsRepeatable || (!this.HasBitFlagAwarded && !this.IsOnQuestString))
			{
				return this.Name + " (Repeatable)";
			}
			return this.Name;
		}
	}

	// Token: 0x170003AD RID: 941
	// (get) Token: 0x06001C00 RID: 7168 RVA: 0x000AF835 File Offset: 0x000ADA35
	public bool HasBitFlagAwarded
	{
		get
		{
			return !string.IsNullOrEmpty(this.BitFlagNameAwarded) && this.BitFlagIndexAwarded > 0;
		}
	}

	// Token: 0x170003AE RID: 942
	// (get) Token: 0x06001C01 RID: 7169 RVA: 0x000AF84F File Offset: 0x000ADA4F
	public bool IsOnQuestString
	{
		get
		{
			return this.QSIndex > 0;
		}
	}

	// Token: 0x170003AF RID: 943
	// (get) Token: 0x06001C02 RID: 7170 RVA: 0x000AF85A File Offset: 0x000ADA5A
	public Color DisplayColor
	{
		get
		{
			if (this.IsDaily)
			{
				return Quest.DailyQuestColor;
			}
			if (this.IsSagaQuest)
			{
				return Quest.AutoQuestColor;
			}
			return Quest.DefaultQuestColor;
		}
	}

	// Token: 0x06001C03 RID: 7171 RVA: 0x000AF87D File Offset: 0x000ADA7D
	public bool IsInCategory(QuestCategory category)
	{
		switch (category)
		{
		case QuestCategory.Saga:
			return this.IsSagaQuest;
		case QuestCategory.Daily:
			return this.IsDaily;
		}
		return !this.IsDaily && !this.IsSagaQuest;
	}

	// Token: 0x170003B0 RID: 944
	// (get) Token: 0x06001C04 RID: 7172 RVA: 0x000AF8B8 File Offset: 0x000ADAB8
	public int TargetMapId
	{
		get
		{
			if (!Session.MyPlayerData.HasQuest(this.ID))
			{
				return this.MapID;
			}
			if (Session.MyPlayerData.IsQuestComplete(this.ID))
			{
				return this.MapEndID;
			}
			foreach (QuestObjective questObjective in this.Objectives)
			{
				if (!Session.MyPlayerData.IsQuestObjectiveCompleted(this.ID, questObjective.ID))
				{
					return questObjective.MapID;
				}
			}
			return -1;
		}
	}

	// Token: 0x170003B1 RID: 945
	// (get) Token: 0x06001C05 RID: 7173 RVA: 0x000AF95C File Offset: 0x000ADB5C
	public string TargetMapName
	{
		get
		{
			if (!Session.MyPlayerData.HasQuest(this.ID))
			{
				return this.MapName;
			}
			if (Session.MyPlayerData.IsQuestComplete(this.ID))
			{
				return this.EndMapName;
			}
			foreach (QuestObjective questObjective in this.Objectives)
			{
				if (!Session.MyPlayerData.IsQuestObjectiveCompleted(this.ID, questObjective.ID))
				{
					return questObjective.MapName;
				}
			}
			return "";
		}
	}

	// Token: 0x170003B2 RID: 946
	// (get) Token: 0x06001C06 RID: 7174 RVA: 0x000AFA04 File Offset: 0x000ADC04
	public List<QuestRewardItem> ClaimableRewards
	{
		get
		{
			IEnumerable<QuestRewardItem> source = from x in this.Rewards
			where x.CanClaim()
			select x;
			IEnumerable<QuestRewardItem> enumerable = from x in this.Rewards
			where x.IsFallbackReward()
			select x;
			if (!source.Any<QuestRewardItem>())
			{
				source = enumerable;
			}
			return source.ToList<QuestRewardItem>();
		}
	}

	// Token: 0x040014E2 RID: 5346
	public static Color DefaultQuestColor = new Color32(91, 67, 6, byte.MaxValue);

	// Token: 0x040014E3 RID: 5347
	public static Color AutoQuestColor = new Color32(0, 0, 0, byte.MaxValue);

	// Token: 0x040014E4 RID: 5348
	public static Color DailyQuestColor = new Color32(130, 70, 20, byte.MaxValue);

	// Token: 0x040014E5 RID: 5349
	public int ID;

	// Token: 0x040014E6 RID: 5350
	public string Name;

	// Token: 0x040014E7 RID: 5351
	public string StartNPCName;

	// Token: 0x040014E8 RID: 5352
	public string StartText;

	// Token: 0x040014E9 RID: 5353
	public string EndNPCName;

	// Token: 0x040014EA RID: 5354
	public string EndText;

	// Token: 0x040014EB RID: 5355
	public int Level;

	// Token: 0x040014EC RID: 5356
	public int MapLevel;

	// Token: 0x040014ED RID: 5357
	public int MapMaxLevel;

	// Token: 0x040014EE RID: 5358
	public int XP;

	// Token: 0x040014EF RID: 5359
	public int Gold;

	// Token: 0x040014F0 RID: 5360
	public bool Auto;

	// Token: 0x040014F1 RID: 5361
	public int QSIndex;

	// Token: 0x040014F2 RID: 5362
	public int QSValue;

	// Token: 0x040014F3 RID: 5363
	public int MapID;

	// Token: 0x040014F4 RID: 5364
	public string MapName;

	// Token: 0x040014F5 RID: 5365
	public int MapEndID;

	// Token: 0x040014F6 RID: 5366
	public string EndMapName;

	// Token: 0x040014F7 RID: 5367
	public int TurnInNpcCellId;

	// Token: 0x040014F8 RID: 5368
	public int TurnInNpcSpawnId;

	// Token: 0x040014F9 RID: 5369
	public bool IsRepeatable;

	// Token: 0x040014FA RID: 5370
	public bool IsScaling;

	// Token: 0x040014FB RID: 5371
	public string BitFlagNameRequired;

	// Token: 0x040014FC RID: 5372
	public byte BitFlagIndexRequired;

	// Token: 0x040014FD RID: 5373
	public string BitFlagNameAwarded;

	// Token: 0x040014FE RID: 5374
	public byte BitFlagIndexAwarded;

	// Token: 0x040014FF RID: 5375
	public string RequiredBadgeName;

	// Token: 0x04001500 RID: 5376
	public string AwardedBadgeName;

	// Token: 0x04001501 RID: 5377
	public int ClassUnlockableRequirement;

	// Token: 0x04001502 RID: 5378
	public string TurninText;

	// Token: 0x04001503 RID: 5379
	public QuestTurnInType TurnInType;

	// Token: 0x04001504 RID: 5380
	public int EndDialogID;

	// Token: 0x04001505 RID: 5381
	public bool IsSagaQuest;

	// Token: 0x04001506 RID: 5382
	public float fXP;

	// Token: 0x04001507 RID: 5383
	public float fGold;

	// Token: 0x04001508 RID: 5384
	public float fClassXP;

	// Token: 0x04001509 RID: 5385
	public List<IAQuestStringRequiredCore> QSRequirements = new List<IAQuestStringRequiredCore>();

	// Token: 0x0400150A RID: 5386
	public bool IsDaily;

	// Token: 0x0400150B RID: 5387
	public bool bStaff;

	// Token: 0x0400150C RID: 5388
	public int SagaDialogID;

	// Token: 0x0400150D RID: 5389
	public bool HideTurnIn;

	// Token: 0x0400150E RID: 5390
	public QuestRewardType QuestRewardType;

	// Token: 0x0400150F RID: 5391
	public Queue<int> ChosenRewardIDs = new Queue<int>();

	// Token: 0x04001510 RID: 5392
	public int QuestRewardOptionQty;

	// Token: 0x04001511 RID: 5393
	public List<QuestObjective> Objectives = new List<QuestObjective>();

	// Token: 0x04001512 RID: 5394
	public List<QuestRewardItem> Rewards = new List<QuestRewardItem>();
}
