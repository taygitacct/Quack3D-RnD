using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x020003D3 RID: 979
public static class ChatCommands
{
	// Token: 0x1700040F RID: 1039
	// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x000C44F4 File Offset: 0x000C26F4
	public static bool AreAllCommandsLoaded
	{
		get
		{
			return ChatCommands.ServerCommands.Count > 0;
		}
	}

	// Token: 0x06001FB4 RID: 8116 RVA: 0x000C4503 File Offset: 0x000C2703
	public static void RunCommand(string msg)
	{
		ChatCommands.ProcessCommand(msg.Substring(1).Split(new char[]
		{
			' '
		}, StringSplitOptions.RemoveEmptyEntries).ToList<string>());
	}

	// Token: 0x06001FB5 RID: 8117 RVA: 0x000C4528 File Offset: 0x000C2728
	public static void ProcessCommand(List<string> args)
	{
		string text = args[0].ToLower();
		ChatCommand command = ChatCommands.GetCommand(text, Entities.Instance.me.AccessLevel);
		if (command == null)
		{
			ChatCommands.SendServerCommand(args);
			return;
		}
		if (args.Count - 1 < command.ArgsRequired)
		{
			Chat.AddMessage(InterfaceColors.Chat.Red.ToBBCode() + "\nMissing /" + text + " arguments. Correct use:[-]");
			ChatCommands.ShowHelp(command);
			return;
		}
		ChatActionParams obj = new ChatActionParams(args);
		command.method(obj);
	}

	// Token: 0x06001FB6 RID: 8118 RVA: 0x000C45AC File Offset: 0x000C27AC
	public static List<ChatCommand> GetAllCommands()
	{
		return (from c in (from c in ChatCommands.ClientCommands
		where ChatCommands.HasPermission(Entities.Instance.me.AccessLevel, c.permission)
		select c).ToList<ChatCommand>().Concat(ChatCommands.ServerCommands)
		orderby c.command
		select c).ToList<ChatCommand>();
	}

	// Token: 0x06001FB7 RID: 8119 RVA: 0x000C461A File Offset: 0x000C281A
	public static void LoadServerCommands()
	{
		Game.Instance.SendGetChatCommandsRequest();
	}

	// Token: 0x06001FB8 RID: 8120 RVA: 0x000C4626 File Offset: 0x000C2826
	public static void SetServerCommands(List<ChatCommand> serverCommands)
	{
		ChatCommands.ServerCommands = serverCommands;
		UIChatCommands.OnCommandsLoaded();
	}

	// Token: 0x06001FB9 RID: 8121 RVA: 0x000C4634 File Offset: 0x000C2834
	private static ChatCommand GetCommand(string strCommand, int playerAccessLevel)
	{
		return ChatCommands.ClientCommands.FirstOrDefault((ChatCommand cmd) => (cmd.command == strCommand || cmd.aliases.Contains(strCommand)) && ChatCommands.HasPermission(playerAccessLevel, cmd.permission));
	}

	// Token: 0x06001FBA RID: 8122 RVA: 0x000C466C File Offset: 0x000C286C
	private static bool HasPermission(int playerAccessLevel, ChatCommands.Role permission)
	{
		if ((permission & ChatCommands.Role.Player) > ChatCommands.Role.None)
		{
			return playerAccessLevel >= 0;
		}
		if ((permission & ChatCommands.Role.Tester) > ChatCommands.Role.None)
		{
			return playerAccessLevel >= 50;
		}
		if ((permission & ChatCommands.Role.WhiteHat) > ChatCommands.Role.None)
		{
			return playerAccessLevel >= 55;
		}
		if ((permission & ChatCommands.Role.Mod) > ChatCommands.Role.None)
		{
			return playerAccessLevel >= 60;
		}
		if ((permission & ChatCommands.Role.Admin) > ChatCommands.Role.None)
		{
			return playerAccessLevel >= 100;
		}
		return (permission & ChatCommands.Role.SuperAdmin) > ChatCommands.Role.None && playerAccessLevel >= 101;
	}

	// Token: 0x06001FBB RID: 8123 RVA: 0x000C46D5 File Offset: 0x000C28D5
	private static void SendServerCommand(List<string> args)
	{
		if (args.Count <= 0)
		{
			return;
		}
		if (Entities.Instance.me.AccessLevel == 60)
		{
			ChatCommands.SendModeratorServerCommand(args);
			return;
		}
		ChatCommands.SendTesterServerCommand(args);
	}

	// Token: 0x06001FBC RID: 8124 RVA: 0x000C4704 File Offset: 0x000C2904
	private static void SendTesterServerCommand(List<string> args)
	{
		RequestCmd requestCmd = new RequestCmd();
		requestCmd.cmd = 1;
		requestCmd.args = new List<string>(args);
		if (Session.MyPlayerData.HasCurrentlyTrackedQuest)
		{
			Quest currentlyTrackedQuest = Session.MyPlayerData.CurrentlyTrackedQuest;
			foreach (QuestObjective questObjective in currentlyTrackedQuest.Objectives)
			{
				if (Session.MyPlayerData.GetQuestObjectiveProgress(questObjective) < questObjective.Qty)
				{
					requestCmd.questID = currentlyTrackedQuest.ID;
					requestCmd.objectiveID = questObjective.ID;
					break;
				}
			}
		}
		Entity target = Entities.Instance.me.Target;
		if (target != null)
		{
			requestCmd.eID = target.ID;
			requestCmd.etype = target.type;
		}
		Game.Instance.aec.sendRequest(requestCmd);
	}

	// Token: 0x06001FBD RID: 8125 RVA: 0x000C47EC File Offset: 0x000C29EC
	private static void SendModeratorServerCommand(List<string> args)
	{
		RequestCmd requestCmd = new RequestCmd();
		requestCmd.cmd = 1;
		requestCmd.args = new List<string>(args);
		Entity target = Entities.Instance.me.Target;
		if (target != null)
		{
			requestCmd.eID = target.ID;
			requestCmd.etype = target.type;
		}
		Game.Instance.aec.sendRequest(requestCmd);
	}

	// Token: 0x06001FBE RID: 8126 RVA: 0x000C484D File Offset: 0x000C2A4D
	private static string GetCharName(string input)
	{
		if (Regex.Match(input, "^<(.*?)>$").Success)
		{
			return input.Substring(1, input.Length - 2);
		}
		return input;
	}

	// Token: 0x06001FBF RID: 8127 RVA: 0x000C4874 File Offset: 0x000C2A74
	private static void CommandHelp(ChatActionParams ap)
	{
		if (ap.args.Count < 2)
		{
			UIChatCommands.Show();
			return;
		}
		ChatCommand command = ChatCommands.GetCommand(ap.args[1].ToLower(), Entities.Instance.me.AccessLevel);
		if (command == null)
		{
			RequestCmd requestCmd = new RequestCmd();
			requestCmd.cmd = 1;
			requestCmd.args = new List<string>(ap.args);
			Game.Instance.aec.sendRequest(requestCmd);
			return;
		}
		ChatCommands.ShowHelp(command);
	}

	// Token: 0x06001FC0 RID: 8128 RVA: 0x000C48F3 File Offset: 0x000C2AF3
	public static void ShowHelp(ChatCommand command)
	{
		Chat.AddMessage("\n" + command.HelpMessage);
	}

	// Token: 0x06001FC1 RID: 8129 RVA: 0x000C490A File Offset: 0x000C2B0A
	private static void GetAnimationNames(ChatActionParams _)
	{
		AdamTools.GetEntityAnimationNames();
	}

	// Token: 0x06001FC2 RID: 8130 RVA: 0x000C4911 File Offset: 0x000C2B11
	private static void GetMyAnimationNames(ChatActionParams _)
	{
		AdamTools.GetMyAnimationNames();
	}

	// Token: 0x06001FC3 RID: 8131 RVA: 0x000C4918 File Offset: 0x000C2B18
	private static void SetAnimation(ChatActionParams ap)
	{
		float speed;
		float time;
		if (ap.args.Count == 4 && float.TryParse(ap.args[3], out speed) && float.TryParse(ap.args[2], out time))
		{
			AdamTools.SetEntityAnimation(ap.args[1], time, speed);
		}
	}

	// Token: 0x06001FC4 RID: 8132 RVA: 0x000C4970 File Offset: 0x000C2B70
	private static void SetAllAnimations(ChatActionParams ap)
	{
		float speed;
		float time;
		if (ap.args.Count == 4 && float.TryParse(ap.args[3], out speed) && float.TryParse(ap.args[2], out time))
		{
			AdamTools.SetAllEntityAnimations(ap.args[1], time, speed);
		}
	}

