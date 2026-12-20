using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

// Token: 0x020005C3 RID: 1475
public class Chat : MonoBehaviour
{
	// Token: 0x17000454 RID: 1108
	// (get) Token: 0x060024C3 RID: 9411 RVA: 0x000D781B File Offset: 0x000D5A1B
	private string lastCommand
	{
		get
		{
			if (this.cmdHistory.Count <= 0)
			{
				return "";
			}
			return this.cmdHistory[this.cmdHistory.Count - 1];
		}
	}

	// Token: 0x060024C4 RID: 9412 RVA: 0x000D784C File Offset: 0x000D5A4C
	private void Start()
	{
		Chat.Instance = this;
		foreach (object obj in Enum.GetValues(typeof(Chat.FilterType)))
		{
			Chat.FilterType key = (Chat.FilterType)obj;
			this.ChatHistory[key] = new List<Chat.ChatMessage>();
		}
		this.lblChatText.fontSize = SettingsManager.ChatTextSize;
		Chat.showTimestamp = SettingsManager.IsTimestampEnabled;
		this.chatText.Clear();
		this.chatInput.onChatSubmit += this.OnChatSubmit;
		this.chatInput.onInputChanged += this.onInputChanged;
		this.chatInput.onFocus += this.onFocus;
		this.curChType = 0;
		this.chatFilter = new ChatFilter();
		this.ChangeChannelGeneral();
		this.OnPartyUpdated();
		this.SetOpacityFromPrefs();
		Chat.Notify(Session.MyPlayerData.MOTD, "[FFB71C]", Chat.FilterType.Notification);
		if (Session.MyPlayerData.IsInGuild && !string.IsNullOrEmpty(Session.MyPlayerData.Guild.MOTD))
		{
			Chat.Notify(string.Concat(new string[]
			{
				Session.MyPlayerData.Guild.name,
				": ",
				Session.MyPlayerData.Guild.MOTD,
				System.Environment.NewLine,
				"[Current Guild Tax: ",
				Session.MyPlayerData.Guild.TaxRate.ToString(),
				"%]"
			}), InterfaceColors.Chat.Guild.ToBBCode(), Chat.FilterType.Guild);
		}
		this.TurnOnGuild();
		this.tabs.Reposition();
	}

	// Token: 0x060024C5 RID: 9413 RVA: 0x000D7A18 File Offset: 0x000D5C18
	private void OnEnable()
	{
		PartyManager.PartyUpdated += this.OnPartyUpdated;
		Session.MyPlayerData.GuildsUpdated += this.OnGuildUpdated;
		Game.Instance.ChatReceived += this.ProcessChatResponse;
		SettingsManager.ChatTextSizeUpdated += this.ChatTextSizeUpdated;
		SettingsManager.TimestampEnabledUpdated += this.ToggleTimestamp;
		SettingsManager.ChatBackgroundOpacityUpdated += this.ChangeChatBGOpacity;
	}

	// Token: 0x060024C6 RID: 9414 RVA: 0x000D7A98 File Offset: 0x000D5C98
	private void OnDisable()
	{
		PartyManager.PartyUpdated -= this.OnPartyUpdated;
		Session.MyPlayerData.GuildsUpdated -= this.OnGuildUpdated;
		Game.Instance.ChatReceived -= this.ProcessChatResponse;
		SettingsManager.ChatTextSizeUpdated -= this.ChatTextSizeUpdated;
		SettingsManager.TimestampEnabledUpdated -= this.ToggleTimestamp;
		SettingsManager.ChatBackgroundOpacityUpdated -= this.ChangeChatBGOpacity;
	}

	// Token: 0x060024C7 RID: 9415 RVA: 0x000D7B15 File Offset: 0x000D5D15
	private void OnPartyUpdated()
	{
		if (this.currentFilter == Chat.FilterType.Party && !PartyManager.IsInParty)
		{
			this.ChangeChannelGeneral();
		}
		this.toggleParty.gameObject.SetActive(PartyManager.IsInParty);
		this.tabs.Reposition();
	}

	// Token: 0x060024C8 RID: 9416 RVA: 0x000D7B4D File Offset: 0x000D5D4D
	private void OnGuildUpdated(bool leaveGuild)
	{
		if (this.currentFilter == Chat.FilterType.Guild && leaveGuild)
		{
			this.ChangeChannelGeneral();
		}
		this.toggleGuild.gameObject.SetActive(Session.MyPlayerData.IsInGuild);
		this.tabs.Reposition();
	}

