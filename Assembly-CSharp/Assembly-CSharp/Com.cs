using System;

// Token: 0x020003D7 RID: 983
public sealed class Com
{
	// Token: 0x04001903 RID: 6403
	public static readonly byte CmdNone = 1;

	// Token: 0x02000B57 RID: 2903
	public enum Type : byte
	{
		// Token: 0x04004565 RID: 17765
		NULL,
		// Token: 0x04004566 RID: 17766
		Move,
		// Token: 0x04004567 RID: 17767
		NpcMove,
		// Token: 0x04004568 RID: 17768
		Login,
		// Token: 0x04004569 RID: 17769
		Chat,
		// Token: 0x0400456A RID: 17770
		Joinmychannels,
		// Token: 0x0400456B RID: 17771
		Channel,
		// Token: 0x0400456C RID: 17772
		Area,
		// Token: 0x0400456D RID: 17773
		Cell,
		// Token: 0x0400456E RID: 17774
		Command,
		// Token: 0x0400456F RID: 17775
		Item,
		// Token: 0x04004570 RID: 17776
		Trade,
		// Token: 0x04004571 RID: 17777
		Combat,
		// Token: 0x04004572 RID: 17778
		NPCTemplates,
		// Token: 0x04004573 RID: 17779
		SpellTemplates,
		// Token: 0x04004574 RID: 17780
		Quest,
		// Token: 0x04004575 RID: 17781
		Loot,
		// Token: 0x04004576 RID: 17782
		Entity,
		// Token: 0x04004577 RID: 17783
		NPC,
		// Token: 0x04004578 RID: 17784
		Machine,
		// Token: 0x04004579 RID: 17785
		PvP,
		// Token: 0x0400457A RID: 17786
		Emote,
		// Token: 0x0400457B RID: 17787
		_DEBUG,
		// Token: 0x0400457C RID: 17788
		Report,
		// Token: 0x0400457D RID: 17789
		SyncIgnore,
		// Token: 0x0400457E RID: 17790
		Message,
		// Token: 0x0400457F RID: 17791
		CombatClasses,
		// Token: 0x04004580 RID: 17792
		Misc,
		// Token: 0x04004581 RID: 17793
		Merge,
		// Token: 0x04004582 RID: 17794
		Friend,
		// Token: 0x04004583 RID: 17795
		Disconnect,
		// Token: 0x04004584 RID: 17796
		Party,
		// Token: 0x04004585 RID: 17797
		Bank,
		// Token: 0x04004586 RID: 17798
		EndTransfer,
		// Token: 0x04004587 RID: 17799
		Admin,
		// Token: 0x04004588 RID: 17800
		AdWatch,
		// Token: 0x04004589 RID: 17801
		Player,
		// Token: 0x0400458A RID: 17802
		SystemPerformance,
		// Token: 0x0400458B RID: 17803
		DirectCommand,
		// Token: 0x0400458C RID: 17804
		Resource,
		// Token: 0x0400458D RID: 17805
		Guild,
		// Token: 0x0400458E RID: 17806
		DailyTask,
		// Token: 0x0400458F RID: 17807
		ServerDailyTask,
		// Token: 0x04004590 RID: 17808
		Leaderboard,
		// Token: 0x04004591 RID: 17809
		SuperClient,
		// Token: 0x04004592 RID: 17810
		DailyQuestReset,
		// Token: 0x04004593 RID: 17811
		ServerTools,
		// Token: 0x04004594 RID: 17812
		Audio,
		// Token: 0x04004595 RID: 17813
		Sheathing,
		// Token: 0x04004596 RID: 17814
		ServerEvent,
		// Token: 0x04004597 RID: 17815
		Housing,
		// Token: 0x04004598 RID: 17816
		Mail,
		// Token: 0x04004599 RID: 17817
		BagSpace,
		// Token: 0x0400459A RID: 17818
		PhaseChange,
		// Token: 0x0400459B RID: 17819
		LiveEvent
	}

	// Token: 0x02000B58 RID: 2904
	public enum CmdAdmin : byte
	{
		// Token: 0x0400459D RID: 17821
		NULL,
		// Token: 0x0400459E RID: 17822
		QSSet,
		// Token: 0x0400459F RID: 17823
		Dialog,
		// Token: 0x040045A0 RID: 17824
		ReloadData,
		// Token: 0x040045A1 RID: 17825
		ReloadShop,
		// Token: 0x040045A2 RID: 17826
		ReloadQuest,
		// Token: 0x040045A3 RID: 17827
		ReloadMongo,
		// Token: 0x040045A4 RID: 17828
		ReloadGlobalLoot,
		// Token: 0x040045A5 RID: 17829
		QSInfo,
		// Token: 0x040045A6 RID: 17830
		ApopEdit
	}

	// Token: 0x02000B59 RID: 2905
	public enum CmdBank : byte
	{
		// Token: 0x040045A8 RID: 17832
		NULL,
		// Token: 0x040045A9 RID: 17833
		LoadItems,
		// Token: 0x040045AA RID: 17834
		TransferItem,
		// Token: 0x040045AB RID: 17835
		PurchaseSlot,
		// Token: 0x040045AC RID: 17836
		LoadAllItems
	}