	// Token: 0x06001FC5 RID: 8133 RVA: 0x000C49C8 File Offset: 0x000C2BC8
	private static void SetMyAnimation(ChatActionParams ap)
	{
		float speed;
		float time;
		if (ap.args.Count == 4 && float.TryParse(ap.args[3], out speed) && float.TryParse(ap.args[2], out time))
		{
			AdamTools.SetMyAnimation(ap.args[1], time, speed);
		}
	}

	// Token: 0x06001FC6 RID: 8134 RVA: 0x000C4A20 File Offset: 0x000C2C20
	private static void ResetMyAnimations(ChatActionParams _)
	{
		AdamTools.ResetMyController();
	}

	// Token: 0x06001FC7 RID: 8135 RVA: 0x000C4A28 File Offset: 0x000C2C28
	private static void SetEntityFace(ChatActionParams ap)
	{
		if (ap.args.Count < 5)
		{
			return;
		}
		Vector4 zero = Vector4.zero;
		float.TryParse(ap.args[1], out zero.x);
		float.TryParse(ap.args[2], out zero.y);
		float.TryParse(ap.args[3], out zero.z);
		float.TryParse(ap.args[4], out zero.w);
		AdamTools.SetEntityFace(zero);
	}

	// Token: 0x06001FC8 RID: 8136 RVA: 0x000C4AB4 File Offset: 0x000C2CB4
	private static void SetMyFace(ChatActionParams ap)
	{
		if (ap.args.Count < 5)
		{
			return;
		}
		Vector4 zero = Vector4.zero;
		float.TryParse(ap.args[1], out zero.x);
		float.TryParse(ap.args[2], out zero.y);
		float.TryParse(ap.args[3], out zero.z);
		float.TryParse(ap.args[4], out zero.w);
		AdamTools.SetMyFace(zero);
	}

	// Token: 0x06001FC9 RID: 8137 RVA: 0x000C4B40 File Offset: 0x000C2D40
	private static void CancelAnimation(ChatActionParams ap)
	{
		Entities.Instance.me.entitycontroller.CancelAction();
	}

	// Token: 0x06001FCA RID: 8138 RVA: 0x000C4B58 File Offset: 0x000C2D58
	private static void GreenScreenDistance(ChatActionParams ap)
	{
		float value;
		if (ap.args.Count >= 2 && float.TryParse(ap.args[1], out value))
		{
			AdamTools.GreenScreenDistance(value);
		}
	}

	// Token: 0x06001FCB RID: 8139 RVA: 0x000C4B90 File Offset: 0x000C2D90
	private static void CreateDialogueBg(ChatActionParams ap)
	{
		string text = "jpg";
		if (ap.args.Count > 1)
		{
			text = ap.args[1];
		}
		AdamTools.CreateDialogueBg(text);
		Chat.AddMessage("Screenshot taken using " + text + " format!");
	}

	// Token: 0x06001FCC RID: 8140 RVA: 0x000C4BD9 File Offset: 0x000C2DD9
	private static void MoveToMe(ChatActionParams _)
	{
		AdamTools.MoveEntity();
	}

	// Token: 0x06001FCD RID: 8141 RVA: 0x000C4BE0 File Offset: 0x000C2DE0
	private static void OpenBank(ChatActionParams _)
	{
		UIBankManager.Show();
	}

	// Token: 0x06001FCE RID: 8142 RVA: 0x000C4BE8 File Offset: 0x000C2DE8
	private static void ToggleChatError(ChatActionParams ap)
	{
		if (ap.args.Count < 2)
		{
			return;
		}
		if (ap.args[1].ToLower() == "on")
		{
			PlayerPrefs.SetInt("CHATERROR", 1);
			PlayerPrefs.Save();
			Chat.Notify("Chat Errors Enabled!", InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.Notification);
			return;
		}
		if (ap.args[1].ToLower() == "off")
		{
			PlayerPrefs.SetInt("CHATERROR", 0);
			PlayerPrefs.Save();
			Chat.Notify("Chat Errors Disabled!", InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.Notification);
		}
	}

	// Token: 0x06001FCF RID: 8143 RVA: 0x000C4C89 File Offset: 0x000C2E89
	private static void ShowCinematic(ChatActionParams ap)
	{
		if (ap.args.Count >= 2)
		{
			DialogueSlotManager.Show(ap.args[1], null);
		}
	}

	// Token: 0x06001FD0 RID: 8144 RVA: 0x000C4CAB File Offset: 0x000C2EAB
	private static void ClearChat(ChatActionParams _)
	{
		Chat.Instance.ClearChat();
	}

	// Token: 0x06001FD1 RID: 8145 RVA: 0x000C4CB7 File Offset: 0x000C2EB7
	private static void ClearPrefs(ChatActionParams _)
	{
		PlayerPrefs.DeleteAll();
		PlayerPrefs.Save();
	}

	// Token: 0x06001FD2 RID: 8146 RVA: 0x000C4CC3 File Offset: 0x000C2EC3
	private static void ClearPromo(ChatActionParams _)
	{
		PlayerPrefs.DeleteKey("PromosLastShown");
		PlayerPrefs.Save();
	}

	// Token: 0x06001FD3 RID: 8147 RVA: 0x000C4CD4 File Offset: 0x000C2ED4
	private static void Customize(ChatActionParams _)
	{
		UICharCustomize.Show();
	}

	// Token: 0x06001FD4 RID: 8148 RVA: 0x000C4CDC File Offset: 0x000C2EDC
	private static void Dialog(ChatActionParams ap)
	{
		int id;
		if (ap.args.Count < 2 || !int.TryParse(ap.args[1], out id))
		{
			return;
		}
		bool skipCompleteAction = ap.args.Count >= 3 && ap.args[2].ToLower() == "false";
		DialogueSlotManager.Show(id, null, skipCompleteAction, 0);
	}

	// Token: 0x06001FD5 RID: 8149 RVA: 0x000C4D43 File Offset: 0x000C2F43
	private static void DisableAutoLogin(ChatActionParams _)
	{
		PlayerPrefs.SetInt("DisableAutoLogin", 1);
		PlayerPrefs.Save();
	}

	// Token: 0x06001FD6 RID: 8150 RVA: 0x000C4D55 File Offset: 0x000C2F55
	private static void Disconnect(ChatActionParams _)
	{
		AEC.getInstance().Disconnect();
	}

	// Token: 0x06001FD7 RID: 8151 RVA: 0x000C4D64 File Offset: 0x000C2F64
	private static void Duel(ChatActionParams ap)
	{
		if (ap.args.Count > 1 && !string.IsNullOrEmpty(ap.args[1]))
		{
			Game.Instance.SendPvPDuelChallengeRequest(ap.args[1]);
			return;
		}
		Entity target = Entities.Instance.me.Target;
		if (target != null && target.type == Entity.Type.Player)
		{
			Game.Instance.SendPvPDuelChallengeRequest(target.name);
		}
	}

	// Token: 0x06001FD8 RID: 8152 RVA: 0x000C4DD8 File Offset: 0x000C2FD8
	private static void DuelAccept(ChatActionParams ap)
	{
		int challengerId;
		if (ap.args.Count >= 2 && int.TryParse(ap.args[1], out challengerId))
		{
			Game.Instance.SendPvPDuelAcceptRequest(challengerId, true);
		}
	}

	// Token: 0x06001FD9 RID: 8153 RVA: 0x000C4E14 File Offset: 0x000C3014
	private static void DuelForfeit(ChatActionParams _)
	{
		if (Entities.Instance.me.DuelOpponentID != -1)
		{
			Game.Instance.SendDuelForfeitRequest();
		}
	}

	// Token: 0x06001FDA RID: 8154 RVA: 0x000C4E34 File Offset: 0x000C3034
	private static void Friend(ChatActionParams ap)
	{
		if (!Session.MyPlayerData.CanAddMoreFriends)
		{
			Chat.Notify("You can only have have up to " + Session.MyPlayerData.FriendsListCap.ToString() + " friends.", InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.Notification);
			return;
		}
		string name = ChatCommands.GetCharName(string.Join(" ", ap.args.Skip(1).ToArray<string>())).ToLower();
		Game.Instance.SendFriendRequest(name);
	}

	// Token: 0x06001FDB RID: 8155 RVA: 0x000C4EAD File Offset: 0x000C30AD
	private static void FullScreen(ChatActionParams _)
	{
		Screen.fullScreen = !Screen.fullScreen;
	}

