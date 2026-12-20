using System;
using System.Collections.Generic;

// Token: 0x02000326 RID: 806
public class PartyManager
{
	// Token: 0x14000089 RID: 137
	// (add) Token: 0x06001BB4 RID: 7092 RVA: 0x000AE214 File Offset: 0x000AC414
	// (remove) Token: 0x06001BB5 RID: 7093 RVA: 0x000AE248 File Offset: 0x000AC448
	public static event Action PartyUpdated;

	// Token: 0x1700039F RID: 927
	// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x000AE27B File Offset: 0x000AC47B
	// (set) Token: 0x06001BB7 RID: 7095 RVA: 0x000AE282 File Offset: 0x000AC482
	public static Dictionary<int, PlayerPartyData> MemberData { get; private set; } = new Dictionary<int, PlayerPartyData>();

	// Token: 0x170003A0 RID: 928
	// (get) Token: 0x06001BB8 RID: 7096 RVA: 0x000AE28A File Offset: 0x000AC48A
	// (set) Token: 0x06001BB9 RID: 7097 RVA: 0x000AE291 File Offset: 0x000AC491
	public static int LeaderID { get; private set; }

	// Token: 0x170003A1 RID: 929
	// (get) Token: 0x06001BBA RID: 7098 RVA: 0x000AE299 File Offset: 0x000AC499
	// (set) Token: 0x06001BBB RID: 7099 RVA: 0x000AE2A0 File Offset: 0x000AC4A0
	public static bool IsPrivate { get; private set; }

	// Token: 0x170003A2 RID: 930
	// (get) Token: 0x06001BBC RID: 7100 RVA: 0x000AE2A8 File Offset: 0x000AC4A8
	public static List<Player> Members
	{
		get
		{
			List<Player> list = new List<Player>();
			foreach (int id in PartyManager.MemberData.Keys)
			{
				Player playerById = Entities.Instance.GetPlayerById(id);
				if (playerById != null && playerById != Entities.Instance.me)
				{
					list.Add(playerById);
				}
			}
			return list;
		}
	}

	// Token: 0x170003A3 RID: 931
	// (get) Token: 0x06001BBD RID: 7101 RVA: 0x000AE324 File Offset: 0x000AC524
	public static bool IsInParty
	{
		get
		{
			return PartyManager.MemberData.Count > 1;
		}
	}

	// Token: 0x170003A4 RID: 932
	// (get) Token: 0x06001BBE RID: 7102 RVA: 0x000AE333 File Offset: 0x000AC533
	public static bool IsLeader
	{
		get
		{
			return PartyManager.IsInParty && PartyManager.LeaderID == Entities.Instance.me.ID;
		}
	}

	// Token: 0x170003A5 RID: 933
	// (get) Token: 0x06001BBF RID: 7103 RVA: 0x000AE354 File Offset: 0x000AC554
	public static bool IsPrivateLeader
	{
		get
		{
			return PartyManager.IsLeader && PartyManager.IsPrivate;
		}
	}

	// Token: 0x170003A6 RID: 934
	// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x000AE364 File Offset: 0x000AC564
	public static int MemberCount
	{
		get
		{
			return PartyManager.MemberData.Count;
		}
	}

	// Token: 0x06001BC1 RID: 7105 RVA: 0x000AE370 File Offset: 0x000AC570
	public static void SetPartyData(Dictionary<int, PlayerPartyData> memberData, int leaderID, bool isPrivate)
	{
		PartyManager.MemberData = memberData;
		PartyManager.LeaderID = leaderID;
		PartyManager.IsPrivate = isPrivate;
		Action partyUpdated = PartyManager.PartyUpdated;
		if (partyUpdated == null)
		{
			return;
		}
		partyUpdated();
	}

	// Token: 0x06001BC2 RID: 7106 RVA: 0x000AE393 File Offset: 0x000AC593
	public static void UpdatePrivacy(bool isPrivate)
	{
		PartyManager.IsPrivate = isPrivate;
		Action partyUpdated = PartyManager.PartyUpdated;
		if (partyUpdated == null)
		{
			return;
		}
		partyUpdated();
	}

	// Token: 0x06001BC3 RID: 7107 RVA: 0x000AE3AA File Offset: 0x000AC5AA
	public static void Clear()
	{
		PartyManager.MemberData.Clear();
		PartyManager.LeaderID = 0;
		PartyManager.PartyInvite = null;
		Action partyUpdated = PartyManager.PartyUpdated;
		if (partyUpdated == null)
		{
			return;
		}
		partyUpdated();
	}

	// Token: 0x06001BC4 RID: 7108 RVA: 0x000AE3D1 File Offset: 0x000AC5D1
	public static void AddPartyInvite(ResponsePartyInvite req)
	{
		PartyManager.PartyInvite = req;
	}

	// Token: 0x06001BC5 RID: 7109 RVA: 0x000AE3D9 File Offset: 0x000AC5D9
	public static void RemovePartyInvite()
	{
		PartyManager.PartyInvite = null;
	}

	// Token: 0x06001BC6 RID: 7110 RVA: 0x000AE3E1 File Offset: 0x000AC5E1
	public static bool IsMember(int playerID)
	{
		return PartyManager.MemberData.ContainsKey(playerID);
	}

	// Token: 0x06001BC7 RID: 7111 RVA: 0x000AE3EE File Offset: 0x000AC5EE
	public static bool IsPartyFull()
	{
		return PartyManager.MemberCount >= 5;
	}

	// Token: 0x06001BC8 RID: 7112 RVA: 0x000AE3FC File Offset: 0x000AC5FC
	public static int GetMemberIDByName(string name)
	{
		foreach (KeyValuePair<int, PlayerPartyData> keyValuePair in PartyManager.MemberData)
		{
			if (keyValuePair.Value.name == name)
			{
				return keyValuePair.Key;
			}
		}
		return 0;
	}

	// Token: 0x040014A9 RID: 5289
	public static ResponsePartyInvite PartyInvite;
}
