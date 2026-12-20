using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.NetworkClient.CommClasses;
using Assets.Scripts.UI;
using StatCurves;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x02000320 RID: 800
public class MyPlayerData
{
	// Token: 0x17000378 RID: 888
	// (get) Token: 0x06001A62 RID: 6754 RVA: 0x000A77BA File Offset: 0x000A59BA
	// (set) Token: 0x06001A63 RID: 6755 RVA: 0x000A77C8 File Offset: 0x000A59C8
	public List<InventoryItem> items
	{
		get
		{
			return this.allItems[0];
		}
		set
		{
			this.allItems[0] = value;
		}
	}

	// Token: 0x17000379 RID: 889
	// (get) Token: 0x06001A64 RID: 6756 RVA: 0x000A77D7 File Offset: 0x000A59D7
	// (set) Token: 0x06001A65 RID: 6757 RVA: 0x000A77DF File Offset: 0x000A59DF
	public Guild Guild
	{
		get
		{
			return this.guild;
		}
		set
		{
			this.guild = value;
		}
	}

	// Token: 0x1700037A RID: 890
	// (get) Token: 0x06001A66 RID: 6758 RVA: 0x000A77E8 File Offset: 0x000A59E8
	public bool IsInGuild
	{
		get
		{
			return this.Guild != null;
		}
	}

	// Token: 0x1700037B RID: 891
	// (get) Token: 0x06001A67 RID: 6759 RVA: 0x000A77F4 File Offset: 0x000A59F4
	public int BagSlots
	{
		get
		{
			int num = 100;
			num += this.PurchasedBagSlots;
			if (this.CheckBitFlag("ic9", 63))
			{
				num += 50;
			}
			if (this.CheckBitFlag("iu0", 3))
			{
				num += 10;
			}
			if (this.AccessLevel >= 50)
			{
				num += 100;
			}
			if (this.CheckBitFlag("iu4", 9))
			{
				num = 999999;
			}
			return num;
		}
	}

	// Token: 0x1700037C RID: 892
	// (get) Token: 0x06001A68 RID: 6760 RVA: 0x000A7859 File Offset: 0x000A5A59
	public int BankSlots
	{
		get
		{
			if (this.CheckBitFlag("iu0", 16))
			{
				return 60;
			}
			if (this.CheckBitFlag("ic9", 63))
			{
				return 50;
			}
			return 40;
		}
	}

	// Token: 0x1700037D RID: 893
	// (get) Token: 0x06001A69 RID: 6761 RVA: 0x000A7884 File Offset: 0x000A5A84
	public int CurrentBankVault
	{
		get
		{
			int num = this.BankVaultCount;
			if (this.CheckBitFlag("ic1", 23))
			{
				num++;
			}
			if (this.CheckBitFlag("ic6", 33))
			{
				num++;
			}
			return num;
		}
	}

	// Token: 0x1700037E RID: 894
	// (get) Token: 0x06001A6A RID: 6762 RVA: 0x000A78C0 File Offset: 0x000A5AC0
	public int AverageItemPower
	{
		get
		{
			float num = 0f;
			foreach (InventoryItem inventoryItem in this.items)
			{
				if (inventoryItem.IsStatEquip)
				{
					num += (float)inventoryItem.GetCombatPower();
				}
			}
			return Mathf.CeilToInt(num / (float)ItemSlots.TotalPowerSlots);
		}
	}

	// Token: 0x14000059 RID: 89
	// (add) Token: 0x06001A6B RID: 6763 RVA: 0x000A7934 File Offset: 0x000A5B34
	// (remove) Token: 0x06001A6C RID: 6764 RVA: 0x000A796C File Offset: 0x000A5B6C
	public event Action StarterPackUpdated;

	// Token: 0x1400005A RID: 90
	// (add) Token: 0x06001A6D RID: 6765 RVA: 0x000A79A4 File Offset: 0x000A5BA4
	// (remove) Token: 0x06001A6E RID: 6766 RVA: 0x000A79DC File Offset: 0x000A5BDC
	public event Action DevModeToggled;

	// Token: 0x1400005B RID: 91
	// (add) Token: 0x06001A6F RID: 6767 RVA: 0x000A7A14 File Offset: 0x000A5C14
	// (remove) Token: 0x06001A70 RID: 6768 RVA: 0x000A7A4C File Offset: 0x000A5C4C
	public event Action QuestStateUpdated;

	// Token: 0x1400005C RID: 92
	// (add) Token: 0x06001A71 RID: 6769 RVA: 0x000A7A84 File Offset: 0x000A5C84
	// (remove) Token: 0x06001A72 RID: 6770 RVA: 0x000A7ABC File Offset: 0x000A5CBC
	public event Action AreasReceived;

	// Token: 0x1400005D RID: 93
	// (add) Token: 0x06001A73 RID: 6771 RVA: 0x000A7AF4 File Offset: 0x000A5CF4
	// (remove) Token: 0x06001A74 RID: 6772 RVA: 0x000A7B2C File Offset: 0x000A5D2C
	public event Action DataSynced;

	// Token: 0x1400005E RID: 94
	// (add) Token: 0x06001A75 RID: 6773 RVA: 0x000A7B64 File Offset: 0x000A5D64
	// (remove) Token: 0x06001A76 RID: 6774 RVA: 0x000A7B9C File Offset: 0x000A5D9C
	public event Action FriendsUpdated;

	// Token: 0x1400005F RID: 95
	// (add) Token: 0x06001A77 RID: 6775 RVA: 0x000A7BD4 File Offset: 0x000A5DD4
	// (remove) Token: 0x06001A78 RID: 6776 RVA: 0x000A7C0C File Offset: 0x000A5E0C
	public event Action FriendRequestReceived;

	// Token: 0x14000060 RID: 96
	// (add) Token: 0x06001A79 RID: 6777 RVA: 0x000A7C44 File Offset: 0x000A5E44
	// (remove) Token: 0x06001A7A RID: 6778 RVA: 0x000A7C7C File Offset: 0x000A5E7C
	public event Action FriendRequestUpdated;

	// Token: 0x14000061 RID: 97
	// (add) Token: 0x06001A7B RID: 6779 RVA: 0x000A7CB4 File Offset: 0x000A5EB4
	// (remove) Token: 0x06001A7C RID: 6780 RVA: 0x000A7CEC File Offset: 0x000A5EEC
	public event Action<bool> GuildsUpdated;

	// Token: 0x14000062 RID: 98
	// (add) Token: 0x06001A7D RID: 6781 RVA: 0x000A7D24 File Offset: 0x000A5F24
	// (remove) Token: 0x06001A7E RID: 6782 RVA: 0x000A7D5C File Offset: 0x000A5F5C
	public event Action<string> GuildNameChanged;

	// Token: 0x14000063 RID: 99
	// (add) Token: 0x06001A7F RID: 6783 RVA: 0x000A7D94 File Offset: 0x000A5F94
	// (remove) Token: 0x06001A80 RID: 6784 RVA: 0x000A7DCC File Offset: 0x000A5FCC
	public event Action<string> GuildTagChanged;

	// Token: 0x14000064 RID: 100
	// (add) Token: 0x06001A81 RID: 6785 RVA: 0x000A7E04 File Offset: 0x000A6004
	// (remove) Token: 0x06001A82 RID: 6786 RVA: 0x000A7E3C File Offset: 0x000A603C
	public event Action<string> GuildMOTDUpdated;

	// Token: 0x14000065 RID: 101
	// (add) Token: 0x06001A83 RID: 6787 RVA: 0x000A7E74 File Offset: 0x000A6074
	// (remove) Token: 0x06001A84 RID: 6788 RVA: 0x000A7EAC File Offset: 0x000A60AC
	public event Action DailyTaskUpdated;

	// Token: 0x14000066 RID: 102
	// (add) Token: 0x06001A85 RID: 6789 RVA: 0x000A7EE4 File Offset: 0x000A60E4
	// (remove) Token: 0x06001A86 RID: 6790 RVA: 0x000A7F1C File Offset: 0x000A611C
	public event Action<int, DateTime, int> DailyRewardUpdated;

	// Token: 0x14000067 RID: 103
	// (add) Token: 0x06001A87 RID: 6791 RVA: 0x000A7F54 File Offset: 0x000A6154
	// (remove) Token: 0x06001A88 RID: 6792 RVA: 0x000A7F8C File Offset: 0x000A618C
	public event Action CurrencyUpdated;

	// Token: 0x14000068 RID: 104
	// (add) Token: 0x06001A89 RID: 6793 RVA: 0x000A7FC4 File Offset: 0x000A61C4
	// (remove) Token: 0x06001A8A RID: 6794 RVA: 0x000A7FFC File Offset: 0x000A61FC
	public event Action<int, int> ClassXPUpdated;

	// Token: 0x14000069 RID: 105
	// (add) Token: 0x06001A8B RID: 6795 RVA: 0x000A8034 File Offset: 0x000A6234
	// (remove) Token: 0x06001A8C RID: 6796 RVA: 0x000A806C File Offset: 0x000A626C
	public event Action<int, int> GloryXPUpdated;

	// Token: 0x1400006A RID: 106
	// (add) Token: 0x06001A8D RID: 6797 RVA: 0x000A80A4 File Offset: 0x000A62A4
	// (remove) Token: 0x06001A8E RID: 6798 RVA: 0x000A80DC File Offset: 0x000A62DC
	public event Action<int, int> ClassRankUpdated;

	// Token: 0x1400006B RID: 107
	// (add) Token: 0x06001A8F RID: 6799 RVA: 0x000A8114 File Offset: 0x000A6314
	// (remove) Token: 0x06001A90 RID: 6800 RVA: 0x000A814C File Offset: 0x000A634C
	public event Action<int> QuestAdded;

	// Token: 0x1400006C RID: 108
	// (add) Token: 0x06001A91 RID: 6801 RVA: 0x000A8184 File Offset: 0x000A6384
	// (remove) Token: 0x06001A92 RID: 6802 RVA: 0x000A81BC File Offset: 0x000A63BC
	public event Action<int> QuestRemoved;

	// Token: 0x1400006D RID: 109
	// (add) Token: 0x06001A93 RID: 6803 RVA: 0x000A81F4 File Offset: 0x000A63F4
	// (remove) Token: 0x06001A94 RID: 6804 RVA: 0x000A822C File Offset: 0x000A642C
	public event Action<int> QuestTurnedIn;

	// Token: 0x1400006E RID: 110
	// (add) Token: 0x06001A95 RID: 6805 RVA: 0x000A8264 File Offset: 0x000A6464
	// (remove) Token: 0x06001A96 RID: 6806 RVA: 0x000A829C File Offset: 0x000A649C
	public event Action<int> ClassAdded;

	// Token: 0x1400006F RID: 111
	// (add) Token: 0x06001A97 RID: 6807 RVA: 0x000A82D4 File Offset: 0x000A64D4
	// (remove) Token: 0x06001A98 RID: 6808 RVA: 0x000A830C File Offset: 0x000A650C
	public event Action<int> ClassEquipped;

	// Token: 0x14000070 RID: 112
	// (add) Token: 0x06001A99 RID: 6809 RVA: 0x000A8344 File Offset: 0x000A6544
	// (remove) Token: 0x06001A9A RID: 6810 RVA: 0x000A837C File Offset: 0x000A657C
	public event Action<int> BankCountUpdated;

	// Token: 0x14000071 RID: 113
	// (add) Token: 0x06001A9B RID: 6811 RVA: 0x000A83B4 File Offset: 0x000A65B4
	// (remove) Token: 0x06001A9C RID: 6812 RVA: 0x000A83EC File Offset: 0x000A65EC
	public event Action<int, int> XPUpdated;

	// Token: 0x14000072 RID: 114
	// (add) Token: 0x06001A9D RID: 6813 RVA: 0x000A8424 File Offset: 0x000A6624
	// (remove) Token: 0x06001A9E RID: 6814 RVA: 0x000A845C File Offset: 0x000A665C
	public event Action<int, int> QuestObjectiveUpdated;

	// Token: 0x14000073 RID: 115
	// (add) Token: 0x06001A9F RID: 6815 RVA: 0x000A8494 File Offset: 0x000A6694
	// (remove) Token: 0x06001AA0 RID: 6816 RVA: 0x000A84CC File Offset: 0x000A66CC
	public event Action<int, int> QuestStringUpdated;

	// Token: 0x14000074 RID: 116
	// (add) Token: 0x06001AA1 RID: 6817 RVA: 0x000A8504 File Offset: 0x000A6704
	// (remove) Token: 0x06001AA2 RID: 6818 RVA: 0x000A853C File Offset: 0x000A673C
	public event Action<long, int, int, InventoryItem> ItemTransferred;

	// Token: 0x14000075 RID: 117
	// (add) Token: 0x06001AA3 RID: 6819 RVA: 0x000A8574 File Offset: 0x000A6774
	// (remove) Token: 0x06001AA4 RID: 6820 RVA: 0x000A85AC File Offset: 0x000A67AC
	public event Action<InventoryItem> ItemAdded;

	// Token: 0x14000076 RID: 118
	// (add) Token: 0x06001AA5 RID: 6821 RVA: 0x000A85E4 File Offset: 0x000A67E4
	// (remove) Token: 0x06001AA6 RID: 6822 RVA: 0x000A861C File Offset: 0x000A681C
	public event Action<InventoryItem> ItemRemoved;