	// Token: 0x02000B5A RID: 2906
	public enum CmdMove : byte
	{
		// Token: 0x040045AE RID: 17838
		NULL,
		// Token: 0x040045AF RID: 17839
		Full,
		// Token: 0x040045B0 RID: 17840
		Synch,
		// Token: 0x040045B1 RID: 17841
		CollisionSync,
		// Token: 0x040045B2 RID: 17842
		Jump
	}

	// Token: 0x02000B5B RID: 2907
	public enum CmdNpcMove : byte
	{
		// Token: 0x040045B4 RID: 17844
		NULL,
		// Token: 0x040045B5 RID: 17845
		Path,
		// Token: 0x040045B6 RID: 17846
		Speed,
		// Token: 0x040045B7 RID: 17847
		Stop,
		// Token: 0x040045B8 RID: 17848
		StopSync
	}

	// Token: 0x02000B5C RID: 2908
	public enum CmdChat : byte
	{
		// Token: 0x040045BA RID: 17850
		NULL,
		// Token: 0x040045BB RID: 17851
		Multi,
		// Token: 0x040045BC RID: 17852
		Whisper,
		// Token: 0x040045BD RID: 17853
		Party,
		// Token: 0x040045BE RID: 17854
		Guild,
		// Token: 0x040045BF RID: 17855
		NPC
	}

	// Token: 0x02000B5D RID: 2909
	public enum CmdArea : byte
	{
		// Token: 0x040045C1 RID: 17857
		NULL,
		// Token: 0x040045C2 RID: 17858
		Join,
		// Token: 0x040045C3 RID: 17859
		Remove,
		// Token: 0x040045C4 RID: 17860
		List,
		// Token: 0x040045C5 RID: 17861
		WarSync,
		// Token: 0x040045C6 RID: 17862
		MatchState,
		// Token: 0x040045C7 RID: 17863
		ExitInstance,
		// Token: 0x040045C8 RID: 17864
		DynamicScale,
		// Token: 0x040045C9 RID: 17865
		StartSpeedrun,
		// Token: 0x040045CA RID: 17866
		EndSpeedrun
	}

	// Token: 0x02000B5E RID: 2910
	public enum CmdCell : byte
	{
		// Token: 0x040045CC RID: 17868
		NULL,
		// Token: 0x040045CD RID: 17869
		Join,
		// Token: 0x040045CE RID: 17870
		Add,
		// Token: 0x040045CF RID: 17871
		Remove,
		// Token: 0x040045D0 RID: 17872
		Teleport,
		// Token: 0x040045D1 RID: 17873
		Score,
		// Token: 0x040045D2 RID: 17874
		SoundTrackUpdate,
		// Token: 0x040045D3 RID: 17875
		TimerPause,
		// Token: 0x040045D4 RID: 17876
		TimerStart,
		// Token: 0x040045D5 RID: 17877
		TimerStop,
		// Token: 0x040045D6 RID: 17878
		TimerUnpause
	}

	// Token: 0x02000B5F RID: 2911
	public enum CmdChannel : byte
	{
		// Token: 0x040045D8 RID: 17880
		NULL,
		// Token: 0x040045D9 RID: 17881
		Join,
		// Token: 0x040045DA RID: 17882
		Add,
		// Token: 0x040045DB RID: 17883
		Remove
	}

	// Token: 0x02000B60 RID: 2912
	public enum CmdCommand : byte
	{
		// Token: 0x040045DD RID: 17885
		NULL,
		// Token: 0x040045DE RID: 17886
		Admin,
		// Token: 0x040045DF RID: 17887
		Join,
		// Token: 0x040045E0 RID: 17888
		VoteKick,
		// Token: 0x040045E1 RID: 17889
		Help,
		// Token: 0x040045E2 RID: 17890
		Get
	}

	// Token: 0x02000B61 RID: 2913
	public enum CmdItem : byte
	{
		// Token: 0x040045E4 RID: 17892
		NULL,
		// Token: 0x040045E5 RID: 17893
		Equip,
		// Token: 0x040045E6 RID: 17894
		Unequip,
		// Token: 0x040045E7 RID: 17895
		Update,
		// Token: 0x040045E8 RID: 17896
		Remove,
		// Token: 0x040045E9 RID: 17897
		Add,
		// Token: 0x040045EA RID: 17898
		Use,
		// Token: 0x040045EB RID: 17899
		Load,
		// Token: 0x040045EC RID: 17900
		Claim,
		// Token: 0x040045ED RID: 17901
		OpenLootBox,
		// Token: 0x040045EE RID: 17902
		DailyReward,
		// Token: 0x040045EF RID: 17903
		DustLookBoxItem,
		// Token: 0x040045F0 RID: 17904
		EquipBest,
		// Token: 0x040045F1 RID: 17905
		Infuse,
		// Token: 0x040045F2 RID: 17906
		Extract,
		// Token: 0x040045F3 RID: 17907
		Log,
		// Token: 0x040045F4 RID: 17908
		InfuseResponse,
		// Token: 0x040045F5 RID: 17909
		ExtractResponse,
		// Token: 0x040045F6 RID: 17910
		ReloadInventory,
		// Token: 0x040045F7 RID: 17911
		ModifierReroll,
		// Token: 0x040045F8 RID: 17912
		ModifierRerollResponse,
		// Token: 0x040045F9 RID: 17913
		ModifierRerollConfirm,
		// Token: 0x040045FA RID: 17914
		ModifierRerollConfirmResponse
	}

