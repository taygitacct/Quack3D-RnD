using System;
using StatCurves;
using UnityEngine;

// Token: 0x020005E0 RID: 1504
public static class InterfaceColors
{
	// Token: 0x06002599 RID: 9625 RVA: 0x000DC741 File Offset: 0x000DA941
	public static string ToHex(this Color32 color)
	{
		return BitConverter.ToString(new byte[]
		{
			color.r,
			color.g,
			color.b
		}).Replace("-", string.Empty);
	}

	// Token: 0x0600259A RID: 9626 RVA: 0x000DC778 File Offset: 0x000DA978
	public static string ToBBCode(this Color32 color)
	{
		return "[" + color.ToHex() + "]";
	}

	// Token: 0x02000BD1 RID: 3025
	public static class Names
	{
		// Token: 0x0600471D RID: 18205 RVA: 0x001BDE6C File Offset: 0x001BC06C
		public static Color32 GetColor(int accessLevel)
		{
			if (accessLevel >= 100)
			{
				return InterfaceColors.Names.Staff;
			}
			if (accessLevel >= 60)
			{
				return InterfaceColors.Names.Mod;
			}
			if (accessLevel >= 55)
			{
				return InterfaceColors.Names.WhiteHat;
			}
			if (accessLevel >= 50)
			{
				return InterfaceColors.Names.Tester;
			}
			return Color.white;
		}

		// Token: 0x040048E9 RID: 18665
		public static readonly Color32 Staff = new Color32(byte.MaxValue, 183, 28, byte.MaxValue);

		// Token: 0x040048EA RID: 18666
		public static readonly Color32 Mod = new Color32(248, 84, 57, byte.MaxValue);

		// Token: 0x040048EB RID: 18667
		public static readonly Color32 Tester = new Color32(57, 130, 248, byte.MaxValue);

		// Token: 0x040048EC RID: 18668
		public static readonly Color32 WhiteHat = new Color32(75, 248, 233, byte.MaxValue);
	}

	// Token: 0x02000BD2 RID: 3026
	public static class Chat
	{
		// Token: 0x040048ED RID: 18669
		public static readonly Color32 White = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x040048EE RID: 18670
		public static readonly Color32 Dark_White = new Color32(204, 204, 204, byte.MaxValue);

		// Token: 0x040048EF RID: 18671
		public static readonly Color32 Gray_90 = new Color32(229, 229, 229, byte.MaxValue);

		// Token: 0x040048F0 RID: 18672
		public static readonly Color32 Green = new Color32(0, 167, 0, byte.MaxValue);

		// Token: 0x040048F1 RID: 18673
		public static readonly Color32 Yellow = new Color32(byte.MaxValue, 183, 28, byte.MaxValue);

		// Token: 0x040048F2 RID: 18674
		public static readonly Color32 Red = new Color32(byte.MaxValue, 45, 45, byte.MaxValue);

		// Token: 0x040048F3 RID: 18675
		public static readonly Color32 Pink = new Color32(byte.MaxValue, 102, byte.MaxValue, byte.MaxValue);

		// Token: 0x040048F4 RID: 18676
		public static readonly Color32 Party = new Color32(95, 233, byte.MaxValue, byte.MaxValue);

		// Token: 0x040048F5 RID: 18677
		public static readonly Color32 Party_Dark = new Color32(0, 214, 248, byte.MaxValue);

		// Token: 0x040048F6 RID: 18678
		public static readonly Color32 Magenta = new Color32(byte.MaxValue, 0, byte.MaxValue, byte.MaxValue);

		// Token: 0x040048F7 RID: 18679
		public static readonly Color32 Dark_Whisper_Pink = new Color32(253, 53, 230, byte.MaxValue);

		// Token: 0x040048F8 RID: 18680
		public static readonly Color32 Whisper_Pink = new Color32(253, 87, 234, byte.MaxValue);

		// Token: 0x040048F9 RID: 18681
		public static readonly Color32 Dark_Teal = new Color32(71, 134, 118, byte.MaxValue);

		// Token: 0x040048FA RID: 18682
		public static readonly Color32 Light_Blue = new Color32(182, 217, byte.MaxValue, byte.MaxValue);