	// Token: 0x14000077 RID: 119
	// (add) Token: 0x06001AA7 RID: 6823 RVA: 0x000A8654 File Offset: 0x000A6854
	// (remove) Token: 0x06001AA8 RID: 6824 RVA: 0x000A868C File Offset: 0x000A688C
	public event Action<InventoryItem> ItemUpdated;

	// Token: 0x14000078 RID: 120
	// (add) Token: 0x06001AA9 RID: 6825 RVA: 0x000A86C4 File Offset: 0x000A68C4
	// (remove) Token: 0x06001AAA RID: 6826 RVA: 0x000A86FC File Offset: 0x000A68FC
	public event Action<InventoryItem> ItemEquipped;

	// Token: 0x14000079 RID: 121
	// (add) Token: 0x06001AAB RID: 6827 RVA: 0x000A8734 File Offset: 0x000A6934
	// (remove) Token: 0x06001AAC RID: 6828 RVA: 0x000A876C File Offset: 0x000A696C
	public event Action<InventoryItem> ItemUnequipped;

	// Token: 0x1400007A RID: 122
	// (add) Token: 0x06001AAD RID: 6829 RVA: 0x000A87A4 File Offset: 0x000A69A4
	// (remove) Token: 0x06001AAE RID: 6830 RVA: 0x000A87DC File Offset: 0x000A69DC
	public event Action InventoryReload;

	// Token: 0x1400007B RID: 123
	// (add) Token: 0x06001AAF RID: 6831 RVA: 0x000A8814 File Offset: 0x000A6A14
	// (remove) Token: 0x06001AB0 RID: 6832 RVA: 0x000A884C File Offset: 0x000A6A4C
	public event Action<int, int> TradeSkillXPUpdated;

	// Token: 0x1400007C RID: 124
	// (add) Token: 0x06001AB1 RID: 6833 RVA: 0x000A8884 File Offset: 0x000A6A84
	// (remove) Token: 0x06001AB2 RID: 6834 RVA: 0x000A88BC File Offset: 0x000A6ABC
	public event Action<InventoryItem> InfusionFinished;

	// Token: 0x1400007D RID: 125
	// (add) Token: 0x06001AB3 RID: 6835 RVA: 0x000A88F4 File Offset: 0x000A6AF4
	// (remove) Token: 0x06001AB4 RID: 6836 RVA: 0x000A892C File Offset: 0x000A6B2C
	public event Action<ItemModifier> modifierRerolled;

	// Token: 0x1400007E RID: 126
	// (add) Token: 0x06001AB5 RID: 6837 RVA: 0x000A8964 File Offset: 0x000A6B64
	// (remove) Token: 0x06001AB6 RID: 6838 RVA: 0x000A899C File Offset: 0x000A6B9C
	public event Action<InventoryItem> modifierConfirmed;

	// Token: 0x1700037F RID: 895
	// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x000A89D1 File Offset: 0x000A6BD1
	public bool IsCastingMachine
	{
		get
		{
			return this.CastMachineID > -1;
		}
	}

	// Token: 0x1400007F RID: 127
	// (add) Token: 0x06001AB8 RID: 6840 RVA: 0x000A89DC File Offset: 0x000A6BDC
	// (remove) Token: 0x06001AB9 RID: 6841 RVA: 0x000A8A14 File Offset: 0x000A6C14
	public event Action<Merge> MergeAdded;

	// Token: 0x14000080 RID: 128
	// (add) Token: 0x06001ABA RID: 6842 RVA: 0x000A8A4C File Offset: 0x000A6C4C
	// (remove) Token: 0x06001ABB RID: 6843 RVA: 0x000A8A84 File Offset: 0x000A6C84
	public event Action<Merge> MergeRemoved;

	// Token: 0x14000081 RID: 129
	// (add) Token: 0x06001ABC RID: 6844 RVA: 0x000A8ABC File Offset: 0x000A6CBC
	// (remove) Token: 0x06001ABD RID: 6845 RVA: 0x000A8AF4 File Offset: 0x000A6CF4
	public event Action<int, List<InventoryItem>> BankLoaded;

	// Token: 0x14000082 RID: 130
	// (add) Token: 0x06001ABE RID: 6846 RVA: 0x000A8B2C File Offset: 0x000A6D2C
	// (remove) Token: 0x06001ABF RID: 6847 RVA: 0x000A8B64 File Offset: 0x000A6D64
	public event Action<Dictionary<int, List<InventoryItem>>> AllBanksLoaded;

	// Token: 0x14000083 RID: 131
	// (add) Token: 0x06001AC0 RID: 6848 RVA: 0x000A8B9C File Offset: 0x000A6D9C
	// (remove) Token: 0x06001AC1 RID: 6849 RVA: 0x000A8BD4 File Offset: 0x000A6DD4
	public event Action<string, byte, bool> BitFlagUpdated;

	// Token: 0x14000084 RID: 132
	// (add) Token: 0x06001AC2 RID: 6850 RVA: 0x000A8C0C File Offset: 0x000A6E0C
	// (remove) Token: 0x06001AC3 RID: 6851 RVA: 0x000A8C44 File Offset: 0x000A6E44
	public event Action<int> BagSpaceUpdated;

	// Token: 0x14000085 RID: 133
	// (add) Token: 0x06001AC4 RID: 6852 RVA: 0x000A8C7C File Offset: 0x000A6E7C
	// (remove) Token: 0x06001AC5 RID: 6853 RVA: 0x000A8CB4 File Offset: 0x000A6EB4
	public event Action<NPC> InteractingNPCUpdated;

	// Token: 0x17000380 RID: 896
	// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x000A8CE9 File Offset: 0x000A6EE9
	public CharClass CurrentClass
	{
		get
		{
			return this.charClasses.FirstOrDefault((CharClass x) => x.bEquip);
		}
	}

	// Token: 0x17000381 RID: 897
	// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x000A8D15 File Offset: 0x000A6F15
	public int EquippedClassID
	{
		get
		{
			return this.CurrentClass.ClassID;
		}
	}

	// Token: 0x17000382 RID: 898
	// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x000A8D22 File Offset: 0x000A6F22
	// (set) Token: 0x06001AC9 RID: 6857 RVA: 0x000A8D2F File Offset: 0x000A6F2F
	public int EquippedClassXP
	{
		get
		{
			return this.CurrentClass.ClassXP;
		}
		set
		{
			this.CurrentClass.ClassXP = value;
		}
	}

	// Token: 0x17000383 RID: 899
	// (get) Token: 0x06001ACA RID: 6858 RVA: 0x000A8D3D File Offset: 0x000A6F3D
	public int EquippedClassRank
	{
		get
		{
			return this.CurrentClass.ClassRank;
		}
	}

	// Token: 0x17000384 RID: 900
	// (get) Token: 0x06001ACB RID: 6859 RVA: 0x000A8D4A File Offset: 0x000A6F4A
	public int ScaledClassRank
	{
		get
		{
			if (!Game.Instance.AreaData.HasPvp && !Game.Instance.AreaData.IsPvpLobby)
			{
				return this.EquippedClassRank;
			}
			return 10;
		}
	}

	// Token: 0x17000385 RID: 901
	// (get) Token: 0x06001ACC RID: 6860 RVA: 0x000A8D77 File Offset: 0x000A6F77
	public int EquippedClassGloryRank
	{
		get
		{
			return this.CurrentClass.ClassGloryRank;
		}
	}

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x06001ACD RID: 6861 RVA: 0x000A8D84 File Offset: 0x000A6F84
	public int TotalClassRank
	{
		get
		{
			return (from x in this.charClasses
			where !x.ToCombatClass().IsSkin
			select x).Sum((CharClass x) => x.ClassRank);
		}
	}

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x06001ACE RID: 6862 RVA: 0x000A8DE0 File Offset: 0x000A6FE0
	public List<int> UnlockedCrossSkillIDs
	{
		get
		{
			return (from x in this.charClasses
			where x.ClassRank >= 10 || Game.Instance.AreaData.HasPvp || Game.Instance.AreaData.IsPvpLobby
			select x.ToCombatClass().Spells.Last<int>()).Distinct<int>().ToList<int>();
		}
	}

	// Token: 0x17000388 RID: 904
	// (get) Token: 0x06001ACF RID: 6863 RVA: 0x000A8E48 File Offset: 0x000A7048
	public int GloryLevel
	{
		get
		{
			int num = 0;
			foreach (CharClass charClass in this.charClasses)
			{
				num += charClass.ClassGloryRank;
			}
			return num;
		}
	}

	// Token: 0x14000086 RID: 134
	// (add) Token: 0x06001AD0 RID: 6864 RVA: 0x000A8EA0 File Offset: 0x000A70A0
	// (remove) Token: 0x06001AD1 RID: 6865 RVA: 0x000A8ED8 File Offset: 0x000A70D8
	public event Action<Quest> CurrentlyTrackedQuestUpdated;

	// Token: 0x14000087 RID: 135
	// (add) Token: 0x06001AD2 RID: 6866 RVA: 0x000A8F10 File Offset: 0x000A7110
	// (remove) Token: 0x06001AD3 RID: 6867 RVA: 0x000A8F48 File Offset: 0x000A7148
	public event Action<Quest> AvailableQuestUpdated;

	// Token: 0x17000389 RID: 905
	// (get) Token: 0x06001AD4 RID: 6868 RVA: 0x000A8F7D File Offset: 0x000A717D
	public bool HasCurrentlyTrackedQuest
	{
		get
		{
			return this.CurrentlyTrackedQuest != null;
		}
	}

	// Token: 0x1700038A RID: 906
	// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x000A8F88 File Offset: 0x000A7188
	// (set) Token: 0x06001AD6 RID: 6870 RVA: 0x000A8F90 File Offset: 0x000A7190
	public Quest CurrentlyTrackedQuest
	{
		get
		{
			return this.currentlyTrackedQuest;
		}
		private set
		{
			if (this.currentlyTrackedQuest != value)
			{
				this.currentlyTrackedQuest = value;
				if (this.CurrentlyTrackedQuestUpdated != null)
				{
					this.CurrentlyTrackedQuestUpdated(this.CurrentlyTrackedQuest);
				}
			}
		}
	}

	// Token: 0x1700038B RID: 907
	// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x000A8FBB File Offset: 0x000A71BB
	public bool HasAvailableQuest
	{
		get
		{
			return this.availableQuest != null;
		}
	}

	// Token: 0x1700038C RID: 908
	// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x000A8FC6 File Offset: 0x000A71C6
	// (set) Token: 0x06001AD9 RID: 6873 RVA: 0x000A8FCE File Offset: 0x000A71CE
	public Quest AvailableQuest
	{
		get
		{
			return this.availableQuest;
		}
		set
		{
			if (this.availableQuest != value)
			{
				this.availableQuest = value;
				if (this.AvailableQuestUpdated != null)
				{
					this.AvailableQuestUpdated(this.availableQuest);
				}
			}
		}
	}

	// Token: 0x06001ADB RID: 6875 RVA: 0x000A90FC File Offset: 0x000A72FC
	public void SetAllItems(Dictionary<int, List<InventoryItem>> items)
	{
		this.allItems = items;
		if (items != null)
		{
			foreach (KeyValuePair<int, List<InventoryItem>> keyValuePair in items)
			{
				Items.Add((from iItem in keyValuePair.Value
				select iItem).ToList<Item>());
			}
		}
		if (this.allItems == null)
		{
			this.allItems = new Dictionary<int, List<InventoryItem>>();
			this.allItems[0] = new List<InventoryItem>();
		}
	}

	// Token: 0x06001ADC RID: 6876 RVA: 0x000A91A8 File Offset: 0x000A73A8
	public int CountItemsInBank(int bankID = 0)
	{
		return this.allItems[bankID].Count((InventoryItem p) => p.TakesBagSpace);
	}

	// Token: 0x06001ADD RID: 6877 RVA: 0x000A91DA File Offset: 0x000A73DA
	public bool HasBadgeID(int badgeID)
	{
		return this.HasBadge(Badges.Get(badgeID));
	}

	// Token: 0x06001ADE RID: 6878 RVA: 0x000A91E8 File Offset: 0x000A73E8
	public bool HasBadge(Badge badge)
	{
		return badge != null && this.CheckBitFlag(badge.BitFlagName, (byte)badge.BitFlagIndex);
	}

	// Token: 0x06001ADF RID: 6879 RVA: 0x000A9202 File Offset: 0x000A7402
	public bool BitFlagExists(string name, byte index)
	{
		return !string.IsNullOrEmpty(name) && index > 0;
	}

	// Token: 0x06001AE0 RID: 6880 RVA: 0x000A9214 File Offset: 0x000A7414
	public bool CheckBitFlag(string name, byte index)
	{
		long num;
		return !this.BitFlagExists(name, index) || (this.BitFields.TryGetValue(name, out num) && Util.BitGet(num, (int)index));
	}

	// Token: 0x06001AE1 RID: 6881 RVA: 0x000A9248 File Offset: 0x000A7448
	public void SetBitFlag(string name, byte index, bool value)
	{
		if (!this.BitFlagExists(name, index))
		{
			return;
		}
		long num;
		if (this.BitFields.TryGetValue(name, out num))
		{
			this.BitFields[name] = (value ? Util.BitSet(num, (int)index) : Util.BitClear(num, (int)index));
		}
		if (this.BitFlagUpdated != null)
		{
			this.BitFlagUpdated(name, index, value);
		}
	}