	// Token: 0x02000B62 RID: 2914
	public enum CmdTrade : byte
	{
		// Token: 0x040045FC RID: 17916
		NULL,
		// Token: 0x040045FD RID: 17917
		Buy,
		// Token: 0x040045FE RID: 17918
		Sell,
		// Token: 0x040045FF RID: 17919
		ShopLoad,
		// Token: 0x04004600 RID: 17920
		BuyCollection
	}

	// Token: 0x02000B63 RID: 2915
	public enum CmdMerge : byte
	{
		// Token: 0x04004602 RID: 17922
		NULL,
		// Token: 0x04004603 RID: 17923
		Merge,
		// Token: 0x04004604 RID: 17924
		MergeShopLoad,
		// Token: 0x04004605 RID: 17925
		Claim,
		// Token: 0x04004606 RID: 17926
		BuyOut,
		// Token: 0x04004607 RID: 17927
		Speedup,
		// Token: 0x04004608 RID: 17928
		Add,
		// Token: 0x04004609 RID: 17929
		Remove
	}

	// Token: 0x02000B64 RID: 2916
	public enum CmdCombat : byte
	{
		// Token: 0x0400460B RID: 17931
		NULL,
		// Token: 0x0400460C RID: 17932
		SpellRequest,
		// Token: 0x0400460D RID: 17933
		SpellTrigger,
		// Token: 0x0400460E RID: 17934
		SpellCancel,
		// Token: 0x0400460F RID: 17935
		Spell,
		// Token: 0x04004610 RID: 17936
		EffectPulse,
		// Token: 0x04004611 RID: 17937
		Item,
		// Token: 0x04004612 RID: 17938
		IAO,
		// Token: 0x04004613 RID: 17939
		MachineSpell,
		// Token: 0x04004614 RID: 17940
		EffectRemove,
		// Token: 0x04004615 RID: 17941
		ResetCD,
		// Token: 0x04004616 RID: 17942
		AuraUpdate
	}

	// Token: 0x02000B65 RID: 2917
	public enum CmdQuest : byte
	{
		// Token: 0x04004618 RID: 17944
		NULL,
		// Token: 0x04004619 RID: 17945
		Load,
		// Token: 0x0400461A RID: 17946
		Accept,
		// Token: 0x0400461B RID: 17947
		Abandon,
		// Token: 0x0400461C RID: 17948
		Complete,
		// Token: 0x0400461D RID: 17949
		Progress,
		// Token: 0x0400461E RID: 17950
		Meta
	}

	// Token: 0x02000B66 RID: 2918
	public enum CmdLoot : byte
	{
		// Token: 0x04004620 RID: 17952
		NULL,
		// Token: 0x04004621 RID: 17953
		AddDropBag,
		// Token: 0x04004622 RID: 17954
		RemoveDropItem,
		// Token: 0x04004623 RID: 17955
		GetDropItem,
		// Token: 0x04004624 RID: 17956
		GetLootBag,
		// Token: 0x04004625 RID: 17957
		LootAll
	}

	// Token: 0x02000B67 RID: 2919
	public enum CmdEntity : byte
	{
		// Token: 0x04004627 RID: 17959
		NULL,
		// Token: 0x04004628 RID: 17960
		AddGoldXP,
		// Token: 0x04004629 RID: 17961
		LevelUp,
		// Token: 0x0400462A RID: 17962
		Update,
		// Token: 0x0400462B RID: 17963
		PlayerRespawn,
		// Token: 0x0400462C RID: 17964
		Unused,
		// Token: 0x0400462D RID: 17965
		Class,
		// Token: 0x0400462E RID: 17966
		MCUpdate,
		// Token: 0x0400462F RID: 17967
		GoldUpdate,
		// Token: 0x04004630 RID: 17968
		BitFlagUpdate,
		// Token: 0x04004631 RID: 17969
		AssetOverride,
		// Token: 0x04004632 RID: 17970
		Customize,
		// Token: 0x04004633 RID: 17971
		DataSync,
		// Token: 0x04004634 RID: 17972
		KillSelf,
		// Token: 0x04004635 RID: 17973
		TransferMap,
		// Token: 0x04004636 RID: 17974
		AssetUpdate,
		// Token: 0x04004637 RID: 17975
		PortraitUpdate,
		// Token: 0x04004638 RID: 17976
		TitleUpdate,
		// Token: 0x04004639 RID: 17977
		LoadBadges,
		// Token: 0x0400463A RID: 17978
		PetEquip,
		// Token: 0x0400463B RID: 17979
		PetUnequip,
		// Token: 0x0400463C RID: 17980
		RankUp,
		// Token: 0x0400463D RID: 17981
		AFK,
		// Token: 0x0400463E RID: 17982
		Disconnect,
		// Token: 0x0400463F RID: 17983
		Gender,
		// Token: 0x04004640 RID: 17984
		PetInteract,
		// Token: 0x04004641 RID: 17985
		WeaponUpdate,
		// Token: 0x04004642 RID: 17986
		ToolUpdate,
		// Token: 0x04004643 RID: 17987
		TradeSkillAddXP,
		// Token: 0x04004644 RID: 17988
		TradeSkillLevelUp,
		// Token: 0x04004645 RID: 17989
		CapstoneBarFill,
		// Token: 0x04004646 RID: 17990
		EquipPvpActions,
		// Token: 0x04004647 RID: 17991
		GloryXpUpdate,
		// Token: 0x04004648 RID: 17992
		Sheathe,
		// Token: 0x04004649 RID: 17993
		Spectate
	}