	// Token: 0x06001FDC RID: 8156 RVA: 0x000C4EBC File Offset: 0x000C30BC
	private static void GenderSwap(ChatActionParams _)
	{
		UICharGender.Show();
	}

	// Token: 0x06001FDD RID: 8157 RVA: 0x000C4EC3 File Offset: 0x000C30C3
	private static void Ignore(ChatActionParams ap)
	{
		if (ap.args.Count > 1)
		{
			Game.Instance.Ignore(ChatCommands.GetCharName(string.Join(" ", ap.args.Skip(1).ToArray<string>())).ToLower());
		}
	}

	// Token: 0x06001FDE RID: 8158 RVA: 0x000C4F02 File Offset: 0x000C3102
	private static void IgnoreList(ChatActionParams _)
	{
		Chat.Instance.PrintIgnoreList();
	}

	// Token: 0x06001FDF RID: 8159 RVA: 0x000C4F10 File Offset: 0x000C3110
	private static void PartyInvite(ChatActionParams ap)
	{
		if (PartyManager.IsInParty && !PartyManager.IsLeader)
		{
			Chat.Notify("Only party leaders can send invites.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Game.Instance.SendPartyInviteRequest(ChatCommands.GetCharName(string.Join(" ", ap.args.Skip(1).ToArray<string>())).ToLower());
	}

	// Token: 0x06001FE0 RID: 8160 RVA: 0x000C4F6C File Offset: 0x000C316C
	private static void PartyJoin(ChatActionParams _)
	{
		if (PartyManager.PartyInvite != null)
		{
			int leaderID = PartyManager.PartyInvite.LeaderID;
			Game.Instance.SendPartyJoinRequest(leaderID, true);
		}
	}

	// Token: 0x06001FE1 RID: 8161 RVA: 0x000C4F98 File Offset: 0x000C3198
	private static void PartyDecline(ChatActionParams _)
	{
		if (PartyManager.PartyInvite != null)
		{
			int leaderID = PartyManager.PartyInvite.LeaderID;
			Game.Instance.SendPartyJoinRequest(leaderID, false);
			PartyManager.RemovePartyInvite();
		}
	}

	// Token: 0x06001FE2 RID: 8162 RVA: 0x000C4FC8 File Offset: 0x000C31C8
	private static void PartyKick(ChatActionParams ap)
	{
		int memberIDByName = PartyManager.GetMemberIDByName(ChatCommands.GetCharName(string.Join(" ", ap.args.Skip(1).ToArray<string>())).ToLower());
		if (memberIDByName > 0)
		{
			Game.Instance.SendPartyRemoveRequest(memberIDByName);
		}
	}

	// Token: 0x06001FE3 RID: 8163 RVA: 0x000C500F File Offset: 0x000C320F
	private static void PartyLeave(ChatActionParams _)
	{
		Game.Instance.SendPartyRemoveRequest(Entities.Instance.me.ID);
	}

	// Token: 0x06001FE4 RID: 8164 RVA: 0x000C502C File Offset: 0x000C322C
	private static void PartyPromote(ChatActionParams ap)
	{
		int memberIDByName = PartyManager.GetMemberIDByName(ChatCommands.GetCharName(string.Join(" ", ap.args.Skip(1).ToArray<string>())).ToLower());
		if (memberIDByName > 0)
		{
			Game.Instance.SendPartyPromoteRequest(memberIDByName);
		}
	}

	// Token: 0x06001FE5 RID: 8165 RVA: 0x000C5073 File Offset: 0x000C3273
	private static void AreaJoin(ChatActionParams ap)
	{
		if (ap.args.Count > 1)
		{
			ap.args.RemoveAt(0);
			Game.Instance.SendAreaJoinCommand(string.Join(" ", ap.args));
		}
	}

	// Token: 0x06001FE6 RID: 8166 RVA: 0x000C50A9 File Offset: 0x000C32A9
	private static void Lootbox(ChatActionParams _)
	{
		UIPreviewLoot.LoadShop(114);
	}

	// Token: 0x06001FE7 RID: 8167 RVA: 0x000C50B4 File Offset: 0x000C32B4
	private static void Macro(ChatActionParams ap)
	{
		int macroSlot;
		if (ap.args.Count < 2 || !int.TryParse(ap.args[1], out macroSlot))
		{
			ChatCommands.ShowMacros();
			return;
		}
		if (ap.args.Count < 3)
		{
			Chat.AddMessage(ChatCommands.GetMacroMessage(macroSlot));
			return;
		}
		ap.args.RemoveRange(0, 2);
		string macroText = string.Join(" ", ap.args);
		SettingsManager.SaveMacro(macroSlot, macroText);
		Chat.AddMessage("Updated " + ChatCommands.GetMacroMessage(macroSlot));
	}

	// Token: 0x06001FE8 RID: 8168 RVA: 0x000C5140 File Offset: 0x000C3340
	private static void ShowMacros()
	{
		string text = "";
		bool flag = false;
		int i = 1;
		while (i < SettingsManager.MacroCount)
		{
			if (!string.IsNullOrEmpty(SettingsManager.GetMacroText(i)))
			{
				text = text + "\n" + ChatCommands.GetMacroMessage(i);
				flag = true;
			}
			if (i == 0)
			{
				break;
			}
			if (i == SettingsManager.MacroCount - 1)
			{
				i = 0;
			}
			else
			{
				i++;
			}
		}
		if (!flag)
		{
			text += "\nNo macros currently set.";
			text += "\nAssign macro with /macro <slot> <text>";
			text += "\nUse macros with ctrl+shift+<slot>";
		}
		Chat.AddMessage(text);
	}

	// Token: 0x06001FE9 RID: 8169 RVA: 0x000C51C4 File Offset: 0x000C33C4
	private static string GetMacroMessage(int macroSlot)
	{
		return "Macro " + macroSlot.ToString() + ": " + SettingsManager.GetMacroText(macroSlot);
	}

	// Token: 0x06001FEA RID: 8170 RVA: 0x000C51E2 File Offset: 0x000C33E2
	private static void ResetMacros(ChatActionParams _)
	{
		SettingsManager.ResetAllMacros();
		Chat.AddMessage("All macros reset to defaults");
	}

	// Token: 0x06001FEB RID: 8171 RVA: 0x000C51F3 File Offset: 0x000C33F3
	private static void MergeShop(ChatActionParams ap)
	{
		if (ap.args.Count >= 2)
		{
			UIMerge.Load(int.Parse(ap.args[1]));
		}
	}

	// Token: 0x06001FEC RID: 8172 RVA: 0x000C521C File Offset: 0x000C341C
	private static void OpenLootBox(ChatActionParams ap)
	{
		if (ap.args.Count >= 2)
		{
			RequestOpenLootBox requestOpenLootBox = new RequestOpenLootBox();
			requestOpenLootBox.ItemID = int.Parse(ap.args[1]);
			Game.Instance.aec.sendRequest(requestOpenLootBox);
		}
	}

	// Token: 0x06001FED RID: 8173 RVA: 0x000C5264 File Offset: 0x000C3464
	private static void Report(ChatActionParams ap)
	{
		if (ap.args.Count >= 2)
		{
			UICharReport.Show(ChatCommands.GetCharName(string.Join(" ", ap.args.Skip(1).ToArray<string>())), null, 1, 0);
		}
	}

	// Token: 0x06001FEE RID: 8174 RVA: 0x000C529C File Offset: 0x000C349C
	private static void ClearHouse(ChatActionParams ap)
	{
		AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.HouseItemClearAll, 0, 0, 0, 0));
	}