	// Token: 0x06001AE2 RID: 6882 RVA: 0x000A92A8 File Offset: 0x000A74A8
	public bool HasMaxOfUniqueItem(Item item)
	{
		Func<InventoryItem, bool> <>9__1;
		return this.allItems.Values.Sum(delegate(List<InventoryItem> x)
		{
			Func<InventoryItem, bool> predicate;
			if ((predicate = <>9__1) == null)
			{
				predicate = (<>9__1 = ((InventoryItem y) => y.ID == item.ID));
			}
			return x.Where(predicate).Sum((InventoryItem z) => z.Qty);
		}) >= item.MaxStack;
	}

	// Token: 0x06001AE3 RID: 6883 RVA: 0x000A92F0 File Offset: 0x000A74F0
	public int GetItemCount(int itemID)
	{
		Func<InventoryItem, bool> <>9__1;
		return this.allItems.Values.Sum(delegate(List<InventoryItem> x)
		{
			Func<InventoryItem, bool> predicate;
			if ((predicate = <>9__1) == null)
			{
				predicate = (<>9__1 = ((InventoryItem y) => y.ID == itemID));
			}
			return x.Where(predicate).Sum((InventoryItem z) => z.Qty);
		});
	}

	// Token: 0x06001AE4 RID: 6884 RVA: 0x000A9328 File Offset: 0x000A7528
	public string CanAddItem(Item item)
	{
		if (!this.HasRoomInInventory(item))
		{
			return "Inventory is full";
		}
		Func<InventoryItem, bool> <>9__1;
		if (item.IsUnique && this.allItems.Values.Any(delegate(List<InventoryItem> x)
		{
			Func<InventoryItem, bool> predicate;
			if ((predicate = <>9__1) == null)
			{
				predicate = (<>9__1 = ((InventoryItem y) => y.ID == item.ID && y.BankID > 0));
			}
			return x.Any(predicate);
		}))
		{
			return "You have " + item.Name + " in the bank. You cannot have multiple of this item.";
		}
		if (!item.IsUnique || (!this.HasMaxOfUniqueItem(item) && this.GetItemCount(item.ID) + item.Qty <= item.MaxStack))
		{
			return "";
		}
		if (item.MaxStack == 1)
		{
			return "You cannot have any more " + item.Name;
		}
		return "You cannot have any more stacks of " + item.Name;
	}