	// Token: 0x02000B68 RID: 2920
	public enum CmdNPC : byte
	{
		// Token: 0x0400464B RID: 17995
		NULL,
		// Token: 0x0400464C RID: 17996
		Despawn,
		// Token: 0x0400464D RID: 17997
		Spawn,
		// Token: 0x0400464E RID: 17998
		DialogueStart,
		// Token: 0x0400464F RID: 17999
		DialogueEnd,
		// Token: 0x04004650 RID: 18000
		TurnTo,
		// Token: 0x04004651 RID: 18001
		TeamEvent,
		// Token: 0x04004652 RID: 18002
		Animation,
		// Token: 0x04004653 RID: 18003
		Baited,
		// Token: 0x04004654 RID: 18004
		Behavior,
		// Token: 0x04004655 RID: 18005
		Notify
	}

	// Token: 0x02000B69 RID: 2921
	public enum CmdMachine : byte
	{
		// Token: 0x04004657 RID: 18007
		NULL,
		// Token: 0x04004658 RID: 18008
		TransferPad,
		// Token: 0x04004659 RID: 18009
		Update,
		// Token: 0x0400465A RID: 18010
		Click,
		// Token: 0x0400465B RID: 18011
		Enter,
		// Token: 0x0400465C RID: 18012
		Exit,
		// Token: 0x0400465D RID: 18013
		Cast,
		// Token: 0x0400465E RID: 18014
		Animation,
		// Token: 0x0400465F RID: 18015
		AnimatorLayerWeight,
		// Token: 0x04004660 RID: 18016
		AnimatorParameter,
		// Token: 0x04004661 RID: 18017
		AreaFlag,
		// Token: 0x04004662 RID: 18018
		Trigger,
		// Token: 0x04004663 RID: 18019
		CTState,
		// Token: 0x04004664 RID: 18020
		Collision,
		// Token: 0x04004665 RID: 18021
		HarpoonSync,
		// Token: 0x04004666 RID: 18022
		HarpoonFire,
		// Token: 0x04004667 RID: 18023
		ListenerUpdate,
		// Token: 0x04004668 RID: 18024
		ResourceChannel,
		// Token: 0x04004669 RID: 18025
		ResourceCollect,
		// Token: 0x0400466A RID: 18026
		ResourceDespawn,
		// Token: 0x0400466B RID: 18027
		ResourceDrop,
		// Token: 0x0400466C RID: 18028
		ResourceInteract,
		// Token: 0x0400466D RID: 18029
		ResourceInterrupt,
		// Token: 0x0400466E RID: 18030
		ResourceSpawn,
		// Token: 0x0400466F RID: 18031
		ResourceTrigger,
		// Token: 0x04004670 RID: 18032
		ResourceUsageUpdate,
		// Token: 0x04004671 RID: 18033
		CountUpdate,
		// Token: 0x04004672 RID: 18034
		Cinematic,
		// Token: 0x04004673 RID: 18035
		Dialogue
	}

	// Token: 0x02000B6A RID: 2922
	public enum CmdClass : byte
	{
		// Token: 0x04004675 RID: 18037
		NULL,
		// Token: 0x04004676 RID: 18038
		Add,
		// Token: 0x04004677 RID: 18039
		Equip,
		// Token: 0x04004678 RID: 18040
		CustomSpells,
		// Token: 0x04004679 RID: 18041
		SpellCooldown
	}

	// Token: 0x02000B6B RID: 2923
	public enum CmdLeaderboard : byte
	{
		// Token: 0x0400467B RID: 18043
		NULL,
		// Token: 0x0400467C RID: 18044
		Refresh,
		// Token: 0x0400467D RID: 18045
		PlayerScoreUpdate
	}