		// Token: 0x040048FB RID: 18683
		public static readonly Color32 Guild = new Color32(13, 181, 70, byte.MaxValue);

		// Token: 0x040048FC RID: 18684
		public static readonly Color32 Guild_Dark = new Color32(9, 150, 57, byte.MaxValue);
	}

	// Token: 0x02000BD3 RID: 3027
	public static class Popups
	{
		// Token: 0x040048FD RID: 18685
		public static readonly Color32 Default_Top = new Color32(byte.MaxValue, 50, 75, byte.MaxValue);

		// Token: 0x040048FE RID: 18686
		public static readonly Color32 Default_Bot = new Color32(byte.MaxValue, 12, 120, byte.MaxValue);

		// Token: 0x040048FF RID: 18687
		public static readonly Color32 HP_Gain_Top = new Color32(0, byte.MaxValue, 0, byte.MaxValue);

		// Token: 0x04004900 RID: 18688
		public static readonly Color32 HP_Gain_Bot = new Color32(0, 43, 0, byte.MaxValue);

		// Token: 0x04004901 RID: 18689
		public static readonly Color32 MP_Gain_Top = new Color32(0, 171, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004902 RID: 18690
		public static readonly Color32 MP_Gain_Bot = new Color32(34, 34, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004903 RID: 18691
		public static readonly Color32 My_HP_Loss_Top = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);

		// Token: 0x04004904 RID: 18692
		public static readonly Color32 My_HP_Loss_Bot = new Color32(171, 0, 0, byte.MaxValue);

		// Token: 0x04004905 RID: 18693
		public static readonly Color32 Other_HP_Loss_Top = new Color32(byte.MaxValue, byte.MaxValue, 175, byte.MaxValue);

		// Token: 0x04004906 RID: 18694
		public static readonly Color32 Other_HP_Loss_Bot = new Color32(200, 175, 75, byte.MaxValue);

		// Token: 0x04004907 RID: 18695
		public static readonly Color32 Other_HP_Loss_AA_Top = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004908 RID: 18696
		public static readonly Color32 Other_HP_Loss_AA_Bot = new Color32(174, 174, 174, byte.MaxValue);

		// Token: 0x04004909 RID: 18697
		public static readonly Color32 Other_HP_Loss_Proc_Top = new Color32(105, 205, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400490A RID: 18698
		public static readonly Color32 Other_HP_Loss_Proc_Bot = new Color32(83, 101, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400490B RID: 18699
		public static readonly Color32 HP_Gain_Crit_Top = new Color32(0, byte.MaxValue, 0, byte.MaxValue);

		// Token: 0x0400490C RID: 18700
		public static readonly Color32 HP_Gain_Crit_Bot = new Color32(0, 43, 0, byte.MaxValue);

		// Token: 0x0400490D RID: 18701
		public static readonly Color32 MP_Gain_Crit_Top = new Color32(0, 171, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400490E RID: 18702
		public static readonly Color32 MP_Gain_Crit_Bot = new Color32(34, 34, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400490F RID: 18703
		public static readonly Color32 My_HP_Loss_Crit_Top = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);

		// Token: 0x04004910 RID: 18704
		public static readonly Color32 My_HP_Loss_Crit_Bot = new Color32(171, 0, 0, byte.MaxValue);

		// Token: 0x04004911 RID: 18705
		public static readonly Color32 My_Normal_Text_Top = new Color32(byte.MaxValue, 251, 122, byte.MaxValue);

		// Token: 0x04004912 RID: 18706
		public static readonly Color32 My_Normal_Text_Bot = new Color32(188, 131, 10, byte.MaxValue);

		// Token: 0x04004913 RID: 18707
		public static readonly Color32 Other_Normal_Text_Top = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004914 RID: 18708
		public static readonly Color32 Other_Normal_Text_Bot = new Color32(174, 174, 174, byte.MaxValue);

		// Token: 0x04004915 RID: 18709
		public static readonly Color32 My_Dots_Top = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);

		// Token: 0x04004916 RID: 18710
		public static readonly Color32 My_Dots_Bot = new Color32(171, 0, 0, byte.MaxValue);

		// Token: 0x04004917 RID: 18711
		public static readonly Color32 Other_Dots_Top = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004918 RID: 18712
		public static readonly Color32 Other_Dots_Bot = new Color32(174, 174, 174, byte.MaxValue);

		// Token: 0x04004919 RID: 18713
		public static readonly Color32 My_Message_Top = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400491A RID: 18714
		public static readonly Color32 My_Message_Bot = new Color32(174, 174, 174, byte.MaxValue);

		// Token: 0x0400491B RID: 18715
		public static readonly Color32 Message_Top = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400491C RID: 18716
		public static readonly Color32 Message_Bot = new Color32(174, 174, 174, byte.MaxValue);

		// Token: 0x0400491D RID: 18717
		public static readonly Color32 Other_Message_Top = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x0400491E RID: 18718
		public static readonly Color32 Other_Message_Bot = new Color32(174, 174, 174, byte.MaxValue);

		// Token: 0x0400491F RID: 18719
		public static readonly Color32 Effect_Fades_Top = new Color32(180, 180, 180, byte.MaxValue);

		// Token: 0x04004920 RID: 18720
		public static readonly Color32 Effect_Fades_Bot = new Color32(115, 115, 115, byte.MaxValue);

		// Token: 0x04004921 RID: 18721
		public static readonly Color32 Gold_Top = new Color32(byte.MaxValue, 145, 0, byte.MaxValue);

		// Token: 0x04004922 RID: 18722
		public static readonly Color32 Gold_Bot = new Color32(byte.MaxValue, 145, 0, byte.MaxValue);

		// Token: 0x04004923 RID: 18723
		public static readonly Color32 XP_Top = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);

		// Token: 0x04004924 RID: 18724
		public static readonly Color32 XP_Bot = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);

		// Token: 0x04004925 RID: 18725
		public static readonly Color32 Trade_Skill_XP_Top = new Color32(0, 200, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004926 RID: 18726
		public static readonly Color32 Trade_Skill_XP_Bot = new Color32(0, 200, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004927 RID: 18727
		public static readonly Color32 Class_XP_Top = new Color32(200, 0, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004928 RID: 18728
		public static readonly Color32 Class_XP_Bot = new Color32(200, 0, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004929 RID: 18729
		public static readonly Color32 Level_Up_Top = new Color32(byte.MaxValue, 142, 0, byte.MaxValue);

		// Token: 0x0400492A RID: 18730
		public static readonly Color32 Level_Up_Bot = new Color32(174, 97, 0, byte.MaxValue);

		// Token: 0x0400492B RID: 18731
		public static readonly Color32 Multihit_Top = new Color32(byte.MaxValue, 183, 28, byte.MaxValue);

		// Token: 0x0400492C RID: 18732
		public static readonly Color32 Multihit_Bot = new Color32(188, 131, 10, byte.MaxValue);
	}

	// Token: 0x02000BD4 RID: 3028
	public static class EntityReaction
	{
		// Token: 0x0400492D RID: 18733
		public static readonly Color32 Hostile = new Color32(242, 25, 20, byte.MaxValue);

		// Token: 0x0400492E RID: 18734
		public static readonly Color32 Neutral = new Color32(byte.MaxValue, 113, 0, byte.MaxValue);

		// Token: 0x0400492F RID: 18735
		public static readonly Color32 Friendly = new Color32(36, 165, 36, byte.MaxValue);

		// Token: 0x04004930 RID: 18736
		public static readonly Color32 Inactive = new Color32(77, 161, 184, byte.MaxValue);

		// Token: 0x04004931 RID: 18737
		public static readonly Color32 PvpAlly = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004932 RID: 18738
		public static readonly Color32 Party = new Color32(95, 233, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004933 RID: 18739
		public static readonly Color32 Friend = new Color32(byte.MaxValue, 221, 162, byte.MaxValue);

		// Token: 0x04004934 RID: 18740
		public static readonly Color32 Guild = new Color32(46, 178, 53, byte.MaxValue);
	}

	// Token: 0x02000BD5 RID: 3029
	public static class CastBar
	{
		// Token: 0x04004935 RID: 18741
		public static readonly Color32 Charge = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);

		// Token: 0x04004936 RID: 18742
		public static readonly Color32 Channel = new Color32(147, 0, 227, byte.MaxValue);

		// Token: 0x04004937 RID: 18743
		public static readonly Color32 Interrupt = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);
	}

	// Token: 0x02000BD6 RID: 3030
	public static class ActionButton
	{
		// Token: 0x04004938 RID: 18744
		public static readonly Color Default_Color = new Color(1f, 1f, 1f);

		// Token: 0x04004939 RID: 18745
		public static readonly Color Unable_To_Cast = new Color(0.4f, 0.4f, 0.4f, 1f);
	}

	// Token: 0x02000BD7 RID: 3031
	public static class Portrait
	{
		// Token: 0x0400493A RID: 18746
		public static readonly Color32 Gold = new Color32(byte.MaxValue, 204, 96, byte.MaxValue);

		// Token: 0x0400493B RID: 18747
		public static readonly Color32 White = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
	}

	// Token: 0x02000BD8 RID: 3032
	public static class Stats
	{
		// Token: 0x0400493C RID: 18748
		public static readonly Color32 Red = new Color32(200, 0, 0, byte.MaxValue);

		// Token: 0x0400493D RID: 18749
		public static readonly Color32 Green = new Color32(30, 100, 0, byte.MaxValue);
	}

	// Token: 0x02000BD9 RID: 3033
	public static class Telegraphs
	{
		// Token: 0x06004726 RID: 18214 RVA: 0x001BE798 File Offset: 0x001BC998
		public static Color32 GetColor(bool isActionHarmful, bool canCasterAttackMe, bool isCasterMe)
		{
			if (isActionHarmful && canCasterAttackMe)
			{
				return InterfaceColors.Telegraphs.Hostile;
			}
			if (!isActionHarmful && !canCasterAttackMe)
			{
				return InterfaceColors.Telegraphs.Friendly;
			}
			if (isActionHarmful && isCasterMe)
			{
				return InterfaceColors.Telegraphs.Neutral;
			}
			if (isActionHarmful && !canCasterAttackMe)
			{
				return InterfaceColors.Telegraphs.Neutral;
			}
			if (!isActionHarmful && canCasterAttackMe)
			{
				return InterfaceColors.Telegraphs.HostileFriendly;
			}
			return InterfaceColors.Telegraphs.Error;
		}

		// Token: 0x0400493E RID: 18750
		public static readonly Color32 Hostile = new Color(1f, 0f, 0f, 0.85f);

		// Token: 0x0400493F RID: 18751
		public static readonly Color32 Neutral = new Color(0f, 0.46f, 0.93f, 0.85f);

		// Token: 0x04004940 RID: 18752
		public static readonly Color32 Friendly = new Color(0f, 0.49f, 0.01f, 0.85f);

		// Token: 0x04004941 RID: 18753
		public static readonly Color32 HostileFriendly = new Color(0.65f, 0.91f, 0.01f, 0.75f);

		// Token: 0x04004942 RID: 18754
		public static readonly Color32 Error = new Color(1f, 0.4f, 1f, 1f);
	}

	// Token: 0x02000BDA RID: 3034
	public static class Buttons
	{
		// Token: 0x04004943 RID: 18755
		public static Color32 Selected = new Color32(33, 33, 33, byte.MaxValue);

		// Token: 0x04004944 RID: 18756
		public static Color32 Default = new Color32(9, 9, 9, byte.MaxValue);
	}

	// Token: 0x02000BDB RID: 3035
	public static class Resource
	{
		// Token: 0x06004729 RID: 18217 RVA: 0x001BE8D0 File Offset: 0x001BCAD0
		public static Color32 GetTextColor(Entity.Resource resource)
		{
			switch (resource)
			{
			case Entity.Resource.Mana:
			case Entity.Resource.ManaNoRegen:
				return InterfaceColors.Resource.ManaText;
			case Entity.Resource.Spirit:
				return InterfaceColors.Resource.SpiritText;
			case Entity.Resource.Determination:
				return InterfaceColors.Resource.Determination;
			case Entity.Resource.Bullets:
			case Entity.Resource.Bullet:
				return InterfaceColors.Resource.Bullets;
			case Entity.Resource.Souls:
				return InterfaceColors.Resource.Souls;
			case Entity.Resource.Chi:
				return InterfaceColors.Resource.Chi;
			case Entity.Resource.Focus:
				return InterfaceColors.Resource.Focus;
			case Entity.Resource.Fury:
				return InterfaceColors.Resource.Fury;
			case Entity.Resource.BreathOfTheWind:
				return InterfaceColors.Resource.BreathOfTheWind;
			default:
				return InterfaceColors.Resource.None;
			}
		}

		// Token: 0x0600472A RID: 18218 RVA: 0x001BE950 File Offset: 0x001BCB50
		public static Color32 GetColor(Entity entity)
		{
			if (entity == null)
			{
				return InterfaceColors.Resource.None;
			}
			float num = entity.statsCurrent[Stat.Resource];
			switch (entity.resource)
			{
			case Entity.Resource.Mana:
			case Entity.Resource.ManaNoRegen:
				return InterfaceColors.Resource.Mana;
			case Entity.Resource.Spirit:
				return InterfaceColors.Resource.Spirit;
			case Entity.Resource.Determination:
				if (num < 50f)
				{
					return InterfaceColors.Resource.ResourceLow;
				}
				return InterfaceColors.Resource.Determination;
			case Entity.Resource.Bullets:
			case Entity.Resource.Bullet:
				return InterfaceColors.Resource.Bullets;
			case Entity.Resource.Souls:
				if (num < 40f)
				{
					return InterfaceColors.Resource.ResourceLow;
				}
				return InterfaceColors.Resource.Souls;
			case Entity.Resource.Chi:
				return InterfaceColors.Resource.Chi;
			case Entity.Resource.Focus:
				return InterfaceColors.Resource.Focus;
			case Entity.Resource.Fury:
				if (num < 100f)
				{
					return InterfaceColors.Resource.ResourceLow;
				}
				return InterfaceColors.Resource.Fury;
			}
			return InterfaceColors.Resource.None;
		}

		// Token: 0x04004945 RID: 18757
		public static Color32 None = new Color32(100, 100, 100, byte.MaxValue);

		// Token: 0x04004946 RID: 18758
		public static Color32 ResourceLow = new Color32(150, 150, 150, byte.MaxValue);

		// Token: 0x04004947 RID: 18759
		public static Color32 Mana = new Color32(30, 76, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004948 RID: 18760
		public static Color32 ManaText = new Color32(75, 121, byte.MaxValue, byte.MaxValue);

		// Token: 0x04004949 RID: 18761
		public static Color32 Spirit = new Color32(byte.MaxValue, 170, 0, byte.MaxValue);

		// Token: 0x0400494A RID: 18762
		public static Color32 SpiritText = new Color32(168, 121, 0, byte.MaxValue);

		// Token: 0x0400494B RID: 18763
		public static Color32 Chi = new Color32(182, 133, 13, byte.MaxValue);

		// Token: 0x0400494C RID: 18764
		public static Color32 Determination = new Color32(239, 146, 23, byte.MaxValue);

		// Token: 0x0400494D RID: 18765
		public static Color32 Bullets = new Color32(239, 120, 28, byte.MaxValue);

		// Token: 0x0400494E RID: 18766
		public static Color32 Souls = new Color32(168, 84, 183, byte.MaxValue);

		// Token: 0x0400494F RID: 18767
		public static Color32 Focus = new Color32(17, 122, 40, byte.MaxValue);

		// Token: 0x04004950 RID: 18768
		public static Color32 Fury = new Color32(194, 103, 12, byte.MaxValue);

		// Token: 0x04004951 RID: 18769
		public static Color32 BreathOfTheWind = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
	}

	// Token: 0x02000BDC RID: 3036
	public static class SpellText
	{
		// Token: 0x04004952 RID: 18770
		public const string Name_Color = "[892800]";

		// Token: 0x04004953 RID: 18771
		public const string Description_Color = "[000000]";

		// Token: 0x04004954 RID: 18772
		public const string Property_Name_Color = "[892800]";

		// Token: 0x04004955 RID: 18773
		public const string Property_Color = "[D73D00]";

		// Token: 0x04004956 RID: 18774
		public const string Attack_Color = "[D73D00]";

		// Token: 0x04004957 RID: 18775
		public const string Debuff_Color = "[FF0707]";

		// Token: 0x04004958 RID: 18776
		public const string Helpful_Color = "[077007]";
	}
}
