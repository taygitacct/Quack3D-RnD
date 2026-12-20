using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020003D2 RID: 978
public class ChatCommand
{
	// Token: 0x06001FB0 RID: 8112 RVA: 0x000C42B4 File Offset: 0x000C24B4
	public ChatCommand(string command, string description, ChatCommands.Role permission, Action<ChatActionParams> method, List<string> aliases = null, List<ChatParam> args = null)
	{
		this.command = command.ToLower();
		this.description = description;
		this.permission = permission;
		this.method = method;
		this.aliases = (aliases ?? new List<string>());
		this.args = (args ?? new List<ChatParam>());
	}

	// Token: 0x1700040D RID: 1037
	// (get) Token: 0x06001FB1 RID: 8113 RVA: 0x000C430B File Offset: 0x000C250B
	public int ArgsRequired
	{
		get
		{
			return this.args.Count((ChatParam param) => !param.isOptional);
		}
	}

	// Token: 0x1700040E RID: 1038
	// (get) Token: 0x06001FB2 RID: 8114 RVA: 0x000C4338 File Offset: 0x000C2538
	public string HelpMessage
	{
		get
		{
			string text = "Command: /" + this.command;
			string text2 = "\nDescription: " + this.description;
			string text3 = "";
			string text4 = "";
			if (this.args.Count > 0)
			{
				text4 = "\nParams:";
				text3 = "\nExample: /" + this.command;
				foreach (ChatParam chatParam in this.args)
				{
					text3 = text3 + " " + chatParam.example;
					if (chatParam.isOptional)
					{
						text4 = string.Concat(new string[]
						{
							text4,
							"\n  ",
							chatParam.name,
							" (default=",
							chatParam.defaultValue,
							")"
						});
					}
					else
					{
						text4 = text4 + "\n  " + chatParam.name;
					}
				}
			}
			string text5 = "";
			if (this.aliases.Count > 0)
			{
				text5 = "\nAliases: ";
				foreach (string text6 in this.aliases)
				{
					text5 = text5 + "/" + text6;
					if (text6 != this.aliases.Last<string>())
					{
						text5 += ", ";
					}
				}
			}
			return string.Concat(new string[]
			{
				text,
				text2,
				text4,
				text3,
				text5
			});
		}
	}

	// Token: 0x040018ED RID: 6381
	public string command;

	// Token: 0x040018EE RID: 6382
	public string description;

	// Token: 0x040018EF RID: 6383
	public List<string> aliases;

	// Token: 0x040018F0 RID: 6384
	public ChatCommands.Role permission;

	// Token: 0x040018F1 RID: 6385
	public Action<ChatActionParams> method;

	// Token: 0x040018F2 RID: 6386
	public List<ChatParam> args;
}