	// Token: 0x060024C9 RID: 9417 RVA: 0x000D7B87 File Offset: 0x000D5D87
	public void Focus()
	{
		this.chatInput.mInput.isSelected = true;
	}

	// Token: 0x17000455 RID: 1109
	// (get) Token: 0x060024CA RID: 9418 RVA: 0x000D7B9A File Offset: 0x000D5D9A
	public bool IsFocused
	{
		get
		{
			return this.chatInput.mInput.isSelected;
		}
	}

	// Token: 0x060024CB RID: 9419 RVA: 0x000D7BAC File Offset: 0x000D5DAC
	private void ChangeChannelGeneral()
	{
		this.chatInput.mInput.value = "";
		this.currentChatMode = Com.CmdChat.Multi;
		this.SetPrefix("", Color.white);
		this.SetChatFilter(Chat.FilterType.General);
	}

	// Token: 0x060024CC RID: 9420 RVA: 0x000D7BE8 File Offset: 0x000D5DE8
	private void ChangeChannelParty()
	{
		this.chatInput.mInput.value = "";
		this.currentChatMode = Com.CmdChat.Party;
		this.SetPrefix(InterfaceColors.Chat.Party.ToBBCode() + "[Party]:", InterfaceColors.Chat.Party);
		this.SetChatFilter(Chat.FilterType.Party);
	}

	// Token: 0x060024CD RID: 9421 RVA: 0x000D7C38 File Offset: 0x000D5E38
	public void ChangeChannelGuild()
	{
		this.chatInput.mInput.value = "";
		this.currentChatMode = Com.CmdChat.Guild;
		this.SetPrefix(InterfaceColors.Chat.Guild.ToBBCode() + "[Guild]:", InterfaceColors.Chat.Guild);
		this.SetChatFilter(Chat.FilterType.Guild);
	}

	// Token: 0x060024CE RID: 9422 RVA: 0x000D7C88 File Offset: 0x000D5E88
	private void SetChatFilter(Chat.FilterType type)
	{
		if (this.currentFilter == type)
		{
			return;
		}
		this.currentFilter = type;
		if (this.currentFilter == Chat.FilterType.Party)
		{
			this.toggleParty.value = true;
		}
		else if (this.currentFilter == Chat.FilterType.Guild)
		{
			this.toggleGuild.value = true;
		}
		else
		{
			this.toggleGeneral.value = true;
		}
		this.tabs.Reposition();
		this.RefreshChat();
	}

	// Token: 0x060024CF RID: 9423 RVA: 0x000D7CF1 File Offset: 0x000D5EF1
	private void ChatTextSizeUpdated(int size)
	{
		if (this.lblChatText)
		{
			this.lblChatText.fontSize = size;
		}
		else
		{
			Debug.LogError("This gameObject does not a have a reference to the label");
		}
		this.RefreshChat();
	}

	// Token: 0x060024D0 RID: 9424 RVA: 0x000D7D20 File Offset: 0x000D5F20
	public void ClearChat()
	{
		this.chatText.Clear();
		foreach (Chat.FilterType key in this.ChatHistory.Keys)
		{
			this.ChatHistory[key].Clear();
		}
	}

	// Token: 0x060024D1 RID: 9425 RVA: 0x000D7D90 File Offset: 0x000D5F90
	private void SetGeneralMode()
	{
		this.chatInput.mInput.value = "";
		this.currentChatMode = Com.CmdChat.Multi;
		this.SetPrefix("", Color.white);
		this.SetChatFilter(Chat.FilterType.General);
	}

	// Token: 0x060024D2 RID: 9426 RVA: 0x000D7DCC File Offset: 0x000D5FCC
	public void SetWhisper(string name)
	{
		this.chatInput.mInput.value = "";
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		this.currentChatMode = Com.CmdChat.Whisper;
		this.pmTo = name.ToLower();
		string prefixText = InterfaceColors.Chat.Dark_Whisper_Pink.ToBBCode() + "[To " + name + "]:";
		this.SetPrefix(prefixText, InterfaceColors.Chat.Whisper_Pink);
		this.SetChatFilter(Chat.FilterType.General);
	}

