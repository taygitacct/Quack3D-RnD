using System;
using UnityEngine;

// Token: 0x02000033 RID: 51
public static class ConsoleProDebug
{
	// Token: 0x0600016F RID: 367 RVA: 0x0000BF6E File Offset: 0x0000A16E
	public static void Clear()
	{
	}

	// Token: 0x06000170 RID: 368 RVA: 0x0000BF70 File Offset: 0x0000A170
	public static void LogToFilter(string inLog, string inFilterName)
	{
		Debug.Log(inLog + "\nCPAPI:{\"cmd\":\"Filter\" \"name\":\"" + inFilterName + "\"}");
	}

	// Token: 0x06000171 RID: 369 RVA: 0x0000BF88 File Offset: 0x0000A188
	public static void Watch(string inName, string inValue)
	{
		Debug.Log(string.Concat(new string[]
		{
			inName,
			" : ",
			inValue,
			"\nCPAPI:{\"cmd\":\"Watch\" \"name\":\"",
			inName,
			"\"}"
		}));
	}

	// Token: 0x06000172 RID: 370 RVA: 0x0000BFBE File Offset: 0x0000A1BE
	public static void Search(string inText)
	{
		Debug.Log("\nCPAPI:{\"cmd\":\"Search\" \"text\":\"" + inText + "\"}");
	}
}