	// Token: 0x02000B6C RID: 2924
	public enum CmdMisc : byte
	{
		// Token: 0x0400467F RID: 18047
		NULL,
		// Token: 0x04004680 RID: 18048
		Notify,
		// Token: 0x04004681 RID: 18049
		W6vS2MD75O,
		// Token: 0x04004682 RID: 18050
		ReportError,
		// Token: 0x04004683 RID: 18051
		ServerEvent
	}

	// Token: 0x02000B6D RID: 2925
	public enum CmdFriend : byte
	{
		// Token: 0x04004685 RID: 18053
		NULL,
		// Token: 0x04004686 RID: 18054
		Request,
		// Token: 0x04004687 RID: 18055
		Add,
		// Token: 0x04004688 RID: 18056
		Delete,
		// Token: 0x04004689 RID: 18057
		List,
		// Token: 0x0400468A RID: 18058
		Summon,
		// Token: 0x0400468B RID: 18059
		Goto,
		// Token: 0x0400468C RID: 18060
		Added
	}

	// Token: 0x02000B6E RID: 2926
	public enum ItemTransferResponseType : byte
	{
		// Token: 0x0400468E RID: 18062
		Success,
		// Token: 0x0400468F RID: 18063
		EquippedItem,
		// Token: 0x04004690 RID: 18064
		Duplicate,
		// Token: 0x04004691 RID: 18065
		NotFound,
		// Token: 0x04004692 RID: 18066
		Failure,
		// Token: 0x04004693 RID: 18067
		QuestItem
	}

	// Token: 0x02000B6F RID: 2927
	public enum BankSlotPurchaseResponse : byte
	{
		// Token: 0x04004695 RID: 18069
		Success,
		// Token: 0x04004696 RID: 18070
		NotSufficientFunds,
		// Token: 0x04004697 RID: 18071
		Failure
	}

	// Token: 0x02000B70 RID: 2928
	public enum CmdParty : byte
	{
		// Token: 0x04004699 RID: 18073
		NULL,
		// Token: 0x0400469A RID: 18074
		Invite,
		// Token: 0x0400469B RID: 18075
		Join,
		// Token: 0x0400469C RID: 18076
		Remove,
		// Token: 0x0400469D RID: 18077
		Promote,
		// Token: 0x0400469E RID: 18078
		List,
		// Token: 0x0400469F RID: 18079
		AreaCreate,
		// Token: 0x040046A0 RID: 18080
		Goto,
		// Token: 0x040046A1 RID: 18081
		VoteKickStart,
		// Token: 0x040046A2 RID: 18082
		VoteKickChoice,
		// Token: 0x040046A3 RID: 18083
		VoteKickEnd,
		// Token: 0x040046A4 RID: 18084
		Privacy,
		// Token: 0x040046A5 RID: 18085
		Disconnect,
		// Token: 0x040046A6 RID: 18086
		Reconnect
	}

	// Token: 0x02000B71 RID: 2929
	public enum CmdPvP : byte
	{
		// Token: 0x040046A8 RID: 18088
		NULL,
		// Token: 0x040046A9 RID: 18089
		PvPToggle,
		// Token: 0x040046AA RID: 18090
		DuelChallenge,
		// Token: 0x040046AB RID: 18091
		DuelAccept,
		// Token: 0x040046AC RID: 18092
		DuelCountdown,
		// Token: 0x040046AD RID: 18093
		DuelStart,
		// Token: 0x040046AE RID: 18094
		DuelComplete,
		// Token: 0x040046AF RID: 18095
		DuelForfeit,
		// Token: 0x040046B0 RID: 18096
		PvPScore,
		// Token: 0x040046B1 RID: 18097
		CapturePoint,
		// Token: 0x040046B2 RID: 18098
		CapturePointTick,
		// Token: 0x040046B3 RID: 18099
		SoundTrackCountdown,
		// Token: 0x040046B4 RID: 18100
		MatchStart,
		// Token: 0x040046B5 RID: 18101
		MatchEnd,
		// Token: 0x040046B6 RID: 18102
		MatchLeave,
		// Token: 0x040046B7 RID: 18103
		TimerStart,
		// Token: 0x040046B8 RID: 18104
		FlagPlayers
	}

	// Token: 0x02000B72 RID: 2930
	public enum CmdPlayer : byte
	{
		// Token: 0x040046BA RID: 18106
		NULL,
		// Token: 0x040046BB RID: 18107
		ProductOfferSet,
		// Token: 0x040046BC RID: 18108
		TimedChoice,
		// Token: 0x040046BD RID: 18109
		TimedChoiceCancel,
		// Token: 0x040046BE RID: 18110
		JoinQueue,
		// Token: 0x040046BF RID: 18111
		LeaveQueue,
		// Token: 0x040046C0 RID: 18112
		QueueStatus,
		// Token: 0x040046C1 RID: 18113
		PvPStats,
		// Token: 0x040046C2 RID: 18114
		PvPRecords,
		// Token: 0x040046C3 RID: 18115
		ActionSlot
	}

