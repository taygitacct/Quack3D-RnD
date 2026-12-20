using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;

// Token: 0x020003EA RID: 1002
public class CombatClass
{
	// Token: 0x1700041B RID: 1051
	// (get) Token: 0x06002047 RID: 8263 RVA: 0x000C8647 File Offset: 0x000C6847
	public bool HasClassTokens
	{
		get
		{
			return this.ClassTokenID > 0;
		}
	}

	// Token: 0x1700041C RID: 1052
	// (get) Token: 0x06002048 RID: 8264 RVA: 0x000C8652 File Offset: 0x000C6852
	public bool NeedsTokensToUnlock
	{
		get
		{
			return this.HasClassTokens && this.ClassTokenQuantity > 0;
		}
	}

	// Token: 0x1700041D RID: 1053
	// (get) Token: 0x06002049 RID: 8265 RVA: 0x000C8667 File Offset: 0x000C6867
	public bool IsClassFree
	{
		get
		{
			return this.HasClassTokens && this.ClassTokenQuantity == 0;
		}
	}

	// Token: 0x1700041E RID: 1054
	// (get) Token: 0x0600204A RID: 8266 RVA: 0x000C867C File Offset: 0x000C687C
	public bool HasClassTrainer
	{
		get
		{
			return this.GetTokensNpcName != null && this.GetTokensMapName != null;
		}
	}

	// Token: 0x1700041F RID: 1055
	// (get) Token: 0x0600204B RID: 8267 RVA: 0x000C8691 File Offset: 0x000C6891
	public bool HasToken
	{
		get
		{
			return this.ClassTokenID > 0;
		}
	}

	// Token: 0x17000420 RID: 1056
	// (get) Token: 0x0600204C RID: 8268 RVA: 0x000C869C File Offset: 0x000C689C
	public int ClassTokenCost
	{
		get
		{
			if (!this.IsPreOrder || !Session.MyPlayerData.CheckBitFlag("iu0", 11))
			{
				return this.ClassTokenQuantity;
			}
			return 0;
		}
	}

	// Token: 0x17000421 RID: 1057
	// (get) Token: 0x0600204D RID: 8269 RVA: 0x000C86C1 File Offset: 0x000C68C1
	public bool IsSkin
	{
		get
		{
			return this.SkinClassID > 0;
		}
	}

	// Token: 0x17000422 RID: 1058
	// (get) Token: 0x0600204E RID: 8270 RVA: 0x000C86CC File Offset: 0x000C68CC
	public bool Equipped
	{
		get
		{
			CharClass charClass = this.ToCharClass();
			return charClass != null && charClass.bEquip;
		}
	}

	// Token: 0x0600204F RID: 8271 RVA: 0x000C86EC File Offset: 0x000C68EC
	public CharClass ToCharClass()
	{
		List<CharClass> list = (from c in Session.MyPlayerData.charClasses
		where c.ClassID == this.ID
		select c).ToList<CharClass>();
		if (list.Count == 0)
		{
			return new CharClass
			{
				ClassID = this.ID,
				CharID = -1
			};
		}
		return list[0];
	}

	// Token: 0x06002050 RID: 8272 RVA: 0x000C8744 File Offset: 0x000C6944
	public static CombatClass GetClassByID(int id)
	{
		CombatClass result = null;
		foreach (CombatClass combatClass in Session.MyPlayerData.combatClassList)
		{
			if (combatClass.ID == id)
			{
				result = combatClass;
				break;
			}
		}
		return result;
	}

	// Token: 0x06002051 RID: 8273 RVA: 0x000C87A4 File Offset: 0x000C69A4
	public static CombatClass GetClassByTokenID(int tokenID)
	{
		CombatClass result = null;
		foreach (CombatClass combatClass in Session.MyPlayerData.combatClassList)
		{
			if (combatClass.ClassTokenID == tokenID)
			{
				result = combatClass;
				break;
			}
		}
		return result;
	}

	// Token: 0x06002052 RID: 8274 RVA: 0x000C8804 File Offset: 0x000C6A04
	public string GetResourceString(int amount = 0)
	{
		switch (this.Resource)
		{
		case Entity.Resource.Bullets:
			if (amount != 1)
			{
				return "Gold Bullets";
			}
			return "Gold Bullet";
		case Entity.Resource.Souls:
			if (amount != 1)
			{
				return "Souls";
			}
			return "Soul";
		case Entity.Resource.ManaNoRegen:
			return "Mana";
		case Entity.Resource.BreathOfTheWind:
			return "Breath of the Wind";
		case Entity.Resource.Bullet:
			if (amount != 1)
			{
				return "Bullets";
			}
			return "Bullet";
		}
		return this.Resource.ToString();
	}

	// Token: 0x04001A25 RID: 6693
	public int ID;

	// Token: 0x04001A26 RID: 6694
	public string Name;

	// Token: 0x04001A27 RID: 6695
	public string Description;

	// Token: 0x04001A28 RID: 6696
	public string Icon;

	// Token: 0x04001A29 RID: 6697
	public List<int> Spells;

	// Token: 0x04001A2A RID: 6698
	public int CrossSkillID;

	// Token: 0x04001A2B RID: 6699
	public int ShopID;

	// Token: 0x04001A2C RID: 6700
	public string BitFlagName = "";

	// Token: 0x04001A2D RID: 6701
	public byte BitFlagIndex;

	// Token: 0x04001A2E RID: 6702
	public Entity.Resource Resource;

	// Token: 0x04001A2F RID: 6703
	public int PassiveEffectID;

	// Token: 0x04001A30 RID: 6704
	public bool HideUnavailable;

	// Token: 0x04001A31 RID: 6705
	public bool bStaff;

	// Token: 0x04001A32 RID: 6706
	public int QSIndex;

	// Token: 0x04001A33 RID: 6707
	public int QSValue;

	// Token: 0x04001A34 RID: 6708
	public string RequirementText;

	// Token: 0x04001A35 RID: 6709
	public int ClassTokenID;

	// Token: 0x04001A36 RID: 6710
	public int ClassTokenQuantity;

	// Token: 0x04001A37 RID: 6711
	public EquipItemSlot WeaponRequired;

	// Token: 0x04001A38 RID: 6712
	public bool DualWield;

	// Token: 0x04001A39 RID: 6713
	public int SortOrder;

	// Token: 0x04001A3A RID: 6714
	public int GetTokensNpcID;

	// Token: 0x04001A3B RID: 6715
	public string GetTokensNpcName;

	// Token: 0x04001A3C RID: 6716
	public int GetTokensMapID;

	// Token: 0x04001A3D RID: 6717
	public string GetTokensMapName;

	// Token: 0x04001A3E RID: 6718
	public bool IsPreOrder;

	// Token: 0x04001A3F RID: 6719
	public int SkinClassID;

	// Token: 0x04001A40 RID: 6720
	public bool XPMultiplier;

	// Token: 0x04001A41 RID: 6721
	public int ClassTier;

	// Token: 0x04001A42 RID: 6722
	public int Difficulty;

	// Token: 0x04001A43 RID: 6723
	public Dictionary<int, ClassRankDetails> ClassRankDetails = new Dictionary<int, ClassRankDetails>();

	// Token: 0x04001A44 RID: 6724
	public List<ClassUnlockReq> UnlockReqs = new List<ClassUnlockReq>();

	// Token: 0x04001A45 RID: 6725
	public List<Item> RewardItems = new List<Item>();

	// Token: 0x04001A46 RID: 6726
	public List<Badge> RewardBadges = new List<Badge>();
}
