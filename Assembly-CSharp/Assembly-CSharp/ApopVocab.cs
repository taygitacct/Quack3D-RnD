using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x020002D5 RID: 725
public static class ApopVocab
{
	// Token: 0x060015C2 RID: 5570 RVA: 0x0008400B File Offset: 0x0008220B
	private static ApopVocab.Arg A(string name, ApopVocab.ArgType type, string tip, string refKind = null, bool optional = false, bool skipsBad = false)
	{
		return new ApopVocab.Arg
		{
			Name = name,
			Type = type,
			Tip = tip,
			Ref = refKind,
			Optional = optional,
			SkipsBad = skipsBad
		};
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x0008403E File Offset: 0x0008223E
	private static ApopVocab.Token Act(string name, string tip, params ApopVocab.Arg[] args)
	{
		return new ApopVocab.Token
		{
			Name = name,
			IsAction = true,
			Tip = tip,
			Args = args
		};
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x00084061 File Offset: 0x00082261
	private static ApopVocab.Token Req(string name, string tip, params ApopVocab.Arg[] args)
	{
		return new ApopVocab.Token
		{
			Name = name,
			IsAction = false,
			Tip = tip,
			Args = args
		};
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x00084084 File Offset: 0x00082284
	public static ApopVocab.Token Find(string name, bool action)
	{
		ApopVocab.Token[] array = action ? ApopVocab.Actions : ApopVocab.Requirements;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Name == name)
			{
				return array[i];
			}
		}
		return null;
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x000840C4 File Offset: 0x000822C4
	private static ApopVocab.Token Near(string name, bool action)
	{
		string b = (name ?? "").EndsWith("Core", StringComparison.OrdinalIgnoreCase) ? name.Substring(0, name.Length - 4) : (name ?? "");
		ApopVocab.Token[] array = action ? ApopVocab.Actions : ApopVocab.Requirements;
		for (int i = 0; i < array.Length; i++)
		{
			if (string.Equals(array[i].Name, b, StringComparison.OrdinalIgnoreCase))
			{
				return array[i];
			}
		}
		return null;
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x00084138 File Offset: 0x00082338
	private static string Unknown(string name, bool action)
	{
		ApopVocab.Token token = ApopVocab.Near(name, action);
		string text = action ? "an action" : "a requirement";
		if (token != null)
		{
			return string.Concat(new string[]
			{
				"'",
				name,
				"' is not ",
				text,
				" the client knows: it is spelled '",
				token.Name,
				"'"
			});
		}
		return string.Concat(new string[]
		{
			"'",
			ApopVocab.Clip(name, 40),
			"' is not ",
			text,
			" the client knows",
			action ? " (clicking the option would do nothing)" : " (the client ignores it, so the option is not gated by it)"
		});
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x000841E1 File Offset: 0x000823E1
	private static string Clip(string s, int max)
	{
		s = (s ?? "");
		if (s.Length > max)
		{
			return s.Substring(0, max) + "...";
		}
		return s;
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x0008420C File Offset: 0x0008240C
	public static string StripWhitespace(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		StringBuilder stringBuilder = null;
		for (int i = 0; i < s.Length; i++)
		{
			if (char.IsWhiteSpace(s[i]))
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(s, 0, i, s.Length);
				}
			}
			else if (stringBuilder != null)
			{
				stringBuilder.Append(s[i]);
			}
		}
		if (stringBuilder != null)
		{
			return stringBuilder.ToString();
		}
		return s;
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x00084278 File Offset: 0x00082478
	private static bool TryInt(string s, out int value)
	{
		return int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x00084288 File Offset: 0x00082488
	public static JObject DecodeAction(string text, out string problem)
	{
		problem = null;
		text = (text ?? "");
		string text2 = (text.Split(ApopVocab.Slash)[0] == "CTAChatCommand") ? text : ApopVocab.StripWhitespace(text);
		if (text2.Length == 0)
		{
			return null;
		}
		string[] array = text2.Split(ApopVocab.Slash);
		ApopVocab.Token token = ApopVocab.Find(array[0], true);
		if (token == null)
		{
			problem = ApopVocab.Unknown(array[0], true);
			return null;
		}
		return ApopVocab.DecodeParts(token, array, out problem);
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x00084300 File Offset: 0x00082500
	public static JArray DecodeRequirements(string text, out string problem)
	{
		problem = null;
		JArray jarray = new JArray();
		string text2 = ApopVocab.StripWhitespace(text ?? "");
		if (text2.Length == 0)
		{
			return jarray;
		}
		foreach (string text3 in text2.Split(ApopVocab.Bar))
		{
			if (text3.Length != 0)
			{
				string[] array2 = text3.Split(ApopVocab.Slash);
				ApopVocab.Token token = ApopVocab.Find(array2[0], false);
				if (token == null)
				{
					problem = ApopVocab.Unknown(array2[0], false);
					return null;
				}
				JObject jobject = ApopVocab.DecodeParts(token, array2, out problem);
				if (jobject == null)
				{
					return null;
				}
				jarray.Add(jobject);
			}
		}
		return jarray;
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x000843A0 File Offset: 0x000825A0
	private static JObject DecodeParts(ApopVocab.Token token, string[] parts, out string problem)
	{
		problem = null;
		JObject jobject = new JObject();
		jobject["type"] = token.Name;
		int i = 0;
		while (i < token.Args.Length)
		{
			ApopVocab.Arg arg = token.Args[i];
			if (arg.Type == ApopVocab.ArgType.Rest)
			{
				string text = (parts.Length > i + 1) ? string.Join("/", parts, i + 1, parts.Length - i - 1) : "";
				if (text.Length == 0)
				{
					problem = token.Name + " has no " + arg.Name;
					return null;
				}
				jobject[arg.Name] = text;
				break;
			}
			else
			{
				if (parts.Length <= i + 1)
				{
					if (!arg.Optional)
					{
						problem = token.Name + " has no " + arg.Name + (token.IsAction ? " (the client fails on it and the option then does nothing)" : " (the client fails on it and drops the requirement)");
						return null;
					}
					jobject[arg.Name] = ApopVocab.Default(arg);
				}
				else
				{
					string text2 = parts[i + 1];
					switch (arg.Type)
					{
					case ApopVocab.ArgType.Int:
						if (text2.Length == 0)
						{
							jobject[arg.Name] = 0;
						}
						else
						{
							int num;
							if (!ApopVocab.TryInt(text2, out num))
							{
								problem = string.Concat(new string[]
								{
									token.Name,
									".",
									arg.Name,
									" is '",
									ApopVocab.Clip(text2, 30),
									"', not a whole number (the client reads it as 0)"
								});
								return null;
							}
							jobject[arg.Name] = num;
						}
						break;
					case ApopVocab.ArgType.IntList:
					{
						JArray jarray = new JArray();
						foreach (string text3 in text2.Split(ApopVocab.Comma))
						{
							int num;
							if (ApopVocab.TryInt(text3, out num))
							{
								jarray.Add(num);
							}
							else if (!arg.SkipsBad || text3.Length != 0)
							{
								problem = string.Concat(new string[]
								{
									token.Name,
									".",
									arg.Name,
									" holds '",
									ApopVocab.Clip(text3, 30),
									"', not a whole number",
									arg.SkipsBad ? " (the client skips it)" : " (the client reads it as id 0)"
								});
								return null;
							}
						}
						jobject[arg.Name] = jarray;
						break;
					}
					case ApopVocab.ArgType.Bool:
						if (text2.Length == 0)
						{
							jobject[arg.Name] = false;
						}
						else
						{
							bool value;
							if (!bool.TryParse(text2, out value))
							{
								problem = string.Concat(new string[]
								{
									token.Name,
									".",
									arg.Name,
									" is '",
									ApopVocab.Clip(text2, 30),
									"', not True or False (the client reads it as False)"
								});
								return null;
							}
							jobject[arg.Name] = value;
						}
						break;
					case ApopVocab.ArgType.Flag01:
					{
						int num;
						if (!ApopVocab.TryInt(text2, out num))
						{
							problem = string.Concat(new string[]
							{
								token.Name,
								".",
								arg.Name,
								" is '",
								ApopVocab.Clip(text2, 30),
								"', not 1 or 0 (the client reads anything that is not a number as 0: false)"
							});
							return null;
						}
						jobject[arg.Name] = (num != 0);
						break;
					}
					case ApopVocab.ArgType.Byte:
						if (text2.Length == 0)
						{
							jobject[arg.Name] = 0;
						}
						else
						{
							int num;
							if (!ApopVocab.TryInt(text2, out num) || num < 0 || num > 255)
							{
								problem = string.Concat(new string[]
								{
									token.Name,
									".",
									arg.Name,
									" is '",
									ApopVocab.Clip(text2, 30),
									"', not a number from 0 to 255 (the client reads it as 0)"
								});
								return null;
							}
							jobject[arg.Name] = num;
						}
						break;
					case ApopVocab.ArgType.Number:
					{
						double num2;
						if (!double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out num2) || double.IsNaN(num2) || double.IsInfinity(num2))
						{
							problem = string.Concat(new string[]
							{
								token.Name,
								".",
								arg.Name,
								" is '",
								ApopVocab.Clip(text2, 30),
								"', not a number"
							});
							return null;
						}
						if (num2 == Math.Floor(num2) && Math.Abs(num2) < 1000000000.0)
						{
							jobject[arg.Name] = (int)num2;
						}
						else
						{
							jobject[arg.Name] = num2;
						}
						break;
					}
					case ApopVocab.ArgType.Comparison:
						if (Array.IndexOf<string>(ApopVocab.Comparisons, text2) < 0)
						{
							problem = string.Concat(new string[]
							{
								token.Name,
								".",
								arg.Name,
								" is '",
								ApopVocab.Clip(text2, 30),
								"', not one of = >= <= > < (the client reads it as =)"
							});
							return null;
						}
						jobject[arg.Name] = text2;
						break;
					default:
						if (text2.Length == 0)
						{
							problem = token.Name + "." + arg.Name + " is empty";
							return null;
						}
						jobject[arg.Name] = text2;
						break;
					}
				}
				i++;
			}
		}
		return jobject;
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x00084914 File Offset: 0x00082B14
	private static JToken Default(ApopVocab.Arg a)
	{
		switch (a.Type)
		{
		case ApopVocab.ArgType.Int:
		case ApopVocab.ArgType.Byte:
		case ApopVocab.ArgType.Number:
			return 0;
		case ApopVocab.ArgType.IntList:
			return new JArray();
		case ApopVocab.ArgType.Bool:
		case ApopVocab.ArgType.Flag01:
			return false;
		case ApopVocab.ArgType.Comparison:
			return "=";
		default:
			return "";
		}
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x00084975 File Offset: 0x00082B75
	public static string EncodeAction(JObject action, out string problem)
	{
		problem = null;
		if (action == null)
		{
			return "";
		}
		return ApopVocab.EncodeOne(action, true, out problem);
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x0008498C File Offset: 0x00082B8C
	public static string EncodeRequirements(JArray requirements, out string problem)
	{
		problem = null;
		if (requirements == null || requirements.Count == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < requirements.Count; i++)
		{
			JObject jobject = requirements[i] as JObject;
			if (jobject == null)
			{
				problem = "requirements[" + i.ToString() + "] must be an object like { \"type\": \"IAQuestCompleted\", \"QuestID\": 616, \"Not\": false }";
				return null;
			}
			string text = ApopVocab.EncodeOne(jobject, false, out problem);
			if (text == null)
			{
				problem = "requirements[" + i.ToString() + "]: " + problem;
				return null;
			}
			if (i > 0)
			{
				stringBuilder.Append('|');
			}
			stringBuilder.Append(text);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x00084A34 File Offset: 0x00082C34
	private static string EncodeOne(JObject o, bool action, out string problem)
	{
		problem = null;
		JToken jtoken = o["type"];
		if (jtoken == null || jtoken.Type != JTokenType.String)
		{
			problem = "it needs \"type\": the name of " + (action ? "an action (CTAQuestLoad, CTAShop, CTADialogue, ...)" : "a requirement (IAQuestCompleted, IAQuestStringRequired, ...)");
			return null;
		}
		string name = (string)jtoken;
		ApopVocab.Token token = ApopVocab.Find(name, action);
		if (token == null)
		{
			problem = ApopVocab.Unknown(name, action);
			return null;
		}
		foreach (JProperty jproperty in o.Properties())
		{
			if (!(jproperty.Name == "type"))
			{
				bool flag = false;
				bool flag2 = false;
				string str = null;
				foreach (ApopVocab.Arg arg in token.Args)
				{
					if (arg.Name == jproperty.Name)
					{
						flag = true;
						break;
					}
					if (string.Equals(arg.Name, jproperty.Name, StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
						str = arg.Name;
					}
				}
				if (!flag)
				{
					problem = string.Concat(new string[]
					{
						"'",
						jproperty.Name,
						"' is not a field of ",
						token.Name,
						flag2 ? (": it is spelled '" + str + "'") : ((token.Args.Length == 0) ? ", which takes none" : (". Its fields: " + ApopVocab.ArgNames(token)))
					});
					return null;
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder(token.Name);
		if (token.Args.Length == 0)
		{
			return stringBuilder.Append('/').ToString();
		}
		foreach (ApopVocab.Arg arg2 in token.Args)
		{
			JToken jtoken2 = o[arg2.Name];
			if (jtoken2 == null || jtoken2.Type == JTokenType.Null)
			{
				if (!arg2.Optional)
				{
					problem = string.Concat(new string[]
					{
						token.Name,
						" needs ",
						arg2.Name,
						". ",
						arg2.Tip
					});
					return null;
				}
				jtoken2 = ApopVocab.Default(arg2);
			}
			string str2 = token.Name + "." + arg2.Name;
			stringBuilder.Append('/');
			switch (arg2.Type)
			{
			case ApopVocab.ArgType.Int:
				if (jtoken2.Type != JTokenType.Integer || !ApopVocab.FitsInt(jtoken2))
				{
					problem = str2 + " must be a whole number (no quotes, no decimal point)";
					return null;
				}
				stringBuilder.Append(((int)jtoken2).ToString(CultureInfo.InvariantCulture));
				break;
			case ApopVocab.ArgType.IntList:
			{
				JArray jarray = jtoken2 as JArray;
				if (jarray == null)
				{
					problem = str2 + " must be a list of whole numbers ([12, 15])";
					return null;
				}
				if (jarray.Count == 0 && !arg2.SkipsBad)
				{
					problem = str2 + " must hold at least one id (the client reads an empty list as id 0)";
					return null;
				}
				for (int j = 0; j < jarray.Count; j++)
				{
					if (jarray[j].Type != JTokenType.Integer || !ApopVocab.FitsInt(jarray[j]))
					{
						problem = str2 + "[" + j.ToString() + "] must be a whole number";
						return null;
					}
					if (j > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(((int)jarray[j]).ToString(CultureInfo.InvariantCulture));
				}
				break;
			}
			case ApopVocab.ArgType.Bool:
				if (jtoken2.Type != JTokenType.Boolean)
				{
					problem = str2 + " must be true or false";
					return null;
				}
				stringBuilder.Append(((bool)jtoken2) ? "True" : "False");
				break;
			case ApopVocab.ArgType.Flag01:
				if (jtoken2.Type != JTokenType.Boolean)
				{
					problem = str2 + " must be true or false";
					return null;
				}
				stringBuilder.Append(((bool)jtoken2) ? "1" : "0");
				break;
			case ApopVocab.ArgType.Byte:
				if (jtoken2.Type != JTokenType.Integer || !ApopVocab.FitsInt(jtoken2) || (int)jtoken2 < 0 || (int)jtoken2 > 255)
				{
					problem = str2 + " must be a whole number from 0 to 255";
					return null;
				}
				stringBuilder.Append(((int)jtoken2).ToString(CultureInfo.InvariantCulture));
				break;
			case ApopVocab.ArgType.Number:
			{
				if (jtoken2.Type != JTokenType.Integer && jtoken2.Type != JTokenType.Float)
				{
					problem = str2 + " must be a number";
					return null;
				}
				double d = (double)jtoken2;
				if (double.IsNaN(d) || double.IsInfinity(d))
				{
					problem = str2 + " must be a finite number";
					return null;
				}
				stringBuilder.Append(d.ToString("R", CultureInfo.InvariantCulture));
				break;
			}
			case ApopVocab.ArgType.Comparison:
				if (jtoken2.Type != JTokenType.String || Array.IndexOf<string>(ApopVocab.Comparisons, (string)jtoken2) < 0)
				{
					problem = str2 + " must be one of \"=\", \">=\", \"<=\", \">\", \"<\"";
					return null;
				}
				stringBuilder.Append((string)jtoken2);
				break;
			default:
			{
				if (jtoken2.Type != JTokenType.String)
				{
					problem = str2 + " must be text";
					return null;
				}
				string text = (string)jtoken2;
				string text2 = ApopVocab.TextProblem(text, arg2.Type, action);
				if (text2 != null)
				{
					problem = str2 + " " + text2;
					return null;
				}
				stringBuilder.Append(text);
				break;
			}
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x00084FCC File Offset: 0x000831CC
	private static bool FitsInt(JToken v)
	{
		long num = (long)v;
		return num >= -2147483648L && num <= 2147483647L;
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x00084FF8 File Offset: 0x000831F8
	private static string ArgNames(ApopVocab.Token token)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ApopVocab.Arg arg in token.Args)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(arg.Name);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x0008504C File Offset: 0x0008324C
	private static string TextProblem(string s, ApopVocab.ArgType type, bool action)
	{
		if (s.Length == 0)
		{
			return "must not be empty";
		}
		if (!action && s.IndexOf('|') >= 0)
		{
			return "must not hold a bar (|): it separates requirements";
		}
		if (type != ApopVocab.ArgType.Rest && s.IndexOf('/') >= 0)
		{
			return "must not hold a slash (/): it separates the arguments, so the client would cut the text there";
		}
		if (type != ApopVocab.ArgType.Text)
		{
			for (int i = 0; i < s.Length; i++)
			{
				if (char.IsWhiteSpace(s[i]))
				{
					return "must not hold a space: the client removes all whitespace from this text";
				}
			}
			return null;
		}
		if (s != s.Trim())
		{
			return "must not start or end with a space";
		}
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] < ' ')
			{
				return "must not hold a line break or tab";
			}
		}
		return null;
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x000850F8 File Offset: 0x000832F8
	public static void CollectNamed(JObject decoded, bool action, List<ApopVocab.Named> into)
	{
		if (decoded == null || into == null)
		{
			return;
		}
		ApopVocab.Token token = ApopVocab.Find((string)decoded["type"], action);
		if (token == null)
		{
			return;
		}
		int num = 0;
		JToken jtoken = decoded["QuestID"];
		if (jtoken != null && jtoken.Type == JTokenType.Integer)
		{
			num = (int)jtoken;
		}
		foreach (ApopVocab.Arg arg in token.Args)
		{
			if (arg.Ref != null)
			{
				JToken jtoken2 = decoded[arg.Name];
				if (jtoken2 != null)
				{
					string field = token.Name + "." + arg.Name;
					if (jtoken2.Type == JTokenType.Integer)
					{
						ApopVocab.Named item = new ApopVocab.Named
						{
							Kind = arg.Ref,
							ID = (int)jtoken2,
							QuestID = ((arg.Ref == "questObjective") ? num : 0),
							Field = field
						};
						into.Add(item);
					}
					else if (jtoken2 is JArray)
					{
						foreach (JToken jtoken3 in ((JArray)jtoken2))
						{
							if (jtoken3.Type == JTokenType.Integer)
							{
								ApopVocab.Named item = new ApopVocab.Named
								{
									Kind = arg.Ref,
									ID = (int)jtoken3,
									Field = field
								};
								into.Add(item);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x00085290 File Offset: 0x00083490
	public static int Rename(JObject decoded, bool action, Func<string, int, int> replace)
	{
		if (decoded == null || replace == null)
		{
			return 0;
		}
		ApopVocab.Token token = ApopVocab.Find((string)decoded["type"], action);
		if (token == null)
		{
			return 0;
		}
		int num = 0;
		foreach (ApopVocab.Arg arg in token.Args)
		{
			if (arg.Ref != null)
			{
				JToken jtoken = decoded[arg.Name];
				if (jtoken != null)
				{
					if (jtoken.Type == JTokenType.Integer)
					{
						int num2 = replace(arg.Ref, (int)jtoken);
						if (num2 != (int)jtoken)
						{
							decoded[arg.Name] = num2;
							num++;
						}
					}
					else if (jtoken is JArray)
					{
						JArray jarray = (JArray)jtoken;
						for (int j = 0; j < jarray.Count; j++)
						{
							if (jarray[j].Type == JTokenType.Integer)
							{
								int num3 = replace(arg.Ref, (int)jarray[j]);
								if (num3 != (int)jarray[j])
								{
									jarray[j] = num3;
									num++;
								}
							}
						}
					}
				}
			}
		}
		return num;
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x000853CC File Offset: 0x000835CC
	public static string Describe(JObject decoded, bool action, Func<string, int, string> nameOf = null)
	{
		if (decoded == null)
		{
			if (!action)
			{
				return "";
			}
			return "no action";
		}
		else
		{
			string text = ((string)decoded["type"]) ?? "";
			ApopVocab.Token token = ApopVocab.Find(text, action);
			if (token == null)
			{
				return text;
			}
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2099546229U)
			{
				if (num <= 1132177544U)
				{
					if (num <= 232590528U)
					{
						if (num != 85639793U)
						{
							if (num != 117362506U)
							{
								if (num == 232590528U)
								{
									if (text == "IAItemEquippedRequired")
									{
										return "item " + ApopVocab.Ids(decoded["ItemID"], "item", nameOf) + (ApopVocab.IsTrue(decoded["Not"]) ? " not equipped" : " equipped");
									}
								}
							}
							else if (text == "IAMapRequired")
							{
								return "in map " + ApopVocab.Ids(decoded["MapID"], "map", nameOf);
							}
						}
						else if (text == "IAItemRequired")
						{
							return string.Concat(new string[]
							{
								"item ",
								ApopVocab.Ids(decoded["ItemID"], "item", nameOf),
								": holds ",
								ApopVocab.Plain(decoded["Comparison"]),
								" ",
								ApopVocab.Plain(decoded["Quantity"])
							});
						}
					}
					else if (num <= 831154355U)
					{
						if (num != 436458101U)
						{
							if (num == 831154355U)
							{
								if (text == "CTAOpenApop")
								{
									return "opens apop " + ApopVocab.Ids(decoded["ApopID"], "apop", nameOf);
								}
							}
						}
						else if (text == "CTALoadClassUI")
						{
							return "class window" + ((decoded["ClassID"] != null && decoded["ClassID"].Type == JTokenType.Integer && (int)decoded["ClassID"] != 0) ? (" on class " + ApopVocab.Ids(decoded["ClassID"], "class", nameOf)) : "");
						}
					}
					else if (num != 1048016269U)
					{
						if (num == 1132177544U)
						{
							if (text == "IABitFlagValueRequired")
							{
								return string.Concat(new string[]
								{
									"bit ",
									ApopVocab.Plain(decoded["BitFlagIndex"]),
									" of ",
									ApopVocab.Plain(decoded["BitFlagName"]),
									ApopVocab.IsTrue(decoded["Value"]) ? " is set" : " is clear"
								});
							}
						}
					}
					else if (text == "IABitFlagRequired")
					{
						return string.Concat(new string[]
						{
							"bit ",
							ApopVocab.Plain(decoded["BitFlagIndex"]),
							" of ",
							ApopVocab.Plain(decoded["BitFlagName"]),
							" is set"
						});
					}
				}
				else if (num <= 1422145684U)
				{
					if (num <= 1394645255U)
					{
						if (num != 1332139293U)
						{
							if (num == 1394645255U)
							{
								if (text == "CTADialogue")
								{
									return "dialogue " + ApopVocab.Ids(decoded["ID"], "dialogue", nameOf) + (ApopVocab.IsTrue(decoded["SkipCompleteAction"]) ? " (its complete action is skipped)" : "");
								}
							}
						}
						else if (text == "CTAQuestLoad")
						{
							string text2 = ApopVocab.Ids(decoded["AcceptQuestIDs"], "quest", nameOf);
							string text3 = ApopVocab.Ids(decoded["TurnInQuestIDs"], "quest", nameOf);
							if (text2.Length > 0 && text2 == text3)
							{
								return "quest window: gives and takes " + text2;
							}
							if (text2.Length == 0 && text3.Length == 0)
							{
								return "quest window with no quest";
							}
							return "quest window: " + ((text2.Length > 0) ? ("gives " + text2) : "") + ((text2.Length > 0 && text3.Length > 0) ? "; " : "") + ((text3.Length > 0) ? ("takes " + text3) : "");
						}
					}
					else if (num != 1407028436U)
					{
						if (num == 1422145684U)
						{
							if (text == "CTARandomDialogue")
							{
								return "one of the dialogues " + ApopVocab.Ids(decoded["IDs"], "dialogue", nameOf) + (ApopVocab.IsTrue(decoded["SkipCompleteAction"]) ? " (the complete action is skipped)" : "");
							}
						}
					}
					else if (text == "CTATransferMap")
					{
						return string.Concat(new string[]
						{
							"travel to map ",
							ApopVocab.Ids(decoded["MapID"], "map", nameOf),
							", cell ",
							ApopVocab.Plain(decoded["CellID"]),
							", spawn point ",
							ApopVocab.Plain(decoded["SpawnID"])
						});
					}
				}
				else if (num <= 1519280036U)
				{
					if (num != 1429657240U)
					{
						if (num == 1519280036U)
						{
							if (text == "CTASetBitFlag")
							{
								return string.Concat(new string[]
								{
									"sets bit ",
									ApopVocab.Plain(decoded["BitFlagIndex"]),
									" of ",
									ApopVocab.Plain(decoded["BitFlagName"]),
									" on the character"
								});
							}
						}
					}
					else if (text == "CTAVideo")
					{
						return "video (does nothing today)";
					}
				}
				else if (num != 1910570213U)
				{
					if (num == 2099546229U)
					{
						if (text == "IAClassEquippedRequired")
						{
							return "class " + ApopVocab.Ids(decoded["ClassID"], "class", nameOf) + (ApopVocab.IsTrue(decoded["Not"]) ? " not equipped" : " equipped");
						}
					}
				}
				else if (text == "IASpawnInteractRequired")
				{
					return (ApopVocab.IsTrue(decoded["Not"]) ? "not talking to" : "talking to") + " the NPC of spawn pad " + ApopVocab.Plain(decoded["SpawnID"]);
				}
			}
			else if (num <= 3110607759U)
			{
				if (num <= 2639157379U)
				{
					if (num != 2299805306U)
					{
						if (num != 2345512577U)
						{
							if (num == 2639157379U)
							{
								if (text == "IAQuestObjectiveRequired")
								{
									return string.Concat(new string[]
									{
										"objective ",
										ApopVocab.Plain(decoded["QOID"]),
										" of quest ",
										ApopVocab.Ids(decoded["QuestID"], "quest", nameOf),
										ApopVocab.IsTrue(decoded["Not"]) ? " not open (or the quest is not in the log)" : " open, quest in the log"
									});
								}
							}
						}
						else if (text == "CTACraftShop")
						{
							return "merge shop " + ApopVocab.Ids(decoded["ID"], "mergeShop", nameOf);
						}
					}
					else if (text == "CTACinematic")
					{
						return "cutscene " + ApopVocab.Plain(decoded["Name"]);
					}
				}
				else if (num <= 2814334373U)
				{
					if (num != 2667871613U)
					{
						if (num == 2814334373U)
						{
							if (text == "IAUserRequired")
							{
								return "user account " + ApopVocab.Plain(decoded["UserID"]);
							}
						}
					}
					else if (text == "CTADungeonLoad")
					{
						return "dungeon window: " + ApopVocab.Ids(decoded["DungeonIDs"], "map", nameOf);
					}
				}
				else if (num != 2953798835U)
				{
					if (num == 3110607759U)
					{
						if (text == "IAQuestObjectiveCompleted")
						{
							return string.Concat(new string[]
							{
								"objective ",
								ApopVocab.Plain(decoded["QOID"]),
								" of quest ",
								ApopVocab.Ids(decoded["QuestID"], "quest", nameOf),
								ApopVocab.IsTrue(decoded["Not"]) ? " not done (or the quest is not in the log)" : " done, quest in the log"
							});
						}
					}
				}
				else if (text == "IAQuestStringRequired")
				{
					return string.Concat(new string[]
					{
						"quest string ",
						ApopVocab.Ids(decoded["QSIndex"], "questString", nameOf),
						" ",
						ApopVocab.Plain(decoded["Comparison"]),
						" ",
						ApopVocab.Plain(decoded["QSValue"])
					});
				}
			}
			else if (num <= 3520960106U)
			{
				if (num <= 3226850505U)
				{
					if (num != 3115262341U)
					{
						if (num == 3226850505U)
						{
							if (text == "IANPCInteractRequired")
							{
								return (ApopVocab.IsTrue(decoded["Not"]) ? "not talking to" : "talking to") + " NPC " + ApopVocab.Ids(decoded["NPCID"], "npc", nameOf);
							}
						}
					}
					else if (text == "CTATransferRandom")
					{
						return "travel to one of the maps " + ApopVocab.Ids(decoded["MapIDs"], "map", nameOf);
					}
				}
				else if (num != 3517982180U)
				{
					if (num == 3520960106U)
					{
						if (text == "IAQuestRequired")
						{
							return "quest " + ApopVocab.Ids(decoded["QuestID"], "quest", nameOf) + (ApopVocab.IsTrue(decoded["Not"]) ? " not under way (not in the log, or every objective done)" : " under way (in the log, objectives open)");
						}
					}
				}
				else if (text == "CTAChatCommand")
				{
					return "chat command /" + ApopVocab.Plain(decoded["CommandText"]);
				}
			}
			else if (num <= 3695968670U)
			{
				if (num != 3648439818U)
				{
					if (num == 3695968670U)
					{
						if (text == "CTAExternalLink")
						{
							return "web page " + ApopVocab.Plain(decoded["Url"]);
						}
					}
				}
				else if (text == "IALevelRequired")
				{
					return "level " + ApopVocab.Plain(decoded["Comparison"]) + " " + ApopVocab.Plain(decoded["Level"]);
				}
			}
			else if (num != 3726205269U)
			{
				if (num == 4048132504U)
				{
					if (text == "IAQuestCompleted")
					{
						return "quest " + ApopVocab.Ids(decoded["QuestID"], "quest", nameOf) + (ApopVocab.IsTrue(decoded["Not"]) ? " not ready to turn in (not in the log, or objectives open)" : " ready to turn in (in the log, every objective done)");
					}
				}
			}
			else if (text == "CTAShop")
			{
				return "shop " + ApopVocab.Ids(decoded["ID"], "shop", nameOf);
			}
			StringBuilder stringBuilder = new StringBuilder(text);
			foreach (ApopVocab.Arg arg in token.Args)
			{
				JToken jtoken = decoded[arg.Name];
				if (jtoken != null)
				{
					stringBuilder.Append(' ').Append(arg.Name).Append(' ').Append((arg.Ref != null) ? ApopVocab.Ids(jtoken, arg.Ref, nameOf) : ApopVocab.Plain(jtoken));
				}
			}
			return stringBuilder.ToString();
		}
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x0008608C File Offset: 0x0008428C
	public static string DescribeAll(JArray requirements, Func<string, int, string> nameOf = null)
	{
		if (requirements == null || requirements.Count == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (JToken jtoken in requirements)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" and ");
			}
			stringBuilder.Append(ApopVocab.Describe(jtoken as JObject, false, nameOf));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x00086114 File Offset: 0x00084314
	private static bool IsTrue(JToken t)
	{
		return t != null && t.Type == JTokenType.Boolean && (bool)t;
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x0008612C File Offset: 0x0008432C
	private static string Plain(JToken t)
	{
		if (t == null || t.Type == JTokenType.Null)
		{
			return "?";
		}
		if (t.Type == JTokenType.String)
		{
			return (string)t;
		}
		if (t.Type != JTokenType.Boolean)
		{
			return t.ToString(Formatting.None, Array.Empty<JsonConverter>());
		}
		if (!(bool)t)
		{
			return "false";
		}
		return "true";
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x00086188 File Offset: 0x00084388
	private static string Ids(JToken t, string kind, Func<string, int, string> nameOf)
	{
		if (t == null)
		{
			return "";
		}
		if (t.Type == JTokenType.Integer)
		{
			return ApopVocab.One((int)t, kind, nameOf);
		}
		JArray jarray = t as JArray;
		if (jarray == null)
		{
			return ApopVocab.Plain(t);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (JToken jtoken in jarray)
		{
			if (jtoken.Type == JTokenType.Integer)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(ApopVocab.One((int)jtoken, kind, nameOf));
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x00086238 File Offset: 0x00084438
	private static string One(int id, string kind, Func<string, int, string> nameOf)
	{
		string text = (nameOf != null) ? nameOf(kind, id) : null;
		if (!string.IsNullOrEmpty(text))
		{
			return id.ToString(CultureInfo.InvariantCulture) + " \"" + text + "\"";
		}
		return id.ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x00086288 File Offset: 0x00084488
	public static JArray TableJson(bool actions)
	{
		JArray jarray = new JArray();
		foreach (ApopVocab.Token token in actions ? ApopVocab.Actions : ApopVocab.Requirements)
		{
			JObject jobject = new JObject();
			jobject["type"] = token.Name;
			jobject["what"] = token.Tip;
			JArray jarray2 = new JArray();
			foreach (ApopVocab.Arg arg in token.Args)
			{
				JObject jobject2 = new JObject();
				jobject2["name"] = arg.Name;
				jobject2["is"] = ApopVocab.TypeWords(arg);
				if (arg.Ref != null)
				{
					jobject2["names"] = arg.Ref;
				}
				if (arg.Optional)
				{
					jobject2["optional"] = true;
				}
				if (!string.IsNullOrEmpty(arg.Tip))
				{
					jobject2["tip"] = arg.Tip;
				}
				jarray2.Add(jobject2);
			}
			jobject["fields"] = jarray2;
			jarray.Add(jobject);
		}
		return jarray;
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x000863E0 File Offset: 0x000845E0
	private static string TypeWords(ApopVocab.Arg a)
	{
		switch (a.Type)
		{
		case ApopVocab.ArgType.Int:
			return "whole number";
		case ApopVocab.ArgType.IntList:
			if (!a.SkipsBad)
			{
				return "list of whole numbers (at least one)";
			}
			return "list of whole numbers ([] allowed)";
		case ApopVocab.ArgType.Bool:
		case ApopVocab.ArgType.Flag01:
			return "true or false";
		case ApopVocab.ArgType.Byte:
			return "whole number, 0 to 255";
		case ApopVocab.ArgType.Number:
			return "number";
		case ApopVocab.ArgType.Comparison:
			return "one of = >= <= > <";
		case ApopVocab.ArgType.Word:
			return "text with no space, slash or bar";
		case ApopVocab.ArgType.Text:
			return "text with no slash";
		default:
			return "text (slashes allowed, no spaces)";
		}
	}

	// Token: 0x04001066 RID: 4198
	public const string Version = "2026-11-10c";

	// Token: 0x04001067 RID: 4199
	public const int TypeAction = 1;

	// Token: 0x04001068 RID: 4200
	public const int TypeTalk = 2;

	// Token: 0x04001069 RID: 4201
	public static readonly ApopVocab.Token[] Actions = new ApopVocab.Token[]
	{
		ApopVocab.Act("CTAOpenApop", "Opens another apop. The server follows this link when it lists the quests and shops of a map, so a link that leads back into a tree that leads here again would never end: it is refused.", new ApopVocab.Arg[]
		{
			ApopVocab.A("ApopID", ApopVocab.ArgType.Int, "Any node of an apop tree.", "apop", false, false)
		}),
		ApopVocab.Act("CTAChatCommand", "Runs a chat command as if the player typed it.", new ApopVocab.Arg[]
		{
			ApopVocab.A("CommandText", ApopVocab.ArgType.Text, "The command without its leading slash: \"join myhouse\". A slash inside it cuts it off.", null, false, false)
		}),
		ApopVocab.Act("CTACinematic", "Plays a cutscene that is built into the map.", new ApopVocab.Arg[]
		{
			ApopVocab.A("Name", ApopVocab.ArgType.Word, "The cutscene's name in the map.", null, false, false)
		}),
		ApopVocab.Act("CTACraftShop", "Opens a merge shop (crafting).", new ApopVocab.Arg[]
		{
			ApopVocab.A("ID", ApopVocab.ArgType.Int, "The merge shop (me2_search_content kind mergeShop).", "mergeShop", false, false)
		}),
		ApopVocab.Act("CTADialogue", "Plays a dialogue.", new ApopVocab.Arg[]
		{
			ApopVocab.A("ID", ApopVocab.ArgType.Int, "The dialogue (me2_search_content kind dialogue).", "dialogue", false, false),
			ApopVocab.A("SkipCompleteAction", ApopVocab.ArgType.Bool, "true: the dialogue's own complete action is not run when it ends. Left out: false.", null, true, false)
		}),
		ApopVocab.Act("CTADungeonLoad", "Opens the dungeon window for these maps.", new ApopVocab.Arg[]
		{
			ApopVocab.A("DungeonIDs", ApopVocab.ArgType.IntList, "Map ids (me2_search_content kind map).", "map", false, false)
		}),
		ApopVocab.Act("CTAGender", "Opens the gender change window.", Array.Empty<ApopVocab.Arg>()),
		ApopVocab.Act("CTAIAPStore", "Opens the premium store.", Array.Empty<ApopVocab.Arg>()),
		ApopVocab.Act("CTALoadClassUI", "Opens the class window.", new ApopVocab.Arg[]
		{
			ApopVocab.A("ClassID", ApopVocab.ArgType.Int, "The class it opens on; 0 opens it on no class.", "class", false, false)
		}),
		ApopVocab.Act("CTAPlayTutorial", "Does nothing in the client today: the action's code is empty.", new ApopVocab.Arg[]
		{
			ApopVocab.A("TutorialID", ApopVocab.ArgType.Int, "A tutorial number.", null, false, false)
		}),
		ApopVocab.Act("CTAQuestLoad", "Opens the quest window with the quests the player can accept here and the ones they can turn in here. The same NPC usually gives and takes a quest, so the quest is in both lists. This is also how the server knows which quests a map offers.", new ApopVocab.Arg[]
		{
			ApopVocab.A("AcceptQuestIDs", ApopVocab.ArgType.IntList, "Quests offered here ([] for none).", "quest", false, true),
			ApopVocab.A("TurnInQuestIDs", ApopVocab.ArgType.IntList, "Quests turned in here ([] for none).", "quest", true, true)
		}),
		ApopVocab.Act("CTARandomDialogue", "Plays one of these dialogues, picked at random.", new ApopVocab.Arg[]
		{
			ApopVocab.A("IDs", ApopVocab.ArgType.IntList, "The dialogues.", "dialogue", false, false),
			ApopVocab.A("SkipCompleteAction", ApopVocab.ArgType.Bool, "true: the dialogue's own complete action is not run when it ends.", null, false, false)
		}),
		ApopVocab.Act("CTAShop", "Opens a shop.", new ApopVocab.Arg[]
		{
			ApopVocab.A("ID", ApopVocab.ArgType.Int, "The shop (me2_search_content kind shop).", "shop", false, false)
		}),
		ApopVocab.Act("CTADailyChest", "Opens the daily chest.", Array.Empty<ApopVocab.Arg>()),
		ApopVocab.Act("CTASetBitFlag", "Sets one bit of a bit flag on the character when the option is clicked. It changes the player, so think twice.", new ApopVocab.Arg[]
		{
			ApopVocab.A("BitFlagName", ApopVocab.ArgType.Word, "The bit flag's name (ic6).", null, false, false),
			ApopVocab.A("BitFlagIndex", ApopVocab.ArgType.Byte, "Which bit, 0 to 255.", null, false, false)
		}),
		ApopVocab.Act("CTAInfusion", "Opens the infusion window.", Array.Empty<ApopVocab.Arg>()),
		ApopVocab.Act("CTAAugmentReroll", "Opens the augment reroll window.", Array.Empty<ApopVocab.Arg>()),
		ApopVocab.Act("CTALeaderboard", "Opens a leaderboard.", new ApopVocab.Arg[]
		{
			ApopVocab.A("leaderboardType", ApopVocab.ArgType.Int, "The leaderboard type.", null, false, false)
		}),
		ApopVocab.Act("CTATransferMap", "Sends the player to a map.", new ApopVocab.Arg[]
		{
			ApopVocab.A("MapID", ApopVocab.ArgType.Int, "The map (me2_search_content kind map).", "map", false, false),
			ApopVocab.A("CellID", ApopVocab.ArgType.Int, "The cell of that map.", null, false, false),
			ApopVocab.A("SpawnID", ApopVocab.ArgType.Int, "The player spawn point of that cell.", null, false, false)
		}),
		ApopVocab.Act("CTATransferRandom", "Sends the player to one of these maps, picked at random.", new ApopVocab.Arg[]
		{
			ApopVocab.A("MapIDs", ApopVocab.ArgType.IntList, "Map ids.", "map", false, false)
		}),
		ApopVocab.Act("CTATriggerMachineByID", "Triggers a machine of the map the player is in.", new ApopVocab.Arg[]
		{
			ApopVocab.A("machineID", ApopVocab.ArgType.Int, "The machine's own id in its map (its UniqueID).", null, false, false)
		}),
		ApopVocab.Act("CTATriggerDBMachineByID", "Triggers a machine by its database id.", new ApopVocab.Arg[]
		{
			ApopVocab.A("MachineID", ApopVocab.ArgType.Int, "The machine's MapEntityID.", null, false, false)
		}),
		ApopVocab.Act("CTAVideo", "Does nothing today: the client's video player call is commented out. An option with it shows and clicks, and nothing happens.", new ApopVocab.Arg[]
		{
			ApopVocab.A("URL_Youtube", ApopVocab.ArgType.Word, "The YouTube id. A slash cannot be written here.", null, false, false),
			ApopVocab.A("URL", ApopVocab.ArgType.Word, "The file name. A slash cannot be written here.", null, false, false)
		}),
		ApopVocab.Act("CTAEnterQueue", "Puts the player in a queue.", new ApopVocab.Arg[]
		{
			ApopVocab.A("queueID", ApopVocab.ArgType.Int, "The queue.", "queue", false, false)
		}),
		ApopVocab.Act("CTAPrivateQueue", "Opens a private queue.", new ApopVocab.Arg[]
		{
			ApopVocab.A("queueID", ApopVocab.ArgType.Int, "The queue.", "queue", false, false)
		}),
		ApopVocab.Act("CTALeaveQueue", "Takes the player out of their queue.", Array.Empty<ApopVocab.Arg>()),
		ApopVocab.Act("CTAExternalLink", "Opens a web page outside the game.", new ApopVocab.Arg[]
		{
			ApopVocab.A("Url", ApopVocab.ArgType.Rest, "The whole address: https://www.aq3d.com/", null, false, false)
		}),
		ApopVocab.Act("CTABank", "Opens the bank.", Array.Empty<ApopVocab.Arg>())
	};

	// Token: 0x0400106A RID: 4202
	private const string NotTip = "false: it must be so. true: it must NOT be so.";

	// Token: 0x0400106B RID: 4203
	public static readonly ApopVocab.Token[] Requirements = new ApopVocab.Token[]
	{
		ApopVocab.Req("IASpawnInteractRequired", "The NPC the player is talking to right now is the NPC of this spawn pad. It is not a memory of an earlier talk: it is true only while that NPC's menu is open.", new ApopVocab.Arg[]
		{
			ApopVocab.A("SpawnID", ApopVocab.ArgType.Int, "The spawn pad.", null, false, false),
			ApopVocab.A("Not", ApopVocab.ArgType.Bool, "false: it must be so. true: it must NOT be so.", null, false, false)
		}),
		ApopVocab.Req("IANPCInteractRequired", "The NPC the player is talking to right now is this NPC template. It is not a memory of an earlier talk: it is true only while such an NPC's menu is open.", new ApopVocab.Arg[]
		{
			ApopVocab.A("NPCID", ApopVocab.ArgType.Int, "The NPC template.", "npc", false, false),
			ApopVocab.A("Not", ApopVocab.ArgType.Bool, "false: it must be so. true: it must NOT be so.", null, false, false)
		}),
		ApopVocab.Req("IABitFlagRequired", "One bit of a bit flag is set on the character.", new ApopVocab.Arg[]
		{
			ApopVocab.A("BitFlagName", ApopVocab.ArgType.Word, "The bit flag's name (ic6).", null, false, false),
			ApopVocab.A("BitFlagIndex", ApopVocab.ArgType.Byte, "Which bit, 0 to 255.", null, false, false)
		}),
		ApopVocab.Req("IABitFlagValueRequired", "One bit of a bit flag has this value on the character.", new ApopVocab.Arg[]
		{
			ApopVocab.A("BitFlagName", ApopVocab.ArgType.Word, "The bit flag's name (ic6).", null, false, false),
			ApopVocab.A("BitFlagIndex", ApopVocab.ArgType.Byte, "Which bit, 0 to 255.", null, false, false),
			ApopVocab.A("Value", ApopVocab.ArgType.Flag01, "true: the bit must be set. false: it must be clear.", null, false, false)
		}),
		ApopVocab.Req("IAClassEquippedRequired", "The player has this class equipped.", new ApopVocab.Arg[]
		{
			ApopVocab.A("ClassID", ApopVocab.ArgType.Int, "The class.", "class", false, false),
			ApopVocab.A("Not", ApopVocab.ArgType.Bool, "false: it must be so. true: it must NOT be so.", null, false, false)
		}),
		ApopVocab.Req("IAItemEquippedRequired", "The player has this item equipped.", new ApopVocab.Arg[]
		{
			ApopVocab.A("ItemID", ApopVocab.ArgType.Int, "The item (me2_search_items).", "item", false, false),
			ApopVocab.A("Not", ApopVocab.ArgType.Bool, "false: it must be so. true: it must NOT be so.", null, false, false)
		}),
		ApopVocab.Req("IAItemRequired", "The player holds a number of an item.", new ApopVocab.Arg[]
		{
			ApopVocab.A("ItemID", ApopVocab.ArgType.Int, "The item (me2_search_items).", "item", false, false),
			ApopVocab.A("Quantity", ApopVocab.ArgType.Int, "How many.", null, false, false),
			ApopVocab.A("Comparison", ApopVocab.ArgType.Comparison, "How the number held compares to Quantity: = >= <= > <", null, false, false)
		}),
		ApopVocab.Req("IALevelRequired", "The player's level.", new ApopVocab.Arg[]
		{
			ApopVocab.A("Level", ApopVocab.ArgType.Int, "The level.", null, false, false),
			ApopVocab.A("Comparison", ApopVocab.ArgType.Comparison, "How the player's level compares to Level: = >= <= > <", null, false, false)
		}),
		ApopVocab.Req("IAMachineStateRequired", "A machine of the map the player is in has this state. In a map without that machine the client drops the requirement and says so in chat.", new ApopVocab.Arg[]
		{
			ApopVocab.A("MachineID", ApopVocab.ArgType.Int, "The machine's own id in its map (its UniqueID).", null, false, false),
			ApopVocab.A("State", ApopVocab.ArgType.Byte, "The state, 0 to 255.", null, false, false)
		}),
		ApopVocab.Req("IAMapRequired", "The player is in this map.", new ApopVocab.Arg[]
		{
			ApopVocab.A("MapID", ApopVocab.ArgType.Int, "The map.", "map", false, false)
		}),
		ApopVocab.Req("IANPCStateRequired", "The NPC of a spawn pad of the map the player is in has this state. In a map without that pad the client drops the requirement.", new ApopVocab.Arg[]
		{
			ApopVocab.A("SpawnID", ApopVocab.ArgType.Int, "The spawn pad.", null, false, false),
			ApopVocab.A("State", ApopVocab.ArgType.Byte, "The state, 0 to 255.", null, false, false)
		}),
		ApopVocab.Req("IAQuestCompleted", "The quest is in the player's log with every objective done: ready to turn in. It is false before the quest is accepted AND again after it is turned in (the quest then leaves the log). For \"has finished this quest\" use IAQuestStringRequired on the quest's quest string.", new ApopVocab.Arg[]
		{
			ApopVocab.A("QuestID", ApopVocab.ArgType.Int, "The quest.", "quest", false, false),
			ApopVocab.A("Not", ApopVocab.ArgType.Bool, "false: it must be so. true: it must NOT be so.", null, false, false)
		}),
		ApopVocab.Req("IAQuestObjectiveCompleted", "The quest is in the player's log and this objective of it is done. False once the quest is turned in.", new ApopVocab.Arg[]
		{
			ApopVocab.A("QuestID", ApopVocab.ArgType.Int, "The quest.", "quest", false, false),
			ApopVocab.A("QOID", ApopVocab.ArgType.Int, "The objective's ID.", "questObjective", false, false),
			ApopVocab.A("Not", ApopVocab.ArgType.Bool, "false: it must be so. true: it must NOT be so.", null, false, false)
		}),
		ApopVocab.Req("IAQuestObjectiveRequired", "The quest is in the player's log and this objective of it is still open.", new ApopVocab.Arg[]
		{
			ApopVocab.A("QuestID", ApopVocab.ArgType.Int, "The quest.", "quest", false, false),
			ApopVocab.A("QOID", ApopVocab.ArgType.Int, "The objective's ID.", "questObjective", false, false),
			ApopVocab.A("Not", ApopVocab.ArgType.Bool, "false: it must be so. true: it must NOT be so.", null, false, false)
		}),
		ApopVocab.Req("IAQuestRequired", "The quest is in the player's log and not all its objectives are done yet. It turns false when the last objective is done (IAQuestCompleted is true from then until the turn-in).", new ApopVocab.Arg[]
		{
			ApopVocab.A("QuestID", ApopVocab.ArgType.Int, "The quest.", "quest", false, false),
			ApopVocab.A("Not", ApopVocab.ArgType.Bool, "false: it must be so. true: it must NOT be so.", null, false, false)
		}),
		ApopVocab.Req("IAQuestStringRequired", "The player's value on a quest string.", new ApopVocab.Arg[]
		{
			ApopVocab.A("QSIndex", ApopVocab.ArgType.Int, "The quest string.", "questString", false, false),
			ApopVocab.A("QSValue", ApopVocab.ArgType.Int, "The value.", null, false, false),
			ApopVocab.A("Comparison", ApopVocab.ArgType.Comparison, "How the player's value compares to QSValue: = >= <= > <", null, false, false)
		}),
		ApopVocab.Req("IATradeSkillLevelRequired", "The player's level in a trade skill.", new ApopVocab.Arg[]
		{
			ApopVocab.A("level", ApopVocab.ArgType.Int, "The level.", null, false, false),
			ApopVocab.A("tradeSkillType", ApopVocab.ArgType.Int, "The trade skill's number.", null, false, false),
			ApopVocab.A("comparison", ApopVocab.ArgType.Comparison, "How the player's level compares: = >= <= > <", null, false, false)
		}),
		ApopVocab.Req("IAUserRequired", "The player is this user account.", new ApopVocab.Arg[]
		{
			ApopVocab.A("UserID", ApopVocab.ArgType.Int, "The user id.", null, false, false)
		}),
		ApopVocab.Req("IAWarProgressRequired", "The progress of a war.", new ApopVocab.Arg[]
		{
			ApopVocab.A("WarID", ApopVocab.ArgType.Int, "The war.", "war", false, false),
			ApopVocab.A("WarProgress", ApopVocab.ArgType.Number, "The progress.", null, false, false),
			ApopVocab.A("Comparison", ApopVocab.ArgType.Comparison, "How the war's progress compares to WarProgress: = >= <= > <", null, false, false)
		})
	};

	// Token: 0x0400106C RID: 4204
	public static readonly string[] Icons = new string[]
	{
		"Icon-Chat",
		"Icon-Cinematic",
		"Icon-Class",
		"Icon-Craft",
		"Icon-Shop",
		"Icon-Travel",
		"Icon-Quest",
		"Icon-Home",
		"Icon-Menu-Map",
		"Icon-PVP-People",
		"Icon-Travel-Shard",
		"Icon-Jumping-Man",
		"Icon-Bag",
		"Icon-Danger",
		"Icon-Guilds",
		"Icon-Lock",
		"Icon-Inventory",
		"Icon-Chest",
		"Icon-QuestLetter",
		"Icon-QuestLog",
		"Icon-QuestStory",
		"Icon-QuestTurnin",
		"Icon-Settings",
		"Icon-Star",
		"Icon-QuestDaily",
		"Icon-Potion",
		"Icon-News",
		"Icon-Logout",
		"Icon-Menu",
		"Icon-Menu-Globe",
		"Icon-Menu-Crafting",
		"Icon-Menu-Note",
		"Icon-Bug",
		"Icon-Exit"
	};

	// Token: 0x0400106D RID: 4205
	public static readonly string[] Comparisons = new string[]
	{
		"=",
		">=",
		"<=",
		">",
		"<"
	};

	// Token: 0x0400106E RID: 4206
	private static readonly char[] Slash = new char[]
	{
		'/'
	};

	// Token: 0x0400106F RID: 4207
	private static readonly char[] Bar = new char[]
	{
		'|'
	};

	// Token: 0x04001070 RID: 4208
	private static readonly char[] Comma = new char[]
	{
		','
	};

	// Token: 0x02000A82 RID: 2690
	public enum ArgType
	{
		// Token: 0x04004223 RID: 16931
		Int,
		// Token: 0x04004224 RID: 16932
		IntList,
		// Token: 0x04004225 RID: 16933
		Bool,
		// Token: 0x04004226 RID: 16934
		Flag01,
		// Token: 0x04004227 RID: 16935
		Byte,
		// Token: 0x04004228 RID: 16936
		Number,
		// Token: 0x04004229 RID: 16937
		Comparison,
		// Token: 0x0400422A RID: 16938
		Word,
		// Token: 0x0400422B RID: 16939
		Text,
		// Token: 0x0400422C RID: 16940
		Rest
	}

	// Token: 0x02000A83 RID: 2691
	public sealed class Arg
	{
		// Token: 0x0400422D RID: 16941
		public string Name;

		// Token: 0x0400422E RID: 16942
		public ApopVocab.ArgType Type;

		// Token: 0x0400422F RID: 16943
		public string Ref;

		// Token: 0x04004230 RID: 16944
		public bool Optional;

		// Token: 0x04004231 RID: 16945
		public bool SkipsBad;

		// Token: 0x04004232 RID: 16946
		public string Tip;
	}

	// Token: 0x02000A84 RID: 2692
	public sealed class Token
	{
		// Token: 0x04004233 RID: 16947
		public string Name;

		// Token: 0x04004234 RID: 16948
		public bool IsAction;

		// Token: 0x04004235 RID: 16949
		public ApopVocab.Arg[] Args;

		// Token: 0x04004236 RID: 16950
		public string Tip;
	}

	// Token: 0x02000A85 RID: 2693
	public struct Named
	{
		// Token: 0x04004237 RID: 16951
		public string Kind;

		// Token: 0x04004238 RID: 16952
		public int ID;

		// Token: 0x04004239 RID: 16953
		public int QuestID;

		// Token: 0x0400423A RID: 16954
		public string Field;
	}
}