	// Token: 0x02000B73 RID: 2931
	public enum CmdSystemPerformance : byte
	{
		// Token: 0x040046C5 RID: 18117
		NULL,
		// Token: 0x040046C6 RID: 18118
		Ping,
		// Token: 0x040046C7 RID: 18119
		SessionPing
	}

	// Token: 0x02000B74 RID: 2932
	public enum CmdResource : byte
	{
		// Token: 0x040046C9 RID: 18121
		NULL,
		// Token: 0x040046CA RID: 18122
		BobberDespawn,
		// Token: 0x040046CB RID: 18123
		BobberSpawn,
		// Token: 0x040046CC RID: 18124
		FishCatch,
		// Token: 0x040046CD RID: 18125
		FishHook,
		// Token: 0x040046CE RID: 18126
		FishRelease
	}

	// Token: 0x02000B75 RID: 2933
	public enum CmdGuild : byte
	{
		// Token: 0x040046D0 RID: 18128
		NULL,
		// Token: 0x040046D1 RID: 18129
		Join,
		// Token: 0x040046D2 RID: 18130
		Info,
		// Token: 0x040046D3 RID: 18131
		Leave,
		// Token: 0x040046D4 RID: 18132
		Invite,
		// Token: 0x040046D5 RID: 18133
		Update,
		// Token: 0x040046D6 RID: 18134
		ChangeRole,
		// Token: 0x040046D7 RID: 18135
		GuildMemberStatus,
		// Token: 0x040046D8 RID: 18136
		NameChange,
		// Token: 0x040046D9 RID: 18137
		TagChange,
		// Token: 0x040046DA RID: 18138
		MOTDUpdate,
		// Token: 0x040046DB RID: 18139
		LevelUp,
		// Token: 0x040046DC RID: 18140
		BuyPower,
		// Token: 0x040046DD RID: 18141
		PowerActivated,
		// Token: 0x040046DE RID: 18142
		UpdateTax,
		// Token: 0x040046DF RID: 18143
		GoldXpInfo,
		// Token: 0x040046E0 RID: 18144
		LeaderboardEntries
	}

	// Token: 0x02000B76 RID: 2934
	public enum CmdDailyTask : byte
	{
		// Token: 0x040046E2 RID: 18146
		NULL,
		// Token: 0x040046E3 RID: 18147
		Info
	}

	// Token: 0x02000B77 RID: 2935
	public enum CmdServerDaily : byte
	{
		// Token: 0x040046E5 RID: 18149
		NULL,
		// Token: 0x040046E6 RID: 18150
		Initialize
	}