	// Token: 0x06001FEF RID: 8175 RVA: 0x000C52B2 File Offset: 0x000C34B2
	private static void RevertHouse(ChatActionParams ap)
	{
		AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.RevertModified, 0, 0, 0, 0));
	}

	// Token: 0x06001FF0 RID: 8176 RVA: 0x000C52CC File Offset: 0x000C34CC
	private static void JoinHouse(ChatActionParams ap)
	{
		if (ap.args.Count >= 2)
		{
			int houseID = int.Parse(ap.args[1]);
			HouseData houseData = new HouseData();
			houseData.HouseID = houseID;
			AEC.getInstance().sendRequest(new RequestHouseJoin(houseData));
		}
	}

	// Token: 0x06001FF1 RID: 8177 RVA: 0x000C5316 File Offset: 0x000C3516
	private static void OpenApop(ChatActionParams ap)
	{
		if (ap.args.Count >= 2)
		{
			ApopViewer.Show(int.Parse(ap.args[1]));
		}
	}

	// Token: 0x06001FF2 RID: 8178 RVA: 0x000C533C File Offset: 0x000C353C
	private static void OpenShop(ChatActionParams ap)
	{
		if (ap.args.Count >= 2)
		{
			UIShop.LoadShop(int.Parse(ap.args[1]), ShopType.Shop, 0);
		}
	}

	// Token: 0x06001FF3 RID: 8179 RVA: 0x000C5364 File Offset: 0x000C3564
	private static void Unignore(ChatActionParams ap)
	{
		if (ap.args.Count >= 2)
		{
			Game.Instance.UnIgnore(ChatCommands.GetCharName(string.Join(" ", ap.args.Skip(1).ToArray<string>())).ToLower());
		}
	}

	// Token: 0x06001FF4 RID: 8180 RVA: 0x000C53A4 File Offset: 0x000C35A4
	private static void ProcessVoteKick(ChatActionParams ap)
	{
		if (!Game.Instance.AreaData.isDungeon || PartyManager.IsPrivate)
		{
			Chat.Notify("Vote kick can only be used in a public dungeon.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
			return;
		}
		if (ap.args.Count < 2)
		{
			Entity target = Entities.Instance.me.Target;
			if (target != null && target.type == Entity.Type.Player)
			{
				Game.Instance.SendVoteKickCommand(Entities.Instance.me.Target.name.ToLower());
			}
			return;
		}
		string text = string.Join(" ", ap.args.Skip(1)).ToLower();
		if (text == Entities.Instance.me.name.ToLower())
		{
			Chat.Notify("You cannot initiate a vote kick against yourself.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
			return;
		}
		if (Entities.Instance.GetPlayerByName(text) == null)
		{
			Chat.Notify("The user does not exist in this area.", InterfaceColors.Chat.Yellow.ToBBCode(), Chat.FilterType.Notification);
			return;
		}
		Game.Instance.SendVoteKickCommand(text);
	}

	// Token: 0x06001FF5 RID: 8181 RVA: 0x000C54AD File Offset: 0x000C36AD
	private static void CreateGuild(ChatActionParams ap)
	{
		if (ap.args.Count >= 3)
		{
			Game.Instance.SendCreateGuildRequest(ap.args[1], ap.args[2]);
		}
	}

	// Token: 0x06001FF6 RID: 8182 RVA: 0x000C54E0 File Offset: 0x000C36E0
	private static void JoinGuild(ChatActionParams ap)
	{
		if (ap.args.Count < 3)
		{
			return;
		}
		int charID;
		byte b;
		if (int.TryParse(ap.args[1], out charID) && byte.TryParse(ap.args[2], out b))
		{
			if (b == 0)
			{
				Chat.AddMessage("Can't be a leader for an existing guild. Change role and send request again.");
				return;
			}
			Game.Instance.SendJoinGuildRequest(charID, (int)b, 0, true);
		}
	}

	// Token: 0x06001FF7 RID: 8183 RVA: 0x000C5542 File Offset: 0x000C3742
	private static void LeaveGuild(ChatActionParams _)
	{
		Game.Instance.SendLeaveGuildRequest();
	}

	// Token: 0x06001FF8 RID: 8184 RVA: 0x000C554E File Offset: 0x000C374E
	private static void DevMode(ChatActionParams _)
	{
		Game.Instance.DeveloperModeToggle();
	}

	// Token: 0x06001FF9 RID: 8185 RVA: 0x000C555A File Offset: 0x000C375A
	private static void CheatMode(ChatActionParams _)
	{
		Game.Instance.ToggleCheat();
	}

	// Token: 0x06001FFA RID: 8186 RVA: 0x000C5566 File Offset: 0x000C3766
	private static void QSInfo(ChatActionParams _)
	{
		Session.MyPlayerData.GetQSValue();
	}

	// Token: 0x06001FFB RID: 8187 RVA: 0x000C5572 File Offset: 0x000C3772
	private static void MapInfo(ChatActionParams _)
	{
		Session.MyPlayerData.GetMapInfo();
	}

	// Token: 0x06001FFC RID: 8188 RVA: 0x000C5580 File Offset: 0x000C3780
	private static void ChangeGuildRole(ChatActionParams ap)
	{
		if (ap.args.Count < 3)
		{
			return;
		}
		int guildMemberID;
		byte b;
		if (int.TryParse(ap.args[1], out guildMemberID) && byte.TryParse(ap.args[2], out b))
		{
			if (b == 0)
			{
				Chat.AddMessage("Can't make a member a leader.");
				return;
			}
			Game.Instance.SendGuildChangeRoleRequest(Session.MyPlayerData.ID, guildMemberID, Session.MyPlayerData.Guild.guildID, b, false);
		}
	}

	// Token: 0x06001FFD RID: 8189 RVA: 0x000C55FC File Offset: 0x000C37FC
	private static void SwitchServer(ChatActionParams ap)
	{
		ServerInfo serverInfo = null;
		if (ap.args.Count > 1)
		{
			int idinput;
			if (int.TryParse(ap.args[1], out idinput))
			{
				serverInfo = ServerInfo.Servers.FirstOrDefault((ServerInfo x) => x.ID == idinput || (idinput == -1 && x.Name == "Localhost"));
			}
			else
			{
				string input = string.Join(" ", ap.args.ToArray(), 1, ap.args.Count - 1);
				serverInfo = ServerInfo.Servers.FirstOrDefault((ServerInfo x) => x.Name.ToLower() == input || x.Name.ToLower().Contains(input));
			}
		}
		if (serverInfo == null)
		{
			Chat.AddMessage("The server you input was invalid! Use the ID, full name, or part of the name!");
			return;
		}
		Session.pendingServer = serverInfo;
		AEC.getInstance().sendRequest(new RequestDisconnect());
	}

	// Token: 0x06001FFE RID: 8190 RVA: 0x000C56BC File Offset: 0x000C38BC
	private static void Spell(ChatActionParams ap)
	{
		int num;
		if (!int.TryParse(ap.args[1], out num))
		{
			return;
		}
		SpellTemplate spellT = SpellTemplates.Get(num, Entities.Instance.me.effects, Entities.Instance.me.ScaledClassRank, Entities.Instance.me.EquippedClassID, Entities.Instance.me.comboState.Get(num));
		Game.Instance.combat.TryCastSpell(spellT, true);
	}

	// Token: 0x06001FFF RID: 8191 RVA: 0x000C573C File Offset: 0x000C393C
	private static void JoinQueue(ChatActionParams ap)
	{
		int num;
		if (!int.TryParse(ap.args[1], out num))
		{
			return;
		}
		string password = (ap.args.Count > 2) ? ap.args[2] : "";
		bool createPrivate = false;
		if (ap.args.Count > 3)
		{
			string a = ap.args[3].ToLower();
			if (a == "t" || a == "true" || a == "1")
			{
				createPrivate = true;
			}
		}
		if (num != 4)
		{
			AEC.getInstance().sendRequest(new RequestJoinQueue(num, password, createPrivate));
		}
	}

	// Token: 0x06002000 RID: 8192 RVA: 0x000C57E2 File Offset: 0x000C39E2
	private static void LeaveQueue(ChatActionParams ap)
	{
		AEC.getInstance().sendRequest(new RequestLeaveQueue());
	}

	// Token: 0x06002001 RID: 8193 RVA: 0x000C57F4 File Offset: 0x000C39F4
	private static void ShowVictory(ChatActionParams ap)
	{
		PvpMatchInfo pvpMatchInfo = new PvpMatchInfo();
		pvpMatchInfo.matchSeconds = 0;
		pvpMatchInfo.timeStampServer = GameTime.realtimeSinceServerStartup;
		pvpMatchInfo.yourScore = 750;
		pvpMatchInfo.enemyScore = 360;
		pvpMatchInfo.yourTeam = new List<PvpPlayerStats>
		{
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25))
		};
		pvpMatchInfo.enemyTeam = new List<PvpPlayerStats>
		{
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25))
		};
		PvpRewardInfo pvpRewardInfo = new PvpRewardInfo();
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.Gold, UnityEngine.Random.Range(100, 1000));
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.MarkOfGlory, UnityEngine.Random.Range(100, 1000));
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.XP, UnityEngine.Random.Range(100, 1000));
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.ClassXP, UnityEngine.Random.Range(100, 1000));
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.Glory, UnityEngine.Random.Range(100, 1000));
		UIPvpMatchScreen.Instance.Init(pvpMatchInfo, pvpRewardInfo);
	}

	// Token: 0x06002002 RID: 8194 RVA: 0x000C5C04 File Offset: 0x000C3E04
	private static void ShowDefeat(ChatActionParams ap)
	{
		PvpMatchInfo pvpMatchInfo = new PvpMatchInfo();
		pvpMatchInfo.matchSeconds = 0;
		pvpMatchInfo.timeStampServer = GameTime.realtimeSinceServerStartup;
		pvpMatchInfo.yourScore = 360;
		pvpMatchInfo.enemyScore = 750;
		pvpMatchInfo.yourTeam = new List<PvpPlayerStats>
		{
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25))
		};
		pvpMatchInfo.enemyTeam = new List<PvpPlayerStats>
		{
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25)),
			new PvpPlayerStats(Entities.Instance.me.ID, UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), UnityEngine.Random.Range(0, 25), (float)UnityEngine.Random.Range(0, 100000), (float)UnityEngine.Random.Range(0, 100000), UnityEngine.Random.Range(0, 25))
		};
		PvpRewardInfo pvpRewardInfo = new PvpRewardInfo();
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.Gold, UnityEngine.Random.Range(100, 1000));
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.MarkOfGlory, UnityEngine.Random.Range(100, 1000));
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.XP, UnityEngine.Random.Range(100, 1000));
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.ClassXP, UnityEngine.Random.Range(100, 1000));
		pvpRewardInfo.rewards.Add(PvpMatchRewardType.Glory, UnityEngine.Random.Range(100, 1000));
		UIPvpMatchScreen.Instance.Init(pvpMatchInfo, pvpRewardInfo);
	}

	// Token: 0x06002003 RID: 8195 RVA: 0x000C6013 File Offset: 0x000C4213
	private static void NPCEditor(ChatActionParams ap)
	{
		if (Main.Environment != global::Environment.Content)
		{
			return;
		}
		if (!Session.MyPlayerData.CheckBitFlag("iu1", 30))
		{
			return;
		}
		if (!Game.Instance.TesterMode)
		{
			Game.Instance.DeveloperModeToggle();
		}
		UINPCEditor.Toggle();
	}

	// Token: 0x06002004 RID: 8196 RVA: 0x000C604D File Offset: 0x000C424D
	private static void NPCEditor2(ChatActionParams ap)
	{
		if (Main.Environment != global::Environment.Content)
		{
			return;
		}
		if (!Session.MyPlayerData.CheckBitFlag("iu1", 30))
		{
			return;
		}
		if (!Game.Instance.TesterMode)
		{
			Game.Instance.DeveloperModeToggle();
		}
		UINPCEditorV2.Toggle();
	}

	// Token: 0x06002005 RID: 8197 RVA: 0x000C6087 File Offset: 0x000C4287
	private static void MapEditor(ChatActionParams ap)
	{
		if (Main.Environment != global::Environment.Content)
		{
			return;
		}
		if (!Session.MyPlayerData.CheckBitFlag("iu1", 30))
		{
			return;
		}
		if (!Game.Instance.TesterMode)
		{
			Game.Instance.DeveloperModeToggle();
		}
		UIMapEditor.Toggle();
	}

	// Token: 0x06002006 RID: 8198 RVA: 0x000C60C1 File Offset: 0x000C42C1
	private static void MapEditor2(ChatActionParams ap)
	{
		if (Main.Environment != global::Environment.Content)
		{
			return;
		}
		Session.MyPlayerData.CheckBitFlag("iu1", 30);
	}

	// Token: 0x06002007 RID: 8199 RVA: 0x000C60DE File Offset: 0x000C42DE
	private static bool CanUseContentEditors(string toolName)
	{
		if (Main.Environment == global::Environment.Content && Session.MyPlayerData.CheckBitFlag("iu1", 30))
		{
			return true;
		}
		Chat.Notify(toolName + " needs the Content environment and the AQ3D Map Editor flag (iu1/30).", "[FFB71C]", Chat.FilterType.Notification);
		return false;
	}

	// Token: 0x06002008 RID: 8200 RVA: 0x000C6114 File Offset: 0x000C4314
	private static void ItemColorEditor(ChatActionParams ap)
	{
		if (!ChatCommands.CanUseContentEditors("Item Color Editor"))
		{
			return;
		}
		UIItemColorEditor.Toggle((ap.args.Count > 1) ? ap.args[1] : null);
	}

	// Token: 0x06002009 RID: 8201 RVA: 0x000C6145 File Offset: 0x000C4345
	private static void NPCColorEditor(ChatActionParams ap)
	{
		if (!ChatCommands.CanUseContentEditors("NPC Appearance Editor"))
		{
			return;
		}
		UINPCColorEditor.Toggle();
	}

	// Token: 0x0600200A RID: 8202 RVA: 0x000C615C File Offset: 0x000C435C
	public static void DialogueEditorHotkey()
	{
		Player player = (Entities.Instance != null) ? Entities.Instance.me : null;
		if (player == null || !ChatCommands.HasPermission(player.AccessLevel, ChatCommands.Role.AdminPlus) || !ChatCommands.CanUseContentEditors("Dialogue Editor"))
		{
			return;
		}
		int num;
		int num2;
		if (UIDialogueEditor.Instance == null && !DialogueSlotManager.TryGetShowing(out num, out num2))
		{
			Chat.Notify("No dialogue is showing to edit.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		UIDialogueEditor.Toggle(0);
	}

	// Token: 0x0600200B RID: 8203 RVA: 0x000C61CC File Offset: 0x000C43CC
	private static void DialogueEditor(ChatActionParams ap)
	{
		if (!ChatCommands.CanUseContentEditors("Dialogue Editor"))
		{
			return;
		}
		int dialogueID = 0;
		if (ap.args.Count > 1 && !int.TryParse(ap.args[1], out dialogueID))
		{
			Chat.Notify("Usage: /dialogueeditor [dialogueID]", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		UIDialogueEditor.Toggle(dialogueID);
	}

	// Token: 0x0600200C RID: 8204 RVA: 0x000C6224 File Offset: 0x000C4424
	private static void TogglePreloadLog(ChatActionParams ap)
	{
		NPCAssetPreloader.DebugLog = !NPCAssetPreloader.DebugLog;
		Chat.Notify(string.Concat(new string[]
		{
			"NPC preload logging ",
			NPCAssetPreloader.DebugLog ? "ON" : "OFF",
			" - routine preloader diagnostics now ",
			NPCAssetPreloader.DebugLog ? "print to the log" : "stay silent",
			"."
		}), "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x0600200D RID: 8205 RVA: 0x000C6298 File Offset: 0x000C4498
	private static void ShowLineOfSight(ChatActionParams ap)
	{
		if (ap.args.Count > 1)
		{
			string a = ap.args[1].ToLower();
			if (a == "on" || a == "off")
			{
				LineOfSightDebug.SetEnabled(a == "on");
			}
			else
			{
				LineOfSightDebug.Toggle();
			}
		}
		else
		{
			LineOfSightDebug.Toggle();
		}
		if (LineOfSightDebug.Enabled)
		{
			Chat.Notify("LOS debug ON - green = clear, red = blocked (labelled with the blocking collider and its layer).", "[FFB71C]", Chat.FilterType.Notification);
			Chat.Notify("Failed casts will now print a full line of sight breakdown here.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Chat.Notify("LOS debug OFF.", "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x0600200E RID: 8206 RVA: 0x000C6338 File Offset: 0x000C4538
	private static void ShowAggroDebug(ChatActionParams ap)
	{
		if (ap.args.Count > 1)
		{
			string a = ap.args[1].ToLower();
			if (a == "on" || a == "off")
			{
				AggroDebug.SetEnabled(a == "on");
			}
			else
			{
				AggroDebug.Toggle();
			}
		}
		else
		{
			AggroDebug.Toggle();
		}
		if (AggroDebug.Enabled)
		{
			Chat.Notify("Aggro debug ON - arrows point from each NPC to its current target (red = you).", "[FFB71C]", Chat.FilterType.Notification);
			Chat.Notify("Circles: orange = aggro (on the NPC), blue = leash (on the SPAWN POINT), purple = chain.", "[FFB71C]", Chat.FilterType.Notification);
			Chat.Notify("The leash circle is anchored at the spawn, not the NPC - leaving it drops aggro.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Chat.Notify("Aggro debug OFF.", "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x0600200F RID: 8207 RVA: 0x000C63E8 File Offset: 0x000C45E8
	private static void ShowServerPosition(ChatActionParams ap)
	{
		if (ap.args.Count > 1)
		{
			string a = ap.args[1].ToLower();
			if (a == "on" || a == "off")
			{
				ServerPositionDebug.SetEnabled(a == "on");
			}
			else
			{
				ServerPositionDebug.Toggle();
			}
		}
		else
		{
			ServerPositionDebug.Toggle();
		}
		if (ServerPositionDebug.Enabled)
		{
			Chat.Notify("Server position ON - capsule = where the SERVER has the NPC; a line links it to where you see it.", "[FFB71C]", Chat.FilterType.Notification);
			Chat.Notify("Capsule turns red past 1.5m of drift. Label shows move behavior, pathing state and speed.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Chat.Notify("Server position OFF.", "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x06002010 RID: 8208 RVA: 0x000C6487 File Offset: 0x000C4687
	private static void ActivateDevMode(ChatActionParams ap)
	{
		Game.Instance.NamePlateButtonToggle();
		Session.MyPlayerData.OnDevModeToggled();
	}

	// Token: 0x06002011 RID: 8209 RVA: 0x000C64A0 File Offset: 0x000C46A0
	private static void BuyGuildPower(ChatActionParams ap)
	{
		Debug.Log("buy guild power via chat command");
		RequestGuildBuyPower requestGuildBuyPower = new RequestGuildBuyPower();
		int.TryParse(ap.args[1], out requestGuildBuyPower.GuildID);
		int.TryParse(ap.args[2], out requestGuildBuyPower.ItemID);
		Game.Instance.aec.sendRequest(requestGuildBuyPower);
	}

	// Token: 0x06002012 RID: 8210 RVA: 0x000C6500 File Offset: 0x000C4700
	private static void SpinPlayer(ChatActionParams ap)
	{
		float num = (ap.args.Count > 1 && float.TryParse(ap.args[1], out num)) ? num : 45f;
		bool grouped = false;
		if (ap.args.Count > 2)
		{
			bool.TryParse(ap.args[2], out grouped);
		}
		else if (ap.args.Count > 1)
		{
			bool.TryParse(ap.args[1], out grouped);
		}
		Entities.Instance.me.entitycontroller.SpinPlayer(num, grouped);
	}

	// Token: 0x06002013 RID: 8211 RVA: 0x000C6598 File Offset: 0x000C4798
	private static void SetCameraOffset(ChatActionParams ap)
	{
		Vector3 zero = Vector3.zero;
		float x;
		float y2;
		float z;
		if (ap.args.Count == 2)
		{
			float y;
			if (float.TryParse(ap.args[1], out y))
			{
				zero.y = y;
			}
			else
			{
				Chat.AddMessage("Try /setcamoffset 1 to only change vertical offset OR /setcamoffset 1 1 1 for offsetting in any direction.");
			}
		}
		else if (float.TryParse(ap.args[1], out x) && float.TryParse(ap.args[2], out y2) && float.TryParse(ap.args[3], out z))
		{
			zero = new Vector3(x, y2, z);
		}
		else
		{
			Chat.AddMessage("Try /setcamoffset 1 to only change vertical offset OR /setcamoffset 1 1 1 for offsetting in any direction.");
		}
		Game.Instance.camController.ApplyAdditivePivotOffset(zero);
	}

	// Token: 0x06002014 RID: 8212 RVA: 0x000C664C File Offset: 0x000C484C
	private static void OverrideSpellFXParticle(ChatActionParams ap)
	{
		if (ap.args.Count < 2)
		{
			Chat.AddMessage("Looks like you forgot to add names to override. Format is case sensitive and should be as follows: /swapfx OldName1>NewName1,OldName2>NewName2,OldName3>NewName3");
		}
		string[] array = ap.args[1].Split(',', StringSplitOptions.None);
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split('>', StringSplitOptions.None);
			if (array3.Length == 2)
			{
				SpellFXContainer.mInstance.AddSpellParticleOverride(array3[0].Trim(), array3[1].Trim());
			}
			else
			{
				string[] array4 = array;
				Chat.AddMessage(((array4 != null) ? array4.ToString() : null) + " did not format correctly. Format is case-sensitive and should be as follows: OldName>NewName,OldName2>NewName2");
			}
		}
	}

	// Token: 0x06002015 RID: 8213 RVA: 0x000C66E0 File Offset: 0x000C48E0
	private static void ListTFEmotes(ChatActionParams ap)
	{
		Entity me = Entities.Instance.me;
		if (!me.IsInTransform)
		{
			Chat.AddMessage("No travel form detected. And yet, you still tried the command. You hate to see it.");
			return;
		}
		if (me.entitycontroller.isStandardRig)
		{
			Chat.AddMessage("This travel form can use most humanoid emotes.");
			return;
		}
		if (me.HasTravelFormEmoteOverrides())
		{
			string text = "";
			string[] array = me.ListTravelFormEmoteOverrideKeys();
			for (int i = 0; i < array.Length; i++)
			{
				text += array[i];
				if (i < array.Length - 1)
				{
					text += ", ";
				}
				else
				{
					text += ".";
				}
			}
			Chat.AddMessage("Available emotes are: " + text);
			return;
		}
		Chat.AddMessage("This travel form has no emotes :(");
	}

	// Token: 0x06002016 RID: 8214 RVA: 0x000C6790 File Offset: 0x000C4990
	private static void ResetOverrideSpellFXParticle(ChatActionParams ap)
	{
		SpellFXContainer.mInstance.ClearSpellParticleOverrides();
	}

	// Token: 0x06002017 RID: 8215 RVA: 0x000C679C File Offset: 0x000C499C
	private static void GetSpellfx(ChatActionParams _)
	{
		if (SpellFXContainer.mInstance != null)
		{
			SpellFXContainer.mInstance.PrintSpellFX();
		}
	}

	// Token: 0x06002018 RID: 8216 RVA: 0x000C67B8 File Offset: 0x000C49B8
	private static void SendAnimationClipsToClipboard(ChatActionParams ap)
	{
		Entity target = Entities.Instance.me.Target;
		if (target != null)
		{
			string text = "";
			foreach (AnimationClip animationClip in target.wrapper.GetComponentInChildren<Animator>().runtimeAnimatorController.animationClips)
			{
				text = text + animationClip.name + System.Environment.NewLine;
			}
			GUIUtility.systemCopyBuffer = text;
			Chat.AddMessage("Target animation list has been copied to clipboard.");
			return;
		}
		Chat.AddMessage("Target a character first to get available animations on them.");
	}

	// Token: 0x06002019 RID: 8217 RVA: 0x000C6838 File Offset: 0x000C4A38
	private static void PrintLiveEventTags(ChatActionParams ap)
	{
		foreach (string msg in Game.Instance.LiveEventTags.Keys)
		{
			Chat.Notify(msg, "[FFB71C]", Chat.FilterType.Notification);
		}
	}

	// Token: 0x040018F3 RID: 6387
	private static readonly List<ChatCommand> ClientCommands = new List<ChatCommand>
	{
		new ChatCommand("printliveeventtags", "Prints live event tags in map", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.PrintLiveEventTags), null, null),
		new ChatCommand("apop", "Open the specified apop", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.OpenApop), null, new List<ChatParam>
		{
			new ChatParam("apopID", "7377", false, "")
		}),
		new ChatCommand("joinhouse", "Joins a house with a specified house ID", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.JoinHouse), null, null),
		new ChatCommand("clearhouse", "Clears all house items in your house", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.ClearHouse), null, null),
		new ChatCommand("reverthouse", "Reverts your house to its saved state", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.RevertHouse), null, null),
		new ChatCommand("bank", "Open bank", ChatCommands.Role.TesterPlus, new Action<ChatActionParams>(ChatCommands.OpenBank), null, null),
		new ChatCommand("cancelanim", "Cancel animations", ChatCommands.Role.TesterPlus, new Action<ChatActionParams>(ChatCommands.CancelAnimation), null, null),
		new ChatCommand("chaterror", "Turn chat errors on or off", ChatCommands.Role.TesterPlus, new Action<ChatActionParams>(ChatCommands.ToggleChatError), null, new List<ChatParam>
		{
			new ChatParam("on OR off", "off", false, "")
		}),
		new ChatCommand("cinematic", "Load specified cinematic", ChatCommands.Role.TesterAndAdmin, new Action<ChatActionParams>(ChatCommands.ShowCinematic), null, new List<ChatParam>
		{
			new ChatParam("cinematicName", "DeathIntro01", false, "")
		}),
		new ChatCommand("clear", "Clear all chat window text", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.ClearChat), new List<string>
		{
			"cls"
		}, null),
		new ChatCommand("clearprefs", "Delete all Unity PlayerPrefs values", ChatCommands.Role.TesterAndAdmin, new Action<ChatActionParams>(ChatCommands.ClearPrefs), null, null),
		new ChatCommand("clearpromo", "Reset news popup timer", ChatCommands.Role.TesterAndAdmin, new Action<ChatActionParams>(ChatCommands.ClearPromo), null, null),
		new ChatCommand("customize", "Open the barber shop menu", ChatCommands.Role.TesterAndAdmin, new Action<ChatActionParams>(ChatCommands.Customize), new List<string>
		{
			"barber"
		}, null),
		new ChatCommand("devmode", "Enter the developer mode for editing anything accessible via admin.", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.ActivateDevMode), new List<string>
		{
			"devon",
			"devoff",
			"dev"
		}, null),
		new ChatCommand("dialog", "Open the specified dialog", ChatCommands.Role.TesterAndAdmin, new Action<ChatActionParams>(ChatCommands.Dialog), null, new List<ChatParam>
		{
			new ChatParam("dialogID", "10", false, ""),
			new ChatParam("skipCompleteAction", "true", true, "false")
		}),
		new ChatCommand("disableautologin", "Disable logging into the server automatically", ChatCommands.Role.TesterPlus, new Action<ChatActionParams>(ChatCommands.DisableAutoLogin), null, null),
		new ChatCommand("disconnect", "Disconnect yourself from the server", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.Disconnect), null, null),
		new ChatCommand("duel", "Request a duel", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.Duel), null, new List<ChatParam>
		{
			new ChatParam("playerName", "RabbleFroth", false, "")
		}),
		new ChatCommand("duelaccept", "Accept pending duel", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.DuelAccept), new List<string>
		{
			"acceptduel"
		}, null),
		new ChatCommand("forfeit", "Forfeit your current duel", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.DuelForfeit), new List<string>
		{
			"ff",
			"forfeit"
		}, null),
		new ChatCommand("friend", "Send a friend request", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.Friend), null, new List<ChatParam>
		{
			new ChatParam("playerName", "RabbleFroth", false, "")
		}),
		new ChatCommand("fullscreen", "Toggle fullscreen mode", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.FullScreen), null, null),
		new ChatCommand("genderswap", "Open gender swap UI", ChatCommands.Role.TesterAndAdmin, new Action<ChatActionParams>(ChatCommands.GenderSwap), null, null),
		new ChatCommand("getspellfx", "Get all spellfx prefab names", ChatCommands.Role.Admin, new Action<ChatActionParams>(ChatCommands.GetSpellfx), null, null),
		new ChatCommand("getanimationnames", "Print animations from targeted entity's animator", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.GetAnimationNames), new List<string>
		{
			"getanims"
		}, null),
		new ChatCommand("getmyanimationnames", "Print animations from current animator on self", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.GetMyAnimationNames), new List<string>
		{
			"getmyanims"
		}, null),
		new ChatCommand("greenscreendistance", "Turn on greenscreen at specified distance", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.GreenScreenDistance), new List<string>
		{
			"greenscreen"
		}, new List<ChatParam>
		{
			new ChatParam("distance", "10", false, "")
		}),
		new ChatCommand("dbg", "Create dialogue bg sphere", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.CreateDialogueBg), new List<string>(), new List<ChatParam>
		{
			new ChatParam("imageFormat", "jpg", true, "jpg")
		}),
		new ChatCommand("help", "Get info about chat commands", ChatCommands.Role.TesterPlus, new Action<ChatActionParams>(ChatCommands.CommandHelp), new List<string>
		{
			"?"
		}, new List<ChatParam>
		{
			new ChatParam("command", "spawn", true, "Show all commands")
		}),
		new ChatCommand("ignore", "Ignore specified player", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.Ignore), null, new List<ChatParam>
		{
			new ChatParam("playerName", "RabbleFroth", false, "")
		}),
		new ChatCommand("ignorelist", "Print list of ignored players", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.IgnoreList), null, null),
		new ChatCommand("invite", "Invite player to party", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.PartyInvite), new List<string>
		{
			"partyinvite"
		}, new List<ChatParam>
		{
			new ChatParam("playerName", "RabbleFroth", false, "")
		}),
		new ChatCommand("join", "Travel to a specified map", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.AreaJoin), null, new List<ChatParam>
		{
			new ChatParam("mapID OR joinName OR displayName", "yulgar's inn", false, "")
		}),
		new ChatCommand("leaveparty", "Leave current party", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.PartyLeave), new List<string>
		{
			"partyleave",
			"leave"
		}, null),
		new ChatCommand("lootbox", "Open lootbox menu", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.Lootbox), null, null),
		new ChatCommand("macro", "Assign macros to ctrl+shift+[macroSlot]", ChatCommands.Role.TesterAndAdmin, new Action<ChatActionParams>(ChatCommands.Macro), null, new List<ChatParam>
		{
			new ChatParam("macroSlot", "1", true, "show all macros"),
			new ChatParam("command", "/spawn frogzard 20 neutral", true, "show macro in macroSlot")
		}),
		new ChatCommand("resetmacros", "Reset all macros to default", ChatCommands.Role.TesterAndAdmin, new Action<ChatActionParams>(ChatCommands.ResetMacros), null, null),
		new ChatCommand("mergeshop", "Loads specified merge shop", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.MergeShop), null, new List<ChatParam>
		{
			new ChatParam("mergeShopID", "4", false, "")
		}),
		new ChatCommand("movetome", "Move targeted entity to your position", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.MoveToMe), null, null),
		new ChatCommand("openlootbox", "Open specified loot box", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.OpenLootBox), null, new List<ChatParam>
		{
			new ChatParam("lootBoxID", "1200", false, "")
		}),
		new ChatCommand("partydecline", "Decline current party invite", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.PartyDecline), null, null),
		new ChatCommand("partyjoin", "Accept current party invite", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.PartyJoin), null, null),
		new ChatCommand("partykick", "Kick player from party by name", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.PartyKick), null, new List<ChatParam>
		{
			new ChatParam("playerName", "RabbleFroth", false, "")
		}),
		new ChatCommand("partypromote", "Promote player to party leader by name", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.PartyPromote), new List<string>
		{
			"promote"
		}, new List<ChatParam>
		{
			new ChatParam("playerName", "RabbleFroth", false, "")
		}),
		new ChatCommand("report", "Report specified or targeted player", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.Report), null, new List<ChatParam>
		{
			new ChatParam("playerName", "RabbleFroth", true, "targeted player")
		}),
		new ChatCommand("resetmyanimations", "Reset the animator controller. Character will T-pose.", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.ResetMyAnimations), new List<string>
		{
			"resetmyanims"
		}, null),
		new ChatCommand("setanimation", "Set animation for targeted entity", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.SetAnimation), new List<string>
		{
			"setanim"
		}, new List<ChatParam>
		{
			new ChatParam("animationName", "GroundPound", false, ""),
			new ChatParam("frameNumber", "5", false, ""),
			new ChatParam("animSpeed", "0.25", false, "")
		}),
		new ChatCommand("setallanimation", "Set animation for targeted entity", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.SetAllAnimations), new List<string>
		{
			"setanim"
		}, new List<ChatParam>
		{
			new ChatParam("animationName", "GroundPound", false, ""),
			new ChatParam("frameNumber", "5", false, ""),
			new ChatParam("animSpeed", "0.25", false, "")
		}),
		new ChatCommand("setmyanimation", "Set animation on self", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.SetMyAnimation), new List<string>
		{
			"setmyanim"
		}, new List<ChatParam>
		{
			new ChatParam("animationName", "GroundPound", false, ""),
			new ChatParam("frameNumber", "5", false, ""),
			new ChatParam("animSpeed", "0.25", false, "")
		}),
		new ChatCommand("setentityface", "Set targeted entity's face offset", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.SetEntityFace), null, new List<ChatParam>
		{
			new ChatParam("x", "1", false, ""),
			new ChatParam("y", "1", false, ""),
			new ChatParam("z", "1", false, ""),
			new ChatParam("w", "1", false, "")
		}),
		new ChatCommand("setmyface", "Set your character's face offset", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.SetMyFace), null, new List<ChatParam>
		{
			new ChatParam("x", "1", false, ""),
			new ChatParam("y", "1", false, ""),
			new ChatParam("z", "1", false, ""),
			new ChatParam("w", "1", false, "")
		}),
		new ChatCommand("setcamoffset", "Offset the camera pivot temporarily", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.SetCameraOffset), new List<string>
		{
			"sco"
		}, new List<ChatParam>
		{
			new ChatParam("x", "1", false, ""),
			new ChatParam("y", "1", true, ""),
			new ChatParam("z", "1", true, "")
		}),
		new ChatCommand("shop", "Load specified shop", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.OpenShop), null, new List<ChatParam>
		{
			new ChatParam("shopID", "12", false, "")
		}),
		new ChatCommand("spinme", "Spin your character by a speed", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.SpinPlayer), null, new List<ChatParam>
		{
			new ChatParam("speed", "45", true, ""),
			new ChatParam("groupPet", "true", true, "")
		}),
		new ChatCommand("spell", "Cast any spell", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.Spell), null, new List<ChatParam>
		{
			new ChatParam("spellID", "10", false, "")
		}),
		new ChatCommand("unignore", "Remove a player from your ignore list", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.Unignore), null, new List<ChatParam>
		{
			new ChatParam("playerName", "RabbleFroth", false, "")
		}),
		new ChatCommand("votekick", "Initiate a vote kick against a player in your party", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.ProcessVoteKick), null, new List<ChatParam>
		{
			new ChatParam("playerName", "RabbleFroth", false, "")
		}),
		new ChatCommand("createguild", "Create a guild", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.CreateGuild), null, new List<ChatParam>
		{
			new ChatParam("guildName", "Greatest of all Time", false, ""),
			new ChatParam("guildTag", "GOAT", false, "")
		}),
		new ChatCommand("joinguild", "Join a guild", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.JoinGuild), null, new List<ChatParam>
		{
			new ChatParam("??", "??", false, ""),
			new ChatParam("??", "??", false, "")
		}),
		new ChatCommand("cheat", "Turn on Cheats", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.CheatMode), null, null),
		new ChatCommand("qsinfo", "View Index and max Value of quests here", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.QSInfo), null, null),
		new ChatCommand("mapinfo", "Returns map ID, name, and current cell", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.MapInfo), null, null),
		new ChatCommand("leaveguild", "Leave current guild", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.LeaveGuild), null, null),
		new ChatCommand("changerole", "Change guild role of a member", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.ChangeGuildRole), new List<string>
		{
			"changeguildrole"
		}, new List<ChatParam>
		{
			new ChatParam("memberID", "5", false, ""),
			new ChatParam("newGuildRole", "1", false, "")
		}),
		new ChatCommand("switchserver", "Switch what server you are connected to", ChatCommands.Role.ModPlus, new Action<ChatActionParams>(ChatCommands.SwitchServer), null, new List<ChatParam>
		{
			new ChatParam("server name", "red dragon", false, "")
		}),
		new ChatCommand("queue", "Join the specified queue", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.JoinQueue), new List<string>
		{
			"joinqueue",
			"joinq"
		}, new List<ChatParam>
		{
			new ChatParam("queueID", "1", false, "")
		}),
		new ChatCommand("leavequeue", "Leave current queue", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.LeaveQueue), new List<string>
		{
			"leaveq"
		}, null),
		new ChatCommand("pvpvictory", "Show Victory Screen", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.ShowVictory), null, null),
		new ChatCommand("defeat", "Show Defeat Screen", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.ShowDefeat), null, null),
		new ChatCommand("spawneditor", "Spawn Editor Tool", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.NPCEditor), new List<string>
		{
			"se",
			"seditor",
			"spawne",
			"spawns"
		}, null),
		new ChatCommand("spawneditor2", "Spawn Editor Tool (IMGUI v2)", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.NPCEditor2), new List<string>
		{
			"se2",
			"seditor2"
		}, null),
		new ChatCommand("temporarymapeditor", "Temporary Map Editor Tool", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.MapEditor), new List<string>
		{
			"me",
			"tme",
			"tmeditor",
			"tmape",
			"tmapeditor",
			"doors"
		}, null),
		new ChatCommand("mapeditor2", "Map Editor Tool (IMGUI v2)", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.MapEditor2), new List<string>
		{
			"me2",
			"meditor2"
		}, null),
		new ChatCommand("itemcolor", "Live-preview an equipped item's colors (client only)", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.ItemColorEditor), new List<string>
		{
			"ice",
			"itemcolors"
		}, new List<ChatParam>
		{
			new ChatParam("slot", "Helm", true, "")
		}),
		new ChatCommand("npccolor", "Live-preview your targeted NPC's colors (client only)", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.NPCColorEditor), new List<string>
		{
			"nce",
			"npccolors"
		}, null),
		new ChatCommand("dialogueeditor", "Dialogue editor: a timeline you can scrub (no ID = the dialogue playing)", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.DialogueEditor), new List<string>
		{
			"de",
			"dialogedit",
			"dialogeditor",
			"dge"
		}, new List<ChatParam>
		{
			new ChatParam("dialogueID", "10", true, "")
		}),
		new ChatCommand("buyguildpower", "Buy Guild Power", ChatCommands.Role.Everyone, new Action<ChatActionParams>(ChatCommands.BuyGuildPower), new List<string>
		{
			"buyguildpower",
			"bgp"
		}, null),
		new ChatCommand("spellfxoverride", "Override SpellFx Particle during this session for your client only", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.OverrideSpellFXParticle), new List<string>
		{
			"swapfx"
		}, new List<ChatParam>
		{
			new ChatParam("namesToSwitch", "BulletFire>BulletFire-Doom,Bullet>Bullet-Doom", false, "")
		}),
		new ChatCommand("spellfxreset", "Reset SpellFx Particle Overrides to original values.", ChatCommands.Role.AdminPlus, new Action<ChatActionParams>(ChatCommands.ResetOverrideSpellFXParticle), new List<string>
		{
			"resetfx"
		}, null),
		new ChatCommand("tfemotes", "List available emotes for the current travel form.", ChatCommands.Role.Player, new Action<ChatActionParams>(ChatCommands.ListTFEmotes), null, null),
		new ChatCommand("getanimlist", "Copy list of animation clips available on targeted character.", ChatCommands.Role.SuperAdmin, new Action<ChatActionParams>(ChatCommands.SendAnimationClipsToClipboard), null, null),
		new ChatCommand("showlos", "Toggle line of sight debug lines and logging", ChatCommands.Role.TesterPlus, new Action<ChatActionParams>(ChatCommands.ShowLineOfSight), new List<string>
		{
			"los",
			"loshow"
		}, new List<ChatParam>
		{
			new ChatParam("on OR off", "on", true, "")
		}),
		new ChatCommand("preloadlog", "Toggle NPC asset preloader diagnostic logging", ChatCommands.Role.TesterPlus, new Action<ChatActionParams>(ChatCommands.TogglePreloadLog), null, null),
		new ChatCommand("aggro", "Toggle NPC aggro vectors and aggro/leash/chain range circles", ChatCommands.Role.TesterPlus, new Action<ChatActionParams>(ChatCommands.ShowAggroDebug), new List<string>
		{
			"aggrodebug",
			"showaggro"
		}, new List<ChatParam>
		{
			new ChatParam("on OR off", "on", true, "")
		}),
		new ChatCommand("serverposition", "Toggle capsules showing where the SERVER thinks each NPC is", ChatCommands.Role.TesterPlus, new Action<ChatActionParams>(ChatCommands.ShowServerPosition), new List<string>
		{
			"serverpos",
			"spos"
		}, new List<ChatParam>
		{
			new ChatParam("on OR off", "on", true, "")
		})
	};

	// Token: 0x040018F4 RID: 6388
	private static List<ChatCommand> ServerCommands = new List<ChatCommand>();

	// Token: 0x040018F5 RID: 6389
	public static readonly List<string> SingleCommands = new List<string>
	{
		"help",
		"macro",
		"adminyell",
		"notify",
		"notifyall",
		"yell"
	};

	// Token: 0x02000B52 RID: 2898
	[Flags]
	public enum Role
	{
		// Token: 0x04004551 RID: 17745
		None = 0,
		// Token: 0x04004552 RID: 17746
		Player = 1,
		// Token: 0x04004553 RID: 17747
		Tester = 2,
		// Token: 0x04004554 RID: 17748
		WhiteHat = 4,
		// Token: 0x04004555 RID: 17749
		Mod = 8,
		// Token: 0x04004556 RID: 17750
		Admin = 16,
		// Token: 0x04004557 RID: 17751
		SuperAdmin = 32,
		// Token: 0x04004558 RID: 17752
		Everyone = 63,
		// Token: 0x04004559 RID: 17753
		TesterPlus = 62,
		// Token: 0x0400455A RID: 17754
		ModPlus = 56,
		// Token: 0x0400455B RID: 17755
		AdminPlus = 48,
		// Token: 0x0400455C RID: 17756
		TesterAndAdmin = 54
	}
}
