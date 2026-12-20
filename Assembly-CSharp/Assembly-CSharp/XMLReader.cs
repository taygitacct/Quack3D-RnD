using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200072E RID: 1838
public class XMLReader
{
	// Token: 0x060034FC RID: 13564 RVA: 0x00172F44 File Offset: 0x00171144
	public XMLNodeSimple read(string xml)
	{
		int num = 0;
		XMLNodeSimple xmlnodeSimple = new XMLNodeSimple();
		XMLNodeSimple xmlnodeSimple2 = xmlnodeSimple;
		for (;;)
		{
			int num2 = xml.IndexOf(XMLReader.TAG_START, num);
			if (num2 < 0 || num2 >= xml.Length)
			{
				break;
			}
			num2++;
			num = xml.IndexOf(XMLReader.TAG_END, num2);
			if (num < 0 || num >= xml.Length)
			{
				break;
			}
			int num3 = num - num2;
			string text = xml.Substring(num2, num3);
			if (text[0] == XMLReader.SLASH)
			{
				xmlnodeSimple2 = xmlnodeSimple2.parentNode;
			}
			else
			{
				bool flag = true;
				if (text[num3 - 1] == XMLReader.SLASH)
				{
					text = text.Substring(0, num3 - 1);
					flag = false;
				}
				XMLNodeSimple xmlnodeSimple3 = this.parseTag(text);
				xmlnodeSimple3.parentNode = xmlnodeSimple2;
				xmlnodeSimple2.children.Add(xmlnodeSimple3);
				if (flag)
				{
					xmlnodeSimple2 = xmlnodeSimple3;
				}
			}
		}
		return xmlnodeSimple;
	}

	// Token: 0x060034FD RID: 13565 RVA: 0x0017301C File Offset: 0x0017121C
	public XMLNodeSimple parseTag(string xmlTag)
	{
		XMLNodeSimple xmlnodeSimple = new XMLNodeSimple();
		int num = xmlTag.IndexOf(XMLReader.SPACE, 0);
		if (num < 0)
		{
			xmlnodeSimple.tagName = xmlTag;
			return xmlnodeSimple;
		}
		string tagName = xmlTag.Substring(0, num);
		xmlnodeSimple.tagName = tagName;
		string xmlTag2 = xmlTag.Substring(num, xmlTag.Length - num);
		return this.parseAttributes(xmlTag2, xmlnodeSimple);
	}

	// Token: 0x060034FE RID: 13566 RVA: 0x00173074 File Offset: 0x00171274
	public XMLNodeSimple parseAttributes(string xmlTag, XMLNodeSimple node)
	{
		int num = 0;
		for (;;)
		{
			int num2 = xmlTag.IndexOf(XMLReader.BEGIN_QUOTE, num);
			if (num2 < 0 || num2 > xmlTag.Length)
			{
				break;
			}
			int num3 = xmlTag.LastIndexOf(XMLReader.SPACE, num2);
			if (num3 < 0 || num3 > xmlTag.Length)
			{
				break;
			}
			num3++;
			string key = xmlTag.Substring(num3, num2 - num3);
			num2 += 2;
			num = xmlTag.IndexOf(XMLReader.QUOTE, num2);
			if (num < 0 || num > xmlTag.Length)
			{
				break;
			}
			int length = num - num2;
			string value = xmlTag.Substring(num2, length);
			node.attributes[key] = value;
		}
		return node;
	}

	// Token: 0x060034FF RID: 13567 RVA: 0x0017310C File Offset: 0x0017130C
	public void printXML(XMLNodeSimple node, int indent)
	{
		indent++;
		foreach (object obj in node.children)
		{
			XMLNodeSimple xmlnodeSimple = (XMLNodeSimple)obj;
			string text = " ";
			foreach (KeyValuePair<string, string> keyValuePair in xmlnodeSimple.attributes)
			{
				text = string.Concat(new string[]
				{
					text,
					"[",
					keyValuePair.Key,
					": ",
					keyValuePair.Value,
					"] "
				});
			}
			string str = "";
			for (int i = 0; i < indent; i++)
			{
				str += "-";
			}
			Debug.Log(str + " " + xmlnodeSimple.tagName + text);
			this.printXML(xmlnodeSimple, indent);
		}
	}

	// Token: 0x040032A1 RID: 12961
	private static char TAG_START = '<';

	// Token: 0x040032A2 RID: 12962
	private static char TAG_END = '>';

	// Token: 0x040032A3 RID: 12963
	private static char SPACE = ' ';

	// Token: 0x040032A4 RID: 12964
	private static char QUOTE = '"';

	// Token: 0x040032A5 RID: 12965
	private static char SLASH = '/';

	// Token: 0x040032A6 RID: 12966
	private static char EQUALS = '=';

	// Token: 0x040032A7 RID: 12967
	private static string BEGIN_QUOTE = XMLReader.EQUALS.ToString() + XMLReader.QUOTE.ToString();
}