	// Token: 0x02000B78 RID: 2936
	public enum CmdServerTools : byte
	{
		// Token: 0x040046E8 RID: 18152
		NULL,
		// Token: 0x040046E9 RID: 18153
		Teleport,
		// Token: 0x040046EA RID: 18154
		UpdatePosSpawn,
		// Token: 0x040046EB RID: 18155
		HijackSpawn,
		// Token: 0x040046EC RID: 18156
		AddSpawn,
		// Token: 0x040046ED RID: 18157
		DeleteSpawn,
		// Token: 0x040046EE RID: 18158
		AddNPC,
		// Token: 0x040046EF RID: 18159
		DeleteNPC,
		// Token: 0x040046F0 RID: 18160
		EditNPC,
		// Token: 0x040046F1 RID: 18161
		UpdatePathNPC,
		// Token: 0x040046F2 RID: 18162
		DeletePathNPC,
		// Token: 0x040046F3 RID: 18163
		ResUpdatePosSpawn,
		// Token: 0x040046F4 RID: 18164
		ResHijackSpawn,
		// Token: 0x040046F5 RID: 18165
		ResAddSpawn,
		// Token: 0x040046F6 RID: 18166
		ResDeleteSpawn,
		// Token: 0x040046F7 RID: 18167
		ResAddNPC,
		// Token: 0x040046F8 RID: 18168
		ResDeleteNPC,
		// Token: 0x040046F9 RID: 18169
		ResEditNPC,
		// Token: 0x040046FA RID: 18170
		ResUpdatePathNPC,
		// Token: 0x040046FB RID: 18171
		ResDeletePathNPC,
		// Token: 0x040046FC RID: 18172
		OpenInAdmin,
		// Token: 0x040046FD RID: 18173
		ResOpenInAdmin,
		// Token: 0x040046FE RID: 18174
		OpenApopAdmin,
		// Token: 0x040046FF RID: 18175
		UpdateRequirements,
		// Token: 0x04004700 RID: 18176
		ResUpdateRequirements,
		// Token: 0x04004701 RID: 18177
		AddMapEntity,
		// Token: 0x04004702 RID: 18178
		ResAddMapEntity,
		// Token: 0x04004703 RID: 18179
		DeleteMapEntity,
		// Token: 0x04004704 RID: 18180
		ResDeleteMapEntity,
		// Token: 0x04004705 RID: 18181
		UpdateMapEntity,
		// Token: 0x04004706 RID: 18182
		ResUpdateMapEntity,
		// Token: 0x04004707 RID: 18183
		OpenApops,
		// Token: 0x04004708 RID: 18184
		OpenNPCs,
		// Token: 0x04004709 RID: 18185
		GetMapAssets,
		// Token: 0x0400470A RID: 18186
		ResGetMapAssets,
		// Token: 0x0400470B RID: 18187
		GetFavoriteMapAssets,
		// Token: 0x0400470C RID: 18188
		ResGetFavoriteMapAssets,
		// Token: 0x0400470D RID: 18189
		UpdateNPCEvents,
		// Token: 0x0400470E RID: 18190
		ResUpdateNPCEvents,
		// Token: 0x0400470F RID: 18191
		GetAllMapAssets,
		// Token: 0x04004710 RID: 18192
		ResGetAllMapAssets,
		// Token: 0x04004711 RID: 18193
		GetSpell,
		// Token: 0x04004712 RID: 18194
		ResGetSpell,
		// Token: 0x04004713 RID: 18195
		SaveSpell,
		// Token: 0x04004714 RID: 18196
		ResSaveSpell,
		// Token: 0x04004715 RID: 18197
		DeleteSpell,
		// Token: 0x04004716 RID: 18198
		ResDeleteSpell,
		// Token: 0x04004717 RID: 18199
		GetMachineSpell,
		// Token: 0x04004718 RID: 18200
		ResGetMachineSpell,
		// Token: 0x04004719 RID: 18201
		SaveMachineSpell,
		// Token: 0x0400471A RID: 18202
		ResSaveMachineSpell,
		// Token: 0x0400471B RID: 18203
		DeleteMachineSpell,
		// Token: 0x0400471C RID: 18204
		ResDeleteMachineSpell,
		// Token: 0x0400471D RID: 18205
		CastMachineSpell,
		// Token: 0x0400471E RID: 18206
		ResCastMachineSpell,
		// Token: 0x0400471F RID: 18207
		GetEffect,
		// Token: 0x04004720 RID: 18208
		ResGetEffect,
		// Token: 0x04004721 RID: 18209
		SaveEffect,
		// Token: 0x04004722 RID: 18210
		ResSaveEffect,
		// Token: 0x04004723 RID: 18211
		DeleteEffect,
		// Token: 0x04004724 RID: 18212
		ResDeleteEffect,
		// Token: 0x04004725 RID: 18213
		DuplicateSpawn,
		// Token: 0x04004726 RID: 18214
		ResDuplicateSpawn,
		// Token: 0x04004727 RID: 18215
		GetAggroDebug,
		// Token: 0x04004728 RID: 18216
		ResGetAggroDebug,
		// Token: 0x04004729 RID: 18217
		SaveItemColors,
		// Token: 0x0400472A RID: 18218
		ResSaveItemColors,
		// Token: 0x0400472B RID: 18219
		GetItemVisuals,
		// Token: 0x0400472C RID: 18220
		ResGetItemVisuals,
		// Token: 0x0400472D RID: 18221
		GetNpcTemplates,
		// Token: 0x0400472E RID: 18222
		ResGetNpcTemplates,
		// Token: 0x0400472F RID: 18223
		GetNpcTemplateVisual,
		// Token: 0x04004730 RID: 18224
		ResGetNpcTemplateVisual,
		// Token: 0x04004731 RID: 18225
		SaveNpcAppearance,
		// Token: 0x04004732 RID: 18226
		ResSaveNpcAppearance,
		// Token: 0x04004733 RID: 18227
		GetBundles,
		// Token: 0x04004734 RID: 18228
		ResGetBundles,
		// Token: 0x04004735 RID: 18229
		SaveDialogue,
		// Token: 0x04004736 RID: 18230
		ResSaveDialogue,
		// Token: 0x04004737 RID: 18231
		ValidateDoc,
		// Token: 0x04004738 RID: 18232
		ResValidateDoc,
		// Token: 0x04004739 RID: 18233
		Retired1,
		// Token: 0x0400473A RID: 18234
		Retired2,
		// Token: 0x0400473B RID: 18235
		Retired3,
		// Token: 0x0400473C RID: 18236
		Retired4,
		// Token: 0x0400473D RID: 18237
		Retired5,
		// Token: 0x0400473E RID: 18238
		Retired6,
		// Token: 0x0400473F RID: 18239
		Retired7,
		// Token: 0x04004740 RID: 18240
		Retired8,
		// Token: 0x04004741 RID: 18241
		LogEngineRequest,
		// Token: 0x04004742 RID: 18242
		ResLogEngineRequest,
		// Token: 0x04004743 RID: 18243
		GetEngineRequests,
		// Token: 0x04004744 RID: 18244
		ResGetEngineRequests,
		// Token: 0x04004745 RID: 18245
		GetContent,
		// Token: 0x04004746 RID: 18246
		ResGetContent,
		// Token: 0x04004747 RID: 18247
		SearchContent,
		// Token: 0x04004748 RID: 18248
		ResSearchContent,
		// Token: 0x04004749 RID: 18249
		SaveContent,
		// Token: 0x0400474A RID: 18250
		ResSaveContent,
		// Token: 0x0400474B RID: 18251
		DeleteContent,
		// Token: 0x0400474C RID: 18252
		ResDeleteContent,
		// Token: 0x0400474D RID: 18253
		FindContentRefs,
		// Token: 0x0400474E RID: 18254
		ResFindContentRefs,
		// Token: 0x0400474F RID: 18255
		ReloadContent,
		// Token: 0x04004750 RID: 18256
		ResReloadContent,
		// Token: 0x04004751 RID: 18257
		ResMapEntityBatch
	}

