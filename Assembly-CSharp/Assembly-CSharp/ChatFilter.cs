using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

// Token: 0x020002E3 RID: 739
public class ChatFilter
{
	// Token: 0x06001601 RID: 5633 RVA: 0x000879C8 File Offset: 0x00085BC8
	public ChatFilter()
	{
		this.noiseLength = this.noise.Length;
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x000884CC File Offset: 0x000866CC
	public ChatFilteredMessage ProfanityCheck(string input, bool shouldCleanSymbols)
	{
		string text = shouldCleanSymbols ? this.cleanStr(input, ChatFilter.DIR_INBOUND) : input;
		string text2 = text.ToLower();
		string text3 = "";
		List<int> list = new List<int>();
		for (int i = 0; i < text2.Length; i++)
		{
			if (this.markChars.IndexOf(text2[i]) == -1)
			{
				text3 += text2[i].ToString();
				list.Add(i);
			}
		}
		text2 = text3;
		ChatFilteredMessage chatFilteredMessage = new ChatFilteredMessage();
		for (int j = 0; j < this.profanityB.Length; j++)
		{
			int num = 0;
			while ((num = text2.IndexOf(this.profanityB[j], num, StringComparison.Ordinal)) > -1)
			{
				if ((num == 0 || !char.IsLetter(text2[num - 1])) && (num == text2.Length - this.profanityB[j].Length || !char.IsLetter(text2[num + this.profanityB[j].Length])))
				{
					chatFilteredMessage.terms.Add(this.profanityB[j]);
					chatFilteredMessage.code = 1;
					chatFilteredMessage.indices.Add(list[num]);
					chatFilteredMessage.indices.Add(list[num + this.profanityB[j].Length - 1]);
				}
				num += this.profanityB[j].Length;
			}
		}
		for (int k = 0; k < this.profanityA.Length; k++)
		{
			int num2 = 0;
			while ((num2 = text2.IndexOf(this.profanityA[k], num2, StringComparison.Ordinal)) > -1)
			{
				chatFilteredMessage.terms.Add(this.profanityA[k]);
				chatFilteredMessage.code = 1;
				chatFilteredMessage.indices.Add(list[num2]);
				chatFilteredMessage.indices.Add(list[num2 + this.profanityA[k].Length - 1]);
				num2 += this.profanityA[k].Length;
			}
		}
		if (chatFilteredMessage.code == 1)
		{
			chatFilteredMessage.maskedMessage = this.maskStringByIndices(text, chatFilteredMessage.indices);
		}
		return chatFilteredMessage;
	}

	// Token: 0x06001603 RID: 5635 RVA: 0x00088714 File Offset: 0x00086914
	private string stripWhite(string str)
	{
		str = string.Join("", str.Split('\r', StringSplitOptions.None));
		str = string.Join("", str.Split('\t', StringSplitOptions.None));
		str = string.Join("", str.Split(' ', StringSplitOptions.None));
		return str;
	}

	// Token: 0x06001604 RID: 5636 RVA: 0x00088761 File Offset: 0x00086961
	private string stripWhiteStrict(string str)
	{
		str = this.stripWhite(str);
		str = this.removeChars(str, this.strictComparisonChars);
		return str;
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x0008877C File Offset: 0x0008697C
	private string stripWhiteStrictB(string str)
	{
		str = this.stripWhite(str);
		str = this.removeChars(str, this.strictComparisonCharsB);
		return str;
	}

	// Token: 0x06001606 RID: 5638 RVA: 0x00088797 File Offset: 0x00086997
	private string stripMarks(string str)
	{
		str = this.removeChars(str, this.markChars);
		return str;
	}

	// Token: 0x06001607 RID: 5639 RVA: 0x000887AC File Offset: 0x000869AC
	private string stripDuplicateVowels(string s)
	{
		string text = "";
		for (int i = 0; i < s.Length; i++)
		{
			if (text.Length == 0 || Array.IndexOf<char>(this.vowels, s[i]) == -1 || s[i] != text[text.Length - 1])
			{
				text += s[i].ToString();
			}
		}
		return text;
	}

	// Token: 0x06001608 RID: 5640 RVA: 0x0008881C File Offset: 0x00086A1C
	private string removeChars(string input, string ignored)
	{
		string text = "";
		for (int i = 0; i < input.Length; i++)
		{
			if (ignored.IndexOf(input[i]) == -1)
			{
				text += input[i].ToString();
			}
		}
		return text;
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x00088868 File Offset: 0x00086A68
	private string MaskString(string input, int start, int end)
	{
		string str = input.Substring(0, start);
		for (int i = start; i < end; i++)
		{
			if (input[i] == ' ')
			{
				str += " ";
			}
			else
			{
				str += this.noise[ChatFilter.randomMaskIndex].ToString();
				ChatFilter.randomMaskIndex = (ChatFilter.randomMaskIndex + 1) % this.noiseLength;
			}
		}
		return str + input.Substring(end + 1);
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x000888E4 File Offset: 0x00086AE4
	private string maskStringByIndices(string input, List<int> indeces)
	{
		string text = "";
		int count = indeces.Count;
		if (indeces.Count > 0 && indeces.Count % 2 == 0)
		{
			for (int i = 0; i < input.Length; i++)
			{
				bool flag = false;
				for (int j = 0; j < count; j += 2)
				{
					if (i >= indeces[j] && i <= indeces[j + 1])
					{
						flag = true;
					}
				}
				if (flag)
				{
					if (input[i] == ' ')
					{
						text += " ";
					}
					else
					{
						text += this.noise[ChatFilter.randomMaskIndex].ToString();
						ChatFilter.randomMaskIndex = ((ChatFilter.randomMaskIndex < this.noiseLength - 1) ? (ChatFilter.randomMaskIndex + 1) : 0);
					}
				}
				else
				{
					text += input[i].ToString();
				}
			}
		}
		else
		{
			Debug.Log("*** > Utility.maskStringBetween() > Malformed indeces array.  Must be in format [start,end, start,end, etc] ");
		}
		return text;
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x000889D4 File Offset: 0x00086BD4
	private string removeHTML(string src)
	{
		string text = src.ToLower();
		string text2 = src ?? "";
		foreach (string text3 in new string[]
		{
			"&nbsp;",
			"<br>"
		})
		{
			while (text.IndexOf(text3) > -1)
			{
				int num = text.IndexOf(text3);
				text = text.Substring(0, num) + " " + text.Substring(num + text3.Length, text.Length);
				text2 = text2.Substring(0, num) + " " + text2.Substring(num + text3.Length, text2.Length);
			}
		}
		return text2;
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x00088A8C File Offset: 0x00086C8C
	public string cleanStr(string str, int direction)
	{
		bool flag = direction == ChatFilter.DIR_INBOUND;
		bool flag2 = direction == ChatFilter.DIR_OUTBOUND;
		str = string.Join("", Regex.Split(str, "&#"));
		str = string.Join("", Regex.Split(str, "#038:#"));
		if (flag2)
		{
			str = this.removeHTML(str);
		}
		if (flag2 && str.IndexOf("%") > -1)
		{
			str = string.Join("#037:", Regex.Split(str, "%"));
		}
		if (flag && str.IndexOf("#037:") > -1)
		{
			str = string.Join("%", Regex.Split(str, "#037:"));
		}
		if (flag2 && str.IndexOf("&") > -1)
		{
			str = string.Join("#038:", Regex.Split(str, "&"));
		}
		if (flag && str.IndexOf("#038:") > -1)
		{
			str = string.Join("&", Regex.Split(str, "#038:"));
		}
		if (flag2 && str.IndexOf("<") > -1)
		{
			str = string.Join("#060:", Regex.Split(str, "<"));
		}
		if (flag && str.IndexOf("#060:") > -1)
		{
			str = string.Join("&lt;", Regex.Split(str, "#060:"));
		}
		if (flag2 && str.IndexOf(">") > -1)
		{
			str = string.Join("#062:", Regex.Split(str, ">"));
		}
		if (flag && str.IndexOf("#062:") > -1)
		{
			str = string.Join("&gt;", Regex.Split(str, "#062:"));
		}
		if (flag)
		{
			str = this.removeHTML(str);
		}
		return str;
	}

	// Token: 0x040010E3 RID: 4323
	private string markChars = "~!@#$%^&*()_+-=:\"<>?,.;'\\";

	// Token: 0x040010E4 RID: 4324
	private string strictComparisonChars = "~!@#$%^&*()_+-=:\"<>?,.;'\\ÇüéâäåçêëèïîìÄÅæÆôöòûùÿ֣¥áíóúñ?£ÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÓÔÕÖØÙÚÛÜÝß";

	// Token: 0x040010E5 RID: 4325
	private string strictComparisonCharsB = "~!#%^&()_+-=:\"<>?,.;'\\ÇüéâäåçêëèïîìÄÅæÆôöòûùÿ֣¥áíóúñ?£ÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÓÔÕÖØÙÚÛÜÝß";

	// Token: 0x040010E6 RID: 4326
	private static int randomMaskIndex = 0;

	// Token: 0x040010E7 RID: 4327
	private char[] vowels = new char[]
	{
		'a',
		'e',
		'i',
		'o',
		'u'
	};

	// Token: 0x040010E8 RID: 4328
	private char[] noise = new char[]
	{
		'@',
		'#',
		'$',
		'!',
		'%',
		'&',
		'*'
	};

	// Token: 0x040010E9 RID: 4329
	private int noiseLength;

	// Token: 0x040010EA RID: 4330
	public static int DIR_NONE = 0;

	// Token: 0x040010EB RID: 4331
	public static int DIR_INBOUND = 1;

	// Token: 0x040010EC RID: 4332
	public static int DIR_OUTBOUND = 2;

	// Token: 0x040010ED RID: 4333
	private string[] profanityB = new string[]
	{
		"anal",
		"ass",
		"arse",
		"butt",
		"cum",
		"gay",
		"hore",
		"niga",
		"picka",
		"prat",
		"pron",
		"rape",
		"rapist",
		"rapi",
		"screw",
		"spic",
		"tit",
		"weed"
	};

	// Token: 0x040010EE RID: 4334
	private string[] profanityA = new string[]
	{
		"@$$",
		"@ss",
		"a55",
		"a5s",
		"as5",
		"a$$",
		"a$s",
		"as$",
		"a5$",
		"a$5",
		"a*s",
		"*ss",
		"a**",
		"as*",
		"assclown",
		"assface",
		"asshole",
		"asswipe",
		"bastard",
		"beating the meat",
		"beef curtains",
		"beef flaps",
		"bellend",
		"biatch",
		"bich",
		"b1ch",
		"b!ch",
		"blch",
		"b|ch",
		"bitch",
		"b1tch",
		"b!tch",
		"bltch",
		"b|tch",
		"bizzach",
		"blowjob",
		"bollocks",
		"boobies",
		"boobs",
		"buggery",
		"bullshit",
		"carpet muncher",
		"carpet munchers",
		"carpetlicker",
		"carpetlickers",
		"chode",
		"clit",
		"cocaine",
		"cock",
		"c0ck",
		"co*k",
		"c*ck",
		"cocksucker",
		"condom",
		"cracka",
		"cunt",
		"c*nt",
		"cu*t",
		"*unt",
		"cun*",
		"cvnt",
		"damn",
		"dick",
		"di*k",
		"d!ck",
		"d*ck",
		"d**k",
		"dlck",
		"dildo",
		"diido",
		"dumbass",
		"dyke",
		"ejaculate",
		"ekrem",
		"f*ck",
		"f@g",
		"fag",
		"fagot",
		"f@ggot",
		"faggot",
		"fata$$",
		"fatass",
		"felcher",
		"ffeg",
		"foreskin",
		"fuk",
		"fck",
		"fu*k",
		"fuck",
		"fuuck",
		"fuuk",
		"fcuk",
		"fvck",
		"fvk",
		"fvvck",
		"fvvk",
		"fock",
		"fux0r",
		"fucken",
		"fucker",
		"fucking",
		"fudgepacker",
		"fvdgepacker",
		"gangbang",
		"ganja",
		"hentai",
		"heroin",
		"homo",
		"h0m0",
		"h0mo",
		"hom0",
		"horny",
		"http",
		"injun",
		"jackoff",
		"jerkoff",
		"jism",
		"jiz",
		"jizz",
		"kanker",
		"kawk",
		"kike",
		"klootzak",
		"knulle",
		"kraut",
		"kurac",
		"kurwa",
		"kusi",
		"kyrpa",
		"l3+ch",
		"l3i+ch",
		"lesbian",
		"iesbian",
		"lesbo",
		"mamhoon",
		"marijuana",
		"masturbate",
		"meatpuppet",
		"merd",
		"mibun",
		"milf",
		"motherfucker",
		"mouliwop",
		"muie",
		"mulkku",
		"nads",
		"nazi",
		"nigga",
		"niger",
		"nigger",
		"nutsack",
		"orospu",
		"p0rn",
		"paska",
		"pen15",
		"penis",
		"penls",
		"phuck",
		"pierdol",
		"pillu",
		"pimmel",
		"pimpios",
		"piss",
		"poontsee",
		"pouf",
		"poufter",
		"porn",
		"pr0n",
		"preteen",
		"prick",
		"prostitute",
		"pusy",
		"pussy",
		"puto",
		"queef",
		"raped",
		"rautenberg",
		"retard",
		"rimjob",
		"schaffer",
		"schencter",
		"schiess",
		"schlampe",
		"scrotum",
		"secks",
		"sex",
		"s*x",
		"se*",
		"shaor",
		"sharmuta",
		"sharmute",
		"shipal",
		"shit",
		"sh1t",
		"sh!t",
		"shlt",
		"sh|t",
		"shiz",
		"sh1z",
		"sh!z",
		"shlz",
		"sh|z",
		"shiit",
		"shi!t",
		"sh!it",
		"shilt",
		"shlit",
		"sh||t",
		"shi|t",
		"sh|it",
		"shiiz",
		"s hit",
		"shi t",
		"sh*t",
		"s*it",
		"s**t",
		"shi*",
		"s***",
		"shlong",
		"skank",
		"skribz",
		"skurwysyn",
		"slut",
		"sl*t",
		"s**t",
		"slvt",
		"smartass",
		"smut",
		"spierdalaj",
		"splooge",
		"threesome",
		"tits",
		"titties",
		"twat",
		"vagina",
		"wank",
		"wetback",
		"whack off",
		"whore",
		"wh*r",
		"wh*re",
		"wichser",
		"zabourah"
	};
}