	// Token: 0x060024D3 RID: 9427 RVA: 0x000D7E38 File Offset: 0x000D6038
	private void SetPartyMode()
	{
		this.chatInput.mInput.value = "";
		if (!PartyManager.IsInParty)
		{
			Chat.Notify("You are not in a party.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		this.currentChatMode = Com.CmdChat.Party;
		this.SetPrefix(InterfaceColors.Chat.Party.ToBBCode() + "[Party]:", InterfaceColors.Chat.Party);
	}

	// Token: 0x060024D4 RID: 9428 RVA: 0x000D7E98 File Offset: 0x000D6098
	private void SetGuildMode()
	{
		this.chatInput.mInput.value = "";
		if (!Session.MyPlayerData.IsInGuild)
		{
			Chat.Notify("You are not in a guild.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		this.currentChatMode = Com.CmdChat.Guild;
		this.SetPrefix(InterfaceColors.Chat.Guild.ToBBCode() + "[Guild]:", InterfaceColors.Chat.Guild);
	}

	// Token: 0x060024D5 RID: 9429 RVA: 0x000D7F00 File Offset: 0x000D6100
	private Color32 GetColorByFilter(Chat.FilterType filter)
	{
		Color32 result = InterfaceColors.Chat.Dark_White;
		switch (filter)
		{
		case Chat.FilterType.General:
			result = InterfaceColors.Chat.Dark_White;
			break;
		case Chat.FilterType.Party:
			result = InterfaceColors.Chat.Party;
			break;
		case Chat.FilterType.Whisper:
			result = InterfaceColors.Chat.Whisper_Pink;
			break;
		case Chat.FilterType.ServerMessage:
			result = InterfaceColors.Chat.Red;
			break;
		case Chat.FilterType.Notification:
			result = InterfaceColors.Chat.Yellow;
			break;
		}
		return result;
	}

	// Token: 0x060024D6 RID: 9430 RVA: 0x000D7F56 File Offset: 0x000D6156
	private void SetPrefix(string prefixText, Color32 color)
	{
		this.lblPrefix.text = prefixText;
		base.BroadcastMessage("UpdateAnchors", SendMessageOptions.DontRequireReceiver);
		this.chatInput.mInput.activeTextColor = color;
	}

	// Token: 0x060024D7 RID: 9431 RVA: 0x000D7F86 File Offset: 0x000D6186
	private void onFocus(bool focused)
	{
		if (this.currentChatMode == Com.CmdChat.Party && !PartyManager.IsInParty)
		{
			this.ChangeChannelGeneral();
		}
	}

	// Token: 0x060024D8 RID: 9432 RVA: 0x000D7F9E File Offset: 0x000D619E
	private void onInputChanged(string text)
	{
		if (text.Length >= 3 && text[0] == '/' && text[text.Length - 1] == ' ')
		{
			this.CheckChatState(text);
		}
	}

	// Token: 0x060024D9 RID: 9433 RVA: 0x000D7FD0 File Offset: 0x000D61D0
	private bool CheckChatState(string text)
	{
		string[] array = text.Substring(1, text.Length - 1).Trim().Split(' ', StringSplitOptions.None);
		string text2 = array[0];
		uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
		if (num <= 3792446982U)
		{
			if (num <= 2430402368U)
			{
				if (num != 697505319U)
				{
					if (num != 1581100439U)
					{
						if (num != 2430402368U)
						{
							return false;
						}
						if (!(text2 == "guild"))
						{
							return false;
						}
					}
					else
					{
						if (!(text2 == "party"))
						{
							return false;
						}
						goto IL_23B;
					}
				}
				else
				{
					if (!(text2 == "reply"))
					{
						return false;
					}
					goto IL_225;
				}
			}
			else if (num != 3323459490U)
			{
				if (num != 3374087776U)
				{
					if (num != 3792446982U)
					{
						return false;
					}
					if (!(text2 == "g"))
					{
						return false;
					}
				}
				else
				{
					if (!(text2 == "say"))
					{
						return false;
					}
					goto IL_233;
				}
			}
			else
			{
				if (!(text2 == "tell"))
				{
					return false;
				}
				goto IL_1C5;
			}
			this.SetGuildMode();
			return true;
		}
		if (num <= 4060888886U)
		{
			if (num != 4002569197U)
			{
				if (num != 4044111267U)
				{
					if (num != 4060888886U)
					{
						return false;
					}
					if (!(text2 == "w"))
					{
						return false;
					}
				}
				else if (!(text2 == "t"))
				{
					return false;
				}
			}
			else if (!(text2 == "whisper"))
			{
				return false;
			}
		}
		else if (num != 4111221743U)
		{
			if (num != 4127999362U)
			{
				if (num != 4144776981U)
				{
					return false;
				}
				if (!(text2 == "r"))
				{
					return false;
				}
				goto IL_225;
			}
			else
			{
				if (!(text2 == "s"))
				{
					return false;
				}
				goto IL_233;
			}
		}
		else
		{
			if (!(text2 == "p"))
			{
				return false;
			}
			goto IL_23B;
		}
		IL_1C5:
		if (array.Length == 2 && !array[1].Contains("<"))
		{
			this.SetWhisper(array[1]);
			return true;
		}
		string text3 = string.Join(" ", array.Skip(1).ToArray<string>());
		if (Regex.Match(text3, "^<(.*?)>$").Success)
		{
			this.SetWhisper(text3.Substring(1, text3.Length - 2));
			return true;
		}
		return true;
		IL_225:
		this.SetWhisper(this.pmFrom);
		return true;
		IL_233:
		this.SetGeneralMode();
		return true;
		IL_23B:
		this.SetPartyMode();
		return true;
	}

	// Token: 0x060024DA RID: 9434 RVA: 0x000D822C File Offset: 0x000D642C
	public void PrintIgnoreList()
	{
		if (SettingsManager.ignoreList.Count == 0)
		{
			this.AddText("[FFFFFF]Your ignore list is empty.[-]", Chat.FilterType.General);
			return;
		}
		this.AddText(string.Concat(new string[]
		{
			InterfaceColors.Chat.White.ToBBCode(),
			"You are ignoring:[-]\n",
			InterfaceColors.Chat.Light_Blue.ToBBCode(),
			string.Join("\n", SettingsManager.ignoreList.ToArray()),
			"[-]"
		}), Chat.FilterType.General);
	}

	// Token: 0x060024DB RID: 9435 RVA: 0x000D82A5 File Offset: 0x000D64A5
	public void OpenEmotes()
	{
		UIEmotes.Toggle();
	}

	// Token: 0x060024DC RID: 9436 RVA: 0x000D82AC File Offset: 0x000D64AC
	public void ResubmitLastCommand()
	{
		this.OnChatSubmit(this.lastCommand);
	}

	// Token: 0x060024DD RID: 9437 RVA: 0x000D82BC File Offset: 0x000D64BC
	public void OnChatSubmit(string msg)
	{
		this.cmdIndex = 0;
		if (msg == "")
		{
			return;
		}
		if (msg[0] == '/')
		{
			this.ProcessMultipleCommands(msg);
			return;
		}
		List<string> list = msg.Split('>', StringSplitOptions.None).ToList<string>();
		if (list.Count > 1)
		{
			string toName = list[0];
			string msg2 = list[1];
			this.SendWhisper(msg2, toName);
			return;
		}
		switch (this.currentChatMode)
		{
		case Com.CmdChat.Multi:
			this.SendPublicChatMessage(msg);
			return;
		case Com.CmdChat.Whisper:
			this.SendWhisper(msg, this.pmTo);
			return;
		case Com.CmdChat.Party:
			this.SendPartyChat(msg);
			return;
		case Com.CmdChat.Guild:
			this.SendGuildChat(msg);
			return;
		default:
			return;
		}
	}

	// Token: 0x060024DE RID: 9438 RVA: 0x000D8368 File Offset: 0x000D6568
	private void ProcessMultipleCommands(string msg)
	{
		if (Entities.Instance.me.AccessLevel < 50)
		{
			this.ProcessCommand(msg, true);
			return;
		}
		string item = msg.Substring(1).Split(' ', StringSplitOptions.None).FirstOrDefault<string>();
		if (ChatCommands.SingleCommands.Contains(item))
		{
			this.ProcessCommand(msg, true);
			return;
		}
		base.StartCoroutine(this.ProcessCommandsRoutine(msg));
	}

	// Token: 0x060024DF RID: 9439 RVA: 0x000D83CA File Offset: 0x000D65CA
	private IEnumerator ProcessCommandsRoutine(string msg)
	{
		string[] commandParts = msg.Split(new char[]
		{
			'/'
		}, StringSplitOptions.RemoveEmptyEntries);
		if (commandParts.Length > 1)
		{
			this.AddCmdToHistory(msg);
		}
		foreach (string str in commandParts)
		{
			string msg2 = "/" + str;
			this.ProcessCommand(msg2, commandParts.Length == 1);
			yield return new WaitForSecondsRealtime(0.3f);
		}
		string[] array = null;
		yield break;
	}

	// Token: 0x060024E0 RID: 9440 RVA: 0x000D83E0 File Offset: 0x000D65E0
	private void ProcessCommand(string msg, bool addToHistory = true)
	{
		if (this.CheckChatState(msg))
		{
			return;
		}
		string[] array = msg.Substring(1).Split(new char[]
		{
			' '
		}, StringSplitOptions.RemoveEmptyEntries);
		string cmd = array[0].ToLower();
		if (addToHistory)
		{
			this.AddCmdToHistory(msg);
		}
		Emote byCommand = Emotes.GetByCommand(cmd);
		if (Emotes.IsEmoteUnlocked(byCommand) || (byCommand != null && Entities.Instance.me.HasTravelFormEmoteOverrideState(byCommand.Name)))
		{
			Game.Instance.SendEmoteRequest(byCommand.ID);
			return;
		}
		ChatCommands.ProcessCommand(array.ToList<string>());
	}

	// Token: 0x060024E1 RID: 9441 RVA: 0x000D8468 File Offset: 0x000D6668
	private void SendPublicChatMessage(string msg)
	{
		RequestChat requestChat = new RequestChat();
		Channel channelByType = ChannelManager.Instance.GetChannelByType(this.curChType);
		if (channelByType == null)
		{
			return;
		}
		requestChat.channelID = channelByType.id;
		requestChat.cmd = (byte)this.currentChatMode;
		requestChat.msg = msg;
		this.SendChatRequest(requestChat);
	}

	// Token: 0x060024E2 RID: 9442 RVA: 0x000D84B8 File Offset: 0x000D66B8
	private void SendPartyChat(string message)
	{
		if (!PartyManager.IsInParty)
		{
			this.ChangeChannelGeneral();
			return;
		}
		this.SendChatRequest(new RequestChat
		{
			cmd = 3,
			msg = message
		});
	}

	// Token: 0x060024E3 RID: 9443 RVA: 0x000D84F0 File Offset: 0x000D66F0
	private void SendGuildChat(string message)
	{
		this.SendChatRequest(new RequestChat
		{
			cmd = 4,
			msg = message,
			guildID = Session.MyPlayerData.Guild.guildID,
			sender = Entities.Instance.me.name
		});
	}

	// Token: 0x060024E4 RID: 9444 RVA: 0x000D8544 File Offset: 0x000D6744
	private void SendWhisper(string msg, string toName)
	{
		this.SendChatRequest(new RequestChat
		{
			cmd = 2,
			recipient = toName.ToLower(),
			msg = msg
		});
	}

	// Token: 0x060024E5 RID: 9445 RVA: 0x000D8578 File Offset: 0x000D6778
	private void SendChatRequest(RequestChat request)
	{
		if (Session.IsGuest)
		{
			Game.ShowGuestFeature();
			return;
		}
		Game.Instance.aec.sendRequest(request);
	}

	// Token: 0x060024E6 RID: 9446 RVA: 0x000D8598 File Offset: 0x000D6798
	private void ProcessChatResponse(ResponseChat response)
	{
		if (response.isAdminMessage && response.sender == "SERVER")
		{
			this.AddText(InterfaceColors.Chat.Red.ToBBCode() + response.msg + "[-]", Chat.FilterType.ServerMessage);
			return;
		}
		if (response.isAdminMessage && response.sender == "SERVER NOTIFICATION")
		{
			this.AddText(InterfaceColors.Chat.Yellow.ToBBCode() + response.msg + "[-]", Chat.FilterType.Notification);
			return;
		}
		response.msg = Chat.StripBrailleCharacters(Chat.StripBBCode(response.msg)).Trim();
		if (string.IsNullOrEmpty(response.msg))
		{
			return;
		}
		string text = response.msg;
		if (SettingsManager.IsChatFiltered)
		{
			ChatFilteredMessage chatFilteredMessage = this.chatFilter.ProfanityCheck(response.msg, false);
			if (chatFilteredMessage.code > 0)
			{
				text = chatFilteredMessage.maskedMessage;
			}
		}
		if (response.cmd == 5)
		{
			NPC npcById = Entities.Instance.GetNpcById(response.senderID);
			if (npcById != null)
			{
				npcById.NamePlateBubble(Entities.Instance.me.ScrubText(response.msg));
			}
			return;
		}
		if (SettingsManager.IsIgnoring(response.sender))
		{
			return;
		}
		Player playerByName = Entities.Instance.GetPlayerByName(response.sender);
		if (response.cmd == 1)
		{
			this.AddText(string.Concat(new string[]
			{
				playerByName.GetNamePlateColor().ToBBCode(),
				response.sender,
				": [-]",
				InterfaceColors.Chat.Dark_White.ToBBCode(),
				text,
				"[-]"
			}), Chat.FilterType.General);
			playerByName.NamePlateBubble(text);
			return;
		}
		if (response.cmd == 3)
		{
			this.AddText(string.Concat(new string[]
			{
				InterfaceColors.Chat.Party_Dark.ToBBCode(),
				response.sender,
				":[-] ",
				InterfaceColors.Chat.Party.ToBBCode(),
				text,
				"[-]"
			}), Chat.FilterType.Party);
			return;
		}
		if (response.cmd != 2)
		{
			if (response.cmd == 4)
			{
				this.AddText(string.Concat(new string[]
				{
					InterfaceColors.Chat.Guild_Dark.ToBBCode(),
					response.sender,
					":[-] ",
					InterfaceColors.Chat.Guild.ToBBCode(),
					text,
					"[-]"
				}), Chat.FilterType.Guild);
			}
			return;
		}
		string name = Entities.Instance.me.name;
		if (response.sender.ToLower() == name.ToLower())
		{
			this.AddText(string.Concat(new string[]
			{
				InterfaceColors.Chat.Dark_Whisper_Pink.ToBBCode(),
				"[To ",
				response.recipient,
				"]:[-] ",
				InterfaceColors.Chat.Whisper_Pink.ToBBCode(),
				text,
				"[-]"
			}), Chat.FilterType.Whisper);
			this.SetWhisper(response.recipient);
			return;
		}
		this.pmFrom = response.sender;
		this.AddText(string.Concat(new string[]
		{
			InterfaceColors.Chat.Dark_Whisper_Pink.ToBBCode(),
			"[From ",
			this.pmFrom,
			"]:[-] ",
			InterfaceColors.Chat.Whisper_Pink.ToBBCode(),
			text,
			"[-]"
		}), Chat.FilterType.Whisper);
		AudioManager.PlaySfx("Notif_Whisper");
	}

	// Token: 0x060024E7 RID: 9447 RVA: 0x000D88D0 File Offset: 0x000D6AD0
	private static string StripBrailleCharacters(string input)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in input)
		{
			if (c < '⠀' || c > '⣿')
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060024E8 RID: 9448 RVA: 0x000D891C File Offset: 0x000D6B1C
	private static string StripBBCode(string text)
	{
		string b = text;
		while ((text = Regex.Replace(text, "\\[([^\\[]*?)\\]", string.Empty, RegexOptions.IgnoreCase)) != b)
		{
			b = text;
		}
		text = Regex.Replace(text, "(\\r\\n|\\n\\r|\\r|\\n)+", " ", RegexOptions.IgnoreCase);
		return text;
	}

	// Token: 0x060024E9 RID: 9449 RVA: 0x000D8960 File Offset: 0x000D6B60
	public void AddText(string text, Chat.FilterType filter = Chat.FilterType.General)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		Chat.ChatMessage message = new Chat.ChatMessage(filter, text);
		this.AddChatMessageToHistory(Chat.FilterType.General, message);
		if (filter != Chat.FilterType.General)
		{
			this.AddChatMessageToHistory(filter, message);
		}
		if (this.currentFilter != Chat.FilterType.General && this.currentFilter != filter)
		{
			return;
		}
		if (Chat.showTimestamp)
		{
			this.chatText.Add(this.AddTimestamp(message));
			return;
		}
		this.chatText.Add(text);
	}

	// Token: 0x060024EA RID: 9450 RVA: 0x000D89CC File Offset: 0x000D6BCC
	private string AddTimestamp(Chat.ChatMessage message)
	{
		string str = this.GetColorByFilter(message.Filter).ToBBCode();
		return message.Message.Insert(0, str + "[" + message.recievedTime.ToString("hh:mm tt") + "][-] ");
	}

	// Token: 0x060024EB RID: 9451 RVA: 0x000D8A17 File Offset: 0x000D6C17
	private void AddChatMessageToHistory(Chat.FilterType filter, Chat.ChatMessage message)
	{
		while (this.ChatHistory[filter].Count > 30)
		{
			this.ChatHistory[filter].RemoveAt(0);
		}
		this.ChatHistory[filter].Add(message);
	}

	// Token: 0x060024EC RID: 9452 RVA: 0x000D8A54 File Offset: 0x000D6C54
	private void AddCmdToHistory(string cmd)
	{
		while (this.cmdHistory.Contains(cmd))
		{
			this.cmdHistory.Remove(cmd);
		}
		while (this.cmdHistory.Count > 30)
		{
			this.cmdHistory.RemoveAt(0);
		}
		this.cmdHistory.Add(cmd);
	}

	// Token: 0x060024ED RID: 9453 RVA: 0x000D8AA7 File Offset: 0x000D6CA7
	public void Close()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060024EE RID: 9454 RVA: 0x000D8AB4 File Offset: 0x000D6CB4
	public static void AddMessage(string msg)
	{
		if (Chat.Instance != null)
		{
			Chat.Instance.AddText(msg, Chat.FilterType.General);
		}
	}

	// Token: 0x060024EF RID: 9455 RVA: 0x000D8ACF File Offset: 0x000D6CCF
	public static void Notify(string msg, string color = "[FFB71C]", Chat.FilterType filter = Chat.FilterType.Notification)
	{
		if (Chat.Instance != null && !string.IsNullOrEmpty(msg))
		{
			Chat.Instance.AddText(color + msg + "[-]", filter);
		}
	}

	// Token: 0x060024F0 RID: 9456 RVA: 0x000D8B00 File Offset: 0x000D6D00
	public static bool SendAdminMessage(string msg, string color = "[FF0000]", Chat.FilterType filter = Chat.FilterType.Notification)
	{
		Entities instance = Entities.Instance;
		Entity entity = (instance != null) ? instance.me : null;
		if (entity == null || Chat.Instance == null || string.IsNullOrEmpty(msg))
		{
			return false;
		}
		if (entity.AccessLevel == 100 || entity.AccessLevel == 101 || entity.AccessLevel == 50)
		{
			Chat.Notify(msg, color, filter);
			return true;
		}
		return false;
	}

	// Token: 0x060024F1 RID: 9457 RVA: 0x000D8B64 File Offset: 0x000D6D64
	private void Update()
	{
		if (!this.chatInput.IsSelected)
		{
			return;
		}
		if (this.cmdHistory.Count > 0)
		{
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				this.cmdIndex = (this.cmdIndex - 1 + this.cmdHistory.Count) % this.cmdHistory.Count;
				this.chatInput.mInput.value = this.cmdHistory[this.cmdIndex];
				return;
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				this.cmdIndex = (this.cmdIndex + 1) % this.cmdHistory.Count;
				this.chatInput.mInput.value = this.cmdHistory[this.cmdIndex];
			}
		}
	}

	// Token: 0x060024F2 RID: 9458 RVA: 0x000D8C2C File Offset: 0x000D6E2C
	private void RefreshChat()
	{
		this.chatText.Clear();
		foreach (Chat.ChatMessage chatMessage in this.ChatHistory[this.currentFilter])
		{
			if (Chat.showTimestamp)
			{
				this.chatText.Add(this.AddTimestamp(chatMessage));
			}
			else
			{
				this.chatText.Add(chatMessage.Message);
			}
		}
	}

	// Token: 0x060024F3 RID: 9459 RVA: 0x000D8CBC File Offset: 0x000D6EBC
	private void ToggleTimestamp(bool isEnabled)
	{
		Chat.showTimestamp = isEnabled;
		this.RefreshChat();
	}

	// Token: 0x060024F4 RID: 9460 RVA: 0x000D8CCC File Offset: 0x000D6ECC
	private void ChangeChatBGOpacity(float newValue)
	{
		this.chatBG.color = new Color(this.chatBG.color.r, this.chatBG.color.g, this.chatBG.color.b, newValue);
	}

	// Token: 0x060024F5 RID: 9461 RVA: 0x000D8D1C File Offset: 0x000D6F1C
	private void SetOpacityFromPrefs()
	{
		this.chatBG.color = new Color(this.chatBG.color.r, this.chatBG.color.g, this.chatBG.color.b, SettingsManager.ChatBackgroundOpacity);
	}

	// Token: 0x060024F6 RID: 9462 RVA: 0x000D8D73 File Offset: 0x000D6F73
	public void TurnOnGuild()
	{
		this.toggleGuild.gameObject.SetActive(Session.MyPlayerData.IsInGuild);
		if (!Session.MyPlayerData.IsInGuild)
		{
			this.SetChatFilter(Chat.FilterType.General);
		}
		this.tabs.Reposition();
	}

	// Token: 0x060024F7 RID: 9463 RVA: 0x000D8DB0 File Offset: 0x000D6FB0
	private void OnClick()
	{
		int characterIndexAtPosition = this.lblChatText.GetCharacterIndexAtPosition(UICamera.currentRay.origin, false);
		if (characterIndexAtPosition <= 0)
		{
			return;
		}
		string text = this.lblChatText.text;
		int num = text.LastIndexOf("[FFFFFF]", characterIndexAtPosition) + 8;
		int num2 = text.IndexOf(':', characterIndexAtPosition);
		if (num2 == -1)
		{
			num2 = text.Length;
		}
		if (num >= num2)
		{
			return;
		}
		string text2 = text.Substring(num, num2 - num);
		if (!text2.Contains(":") && !text2.Contains("["))
		{
			this.SetWhisper(text2);
			this.Focus();
		}
	}

	// Token: 0x040022E5 RID: 8933
	public UIToggle toggleGeneral;

	// Token: 0x040022E6 RID: 8934
	public UIToggle toggleParty;

	// Token: 0x040022E7 RID: 8935
	public UIToggle toggleGuild;

	// Token: 0x040022E8 RID: 8936
	public UILabel lblPrefix;

	// Token: 0x040022E9 RID: 8937
	public UILabel lblChatInput;

	// Token: 0x040022EA RID: 8938
	public UILabel lblChatText;

	// Token: 0x040022EB RID: 8939
	public UIGrid tabs;

	// Token: 0x040022EC RID: 8940
	public UIInputChat chatInput;

	// Token: 0x040022ED RID: 8941
	public UITextList chatText;

	// Token: 0x040022EE RID: 8942
	private ChatFilter chatFilter;

	// Token: 0x040022EF RID: 8943
	public UISprite inputBG;

	// Token: 0x040022F0 RID: 8944
	public UISprite chatBG;

	// Token: 0x040022F1 RID: 8945
	public UISprite chatOptionsBG;

	// Token: 0x040022F2 RID: 8946
	private int curChType;

	// Token: 0x040022F3 RID: 8947
	private Com.CmdChat currentChatMode;

	// Token: 0x040022F4 RID: 8948
	private string pmTo;

	// Token: 0x040022F5 RID: 8949
	private string pmFrom;

	// Token: 0x040022F6 RID: 8950
	private Chat.FilterType currentFilter;

	// Token: 0x040022F7 RID: 8951
	public static Chat Instance;

	// Token: 0x040022F8 RID: 8952
	private Dictionary<Chat.FilterType, List<Chat.ChatMessage>> ChatHistory = new Dictionary<Chat.FilterType, List<Chat.ChatMessage>>();

	// Token: 0x040022F9 RID: 8953
	private List<string> cmdHistory = new List<string>();

	// Token: 0x040022FA RID: 8954
	private int cmdIndex;

	// Token: 0x040022FB RID: 8955
	private static bool showTimestamp;

	// Token: 0x02000BBF RID: 3007
	public enum FilterType
	{
		// Token: 0x0400489D RID: 18589
		General,
		// Token: 0x0400489E RID: 18590
		Party,
		// Token: 0x0400489F RID: 18591
		Whisper,
		// Token: 0x040048A0 RID: 18592
		ServerMessage,
		// Token: 0x040048A1 RID: 18593
		Notification,
		// Token: 0x040048A2 RID: 18594
		Guild
	}

	// Token: 0x02000BC0 RID: 3008
	private class ChatMessage
	{
		// Token: 0x060046E7 RID: 18151 RVA: 0x001BD2ED File Offset: 0x001BB4ED
		public ChatMessage(Chat.FilterType filter, string message)
		{
			this.Filter = filter;
			this.Message = message;
			this.recievedTime = DateTime.Now;
		}

		// Token: 0x040048A3 RID: 18595
		public Chat.FilterType Filter;

		// Token: 0x040048A4 RID: 18596
		public string Message;

		// Token: 0x040048A5 RID: 18597
		public DateTime recievedTime;
	}
}