	// Token: 0x02000B79 RID: 2937
	public enum CmdAudio : byte
	{
		// Token: 0x04004753 RID: 18259
		NULL,
		// Token: 0x04004754 RID: 18260
		Play2DClip,
		// Token: 0x04004755 RID: 18261
		Play3DClip
	}

	// Token: 0x02000B7A RID: 2938
	public enum CmdSheathing : byte
	{
		// Token: 0x04004757 RID: 18263
		NULL,
		// Token: 0x04004758 RID: 18264
		Sheathe,
		// Token: 0x04004759 RID: 18265
		Unsheathe
	}

	// Token: 0x02000B7B RID: 2939
	public enum CmdHousing : byte
	{
		// Token: 0x0400475B RID: 18267
		NULL,
		// Token: 0x0400475C RID: 18268
		HouseItemAdd,
		// Token: 0x0400475D RID: 18269
		HouseItemMove,
		// Token: 0x0400475E RID: 18270
		HouseItemRemove,
		// Token: 0x0400475F RID: 18271
		HouseItemClearAll,
		// Token: 0x04004760 RID: 18272
		HouseJoin,
		// Token: 0x04004761 RID: 18273
		HouseSave,
		// Token: 0x04004762 RID: 18274
		HouseExit,
		// Token: 0x04004763 RID: 18275
		HouseData,
		// Token: 0x04004764 RID: 18276
		HouseAdd,
		// Token: 0x04004765 RID: 18277
		HouseUpdate,
		// Token: 0x04004766 RID: 18278
		HouseSaveExit,
		// Token: 0x04004767 RID: 18279
		HouseForceExit,
		// Token: 0x04004768 RID: 18280
		HouseQuest,
		// Token: 0x04004769 RID: 18281
		HouseItemList,
		// Token: 0x0400476A RID: 18282
		HouseItemForceRemove,
		// Token: 0x0400476B RID: 18283
		MapPreview,
		// Token: 0x0400476C RID: 18284
		HouseItems,
		// Token: 0x0400476D RID: 18285
		BuildData,
		// Token: 0x0400476E RID: 18286
		RoleUpdate,
		// Token: 0x0400476F RID: 18287
		InventoryItemAdd,
		// Token: 0x04004770 RID: 18288
		InventoryItemUpdate,
		// Token: 0x04004771 RID: 18289
		InventoryItemRemove,
		// Token: 0x04004772 RID: 18290
		HouseItemUpgrade,
		// Token: 0x04004773 RID: 18291
		RevertModified,
		// Token: 0x04004774 RID: 18292
		HouseLike,
		// Token: 0x04004775 RID: 18293
		HouseUnlike
	}

	// Token: 0x02000B7C RID: 2940
	public enum CmdMail : byte
	{
		// Token: 0x04004777 RID: 18295
		NULL,
		// Token: 0x04004778 RID: 18296
		Box,
		// Token: 0x04004779 RID: 18297
		Send,
		// Token: 0x0400477A RID: 18298
		Receive,
		// Token: 0x0400477B RID: 18299
		Delete,
		// Token: 0x0400477C RID: 18300
		Favorite,
		// Token: 0x0400477D RID: 18301
		Redeem,
		// Token: 0x0400477E RID: 18302
		Seen,
		// Token: 0x0400477F RID: 18303
		MailSettingUpdate
	}

	// Token: 0x02000B7D RID: 2941
	public enum CmdBagSpace : byte
	{
		// Token: 0x04004781 RID: 18305
		NULL,
		// Token: 0x04004782 RID: 18306
		PurchaseIndividual,
		// Token: 0x04004783 RID: 18307
		PurchaseBundle,
		// Token: 0x04004784 RID: 18308
		BagSpaceUpdate
	}

	// Token: 0x02000B7E RID: 2942
	public enum CmdLiveEvent : byte
	{
		// Token: 0x04004786 RID: 18310
		NULL,
		// Token: 0x04004787 RID: 18311
		CommandAdd,
		// Token: 0x04004788 RID: 18312
		EditorData,
		// Token: 0x04004789 RID: 18313
		DataAddUpdate,
		// Token: 0x0400478A RID: 18314
		Play,
		// Token: 0x0400478B RID: 18315
		CommandAddBatch,
		// Token: 0x0400478C RID: 18316
		Stop,
		// Token: 0x0400478D RID: 18317
		Data
	}
}
