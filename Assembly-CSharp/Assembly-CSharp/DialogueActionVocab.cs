using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;

// Token: 0x020002EC RID: 748
public static class DialogueActionVocab
{
	// Token: 0x06001699 RID: 5785 RVA: 0x0008C40E File Offset: 0x0008A60E
	private static DialogueActionVocab.Arg A(string name, DialogueActionVocab.ArgKind kind, string reference = null, bool optional = false, bool zeroOk = false, bool emptyOk = false, bool blankOk = false)
	{
		return new DialogueActionVocab.Arg
		{
			Name = name,
			Kind = kind,
			Ref = reference,
			Optional = optional,
			ZeroOk = zeroOk,
			EmptyOk = emptyOk,
			BlankOk = blankOk
		};
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x0008C449 File Offset: 0x0008A649
	private static DialogueActionVocab.Form F(string name, string does, string note, params DialogueActionVocab.Arg[] args)
	{
		return new DialogueActionVocab.Form
		{
			Name = name,
			Does = does,
			Note = note,
			Args = args
		};
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x0008C46C File Offset: 0x0008A66C
	public static DialogueActionVocab.Form Find(string name)
	{
		foreach (DialogueActionVocab.Form form in DialogueActionVocab.Forms)
		{
			if (form.Name == name)
			{
				return form;
			}
		}
		return null;
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x0008C4A4 File Offset: 0x0008A6A4
	public static string StripWhitespace(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		StringBuilder stringBuilder = null;
		for (int i = 0; i < s.Length; i++)
		{
			if (!char.IsWhiteSpace(s[i]))
			{
				if (stringBuilder != null)
				{
					stringBuilder.Append(s[i]);
				}
			}
			else if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder(s.Length);
				stringBuilder.Append(s, 0, i);
			}
		}
		if (stringBuilder != null)
		{
			return stringBuilder.ToString();
		}
		return s;
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x0008C518 File Offset: 0x0008A718
	private static List<string> Parts(string text, out string name)
	{
		string[] array = DialogueActionVocab.StripWhitespace(text).Split(new char[]
		{
			'/'
		});
		name = ((array.Length != 0) ? array[0] : "");
		List<string> list = new List<string>();
		for (int i = 1; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		return list;
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x0008C56A File Offset: 0x0008A76A
	private static bool TryInt(string s, out int value)
	{
		return int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x0008C57C File Offset: 0x0008A77C
	public static string Check(string text, List<ApopVocab.Named> named = null)
	{
		string name;
		List<string> list = DialogueActionVocab.Parts(text, out name);
		if (name.Length == 0)
		{
			if (list.All((string x) => x.Length == 0))
			{
				return null;
			}
		}
		DialogueActionVocab.Form form = DialogueActionVocab.Find(name);
		if (form != null)
		{
			for (int i = 0; i < form.Args.Length; i++)
			{
				DialogueActionVocab.Arg arg = form.Args[i];
				string text2 = form.Name + "." + arg.Name;
				bool flag = i < list.Count;
				if (!flag || list[i].Length == 0)
				{
					bool flag2 = false;
					for (int j = i + 1; j < list.Count; j++)
					{
						if (list[j].Length > 0)
						{
							flag2 = true;
							break;
						}
					}
					if ((!flag || !arg.BlankOk) && (!arg.EmptyOk || !flag2))
					{
						if (!arg.Optional || flag2)
						{
							return text2 + " is missing: " + DialogueActionVocab.Written(form);
						}
						break;
					}
				}
				else
				{
					string text3 = list[i];
					switch (arg.Kind)
					{
					case DialogueActionVocab.ArgKind.Id:
					{
						int num;
						if (!DialogueActionVocab.TryInt(text3, out num))
						{
							return string.Concat(new string[]
							{
								text2,
								" must be a whole number ('",
								text3,
								"' is not): ",
								DialogueActionVocab.Written(form)
							});
						}
						if (named != null)
						{
							named.Add(new ApopVocab.Named
							{
								Kind = arg.Ref,
								ID = num,
								Field = text2
							});
						}
						if (num == 0 && !arg.ZeroOk)
						{
							return text2 + " is 0, which names nothing";
						}
						break;
					}
					case DialogueActionVocab.ArgKind.IdList:
					{
						string[] array = text3.Split(new char[]
						{
							','
						});
						for (int k = 0; k < array.Length; k++)
						{
							int num;
							if (!DialogueActionVocab.TryInt(array[k], out num))
							{
								return string.Concat(new string[]
								{
									text2,
									" must be whole numbers separated by commas ('",
									text3,
									"' is not): ",
									DialogueActionVocab.Written(form)
								});
							}
							if (named != null)
							{
								named.Add(new ApopVocab.Named
								{
									Kind = arg.Ref,
									ID = num,
									Field = text2
								});
							}
							if (num == 0)
							{
								return text2 + " holds 0, which names nothing";
							}
						}
						break;
					}
					case DialogueActionVocab.ArgKind.Int:
					{
						int num;
						if (!DialogueActionVocab.TryInt(text3, out num))
						{
							return string.Concat(new string[]
							{
								text2,
								" must be a whole number ('",
								text3,
								"' is not): ",
								DialogueActionVocab.Written(form)
							});
						}
						if (form.Name == "CTASetBitFlag" && (num < 0 || num > 255))
						{
							return text2 + " must be 0 to 255";
						}
						break;
					}
					case DialogueActionVocab.ArgKind.Bool:
					{
						bool flag3;
						if (!bool.TryParse(text3, out flag3))
						{
							return text2 + " must be True or False ('" + text3 + "' is not)";
						}
						break;
					}
					}
				}
			}
			return null;
		}
		DialogueActionVocab.Form form2 = DialogueActionVocab.Forms.FirstOrDefault((DialogueActionVocab.Form f) => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));
		if (form2 != null)
		{
			return string.Concat(new string[]
			{
				"'",
				name,
				"' is spelled '",
				form2.Name,
				"' (the client's names are case sensitive)"
			});
		}
		string[] array2 = new string[5];
		array2[0] = "'";
		array2[1] = name;
		array2[2] = "' is not an action a dialogue runs. A dialogue's actions are read by their own short list, not the apop's: ";
		array2[3] = string.Join(", ", from f in DialogueActionVocab.Forms
		select f.Name);
		array2[4] = (name.StartsWith("CTA", StringComparison.Ordinal) ? ". An apop action that is not on it (CTAOpenApop, for one) does nothing here" : "");
		return string.Concat(array2);
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x0008C97C File Offset: 0x0008AB7C
	public static string Written(DialogueActionVocab.Form form)
	{
		return "it is written " + form.Name + string.Concat(from a in form.Args
		select "/" + (a.Optional ? ("[" + a.Name + "]") : a.Name));
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x0008C9C8 File Offset: 0x0008ABC8
	public static string Rename(string text, Func<string, int, int> replace)
	{
		if (replace == null || DialogueActionVocab.Check(text, null) != null)
		{
			return text;
		}
		string text2;
		List<string> list = DialogueActionVocab.Parts(text, out text2);
		DialogueActionVocab.Form form = DialogueActionVocab.Find(text2);
		if (form == null)
		{
			return text;
		}
		bool flag = false;
		int num = 0;
		while (num < form.Args.Length && num < list.Count)
		{
			DialogueActionVocab.Arg arg = form.Args[num];
			if (arg.Ref != null && (arg.Kind == DialogueActionVocab.ArgKind.Id || arg.Kind == DialogueActionVocab.ArgKind.IdList))
			{
				string[] array = list[num].Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					int num2;
					if (DialogueActionVocab.TryInt(array[i], out num2))
					{
						int num3 = replace(arg.Ref, num2);
						if (num3 != num2)
						{
							array[i] = num3.ToString(CultureInfo.InvariantCulture);
							flag = true;
						}
					}
				}
				list[num] = string.Join(",", array);
			}
			num++;
		}
		if (!flag)
		{
			return text;
		}
		return text2 + string.Concat(from p in list
		select "/" + p);
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x0008CAFC File Offset: 0x0008ACFC
	public static string Describe(string text, Func<string, int, string> nameOf = null)
	{
		string text2;
		List<string> list = DialogueActionVocab.Parts(text, out text2);
		if (text2.Length == 0)
		{
			return "";
		}
		string text3 = DialogueActionVocab.Check(text, null);
		DialogueActionVocab.Form form = DialogueActionVocab.Find(text2);
		if (text3 != null || form == null)
		{
			return "NOT RUN by the client: " + (text3 ?? "unknown action");
		}
		List<string> list2 = new List<string>();
		int num = 0;
		while (num < form.Args.Length && num < list.Count)
		{
			DialogueActionVocab.Arg arg = form.Args[num];
			string text4 = list[num];
			if (text4.Length != 0)
			{
				if (nameOf != null && arg.Ref != null && arg.Kind == DialogueActionVocab.ArgKind.Id)
				{
					int arg2;
					string text5 = DialogueActionVocab.TryInt(text4, out arg2) ? nameOf(arg.Ref, arg2) : null;
					if (!string.IsNullOrEmpty(text5))
					{
						text4 = text4 + " \"" + text5 + "\"";
					}
				}
				list2.Add(arg.Name + " " + text4);
			}
			num++;
		}
		return form.Does + ((list2.Count > 0) ? (" (" + string.Join(", ", list2) + ")") : "");
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x0008CC3C File Offset: 0x0008AE3C
	public static JArray TableJson()
	{
		JArray jarray = new JArray();
		foreach (DialogueActionVocab.Form form in DialogueActionVocab.Forms)
		{
			JObject jobject = new JObject();
			jobject.Add("written", form.Name + string.Concat(from a in form.Args
			select "/" + (a.Optional ? ("[" + a.Name + "]") : a.Name)));
			jobject.Add("does", form.Does);
			JObject jobject2 = jobject;
			JArray jarray2 = new JArray();
			foreach (DialogueActionVocab.Arg arg in form.Args)
			{
				string str = (arg.Kind == DialogueActionVocab.ArgKind.Id) ? ("the id of a " + (arg.Ref ?? "thing")) : ((arg.Kind == DialogueActionVocab.ArgKind.IdList) ? ("ids of " + ((arg.Ref != null) ? (arg.Ref + "s") : "things") + ", separated by commas") : ((arg.Kind == DialogueActionVocab.ArgKind.Int) ? "a whole number" : ((arg.Kind == DialogueActionVocab.ArgKind.Bool) ? "True or False" : "a word (no spaces, no slash)")));
				jarray2.Add(new JObject
				{
					{
						"name",
						arg.Name
					},
					{
						"type",
						str + (arg.Optional ? " (may be left out)" : (arg.EmptyOk ? " (may be empty when the next part is given)" : (arg.BlankOk ? " (its slash must be written; nothing after it reads as False)" : "")))
					}
				});
			}
			if (jarray2.Count > 0)
			{
				jobject2["args"] = jarray2;
			}
			if (form.Note != null)
			{
				jobject2["note"] = form.Note;
			}
			jarray.Add(jobject2);
		}
		return jarray;
	}

	// Token: 0x0400113A RID: 4410
	public const string Version = "2026-11-10b";

	// Token: 0x0400113B RID: 4411
	public static readonly DialogueActionVocab.Form[] Forms = new DialogueActionVocab.Form[]
	{
		DialogueActionVocab.F("CTATransferMap", "sends the player to a spawn point of a map", null, new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("MapID", DialogueActionVocab.ArgKind.Id, "map", false, false, false, false),
			DialogueActionVocab.A("CellID", DialogueActionVocab.ArgKind.Int, null, false, false, false, false),
			DialogueActionVocab.A("SpawnID", DialogueActionVocab.ArgKind.Int, null, false, false, false, false)
		}),
		DialogueActionVocab.F("CTATransfer", "sends the player to a map by its join command", null, new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("JoinCommand", DialogueActionVocab.ArgKind.Word, null, false, false, false, false)
		}),
		DialogueActionVocab.F("CTATransferRandom", "sends the player to one of these maps, picked at random", null, new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("MapIDs", DialogueActionVocab.ArgKind.IdList, "map", false, false, false, false)
		}),
		DialogueActionVocab.F("CTACompleteQuest", "turns a quest in", "The player must hold the quest with every objective done: otherwise the server refuses the turn-in, without a word. There is no reward window: a quest whose rewards are a choice gives none of them this way (open the quest window for it: CTAQuestLoad//QuestID).", new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("QuestID", DialogueActionVocab.ArgKind.Id, "quest", false, false, false, false)
		}),
		DialogueActionVocab.F("CTAQuestLoad", "opens the quest window with the quests to accept and, after them, the quests to turn in", "With nothing to accept the first part is left empty: CTAQuestLoad//12.", new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("AcceptQuestIDs", DialogueActionVocab.ArgKind.IdList, "quest", false, false, true, false),
			DialogueActionVocab.A("TurnInQuestIDs", DialogueActionVocab.ArgKind.IdList, "quest", true, false, false, false)
		}),
		DialogueActionVocab.F("CTADialogue", "plays another dialogue", "SkipCompleteAction True: that dialogue's own complete action does not run.", new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("ID", DialogueActionVocab.ArgKind.Id, "dialogue", false, false, false, false),
			DialogueActionVocab.A("SkipCompleteAction", DialogueActionVocab.ArgKind.Bool, null, true, false, false, false)
		}),
		DialogueActionVocab.F("CTARandomDialogue", "plays one of these dialogues, picked at random", "The slash after the ids must be written (CTARandomDialogue/12,13/False; nothing after it reads as False): without it the client fails and nothing plays.", new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("IDs", DialogueActionVocab.ArgKind.IdList, "dialogue", false, false, false, false),
			DialogueActionVocab.A("SkipCompleteAction", DialogueActionVocab.ArgKind.Bool, null, false, false, false, true)
		}),
		DialogueActionVocab.F("CTACinematic", "plays another dialogue", "Despite its name the number is a dialogue id; a cutscene is a frame of a dialogue (FrameType 1 or 2).", new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("ID", DialogueActionVocab.ArgKind.Id, "dialogue", false, false, false, false)
		}),
		DialogueActionVocab.F("CTAShop", "opens a shop", null, new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("ID", DialogueActionVocab.ArgKind.Id, "shop", false, false, false, false)
		}),
		DialogueActionVocab.F("CTACraftShop", "opens a merge shop", null, new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("ID", DialogueActionVocab.ArgKind.Id, "mergeShop", false, false, false, false)
		}),
		DialogueActionVocab.F("CTADungeonLoad", "opens the dungeon window with these dungeons", "A dungeon is named by its map's id.", new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("DungeonIDs", DialogueActionVocab.ArgKind.IdList, "map", false, false, false, false)
		}),
		DialogueActionVocab.F("CTALoadClassUI", "opens the class window", "0 opens it on no class.", new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("ClassID", DialogueActionVocab.ArgKind.Id, "class", false, true, false, false)
		}),
		DialogueActionVocab.F("CTASetBitFlag", "sets a bit flag of the player", "How a choice is remembered: a later choice or apop option asks for it with IABitFlagValueRequired. Index is 0 to 255.", new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("Name", DialogueActionVocab.ArgKind.Word, null, false, false, false, false),
			DialogueActionVocab.A("Index", DialogueActionVocab.ArgKind.Int, null, false, false, false, false)
		}),
		DialogueActionVocab.F("CTATutorial", "shows a tutorial popup or sequence by its number", null, new DialogueActionVocab.Arg[]
		{
			DialogueActionVocab.A("Tutorial", DialogueActionVocab.ArgKind.Int, null, false, false, false, false)
		}),
		DialogueActionVocab.F("CTAIAPStore", "opens the store", null, Array.Empty<DialogueActionVocab.Arg>()),
		DialogueActionVocab.F("CTAVideo", "does nothing in today's client", null, Array.Empty<DialogueActionVocab.Arg>())
	};

	// Token: 0x02000A98 RID: 2712
	public enum ArgKind
	{
		// Token: 0x0400429B RID: 17051
		Id,
		// Token: 0x0400429C RID: 17052
		IdList,
		// Token: 0x0400429D RID: 17053
		Int,
		// Token: 0x0400429E RID: 17054
		Bool,
		// Token: 0x0400429F RID: 17055
		Word
	}

	// Token: 0x02000A99 RID: 2713
	public sealed class Arg
	{
		// Token: 0x040042A0 RID: 17056
		public string Name;

		// Token: 0x040042A1 RID: 17057
		public DialogueActionVocab.ArgKind Kind;

		// Token: 0x040042A2 RID: 17058
		public string Ref;

		// Token: 0x040042A3 RID: 17059
		public bool Optional;

		// Token: 0x040042A4 RID: 17060
		public bool ZeroOk;

		// Token: 0x040042A5 RID: 17061
		public bool EmptyOk;

		// Token: 0x040042A6 RID: 17062
		public bool BlankOk;
	}

	// Token: 0x02000A9A RID: 2714
	public sealed class Form
	{
		// Token: 0x040042A7 RID: 17063
		public string Name;

		// Token: 0x040042A8 RID: 17064
		public string Does;

		// Token: 0x040042A9 RID: 17065
		public string Note;

		// Token: 0x040042AA RID: 17066
		public DialogueActionVocab.Arg[] Args;
	}
}
