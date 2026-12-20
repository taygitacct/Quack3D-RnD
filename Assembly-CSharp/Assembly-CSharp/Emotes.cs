using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020002F7 RID: 759
public class Emotes
{
	// Token: 0x060016C3 RID: 5827 RVA: 0x0008DAF0 File Offset: 0x0008BCF0
	public static List<Emote> GetAll()
	{
		return Emotes.Data.Emotes.Values.ToList<Emote>();
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x0008DB06 File Offset: 0x0008BD06
	public static List<Emote> GetUnlockedEmotes()
	{
		return Emotes.Data.Emotes.Values.Where(new Func<Emote, bool>(Emotes.IsEmoteUnlocked)).ToList<Emote>();
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x0008DB30 File Offset: 0x0008BD30
	public static Emote GetByState(int emoteID)
	{
		Emote result;
		if (Emotes.Data.Emotes.TryGetValue(emoteID, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x0008DB54 File Offset: 0x0008BD54
	public static Emote GetByCommand(string cmd)
	{
		return Emotes.Data.Emotes.Values.FirstOrDefault((Emote e) => e.Command.ToLower() == cmd.ToLower());
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x0008DB8E File Offset: 0x0008BD8E
	public static bool IsEmoteUnlocked(Emote emote)
	{
		return emote != null && !emote.IsHidden && Session.MyPlayerData.AccessLevel >= emote.AccessLevel && (emote.BadgeID == 0 || Session.MyPlayerData.HasBadgeID(emote.BadgeID));
	}

	// Token: 0x060016C8 RID: 5832 RVA: 0x0008DBC9 File Offset: 0x0008BDC9
	public static EmoteSFXLocation GetSFXLocation(int sfxLocationID)
	{
		return Emotes.Data.EmoteSFXLocations[sfxLocationID];
	}

	// Token: 0x060016C9 RID: 5833 RVA: 0x0008DBDB File Offset: 0x0008BDDB
	public static EmotePropType GetPropType(int propTypeID)
	{
		return Emotes.Data.EmotePropTypes[propTypeID];
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x0008DBED File Offset: 0x0008BDED
	public static EmoteCategory GetCategory(int categoryID)
	{
		return Emotes.Data.EmoteCategories[categoryID];
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x0008DBFF File Offset: 0x0008BDFF
	public static EmoteSheatheState GetSheatheState(int sheatheStateID)
	{
		return Emotes.Data.EmoteSheatheStates[sheatheStateID];
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x0008DC14 File Offset: 0x0008BE14
	public static void PrintEmoteList()
	{
		if (Session.MyPlayerData.AccessLevel < 100)
		{
			return;
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		foreach (Emote emote in Emotes.Data.Emotes.Values)
		{
			if (!emote.IsHidden && emote.AccessLevel == 0)
			{
				string item = emote.Name + " /" + emote.Command;
				if (emote.HasCamera)
				{
					list3.Add(item);
				}
				if (emote.BadgeID > 0)
				{
					list2.Add(item);
				}
				else
				{
					list.Add(item);
				}
			}
		}
		list.Sort();
		list3.Sort();
		list2.Sort();
		string text = "";
		foreach (string str in list)
		{
			text = text + str + "\n";
		}
		Debug.LogWarning(text);
		text = "";
		foreach (string str2 in list3)
		{
			text = text + str2 + "\n";
		}
		Debug.LogWarning(text);
		text = "";
		foreach (string str3 in list2)
		{
			text = text + str3 + "\n";
		}
		Debug.LogWarning(text);
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x0008DDFC File Offset: 0x0008BFFC
	public static void AddEmoteData(ComEmoteData data)
	{
		Emotes.Data = data;
	}

	// Token: 0x04001184 RID: 4484
	private static ComEmoteData Data = new ComEmoteData();
}