	// Token: 0x06001AE5 RID: 6885 RVA: 0x000A9420 File Offset: 0x000A7620
	public bool AreBestItemsEquipped()
	{
		foreach (object obj in Enum.GetValues(typeof(EquipItemSlot)))
		{
			EquipItemSlot slot = (EquipItemSlot)obj;
			if (ItemSlots.IsPowerSlot(slot))
			{
				InventoryItem equippedItem = this.GetEquippedItem(slot);
				InventoryItem bestItemBySlot = this.GetBestItemBySlot(slot);
				if (equippedItem != bestItemBySlot)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06001AE6 RID: 6886 RVA: 0x000A94A0 File Offset: 0x000A76A0
	public InventoryItem GetBestItemBySlot(EquipItemSlot slot)
	{
		bool isWeapon = ItemSlots.IsWeaponSlot(slot);
		return (from i in this.items
		where i.CanBeEquipped && i.BankID == 0 && ((isWeapon && i.IsWeapon) || i.EquipSlot == slot) && !i.IsCosmetic
		orderby i.GetCombatPower() descending
		select i).FirstOrDefault<InventoryItem>();
	}

	// Token: 0x06001AE7 RID: 6887 RVA: 0x000A950B File Offset: 0x000A770B
	public bool IsGuardian()
	{
		return this.CheckBitFlag("ic9", 63);
	}

	// Token: 0x06001AE8 RID: 6888 RVA: 0x000A951A File Offset: 0x000A771A
	public void UpdateMC(int mc)
	{
		if (this.MC != mc)
		{
			this.MC = mc;
			this.OnCurrencyUpdated();
			AudioManager.PlaySfx("UI_Dragoncrystal_Transaction");
		}
	}

	// Token: 0x06001AE9 RID: 6889 RVA: 0x000A953C File Offset: 0x000A773C
	public void AddGold(int gold)
	{
		this.Gold += gold;
		this.OnCurrencyUpdated();
		AudioManager.PlaySfx("sfx_engine_gold");
	}

	// Token: 0x06001AEA RID: 6890 RVA: 0x000A955C File Offset: 0x000A775C
	public void UpdateGold(int gold)
	{
		if (this.Gold != gold)
		{
			this.Gold = gold;
			this.OnCurrencyUpdated();
			if (!UIFade.Instance.IsFading && !DialogueSlotManager.Instance.Inprogress)
			{
				AudioManager.PlaySfx("sfx_engine_gold");
			}
		}
	}

	// Token: 0x06001AEB RID: 6891 RVA: 0x000A9596 File Offset: 0x000A7796
	protected void OnCurrencyUpdated()
	{
		if (this.CurrencyUpdated != null)
		{
			this.CurrencyUpdated();
		}
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x000A95AB File Offset: 0x000A77AB
	public void AddXP(int xp)
	{
		this.XP += xp;
		this.OnXPUpdated();
	}

	// Token: 0x06001AED RID: 6893 RVA: 0x000A95C1 File Offset: 0x000A77C1
	public void UpdateXP(int xp)
	{
		this.XP = xp;
		this.OnXPUpdated();
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x000A95D0 File Offset: 0x000A77D0
	public void SetXP(int xp, int xptolevel)
	{
		this.XP = xp;
		this.XPToLevel = xptolevel;
		this.OnXPUpdated();
	}

	// Token: 0x06001AEF RID: 6895 RVA: 0x000A95E6 File Offset: 0x000A77E6
	protected void OnXPUpdated()
	{
		if (this.XPUpdated != null)
		{
			this.XPUpdated(this.XP, this.XPToLevel);
		}
	}

	// Token: 0x06001AF0 RID: 6896 RVA: 0x000A9608 File Offset: 0x000A7808
	public void AddClassXP(int classID, int classXP)
	{
		if (classXP > 0)
		{
			this.charClasses.First((CharClass x) => x.ClassID == classID).ClassXP += classXP;
			this.OnClassXPUpdated(classID);
		}
	}

	// Token: 0x06001AF1 RID: 6897 RVA: 0x000A9658 File Offset: 0x000A7858
	public void UpdateClassXP(int classID, int classXP)
	{
		CharClass mClass = this.charClasses.First((CharClass x) => x.ClassID == classID);
		if (mClass != null && mClass.ClassXP != classXP)
		{
			mClass.ClassXP = classXP;
			this.OnClassXPUpdated(classID);
		}
		if (mClass.ToCombatClass().IsSkin)
		{
			this.charClasses.First((CharClass x) => x.ClassID == mClass.ToCombatClass().SkinClassID).ClassXP = classXP;
			return;
		}
		for (int i = 0; i < this.charClasses.Count; i++)
		{
			if (this.charClasses[i].ToCombatClass().SkinClassID == classID)
			{
				this.charClasses[i].ClassXP = classXP;
			}
		}
	}

	// Token: 0x06001AF2 RID: 6898 RVA: 0x000A9734 File Offset: 0x000A7934
	public void UpdateGloryXP(int classID, int gloryXP)
	{
		CharClass charClass = this.charClasses.First((CharClass x) => x.ClassID == classID);
		if (charClass != null)
		{
			charClass.ClassGlory += gloryXP;
			this.OnGloryXPUpdated(classID, gloryXP);
		}
	}

	// Token: 0x06001AF3 RID: 6899 RVA: 0x000A9784 File Offset: 0x000A7984
	public void UpdateTradeSkillXP(TradeSkillType tradeSkill, int xp)
	{
		this.tradeSkillXP[tradeSkill] = xp;
		this.OnTradeSkillXPUpdated(tradeSkill);
	}

	// Token: 0x06001AF4 RID: 6900 RVA: 0x000A979A File Offset: 0x000A799A
	public void SetTradeSkillXP(TradeSkillType tradeSkill, int xp, int xpToLevel)
	{
		this.tradeSkillXPToLevel[tradeSkill] = xpToLevel;
		this.tradeSkillXP[tradeSkill] = xp;
		this.OnTradeSkillXPUpdated(tradeSkill);
	}

	// Token: 0x06001AF5 RID: 6901 RVA: 0x000A97BD File Offset: 0x000A79BD
	public void OnTradeSkillXPUpdated(TradeSkillType tradeSkill)
	{
		if (this.TradeSkillXPUpdated != null)
		{
			this.TradeSkillXPUpdated(this.tradeSkillXP[tradeSkill], this.tradeSkillXPToLevel[tradeSkill]);
		}
	}

	// Token: 0x06001AF6 RID: 6902 RVA: 0x000A97EC File Offset: 0x000A79EC
	public int GetClassXP(int classID)
	{
		return this.charClasses.First((CharClass x) => x.ClassID == classID).ClassXP;
	}

	// Token: 0x06001AF7 RID: 6903 RVA: 0x000A9822 File Offset: 0x000A7A22
	public void OnClassXPUpdated(int classID)
	{
		if (this.ClassXPUpdated != null && Session.MyPlayerData.EquippedClassID == classID)
		{
			this.ClassXPUpdated(classID, this.GetClassXP(classID));
		}
	}

	// Token: 0x06001AF8 RID: 6904 RVA: 0x000A984C File Offset: 0x000A7A4C
	public void OnGloryXPUpdated(int classID, int gloryXP)
	{
		if (this.GloryXPUpdated != null)
		{
			this.GloryXPUpdated(classID, gloryXP);
		}
	}

	// Token: 0x06001AF9 RID: 6905 RVA: 0x000A9863 File Offset: 0x000A7A63
	public void OnClassRankUpdated(int classID)
	{
		if (this.ClassRankUpdated != null)
		{
			this.ClassRankUpdated(classID, this.GetClassRank(classID));
		}
	}

	// Token: 0x06001AFA RID: 6906 RVA: 0x000A9880 File Offset: 0x000A7A80
	public bool HasClassUsingWeaponSlot(EquipItemSlot equipSlot)
	{
		return !ItemSlots.IsWeaponSlot(equipSlot) || this.charClasses.Any((CharClass c) => c.ToCombatClass().WeaponRequired == equipSlot);
	}

	// Token: 0x06001AFB RID: 6907 RVA: 0x000A98C0 File Offset: 0x000A7AC0
	public void OnDevModeToggled()
	{
		if (this.DevModeToggled != null)
		{
			this.DevModeToggled();
		}
	}

	// Token: 0x06001AFC RID: 6908 RVA: 0x000A98D5 File Offset: 0x000A7AD5
	protected void OnQuestStateUpdated()
	{
		if (this.QuestStateUpdated != null)
		{
			this.QuestStateUpdated();
		}
	}

	// Token: 0x06001AFD RID: 6909 RVA: 0x000A98EA File Offset: 0x000A7AEA
	protected void OnItemAdded(InventoryItem iItem)
	{
		if (this.ItemAdded != null)
		{
			this.ItemAdded(iItem);
		}
	}

	// Token: 0x06001AFE RID: 6910 RVA: 0x000A9900 File Offset: 0x000A7B00
	protected void OnItemRemoved(InventoryItem iItem)
	{
		if (this.ItemRemoved != null)
		{
			this.ItemRemoved(iItem);
		}
	}

	// Token: 0x06001AFF RID: 6911 RVA: 0x000A9916 File Offset: 0x000A7B16
	protected void OnItemUpdated(InventoryItem iItem)
	{
		if (this.ItemUpdated != null)
		{
			this.ItemUpdated(iItem);
		}
	}

	// Token: 0x06001B00 RID: 6912 RVA: 0x000A992C File Offset: 0x000A7B2C
	protected void OnItemEquipped(InventoryItem iItem)
	{
		if (this.ItemEquipped != null)
		{
			this.ItemEquipped(iItem);
		}
	}

	// Token: 0x06001B01 RID: 6913 RVA: 0x000A9942 File Offset: 0x000A7B42
	protected void OnItemUnequipped(InventoryItem iItem)
	{
		if (this.ItemUnequipped != null)
		{
			this.ItemUnequipped(iItem);
		}
	}

	// Token: 0x06001B02 RID: 6914 RVA: 0x000A9958 File Offset: 0x000A7B58
	public InventoryItem GetItem(long CharItemID)
	{
		for (int i = 0; i < this.items.Count; i++)
		{
			if (this.items[i].CharItemID == CharItemID)
			{
				return this.items[i];
			}
		}
		return null;
	}

	// Token: 0x06001B03 RID: 6915 RVA: 0x000A99A0 File Offset: 0x000A7BA0
	public int GetItemIndex(long CharItemID)
	{
		for (int i = 0; i < this.items.Count; i++)
		{
			if (this.items[i].CharItemID == CharItemID)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06001B04 RID: 6916 RVA: 0x000A99DC File Offset: 0x000A7BDC
	public int GetInventoryItemCount(int itemID)
	{
		int num = 0;
		foreach (InventoryItem inventoryItem in this.allItems[0])
		{
			if (inventoryItem.ID == itemID)
			{
				num += inventoryItem.Qty;
			}
		}
		return num;
	}

	// Token: 0x06001B05 RID: 6917 RVA: 0x000A9A44 File Offset: 0x000A7C44
	public string GetComparisonStatText(Item item)
	{
		if (!item.HasStats)
		{
			return "";
		}
		string text = "";
		InventoryItem inventoryItem = this.GetEquippedItem(item.EquipSlot) ?? new InventoryItem();
		if (item.DisplayMaxHealth != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(inventoryItem.DisplayMaxHealth, item.DisplayMaxHealth, Stat.Health) + "\n";
		}
		if (item.DisplayAttack != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(inventoryItem.DisplayAttack, item.DisplayAttack, Stat.Attack) + "\n";
		}
		if (item.DisplayArmor != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(inventoryItem.DisplayArmor, item.DisplayArmor, Stat.Armor) + "\n";
		}
		if (item.DisplayEvasion != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(inventoryItem.DisplayEvasion, item.DisplayEvasion, Stat.Evasion) + "\n";
		}
		if (item.DisplayCrit != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(inventoryItem.DisplayCrit, item.DisplayCrit, Stat.Crit) + "\n";
		}
		if (item.DisplayHaste != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(inventoryItem.DisplayHaste, item.DisplayHaste, Stat.Haste) + "\n";
		}
		return text.Trim('\n');
	}

	// Token: 0x06001B06 RID: 6918 RVA: 0x000A9B88 File Offset: 0x000A7D88
	public string GetComparisonStatText(Item item, Item initialItem)
	{
		if (!item.HasStats)
		{
			return "";
		}
		string text = "";
		if (item.DisplayMaxHealth != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(initialItem.DisplayMaxHealth, item.DisplayMaxHealth, Stat.Health) + "\n";
		}
		if (item.DisplayAttack != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(initialItem.DisplayAttack, item.DisplayAttack, Stat.Attack) + "\n";
		}
		if (item.DisplayArmor != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(initialItem.DisplayArmor, item.DisplayArmor, Stat.Armor) + "\n";
		}
		if (item.DisplayEvasion != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(initialItem.DisplayEvasion, item.DisplayEvasion, Stat.Evasion) + "\n";
		}
		if (item.DisplayCrit != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(initialItem.DisplayCrit, item.DisplayCrit, Stat.Crit) + "\n";
		}
		if (item.DisplayHaste != 0f)
		{
			text = text + MyPlayerData.GetStatComparison(initialItem.DisplayHaste, item.DisplayHaste, Stat.Haste) + "\n";
		}
		return text.Trim('\n');
	}

	// Token: 0x06001B07 RID: 6919 RVA: 0x000A9CB8 File Offset: 0x000A7EB8
	public static string GetStatComparison(float equippedValue, float compareValue, Stat displayStat)
	{
		float num = compareValue - equippedValue;
		string text;
		string text2;
		if (equippedValue < compareValue)
		{
			text = "005900";
			text2 = " +" + num.ToString();
		}
		else if (equippedValue > compareValue)
		{
			text = "ad0000";
			text2 = " " + num.ToString();
		}
		else
		{
			text = "5e5e5e";
			text2 = " +0";
		}
		return string.Concat(new string[]
		{
			"[000000]",
			compareValue.ToString(),
			" ",
			displayStat.ToString(),
			"[",
			text,
			"]",
			text2,
			"[-]"
		});
	}

	// Token: 0x06001B08 RID: 6920 RVA: 0x000A9D74 File Offset: 0x000A7F74
	public InventoryItem GetEquippedItem(EquipItemSlot slot)
	{
		return this.items.FirstOrDefault((InventoryItem i) => ((ItemSlots.IsWeaponSlot(slot) && i.IsWeapon) || i.EquipSlot == slot) && i.IsStatEquip && i.BankID == 0);
	}

	// Token: 0x06001B09 RID: 6921 RVA: 0x000A9DA8 File Offset: 0x000A7FA8
	public InventoryItem GetCosmeticItem(EquipItemSlot slot)
	{
		return this.items.FirstOrDefault((InventoryItem i) => i.EquipSlot == slot && i.IsCosmeticEquip && i.BankID == 0);
	}

	// Token: 0x06001B0A RID: 6922 RVA: 0x000A9DDC File Offset: 0x000A7FDC
	public void EquipItem(long CharItemID, InventoryItem.Equip equipID)
	{
		InventoryItem item = this.GetItem(CharItemID);
		if (item == null)
		{
			return;
		}
		EquipItemSlot weaponRequired = Entities.Instance.me.baseAsset.WeaponRequired;
		bool flag = equipID == InventoryItem.Equip.Stat && item.IsWeapon && !item.IsTool && item.EquipSlot != weaponRequired && this.GetCosmeticItem(weaponRequired) == null;
		foreach (InventoryItem inventoryItem in this.items)
		{
			if (flag && inventoryItem.IsWeapon && inventoryItem.EquipID == InventoryItem.Equip.Stat && inventoryItem.EquipSlot == weaponRequired)
			{
				inventoryItem.EquipID = InventoryItem.Equip.Cosmetic;
				this.OnItemEquipped(inventoryItem);
			}
			else if (inventoryItem.EquipID == equipID && ((equipID == InventoryItem.Equip.Stat && item.IsWeapon && inventoryItem.IsWeapon) || inventoryItem.EquipSlot == item.EquipSlot))
			{
				inventoryItem.EquipID = InventoryItem.Equip.None;
				this.OnItemUnequipped(inventoryItem);
			}
		}
		AudioManager.PlaySfx("UI_Equip_Gear");
		item.EquipID = equipID;
		this.OnItemEquipped(item);
	}

	// Token: 0x06001B0B RID: 6923 RVA: 0x000A9F00 File Offset: 0x000A8100
	public void UnequipItem(long charItemID)
	{
		InventoryItem item = this.GetItem(charItemID);
		if (item != null)
		{
			item.EquipID = InventoryItem.Equip.None;
			this.OnItemUnequipped(item);
			AudioManager.PlaySfx("UI_Equip_Gear");
		}
	}

	// Token: 0x06001B0C RID: 6924 RVA: 0x000A9F30 File Offset: 0x000A8130
	public void AddItem(InventoryItem inventoryItem)
	{
		this.items.Add(inventoryItem);
		Items.Add(inventoryItem);
		this.UpdateQuestObjective(inventoryItem);
		this.OnItemAdded(inventoryItem);
	}

	// Token: 0x06001B0D RID: 6925 RVA: 0x000A9F54 File Offset: 0x000A8154
	public void RemoveItem(long charItemID, int bankID)
	{
		InventoryItem item = this.GetItem(charItemID);
		if (item != null)
		{
			this.items.Remove(item);
			this.OnItemRemoved(item);
			this.UpdateQuestObjective(item);
			return;
		}
		if (this.LoadedBanks.Contains(bankID))
		{
			InventoryItem inventoryItem = this.allItems[bankID].Find((InventoryItem p) => p.CharItemID == charItemID);
			if (inventoryItem != null)
			{
				this.allItems[bankID].Remove(inventoryItem);
				this.OnItemRemoved(inventoryItem);
			}
		}
	}

	// Token: 0x06001B0E RID: 6926 RVA: 0x000A9FE4 File Offset: 0x000A81E4
	public void UpdateItem(long charItemID, int quantity, int bankID)
	{
		if (this.LoadedBanks.Contains(bankID))
		{
			InventoryItem inventoryItem = this.allItems[bankID].Find((InventoryItem p) => p.CharItemID == charItemID);
			if (inventoryItem != null)
			{
				inventoryItem.Qty = quantity;
				this.OnItemUpdated(inventoryItem);
				this.UpdateQuestObjective(inventoryItem);
				if (inventoryItem.Qty <= 0)
				{
					this.RemoveItem(charItemID, bankID);
				}
			}
		}
	}

	// Token: 0x06001B0F RID: 6927 RVA: 0x000AA058 File Offset: 0x000A8258
	public void InfuseConfirmation(InventoryItem charItem)
	{
		if (charItem != null)
		{
			this.items[this.GetItemIndex(charItem.CharItemID)] = charItem;
		}
		Action<InventoryItem> infusionFinished = this.InfusionFinished;
		if (infusionFinished == null)
		{
			return;
		}
		infusionFinished(charItem);
	}

	// Token: 0x06001B10 RID: 6928 RVA: 0x000AA086 File Offset: 0x000A8286
	public void ExtractConfirmation(InventoryItem charItem)
	{
		if (charItem != null)
		{
			this.items[this.GetItemIndex(charItem.CharItemID)] = charItem;
		}
	}

	// Token: 0x06001B11 RID: 6929 RVA: 0x000AA0A3 File Offset: 0x000A82A3
	public void ItemRerollResponse(ItemModifier modifier)
	{
		Action<ItemModifier> action = this.modifierRerolled;
		if (action == null)
		{
			return;
		}
		action(modifier);
	}

	// Token: 0x06001B12 RID: 6930 RVA: 0x000AA0B6 File Offset: 0x000A82B6
	public void ItemModifierRerollConfirmation(InventoryItem charItem)
	{
		if (charItem != null)
		{
			this.items[this.GetItemIndex(charItem.CharItemID)] = charItem;
			Action<InventoryItem> action = this.modifierConfirmed;
			if (action == null)
			{
				return;
			}
			action(charItem);
		}
	}

	// Token: 0x06001B13 RID: 6931 RVA: 0x000AA0E4 File Offset: 0x000A82E4
	public void SellItem(long charItemID, int quantity)
	{
		InventoryItem item = this.GetItem(charItemID);
		if (item != null)
		{
			if (quantity >= item.Qty)
			{
				this.RemoveItem(charItemID, 0);
				return;
			}
			this.UpdateItem(charItemID, item.Qty - quantity, 0);
		}
	}

	// Token: 0x06001B14 RID: 6932 RVA: 0x000AA11E File Offset: 0x000A831E
	public void SetBankCount(int count)
	{
		this.BankVaultCount = count;
		if (this.BankCountUpdated != null)
		{
			this.BankCountUpdated(this.CurrentBankVault);
		}
	}

	// Token: 0x06001B15 RID: 6933 RVA: 0x000AA140 File Offset: 0x000A8340
	public void ReloadInventory()
	{
		if (this.InventoryReload != null)
		{
			this.InventoryReload();
		}
	}

	// Token: 0x06001B16 RID: 6934 RVA: 0x000AA158 File Offset: 0x000A8358
	public void TransferItem(long charitemid, int fromBank, int toBank, int transferID)
	{
		InventoryItem inventoryItem = null;
		if (this.LoadedBanks.Contains(fromBank))
		{
			inventoryItem = this.allItems[fromBank].Find((InventoryItem p) => p.CharItemID == charitemid);
		}
		if (inventoryItem != null)
		{
			this.allItems[fromBank].Remove(inventoryItem);
			inventoryItem.BankID = toBank;
			inventoryItem.TransferID = transferID;
			if (this.LoadedBanks.Contains(toBank))
			{
				this.allItems[toBank].Add(inventoryItem);
			}
			if (this.ItemTransferred != null)
			{
				this.ItemTransferred(charitemid, fromBank, toBank, inventoryItem);
			}
			if (fromBank == 0 && this.ItemRemoved != null)
			{
				this.ItemRemoved(inventoryItem);
			}
			if (toBank == 0 && this.ItemAdded != null)
			{
				this.ItemAdded(inventoryItem);
			}
		}
	}

	// Token: 0x06001B17 RID: 6935 RVA: 0x000AA234 File Offset: 0x000A8434
	public void SetBankItems(int bankID, List<InventoryItem> items)
	{
		this.LoadedBanks.Add(bankID);
		this.allItems[bankID] = (items ?? new List<InventoryItem>());
		Action<int, List<InventoryItem>> bankLoaded = this.BankLoaded;
		if (bankLoaded == null)
		{
			return;
		}
		bankLoaded(bankID, this.allItems[bankID]);
	}

	// Token: 0x06001B18 RID: 6936 RVA: 0x000AA284 File Offset: 0x000A8484
	public void SetAllBankItems(Dictionary<int, List<InventoryItem>> items)
	{
		foreach (KeyValuePair<int, List<InventoryItem>> keyValuePair in items)
		{
			this.LoadedBanks.Add(keyValuePair.Key);
			this.allItems[keyValuePair.Key] = ((items[keyValuePair.Key] == null) ? new List<InventoryItem>() : items[keyValuePair.Key]);
		}
		Action<Dictionary<int, List<InventoryItem>>> allBanksLoaded = this.AllBanksLoaded;
		if (allBanksLoaded == null)
		{
			return;
		}
		allBanksLoaded(items);
	}

	// Token: 0x06001B19 RID: 6937 RVA: 0x000AA324 File Offset: 0x000A8524
	public bool HasItem(int itemID, int bankID = 0)
	{
		return this.allItems[bankID].FirstOrDefault((InventoryItem x) => x.ID == itemID) != null;
	}

	// Token: 0x06001B1A RID: 6938 RVA: 0x000AA360 File Offset: 0x000A8560
	public bool HasItemInInventory(int itemID)
	{
		return this.items.FirstOrDefault((InventoryItem x) => x.ID == itemID) != null;
	}

	// Token: 0x06001B1B RID: 6939 RVA: 0x000AA394 File Offset: 0x000A8594
	public bool HasItemInBank(int itemID)
	{
		Func<InventoryItem, bool> <>9__1;
		return this.allItems.Values.Any(delegate(List<InventoryItem> x)
		{
			Func<InventoryItem, bool> predicate;
			if ((predicate = <>9__1) == null)
			{
				predicate = (<>9__1 = ((InventoryItem y) => y.ID == itemID && y.BankID > 0));
			}
			return x.Any(predicate);
		});
	}

	// Token: 0x06001B1C RID: 6940 RVA: 0x000AA3CC File Offset: 0x000A85CC
	public bool HasCharItem(long charItemID)
	{
		return this.items.Find((InventoryItem p) => p.CharItemID == charItemID) != null;
	}

	// Token: 0x06001B1D RID: 6941 RVA: 0x000AA400 File Offset: 0x000A8600
	public bool HasCharItem(long charItemID, out InventoryItem charItem)
	{
		charItem = this.items.Find((InventoryItem p) => p.CharItemID == charItemID);
		return charItem != null;
	}

	// Token: 0x06001B1E RID: 6942 RVA: 0x000AA438 File Offset: 0x000A8638
	public bool IsStackableItem(int itemID)
	{
		return Items.Get(itemID).MaxStack > 1;
	}

	// Token: 0x06001B1F RID: 6943 RVA: 0x000AA448 File Offset: 0x000A8648
	public bool HasSlotsAvailableInInventory(int slotsNeeded)
	{
		return slotsNeeded <= 0 || this.CountItemsInBank(0) + slotsNeeded <= this.BagSlots;
	}

	// Token: 0x06001B20 RID: 6944 RVA: 0x000AA464 File Offset: 0x000A8664
	public bool HasRoomInInventory(Item itemToAdd)
	{
		return this.HasRoomInInventory(new List<Item>
		{
			itemToAdd
		});
	}

	// Token: 0x06001B21 RID: 6945 RVA: 0x000AA478 File Offset: 0x000A8678
	public bool HasRoomInInventory(List<Item> itemsToAdd)
	{
		int num = 0;
		if (itemsToAdd == null || itemsToAdd.Count == 0)
		{
			return true;
		}
		using (List<Item>.Enumerator enumerator = itemsToAdd.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Item item = enumerator.Current;
				if (item.TakesBagSpace)
				{
					int num2 = item.Qty;
					if (this.HasItemInInventory(item.ID))
					{
						foreach (InventoryItem inventoryItem in (from x in this.items
						where x.ID == item.ID
						select x).ToArray<InventoryItem>())
						{
							if (inventoryItem.Qty < inventoryItem.MaxStack)
							{
								int num3 = item.MaxStack - inventoryItem.Qty;
								if (num3 > num2)
								{
									num3 = num2;
								}
								num2 -= num3;
								if (num2 <= 0)
								{
									break;
								}
							}
						}
						if (num2 > 0)
						{
							int num4 = num2 / item.MaxStack;
							int num5 = num2 % item.MaxStack;
							int num6 = num4 + ((num5 > 0) ? 1 : 0);
							num += num6;
							if (!this.HasSlotsAvailableInInventory(num))
							{
								return false;
							}
						}
					}
					else
					{
						int num7 = num2 / item.MaxStack;
						int num8 = num2 % item.MaxStack;
						int num9 = num7 + ((num8 > 0) ? 1 : 0);
						num += num9;
						if (!this.HasSlotsAvailableInInventory(num))
						{
							return false;
						}
					}
				}
			}
		}
		return this.HasSlotsAvailableInInventory(num);
	}

	// Token: 0x06001B22 RID: 6946 RVA: 0x000AA610 File Offset: 0x000A8810
	public bool MeetsClassUnlockReqs(int classID)
	{
		CombatClass classByID = CombatClass.GetClassByID(classID);
		if (classByID == null)
		{
			return true;
		}
		return classByID.UnlockReqs.All((ClassUnlockReq req) => req.PlayerMeetsReq());
	}

	// Token: 0x06001B23 RID: 6947 RVA: 0x000AA654 File Offset: 0x000A8854
	public bool IsClassAvailable(CombatClass combatClass)
	{
		return combatClass != null && this.CheckBitFlag(combatClass.BitFlagName, combatClass.BitFlagIndex) && this.GetQSValue(combatClass.QSIndex) >= combatClass.QSValue && (!combatClass.bStaff || this.AccessLevel >= 50);
	}

	// Token: 0x06001B24 RID: 6948 RVA: 0x000AA6A8 File Offset: 0x000A88A8
	public bool OwnsClass(int classID)
	{
		return classID <= 0 || this.charClasses.Any((CharClass t) => classID == t.ClassID);
	}

	// Token: 0x06001B25 RID: 6949 RVA: 0x000AA6E4 File Offset: 0x000A88E4
	public void AddClass(CharClass charClass)
	{
		if (this.charClasses.FirstOrDefault((CharClass x) => x.ClassID == charClass.ClassID) == null)
		{
			this.charClasses.Add(charClass);
			Action<int> classAdded = this.ClassAdded;
			if (classAdded != null)
			{
				classAdded(charClass.ClassID);
			}
			Debug.Log("Added CharClass #" + charClass.ClassID.ToString() + " to MyPlayerData CharClasses");
			return;
		}
		Debug.Log("Error - Already owns classID " + charClass.ClassID.ToString());
	}

	// Token: 0x06001B26 RID: 6950 RVA: 0x000AA788 File Offset: 0x000A8988
	public void EquipClass(int classID)
	{
		if (this.charClasses.FirstOrDefault((CharClass x) => x.ClassID == classID) == null)
		{
			return;
		}
		AudioManager.PlaySfx("UI_Change_Class");
		foreach (CharClass charClass in this.charClasses)
		{
			charClass.bEquip = (charClass.ClassID == classID);
		}
		Action<int> classEquipped = this.ClassEquipped;
		if (classEquipped == null)
		{
			return;
		}
		classEquipped(classID);
	}

	// Token: 0x06001B27 RID: 6951 RVA: 0x000AA830 File Offset: 0x000A8A30
	public void RefreshActions()
	{
		Action refreshCustomActions = this.RefreshCustomActions;
		if (refreshCustomActions == null)
		{
			return;
		}
		refreshCustomActions();
	}

	// Token: 0x1700038D RID: 909
	// (get) Token: 0x06001B28 RID: 6952 RVA: 0x000AA842 File Offset: 0x000A8A42
	public ActionBar.ActionBarLayout CurrentActionBarLayout
	{
		get
		{
			if (Game.Instance.AreaData.PvpType == PvpType.None)
			{
				return ActionBar.ActionBarLayout.Pve;
			}
			return ActionBar.ActionBarLayout.Pvp;
		}
	}

	// Token: 0x1700038E RID: 910
	// (get) Token: 0x06001B29 RID: 6953 RVA: 0x000AA858 File Offset: 0x000A8A58
	public ActionBar CurrentActionBar
	{
		get
		{
			return this.ActionBars[this.CurrentActionBarLayout];
		}
	}

	// Token: 0x1700038F RID: 911
	// (get) Token: 0x06001B2A RID: 6954 RVA: 0x000AA86C File Offset: 0x000A8A6C
	public List<SpellTemplate> MySpells
	{
		get
		{
			Entity me = Entities.Instance.me;
			List<SpellTemplate> list = (from ID in me.CombatClass.Spells
			where ID != me.CombatClass.CrossSkillID
			select SpellTemplates.Get(ID, me.effects, me.ScaledClassRank, me.CombatClass.ID, me.comboState.Get(ID))).ToList<SpellTemplate>();
			list.RemoveAll((SpellTemplate skill) => skill == null);
			return list;
		}
	}

	// Token: 0x06001B2B RID: 6955 RVA: 0x000AA8EC File Offset: 0x000A8AEC
	public void AddQuest(int questID)
	{
		if (!this.CurQuests.Contains(questID))
		{
			this.CurQuests.Add(questID);
			Quest quest = Quests.Get(questID);
			if (!quest.IsSagaQuest)
			{
				this.questAreas.Add(quest.MapID);
			}
			Action<int> questAdded = this.QuestAdded;
			if (questAdded != null)
			{
				questAdded(questID);
			}
			this.OnQuestStateUpdated();
		}
	}

	// Token: 0x06001B2C RID: 6956 RVA: 0x000AA94B File Offset: 0x000A8B4B
	public bool HasQuest(int questID)
	{
		return this.CurQuests.Contains(questID);
	}

	// Token: 0x06001B2D RID: 6957 RVA: 0x000AA95C File Offset: 0x000A8B5C
	public bool IsQuestComplete(int questID)
	{
		if (!this.CurQuests.Contains(questID))
		{
			return false;
		}
		Quest quest = Quests.Get(questID);
		if (quest == null)
		{
			return false;
		}
		foreach (QuestObjective questObjective in quest.Objectives)
		{
			if (this.GetQuestObjectiveProgress(questObjective) < questObjective.Qty)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001B2E RID: 6958 RVA: 0x000AA9DC File Offset: 0x000A8BDC
	public bool CanSendUniqueRewardToBank(Quest quest)
	{
		return (from x in quest.ClaimableRewards
		where x.IsUnique
		select x).Any((QuestRewardItem x) => this.HasItemInBank(x.ID) && this.GetItemCount(x.ID) < x.MaxStack && x.MaxStack > 1);
	}

	// Token: 0x06001B2F RID: 6959 RVA: 0x000AAA1C File Offset: 0x000A8C1C
	public string CanTurnIn(Quest quest, Queue<int> ChosenRewardIDs)
	{
		using (List<QuestObjective>.Enumerator enumerator = quest.Objectives.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				QuestObjective objective = enumerator.Current;
				if (objective.Type == QuestObjectiveType.Turnin)
				{
					int num = (from x in this.items
					where x.ID == objective.RefID
					select x).Sum((InventoryItem x) => x.Qty);
					int num2 = (from x in this.items
					where x.ID == objective.RefID && !x.IsEquipped
					select x).Sum((InventoryItem x) => x.Qty);
					if (num < objective.Qty)
					{
						return "Required item not found";
					}
					if (num2 < objective.Qty)
					{
						return "Required item is currently equipped";
					}
				}
			}
		}
		if (quest.QuestRewardType == QuestRewardType.Default)
		{
			if (!this.HasRoomInInventory((from x in quest.ClaimableRewards
			where !x.IsUnique || (x.IsUnique && this.GetItemCount(x.ID) == 0)
			select x).ToList<Item>()))
			{
				return "Not enough inventory space for the quest rewards!";
			}
		}
		if (quest.QuestRewardType == QuestRewardType.Choice)
		{
			if ((from x in quest.ClaimableRewards
			where x.IsUnique && ChosenRewardIDs.Contains(x.ID)
			select x).Any((QuestRewardItem x) => this.GetItemCount(x.ID) + x.Qty > x.MaxStack))
			{
				return "Unique item is at max stack";
			}
		}
		else if (quest.QuestRewardType == QuestRewardType.Default)
		{
			if ((from x in quest.ClaimableRewards
			where x.IsUnique
			select x).Any((QuestRewardItem x) => this.GetItemCount(x.ID) + x.Qty > x.MaxStack))
			{
				return "Unique item is at max stack";
			}
		}
		return "";
	}

	// Token: 0x06001B30 RID: 6960 RVA: 0x000AAC2C File Offset: 0x000A8E2C
	public string CanCraft(Merge merge)
	{
		if (merge.IsUnique && this.GetItemCount(merge.ID) >= merge.MaxStack)
		{
			Func<InventoryItem, bool> <>9__1;
			if (this.allItems.Values.Any(delegate(List<InventoryItem> x)
			{
				Func<InventoryItem, bool> predicate;
				if ((predicate = <>9__1) == null)
				{
					predicate = (<>9__1 = ((InventoryItem y) => y.ID == merge.ID && y.BankID > 0));
				}
				return x.Any(predicate);
			}))
			{
				return "You have '" + merge.Name + "' in bank. You cannot have any more of this item!";
			}
			return "You cannot have any more '" + merge.Name + "'.";
		}
		else
		{
			if (this.Gold < merge.MergeCost)
			{
				return "You don't have enough gold.";
			}
			using (List<MergeItem>.Enumerator enumerator = merge.MergeItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MergeItem mat = enumerator.Current;
					int num = (from x in this.items
					where x.ID == mat.ID
					select x).Sum((InventoryItem x) => x.Qty);
					int num2 = (from x in this.items
					where x.ID == mat.ID && !x.IsEquipped
					select x).Sum((InventoryItem x) => x.Qty);
					if (num < mat.Qty)
					{
						return "Required item not found";
					}
					if (num2 < mat.Qty)
					{
						return "Required item is currently equipped";
					}
				}
			}
			return "";
		}
	}

	// Token: 0x06001B31 RID: 6961 RVA: 0x000AADE0 File Offset: 0x000A8FE0
	public bool IsItemEquipped(int itemID)
	{
		foreach (InventoryItem inventoryItem in this.items)
		{
			if (inventoryItem.ID == itemID && inventoryItem.IsEquipped)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001B32 RID: 6962 RVA: 0x000AAE44 File Offset: 0x000A9044
	public bool IsQuestObjectiveCompleted(int questID, int QOID)
	{
		Quest quest = Quests.Get(questID);
		if (quest == null)
		{
			return false;
		}
		foreach (QuestObjective questObjective in quest.Objectives)
		{
			if (questObjective.ID == QOID)
			{
				return this.GetQuestObjectiveProgress(questObjective) >= questObjective.Qty;
			}
		}
		return false;
	}

	// Token: 0x06001B33 RID: 6963 RVA: 0x000AAEC0 File Offset: 0x000A90C0
	public bool IsQuestObjectiveInProgress(int questID, int QOID)
	{
		Quest quest = Quests.Get(questID);
		if (quest == null)
		{
			return false;
		}
		foreach (QuestObjective questObjective in quest.Objectives)
		{
			if (questObjective.ID == QOID)
			{
				return this.GetQuestObjectiveProgress(questObjective) < questObjective.Qty;
			}
		}
		return false;
	}

	// Token: 0x06001B34 RID: 6964 RVA: 0x000AAF38 File Offset: 0x000A9138
	public int GetQuestObjectiveProgress(QuestObjective qo)
	{
		if (qo.Type == QuestObjectiveType.Turnin)
		{
			return this.GetInventoryItemCount(qo.RefID);
		}
		if (qo.Type == QuestObjectiveType.QuestString)
		{
			return this.GetQSValue(qo.RefID);
		}
		if (this.CurQuestObjectives.ContainsKey(qo.ID))
		{
			return this.CurQuestObjectives[qo.ID];
		}
		return 0;
	}

	// Token: 0x06001B35 RID: 6965 RVA: 0x000AAF98 File Offset: 0x000A9198
	public string GetQuestObjectiveProgressText(QuestObjective qo)
	{
		if (qo.Type == QuestObjectiveType.QuestString)
		{
			return ((this.GetQuestObjectiveProgress(qo) >= qo.Qty) ? 1 : 0).ToString() + "/1 " + qo.Desc;
		}
		return string.Concat(new string[]
		{
			this.GetQuestObjectiveProgress(qo).ToString(),
			"/",
			qo.Qty.ToString(),
			" ",
			qo.Desc
		});
	}

	// Token: 0x06001B36 RID: 6966 RVA: 0x000AB020 File Offset: 0x000A9220
	public bool HasTalkObjectiveInProgress(int mapID, int cellID, int spawnID)
	{
		foreach (int id in this.CurQuests)
		{
			Quest quest = Quests.Get(id);
			if (quest != null)
			{
				foreach (QuestObjective questObjective in quest.Objectives)
				{
					if (questObjective.Type == QuestObjectiveType.Talk && questObjective.MapID == mapID && questObjective.CellID == cellID && questObjective.RefID == spawnID && this.GetQuestObjectiveProgress(questObjective) < questObjective.Qty)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06001B37 RID: 6967 RVA: 0x000AB0EC File Offset: 0x000A92EC
	public void UpdateQuestObjective(int qoid, int qty)
	{
		this.CurQuestObjectives[qoid] = qty;
		foreach (int id in this.CurQuests)
		{
			Quest quest = Quests.Get(id);
			if (quest != null)
			{
				foreach (QuestObjective questObjective in quest.Objectives)
				{
					if (questObjective.Type != QuestObjectiveType.Turnin && questObjective.ID == qoid)
					{
						if (this.QuestObjectiveUpdated != null)
						{
							this.QuestObjectiveUpdated(quest.ID, questObjective.ID);
						}
						this.OnQuestStateUpdated();
					}
				}
			}
		}
	}

	// Token: 0x06001B38 RID: 6968 RVA: 0x000AB1C0 File Offset: 0x000A93C0
	private void UpdateQuestObjective(InventoryItem item)
	{
		foreach (int id in this.CurQuests)
		{
			Quest quest = Quests.Get(id);
			if (quest != null)
			{
				foreach (QuestObjective questObjective in quest.Objectives)
				{
					if (questObjective.Type == QuestObjectiveType.Turnin && questObjective.RefID == item.ID)
					{
						if (this.QuestObjectiveUpdated != null)
						{
							this.QuestObjectiveUpdated(quest.ID, questObjective.ID);
						}
						this.OnQuestStateUpdated();
					}
				}
			}
		}
	}

	// Token: 0x06001B39 RID: 6969 RVA: 0x000AB290 File Offset: 0x000A9490
	public void TurnInQuest(int questID, int qsInc)
	{
		Quest quest = Quests.Get(questID);
		if (quest == null)
		{
			return;
		}
		if (quest.QSIndex > 0 && !quest.IsRepeatable && this.GetQSValue(quest.QSIndex) == quest.QSValue)
		{
			this.SetQSValue(quest.QSIndex, quest.QSValue + qsInc);
		}
		this.RemoveQuest(questID);
		if (this.QuestTurnedIn != null)
		{
			this.QuestTurnedIn(questID);
		}
		this.OnQuestStateUpdated();
	}

	// Token: 0x06001B3A RID: 6970 RVA: 0x000AB304 File Offset: 0x000A9504
	public void RemoveQuest(int questID)
	{
		Quest quest = Quests.Get(questID);
		if (this.CurQuests.Contains(questID) && quest != null)
		{
			foreach (QuestObjective questObjective in quest.Objectives)
			{
				if (questObjective.Type != QuestObjectiveType.Turnin && questObjective.Type != QuestObjectiveType.QuestString)
				{
					this.CurQuestObjectives.Remove(questObjective.ID);
				}
			}
			this.CurQuests.Remove(questID);
			this.questAreas.Remove(quest.MapID);
			if (questID == SettingsManager.TrackedQuestID)
			{
				this.ClearTrackedQuest();
			}
			if (this.QuestRemoved != null)
			{
				this.QuestRemoved(questID);
			}
			this.OnQuestStateUpdated();
		}
	}

	// Token: 0x06001B3B RID: 6971 RVA: 0x000AB3E0 File Offset: 0x000A95E0
	public bool IsQuestAvailable(Quest quest)
	{
		return quest != null && (this.HasQuest(quest.ID) || ((quest.IsDaily || !this.BitFlagExists(quest.BitFlagNameAwarded, quest.BitFlagIndexAwarded) || !this.CheckBitFlag(quest.BitFlagNameAwarded, quest.BitFlagIndexAwarded)) && this.QSRequirementsMet(quest) && (!quest.bStaff || Session.MyPlayerData.AccessLevel >= 100 || Main.Environment >= global::Environment.Content)));
	}

	// Token: 0x06001B3C RID: 6972 RVA: 0x000AB460 File Offset: 0x000A9660
	public bool IsQuestAcceptable(Quest quest)
	{
		return quest != null && (this.HasQuest(quest.ID) || (this.IsQuestAvailable(quest) && Entities.Instance.me.Level >= quest.RequiredLevel && (!this.BitFlagExists(quest.BitFlagNameRequired, quest.BitFlagIndexRequired) || this.CheckBitFlag(quest.BitFlagNameRequired, quest.BitFlagIndexRequired)) && (!this.BitFlagExists(quest.BitFlagNameAwarded, quest.BitFlagIndexAwarded) || !this.CheckBitFlag(quest.BitFlagNameAwarded, quest.BitFlagIndexAwarded)) && !this.HasDailyQuestOfSameIndex(quest) && (this.MeetsClassUnlockReqs(quest.ClassUnlockableRequirement) || this.OwnsClass(quest.ClassUnlockableRequirement))));
	}

	// Token: 0x06001B3D RID: 6973 RVA: 0x000AB524 File Offset: 0x000A9724
	public string GetQuestLockInfo(Quest quest)
	{
		if (quest == null)
		{
			return null;
		}
		if (Entities.Instance.me.Level < quest.RequiredLevel)
		{
			return "Level requirement not met.";
		}
		if (this.BitFlagExists(quest.BitFlagNameRequired, quest.BitFlagIndexRequired) && !this.CheckBitFlag(quest.BitFlagNameRequired, quest.BitFlagIndexRequired))
		{
			return quest.RequiredBadgeName + " Badge required to do this quest.";
		}
		if (this.BitFlagExists(quest.BitFlagNameAwarded, quest.BitFlagIndexAwarded) && this.CheckBitFlag(quest.BitFlagNameAwarded, quest.BitFlagIndexAwarded))
		{
			return "A " + quest.AwardedBadgeName + " quest has already been completed today.";
		}
		if (this.HasDailyQuestOfSameIndex(quest))
		{
			return "Another " + quest.AwardedBadgeName + " quest is already in your quest log.";
		}
		if (!this.MeetsClassUnlockReqs(quest.ClassUnlockableRequirement) && !this.OwnsClass(quest.ClassUnlockableRequirement))
		{
			string name = CombatClass.GetClassByID(quest.ClassUnlockableRequirement).Name;
			return "Complete " + name + " class requirements to do this quest.";
		}
		if (!this.IsQuestAvailable(quest))
		{
			return "Quest requirement not met.";
		}
		return null;
	}

	// Token: 0x06001B3E RID: 6974 RVA: 0x000AB638 File Offset: 0x000A9838
	private bool QSRequirementsMet(Quest quest)
	{
		return (quest.QSIndex <= 0 || this.GetQSValue(quest.QSIndex) == quest.QSValue || (quest.IsRepeatable && this.GetQSValue(quest.QSIndex) >= quest.QSValue)) && quest.QSRequirements.All((IAQuestStringRequiredCore x) => x.IsRequirementMet(this));
	}

	// Token: 0x06001B3F RID: 6975 RVA: 0x000AB698 File Offset: 0x000A9898
	public bool HasDailyQuestOfSameIndex(Quest quest)
	{
		if (!quest.IsDaily)
		{
			return false;
		}
		foreach (int id in this.CurQuests)
		{
			Quest quest2 = Quests.Get(id);
			if (quest2 != null && quest2.ID != quest.ID && quest2.IsDaily && quest.BitFlagNameAwarded == quest2.BitFlagNameAwarded && quest2.BitFlagIndexAwarded == quest.BitFlagIndexAwarded)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001B40 RID: 6976 RVA: 0x000AB734 File Offset: 0x000A9934
	public int GetQSValue(int index)
	{
		if (this.QuestChains.ContainsKey(index))
		{
			return this.QuestChains[index];
		}
		return 0;
	}

	// Token: 0x06001B41 RID: 6977 RVA: 0x000AB752 File Offset: 0x000A9952
	public void TrackQuest(int qid)
	{
		SettingsManager.TrackedQuestID.Set(qid, true, true, true);
		this.CurrentlyTrackedQuest = Quests.Get(qid);
	}

	// Token: 0x06001B42 RID: 6978 RVA: 0x000AB76E File Offset: 0x000A996E
	public void ClearTrackedQuest()
	{
		SettingsManager.TrackedQuestID.Set(0, true, true, true);
		this.CurrentlyTrackedQuest = null;
	}

	// Token: 0x06001B43 RID: 6979 RVA: 0x000AB788 File Offset: 0x000A9988
	public void UpdateTrackedQuest()
	{
		if (SettingsManager.TrackedQuestID > 0)
		{
			if (!this.HasQuest(SettingsManager.TrackedQuestID))
			{
				SettingsManager.TrackedQuestID.Set(0, false, false, false);
			}
			Quest quest = Quests.Get(SettingsManager.TrackedQuestID);
			this.CurrentlyTrackedQuest = quest;
		}
	}

	// Token: 0x06001B44 RID: 6980 RVA: 0x000AB7D9 File Offset: 0x000A99D9
	public void SetQSValue(int index, int value)
	{
		this.QuestChains[index] = value;
		if (this.QuestStringUpdated != null)
		{
			this.QuestStringUpdated(index, value);
		}
	}

	// Token: 0x06001B45 RID: 6981 RVA: 0x000AB800 File Offset: 0x000A9A00
	public void GetQSValue()
	{
		string text = "";
		string text2 = "";
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		int num5 = -1;
		int num6 = -1;
		QuestString questString;
		if (this.QuestStrings.TryGetValue(Game.Instance.AreaData.SagaID, out questString))
		{
			num = questString.QuestIndex;
			num3 = questString.MaxValue;
			Quest quest = (from x in (from x in Quests.GetSagaQuests(num)
			orderby x.QSValue
			select x).ToList<Quest>()
			where this.HasQuest(x.ID)
			select x).FirstOrDefault<Quest>();
			if (quest != null)
			{
				num2 = quest.QSValue;
			}
		}
		QuestString questString2;
		if (this.CurrentlyTrackedQuest != null && this.QuestStrings.TryGetValue(this.CurrentlyTrackedQuest.QSIndex, out questString2))
		{
			num4 = questString2.QuestIndex;
			num6 = questString2.MaxValue;
			num5 = this.CurrentlyTrackedQuest.QSValue;
		}
		Chat.Notify("SAGA QUEST STRING:", "[ccff99]", Chat.FilterType.Notification);
		if (num >= 0)
		{
			string arg;
			if (num2 >= 0)
			{
				arg = num2.ToString();
			}
			else
			{
				arg = "You don't have a quest in this saga";
			}
			text += string.Format("QSIndex = {0}\nQSValue = {1}\nQSMaxValue = {2}", num, arg, num3);
		}
		else
		{
			text += "There are no saga quests in this area.";
		}
		Chat.Notify(text, "[ffffff]", Chat.FilterType.Notification);
		Chat.Notify("CURRENTLY TRACKED QUEST STRING:", "[99ccff]", Chat.FilterType.Notification);
		if (num4 >= 0)
		{
			text2 += string.Format("QSIndex = {0}\nQSValue = {1}\nQSMaxValue = {2}", num4, num5, num6);
		}
		else
		{
			text2 += "You are not currently tracking a quest.";
		}
		Chat.Notify(text2, "[ffffff]", Chat.FilterType.Notification);
	}

	// Token: 0x06001B46 RID: 6982 RVA: 0x000AB9A8 File Offset: 0x000A9BA8
	public void GetMapInfo()
	{
		string text = "";
		if (Game.Instance.AreaData == null)
		{
			return;
		}
		text = string.Concat(new string[]
		{
			text,
			"MapID = ",
			Game.CurrentAreaID.ToString(),
			"\nJoinCommand = ",
			Game.Instance.AreaData.name,
			"\nDisplayName = ",
			Game.Instance.AreaData.displayName,
			"\nCellID = ",
			Game.Instance.AreaData.currentCellID.ToString()
		});
		Chat.Notify(text, "[ffffff]", Chat.FilterType.Notification);
	}

	// Token: 0x06001B47 RID: 6983 RVA: 0x000ABA50 File Offset: 0x000A9C50
	private char IntToQuestStringChar(int val)
	{
		if (val >= 0 && val <= 9)
		{
			return (char)(val + 48);
		}
		if (val >= 10 && val <= 35)
		{
			return (char)(val + 55);
		}
		if (val >= 36 && val <= 61)
		{
			return (char)(val + 61);
		}
		return '0';
	}

	// Token: 0x06001B48 RID: 6984 RVA: 0x000ABA84 File Offset: 0x000A9C84
	private int QuestStringCharToInt(char ch)
	{
		if (ch >= '0' && ch <= '9')
		{
			return (int)(ch - '0');
		}
		if (ch >= 'A' && ch <= 'Z')
		{
			return (int)(ch - '7');
		}
		if (ch >= 'a' && ch <= 'z')
		{
			return (int)(ch - '=');
		}
		return 0;
	}

	// Token: 0x06001B49 RID: 6985 RVA: 0x000ABAC1 File Offset: 0x000A9CC1
	public void UpdateDailyReward(int day, DateTime date, int itemID)
	{
		this.RewardIndex = day;
		this.RewardDate = date;
		if (this.DailyRewardUpdated != null)
		{
			this.DailyRewardUpdated(day, date, itemID);
		}
	}

	// Token: 0x06001B4A RID: 6986 RVA: 0x000ABAE7 File Offset: 0x000A9CE7
	public void SetStarterPack(ProductID productID, DateTime expireUTC)
	{
		this.ProductOffers[productID] = new ProductOffer(productID, expireUTC);
		if (this.StarterPackUpdated != null)
		{
			this.StarterPackUpdated();
		}
	}

	// Token: 0x06001B4B RID: 6987 RVA: 0x000ABB0F File Offset: 0x000A9D0F
	public void SetAreaList(List<AreaData> areas, List<RegionData> regions)
	{
		this.areaList = areas;
		this.regionList = regions;
		if (this.AreasReceived != null)
		{
			Debug.Log("AREAS RECEIVED!!!! >>>> ");
			this.AreasReceived();
		}
	}

	// Token: 0x06001B4C RID: 6988 RVA: 0x000ABB3C File Offset: 0x000A9D3C
	public bool HasQuestInArea(int areaID)
	{
		return this.questAreas.Contains(areaID);
	}

	// Token: 0x06001B4D RID: 6989 RVA: 0x000ABB4C File Offset: 0x000A9D4C
	public bool HasQuestInRegion(int regionID)
	{
		foreach (AreaData areaData in (from x in this.areaList
		where x.regionID == regionID
		select x).ToList<AreaData>())
		{
			if (this.questAreas.Contains(areaData.id))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001B4E RID: 6990 RVA: 0x000ABBD8 File Offset: 0x000A9DD8
	public void LoadQuestAreas()
	{
		this.questAreas.Clear();
		foreach (int id in this.CurQuests)
		{
			Quest quest = Quests.Get(id);
			if (quest != null && !quest.IsSagaQuest)
			{
				this.questAreas.Add(quest.MapID);
			}
		}
	}

	// Token: 0x06001B4F RID: 6991 RVA: 0x000ABC50 File Offset: 0x000A9E50
	public int GetClassCostInDCs(CombatClass combatClass)
	{
		Item item = Items.Get(combatClass.ClassTokenID);
		if (item == null)
		{
			return 0;
		}
		int inventoryItemCount = this.GetInventoryItemCount(combatClass.ClassTokenID);
		return (combatClass.ClassTokenCost - inventoryItemCount) * item.Cost;
	}

	// Token: 0x06001B50 RID: 6992 RVA: 0x000ABC8C File Offset: 0x000A9E8C
	public int GetClassRank(int classID)
	{
		CharClass charClass = this.charClasses.FirstOrDefault((CharClass x) => x.ClassID == classID);
		if (charClass != null)
		{
			return charClass.ClassRank;
		}
		return 0;
	}

	// Token: 0x06001B51 RID: 6993 RVA: 0x000ABCCC File Offset: 0x000A9ECC
	public void MergeAdd(Merge m)
	{
		if (this.merges.FirstOrDefault((Merge x) => x.MergeID == m.MergeID) == null)
		{
			this.merges.Add(m);
			if (this.MergeAdded != null)
			{
				this.MergeAdded(m);
			}
		}
	}

	// Token: 0x06001B52 RID: 6994 RVA: 0x000ABD2C File Offset: 0x000A9F2C
	public void MergeRemove(int mergeID)
	{
		Merge merge = this.merges.FirstOrDefault((Merge x) => x.MergeID == mergeID);
		if (merge != null)
		{
			this.merges.Remove(merge);
			if (this.MergeRemoved != null)
			{
				this.MergeRemoved(merge);
			}
		}
	}

	// Token: 0x06001B53 RID: 6995 RVA: 0x000ABD82 File Offset: 0x000A9F82
	public void OnDataSync()
	{
		if (this.DataSynced != null)
		{
			this.DataSynced();
		}
	}

	// Token: 0x06001B54 RID: 6996 RVA: 0x000ABD97 File Offset: 0x000A9F97
	public void UpdateFriends(List<FriendData> list)
	{
		this.friendsList = list;
		if (this.FriendsUpdated != null)
		{
			this.FriendsUpdated();
		}
	}

	// Token: 0x06001B55 RID: 6997 RVA: 0x000ABDB3 File Offset: 0x000A9FB3
	public void AddFriendRequest(IMessage rf)
	{
		this.friendRequests.Add(rf);
		if (this.FriendRequestReceived != null)
		{
			this.FriendRequestReceived();
		}
	}

	// Token: 0x06001B56 RID: 6998 RVA: 0x000ABDD4 File Offset: 0x000A9FD4
	public void removeFriendRequest(IMessage rf)
	{
		if (this.friendRequests.Contains(rf))
		{
			this.friendRequests.Remove(rf);
		}
		if (this.FriendRequestUpdated != null)
		{
			this.FriendRequestUpdated();
		}
	}

	// Token: 0x06001B57 RID: 6999 RVA: 0x000ABE04 File Offset: 0x000AA004
	public bool IsFriendsWith(string name)
	{
		using (List<FriendData>.Enumerator enumerator = this.friendsList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.strName.ToLower().TrimEnd(' ') == name.ToLower().TrimEnd(' '))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x17000390 RID: 912
	// (get) Token: 0x06001B58 RID: 7000 RVA: 0x000ABE7C File Offset: 0x000AA07C
	public bool CanAddMoreFriends
	{
		get
		{
			return this.friendsList.Count < this.FriendsListCap;
		}
	}

	// Token: 0x06001B59 RID: 7001 RVA: 0x000ABE91 File Offset: 0x000AA091
	public bool IsStyleAvailable(BaseStyle style)
	{
		return this.CheckBitFlag(style.BitflagName, style.BitflagIndex) && this.GetQSValue(style.QuestStringIndex) >= style.QuestStringValue;
	}

	// Token: 0x06001B5A RID: 7002 RVA: 0x000ABEC0 File Offset: 0x000AA0C0
	public CombatClass GetClassBySpellID(int spellID)
	{
		return this.combatClassList.FirstOrDefault((CombatClass c) => c.Spells.Contains(spellID) && !c.IsSkin);
	}

	// Token: 0x06001B5B RID: 7003 RVA: 0x000ABEF1 File Offset: 0x000AA0F1
	public bool OwnsProduct(ProductDetail productdetail)
	{
		return this.BitFlagExists(productdetail.BitFlagName, (byte)productdetail.BitFlagIndex) && this.CheckBitFlag(productdetail.BitFlagName, (byte)productdetail.BitFlagIndex);
	}

	// Token: 0x06001B5C RID: 7004 RVA: 0x000ABF20 File Offset: 0x000AA120
	public void SetGameParams(string gameParams)
	{
		if (gameParams == null)
		{
			return;
		}
		this.Params = gameParams;
		string[] array = this.Params.Split(',', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':', StringSplitOptions.None);
			if (array2.Length == 2)
			{
				this.GameParams.Add(array2[0], array2[1]);
			}
		}
	}

	// Token: 0x06001B5D RID: 7005 RVA: 0x000ABF78 File Offset: 0x000AA178
	public string GetGameParam(string key)
	{
		if (this.GameParams == null)
		{
			return null;
		}
		if (this.GameParams.ContainsKey(key))
		{
			return this.GameParams[key];
		}
		return null;
	}

	// Token: 0x06001B5E RID: 7006 RVA: 0x000ABFA0 File Offset: 0x000AA1A0
	public void UpdateGuildInfo(Guild guild)
	{
		this.Guild = guild;
		Action<bool> guildsUpdated = this.GuildsUpdated;
		if (guildsUpdated == null)
		{
			return;
		}
		guildsUpdated(guild == null);
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x000ABFC0 File Offset: 0x000AA1C0
	public void UpdateDailyTaskInfo(CharDailyTask task)
	{
		for (int i = 0; i < Session.MyPlayerData.charDailyTasks.Count; i++)
		{
			if (Session.MyPlayerData.charDailyTasks[i].taskID == task.taskID)
			{
				Session.MyPlayerData.charDailyTasks[i].curQty = task.curQty;
			}
		}
		Action dailyTaskUpdated = this.DailyTaskUpdated;
		if (dailyTaskUpdated == null)
		{
			return;
		}
		dailyTaskUpdated();
	}

	// Token: 0x06001B60 RID: 7008 RVA: 0x000AC02F File Offset: 0x000AA22F
	public void UpdateServerDailyTaskInitialization(List<DailyTask> dailyTasks, List<CharDailyTask> charDailyTasks)
	{
		Session.MyPlayerData.serverDailyTasks = dailyTasks;
		Session.MyPlayerData.charDailyTasks = charDailyTasks;
	}

	// Token: 0x06001B61 RID: 7009 RVA: 0x000AC047 File Offset: 0x000AA247
	public void UpdateGuildInfo(bool leaveGuild = false)
	{
		Action<bool> guildsUpdated = this.GuildsUpdated;
		if (guildsUpdated == null)
		{
			return;
		}
		guildsUpdated(leaveGuild);
	}

	// Token: 0x06001B62 RID: 7010 RVA: 0x000AC05C File Offset: 0x000AA25C
	public void ChangeGuildNameTag(string name = null, string tag = null)
	{
		if (name != null)
		{
			Action<string> guildNameChanged = this.GuildNameChanged;
			if (guildNameChanged != null)
			{
				guildNameChanged(name);
			}
			this.Guild.name = name;
		}
		if (tag != null)
		{
			Action<string> guildTagChanged = this.GuildTagChanged;
			if (guildTagChanged != null)
			{
				guildTagChanged(tag);
			}
			this.Guild.tag = tag;
		}
	}

	// Token: 0x06001B63 RID: 7011 RVA: 0x000AC0AB File Offset: 0x000AA2AB
	public void ChangeGuildTax(int newTax = 10)
	{
		this.Guild.TaxRate = newTax;
	}

	// Token: 0x06001B64 RID: 7012 RVA: 0x000AC0B9 File Offset: 0x000AA2B9
	public void MOTDUpdated(string motd)
	{
		Action<string> guildMOTDUpdated = this.GuildMOTDUpdated;
		if (guildMOTDUpdated != null)
		{
			guildMOTDUpdated(motd);
		}
		this.Guild.MOTD = motd;
	}

	// Token: 0x06001B65 RID: 7013 RVA: 0x000AC0DC File Offset: 0x000AA2DC
	public void UpdatePvpRecords(PvpPlayerRecords inRecords)
	{
		this.pvpPlayerRecords.WinsTotal += inRecords.WinsTotal;
		this.pvpPlayerRecords.LossesTotal += inRecords.LossesTotal;
		this.pvpPlayerRecords.KillsTotal += inRecords.KillsTotal;
		this.pvpPlayerRecords.DeathsTotal += inRecords.DeathsTotal;
		this.pvpPlayerRecords.AssistsTotal += inRecords.AssistsTotal;
		this.pvpPlayerRecords.ObjectivesTakenTotal += inRecords.ObjectivesTakenTotal;
		this.pvpPlayerRecords.ObjectivesDefendedTotal += inRecords.ObjectivesDefendedTotal;
	}

	// Token: 0x06001B66 RID: 7014 RVA: 0x000AC191 File Offset: 0x000AA391
	public void AutoEquipPotion(int LootBagID, int itemID)
	{
	}

	// Token: 0x06001B67 RID: 7015 RVA: 0x000AC193 File Offset: 0x000AA393
	public void UpdateBagSpace(ResponseBagSpaceUpdate rBagSpace)
	{
		this.PurchasedBagSlots = rBagSpace.PurchasedBagSpace;
		Action<int> bagSpaceUpdated = this.BagSpaceUpdated;
		if (bagSpaceUpdated == null)
		{
			return;
		}
		bagSpaceUpdated(this.PurchasedBagSlots);
	}

	// Token: 0x06001B68 RID: 7016 RVA: 0x000AC1B8 File Offset: 0x000AA3B8
	public void EquipSpellToActionBar(int spellID, ActionBar.ActionSlotNumber slotNumber)
	{
		ActionBar.ActionSlotType slotType = ActionBar.ActionSlotType.SpellID;
		this.CurrentActionBar.RequestSetActionSlot(slotNumber, slotType, this.CurrentActionBarLayout, (long)spellID);
	}

	// Token: 0x06001B69 RID: 7017 RVA: 0x000AC1DC File Offset: 0x000AA3DC
	public void EquipItemToActionBar(InventoryItem iItem, ActionBar.ActionSlotNumber slotNumber)
	{
		ActionBar.ActionSlotType slotType = ActionBar.ActionSlotType.CharItemID;
		long charItemID = iItem.CharItemID;
		this.CurrentActionBar.RequestSetActionSlot(slotNumber, slotType, this.CurrentActionBarLayout, charItemID);
	}

	// Token: 0x06001B6A RID: 7018 RVA: 0x000AC208 File Offset: 0x000AA408
	public void UpdateActionSlot(ResponseActionSlotUpdate rSlotUpdate)
	{
		ActionSlot slot = rSlotUpdate.Slot;
		this.ActionBars[slot.BarLayout].SetActionSlot(slot);
		if (this.CurrentActionBarLayout == slot.BarLayout)
		{
			Action<ActionSlot> actionSlotUpdated = this.ActionSlotUpdated;
			if (actionSlotUpdated == null)
			{
				return;
			}
			actionSlotUpdated(slot);
		}
	}

	// Token: 0x06001B6B RID: 7019 RVA: 0x000AC254 File Offset: 0x000AA454
	public bool HasItemEquippedToActionBar(int itemID)
	{
		foreach (ActionSlot actionSlot in this.CurrentActionBar.ActionSlotMap.Values)
		{
			if (actionSlot.SlotType == ActionBar.ActionSlotType.CharItemID)
			{
				InventoryItem item = this.GetItem((long)actionSlot.ReferenceID);
				if (item != null && item.ID == itemID)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001B6C RID: 7020 RVA: 0x000AC2D4 File Offset: 0x000AA4D4
	public void UpdateInteractingNPC(NPC npc)
	{
		if (npc == null && this.GetQSValue(244) == 21 && !this.HasItemEquippedToActionBar(15715))
		{
			TutorialSequenceManager.Show(Tutorial.EquipMountSequence, null);
		}
		Action<NPC> interactingNPCUpdated = this.InteractingNPCUpdated;
		if (interactingNPCUpdated == null)
		{
			return;
		}
		interactingNPCUpdated(npc);
	}

	// Token: 0x06001B6D RID: 7021 RVA: 0x000AC310 File Offset: 0x000AA510
	private void AddLiveEventHandlers()
	{
		if (this.HandlerRegistry != null)
		{
			return;
		}
		this.HandlerRegistry = new LiveEventClientHandlerRegistry(this.LiveEventsData.Schema.CommandSchemaIDs.Length);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventPlaceholderHandler.Handle), LiveEventPlaceholderHandler.SchemaID);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventPlayLiveEventHandler.Handle), LiveEventPlayLiveEventHandler.SchemaID);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventNotifyHandler.Handle), LiveEventNotifyHandler.SchemaID);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventColorChange.Handle), LiveEventColorChange.SchemaID);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventPlayTag.Handle), LiveEventPlayTag.SchemaID);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventHueShift.Handle), LiveEventHueShift.SchemaID);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventLookAtHandler.Handle), LiveEventLookAtHandler.SchemaID);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventColorSwap.Handle), LiveEventColorSwap.SchemaID);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventColorCopy.Handle), LiveEventColorCopy.SchemaID);
		this.HandlerRegistry.AddHandler(this.LiveEventsData.Schema, new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>(LiveEventPlayAnimation.Handle), LiveEventPlayAnimation.SchemaID);
	}

	// Token: 0x06001B6E RID: 7022 RVA: 0x000AC4C9 File Offset: 0x000AA6C9
	public void OpenLiveEventEditor(ResponseLiveEventEditor response)
	{
		this.LiveEventsData.Schema = response.Schema;
		this.LiveEventsData.EditorLiveEvents = response.EditorEvents;
		this.AddLiveEventHandlers();
		UILiveEventsEditor.Show(-1, -1, true);
	}

	// Token: 0x06001B6F RID: 7023 RVA: 0x000AC4FB File Offset: 0x000AA6FB
	public void LiveEventAddUpdate(ResponseLiveEventEditorAddUpdate response)
	{
		this.LiveEventsData.EditorLiveEvents[response.EditorEvent.LiveEventID] = response.EditorEvent;
		UILiveEventsEditor.Show(response.LiveEventID, response.CommandID, false);
	}

	// Token: 0x06001B70 RID: 7024 RVA: 0x000AC530 File Offset: 0x000AA730
	public void LiveEventAddPlayer(ResponseLiveEventPlay response)
	{
		LiveEvent liveEvent = this.LiveEventsData.EditorLiveEvents[response.LiveEventID];
		LiveEventClientPlayer value = new LiveEventClientPlayer(liveEvent, this.LiveEventsData.Schema, this.HandlerRegistry, response.StartTime);
		this.LiveEventsData.LiveEventPlayers[liveEvent.LiveEventID] = value;
	}

	// Token: 0x06001B71 RID: 7025 RVA: 0x000AC58C File Offset: 0x000AA78C
	public void LiveEventsPlay()
	{
		foreach (KeyValuePair<int, LiveEventClientPlayer> keyValuePair in this.LiveEventsData.LiveEventPlayers)
		{
			Game.Instance.LiveEventMonobehaviour.StartLiveEvent(keyValuePair.Key, keyValuePair.Value);
		}
	}

	// Token: 0x06001B72 RID: 7026 RVA: 0x000AC5FC File Offset: 0x000AA7FC
	public void LiveEventData(ResponseLiveEventData response)
	{
		this.LiveEventsData.Schema = response.Schema;
		foreach (KeyValuePair<int, LiveEvent> keyValuePair in response.LiveEvents)
		{
			this.LiveEventsData.EditorLiveEvents[keyValuePair.Key] = keyValuePair.Value;
		}
		this.AddLiveEventHandlers();
	}

	// Token: 0x06001B73 RID: 7027 RVA: 0x000AC680 File Offset: 0x000AA880
	public void LiveEventStop(int liveEventID)
	{
		this.LiveEventsData.LiveEventPlayers.Remove(liveEventID);
		Game.Instance.LiveEventMonobehaviour.StopLiveEvent(liveEventID);
	}

	// Token: 0x040013E2 RID: 5090
	public const int DEFAULT_FRIENDS_LIST_CAP = 80;

	// Token: 0x040013E3 RID: 5091
	public int FriendsListCap = 80;

	// Token: 0x040013E4 RID: 5092
	public const int MAX_BANK_VAULT = 100;

	// Token: 0x040013E5 RID: 5093
	public int BankVaultCost;

	// Token: 0x040013E6 RID: 5094
	public int UserID;

	// Token: 0x040013E7 RID: 5095
	public int ID;

	// Token: 0x040013E8 RID: 5096
	public int XP;

	// Token: 0x040013E9 RID: 5097
	public int XPToLevel;

	// Token: 0x040013EA RID: 5098
	public int EndGame;

	// Token: 0x040013EB RID: 5099
	public int LevelCap;

	// Token: 0x040013EC RID: 5100
	public int Gold;

	// Token: 0x040013ED RID: 5101
	public int MC;

	// Token: 0x040013EE RID: 5102
	public HashSet<int> LoadedBanks = new HashSet<int>();

	// Token: 0x040013EF RID: 5103
	public Dictionary<int, List<InventoryItem>> allItems = new Dictionary<int, List<InventoryItem>>();

	// Token: 0x040013F0 RID: 5104
	public List<Merge> merges;

	// Token: 0x040013F1 RID: 5105
	public List<CharClass> charClasses;

	// Token: 0x040013F2 RID: 5106
	public List<CombatClass> combatClassList = new List<CombatClass>();

	// Token: 0x040013F3 RID: 5107
	public List<AreaData> areaList;

	// Token: 0x040013F4 RID: 5108
	public List<RegionData> regionList;

	// Token: 0x040013F5 RID: 5109
	public List<FriendData> friendsList = new List<FriendData>();

	// Token: 0x040013F6 RID: 5110
	public List<IMessage> friendRequests = new List<IMessage>();

	// Token: 0x040013F7 RID: 5111
	public List<int> CurQuests;

	// Token: 0x040013F8 RID: 5112
	public Dictionary<int, int> CurQuestObjectives;

	// Token: 0x040013F9 RID: 5113
	public Dictionary<int, QuestString> QuestStrings;

	// Token: 0x040013FA RID: 5114
	public Dictionary<int, int> QuestChains;

	// Token: 0x040013FB RID: 5115
	public List<int> questAreas = new List<int>();

	// Token: 0x040013FC RID: 5116
	public int AccessLevel;

	// Token: 0x040013FD RID: 5117
	public Dictionary<string, long> BitFields;

	// Token: 0x040013FE RID: 5118
	public Dictionary<TradeSkillType, int> tradeSkillXP;

	// Token: 0x040013FF RID: 5119
	public Dictionary<TradeSkillType, int> tradeSkillXPToLevel;

	// Token: 0x04001400 RID: 5120
	public string MOTD;

	// Token: 0x04001401 RID: 5121
	public int LatencyNotifyThreshold;

	// Token: 0x04001402 RID: 5122
	public int LatencyDisconnectThreshold;

	// Token: 0x04001403 RID: 5123
	private string Params;

	// Token: 0x04001404 RID: 5124
	private Dictionary<string, string> GameParams = new Dictionary<string, string>();

	// Token: 0x04001405 RID: 5125
	public List<CharDailyTask> charDailyTasks = new List<CharDailyTask>();

	// Token: 0x04001406 RID: 5126
	public List<DailyTask> serverDailyTasks = new List<DailyTask>();

	// Token: 0x04001407 RID: 5127
	public DuelResult duelResult;

	// Token: 0x04001408 RID: 5128
	public List<Leaderboard> leaderboards = new List<Leaderboard>();

	// Token: 0x04001409 RID: 5129
	public PvpPlayerRecords pvpPlayerRecords = new PvpPlayerRecords();

	// Token: 0x0400140A RID: 5130
	public bool hasLeft;

	// Token: 0x0400140B RID: 5131
	public bool showNotification;

	// Token: 0x0400140C RID: 5132
	public bool isPvp;

	// Token: 0x0400140D RID: 5133
	public int queueCount;

	// Token: 0x0400140E RID: 5134
	public int maxQueueCount;

	// Token: 0x0400140F RID: 5135
	public float queueDelayPenalty;

	// Token: 0x04001410 RID: 5136
	public bool devMode;

	// Token: 0x04001411 RID: 5137
	public float XPMultiplier = 1f;

	// Token: 0x04001412 RID: 5138
	public float GoldMultiplier = 1f;

	// Token: 0x04001413 RID: 5139
	public float CXPMultiplier = 1f;

	// Token: 0x04001414 RID: 5140
	public float DailyQuestMultiplier = 1f;

	// Token: 0x04001415 RID: 5141
	public float DailyTaskMultiplier = 1f;

	// Token: 0x04001416 RID: 5142
	public Dictionary<string, InventoryTabsRecord> InventoryTabsRecords = new Dictionary<string, InventoryTabsRecord>();

	// Token: 0x04001417 RID: 5143
	public UIInventory.InventoryScope InventoryScope;

	// Token: 0x04001418 RID: 5144
	public List<MailMessage> mailbox = new List<MailMessage>();

	// Token: 0x04001419 RID: 5145
	public Player.MailSettingType mailSetting;

	// Token: 0x0400141A RID: 5146
	public int InertRuneItemID;

	// Token: 0x0400141B RID: 5147
	public int InfusedRuneItemID;

	// Token: 0x0400141C RID: 5148
	public int CapstoneItemID;

	// Token: 0x0400141D RID: 5149
	public int InfusedCapstoneItemID;

	// Token: 0x0400141E RID: 5150
	public int InertRunesPerDaily;

	// Token: 0x0400141F RID: 5151
	public int TimesInfusableDefault;

	// Token: 0x04001420 RID: 5152
	public int CapstonesPerLevelUp;

	// Token: 0x04001421 RID: 5153
	public int InfusedCapstonesPerLevelUp;

	// Token: 0x04001422 RID: 5154
	public BagSpacePurchaseSettings BagSpacePurchaseInfo;

	// Token: 0x04001423 RID: 5155
	public int PurchasedBagSlots;

	// Token: 0x04001424 RID: 5156
	public Item PromoItem35kDC;

	// Token: 0x04001425 RID: 5157
	public bool FartMode;

	// Token: 0x04001426 RID: 5158
	public LiveEventsData LiveEventsData = new LiveEventsData();

	// Token: 0x04001427 RID: 5159
	private Guild guild;

	// Token: 0x04001428 RID: 5160
	public ResponseGuildInvite guildInvite;

	// Token: 0x04001429 RID: 5161
	public int BankVaultCount;

	// Token: 0x0400142A RID: 5162
	public int RewardIndex;

	// Token: 0x0400142B RID: 5163
	public DateTime RewardDate;

	// Token: 0x0400142C RID: 5164
	public Dictionary<ProductID, ProductOffer> ProductOffers = new Dictionary<ProductID, ProductOffer>();

	// Token: 0x04001453 RID: 5203
	public int CastMachineID = -1;

	// Token: 0x0400145B RID: 5211
	private Quest availableQuest;

	// Token: 0x0400145C RID: 5212
	private Quest currentlyTrackedQuest;

	// Token: 0x0400145F RID: 5215
	public Dictionary<ActionBar.ActionBarLayout, ActionBar> ActionBars;

	// Token: 0x04001460 RID: 5216
	public Action<ActionSlot> ActionSlotUpdated;

	// Token: 0x04001461 RID: 5217
	public Action RefreshCustomActions;

	// Token: 0x04001462 RID: 5218
	public LiveEventClientHandlerRegistry HandlerRegistry;
}
