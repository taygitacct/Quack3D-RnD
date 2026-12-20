using System;
using System.Collections.Generic;
using Assets.Scripts.NetworkClient.CommClasses;
using Assets.Scripts.UI;
using StatCurves;

// Token: 0x02000506 RID: 1286
public class ResponseLogin : Response
{
	// Token: 0x04001E49 RID: 7753
	public int status;

	// Token: 0x04001E4A RID: 7754
	public string message;

	// Token: 0x04001E4B RID: 7755
	public int UserID;

	// Token: 0x04001E4C RID: 7756
	public int ID;

	// Token: 0x04001E4D RID: 7757
	public byte Level;

	// Token: 0x04001E4E RID: 7758
	public int XP;

	// Token: 0x04001E4F RID: 7759
	public int XPToLevel;

	// Token: 0x04001E50 RID: 7760
	public int LevelCap;

	// Token: 0x04001E51 RID: 7761
	public int EndGame;

	// Token: 0x04001E52 RID: 7762
	public int Gold;

	// Token: 0x04001E53 RID: 7763
	public int MC;

	// Token: 0x04001E54 RID: 7764
	public Dictionary<int, List<InventoryItem>> items;

	// Token: 0x04001E55 RID: 7765
	public List<Merge> merges;

	// Token: 0x04001E56 RID: 7766
	public List<CharClass> charClasses;

	// Token: 0x04001E57 RID: 7767
	public List<int> Quests;

	// Token: 0x04001E58 RID: 7768
	public Dictionary<int, int> QuestObjectives;

	// Token: 0x04001E59 RID: 7769
	public Dictionary<int, QuestString> QuestStrings;

	// Token: 0x04001E5A RID: 7770
	public Dictionary<int, int> QuestChains;

	// Token: 0x04001E5B RID: 7771
	public int AccessLevel;

	// Token: 0x04001E5C RID: 7772
	public Dictionary<string, long> BitFields;

	// Token: 0x04001E5D RID: 7773
	public DateTime Server;

	// Token: 0x04001E5E RID: 7774
	public DateTime Login;

	// Token: 0x04001E5F RID: 7775
	public int BankVault;

	// Token: 0x04001E60 RID: 7776
	public int BankVaultCost;

	// Token: 0x04001E61 RID: 7777
	public int RewardIndex;

	// Token: 0x04001E62 RID: 7778
	public DateTime RewardDate;

	// Token: 0x04001E63 RID: 7779
	public int NewsApopID;

	// Token: 0x04001E64 RID: 7780
	public byte NewsApopState;

	// Token: 0x04001E65 RID: 7781
	public int NewsApopVersion;

	// Token: 0x04001E66 RID: 7782
	public byte NewsApopCooldown;

	// Token: 0x04001E67 RID: 7783
	public string MOTD;

	// Token: 0x04001E68 RID: 7784
	public int LatencyNotifyThreshold;

	// Token: 0x04001E69 RID: 7785
	public int LatencyDisconnectThreshold;

	// Token: 0x04001E6A RID: 7786
	public string GameParams;

	// Token: 0x04001E6B RID: 7787
	public int GuildID;

	// Token: 0x04001E6C RID: 7788
	public int DuelOpponentID;

	// Token: 0x04001E6D RID: 7789
	public int InertRuneItemID;

	// Token: 0x04001E6E RID: 7790
	public int InfusedRuneItemID;

	// Token: 0x04001E6F RID: 7791
	public int CapstoneItemID;

	// Token: 0x04001E70 RID: 7792
	public int InfusedCapstoneItemID;

	// Token: 0x04001E71 RID: 7793
	public int InertRunesPerDaily;

	// Token: 0x04001E72 RID: 7794
	public int TimesInfusableDefault;

	// Token: 0x04001E73 RID: 7795
	public int CapstonesPerLevelUp;

	// Token: 0x04001E74 RID: 7796
	public int InfusedCapstonesPerLevelUp;

	// Token: 0x04001E75 RID: 7797
	public BagSpacePurchaseSettings BagSpacePurchaseSettings;

	// Token: 0x04001E76 RID: 7798
	public int PurchasedBagSlots;

	// Token: 0x04001E77 RID: 7799
	public Dictionary<int, Badge> Badges;

	// Token: 0x04001E78 RID: 7800
	public Dictionary<int, BadgeTitleCategory> BadgeTitleCategories;

	// Token: 0x04001E79 RID: 7801
	public List<CombatClass> classes;

	// Token: 0x04001E7A RID: 7802
	public List<Item> tokens;

	// Token: 0x04001E7B RID: 7803
	public List<Item> resources;

	// Token: 0x04001E7C RID: 7804
	public Dictionary<ProductID, ProductOffer> productOffers;

	// Token: 0x04001E7D RID: 7805
	public Dictionary<ProductID, ProductDetail> ProductPackages;

	// Token: 0x04001E7E RID: 7806
	public Dictionary<TradeSkillType, int> tradeSkillXP;

	// Token: 0x04001E7F RID: 7807
	public Dictionary<TradeSkillType, int> tradeSkillXPToLevel;

	// Token: 0x04001E80 RID: 7808
	public Dictionary<int, SoundTrack> soundTracks;

	// Token: 0x04001E81 RID: 7809
	public List<Item> GuildPowerItemList;

	// Token: 0x04001E82 RID: 7810
	public Dictionary<ActionBar.ActionBarLayout, ActionBar> ActionBars;

	// Token: 0x04001E83 RID: 7811
	public Player.MailSettingType mailSetting;

	// Token: 0x04001E84 RID: 7812
	public Item PromoItem35kDC;

	// Token: 0x04001E85 RID: 7813
	public bool FartMode;

	// Token: 0x04001E86 RID: 7814
	public int FriendsListCap;

	// Token: 0x04001E87 RID: 7815
	public ComHousingInit HousingInit;
}
