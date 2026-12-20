using System;
using UniPasteBoardPlugin;

// Token: 0x0200078A RID: 1930
public class UniPasteBoard
{
	// Token: 0x060037C2 RID: 14274 RVA: 0x00184303 File Offset: 0x00182503
	public static string GetClipBoardString()
	{
		return UniPasteBoardPlugin.UniPasteBoard.GetClipBoardString();
	}

	// Token: 0x060037C3 RID: 14275 RVA: 0x0018430A File Offset: 0x0018250A
	public static void SetClipBoardString(string text)
	{
		UniPasteBoardPlugin.UniPasteBoard.SetClipBoardString(text);
	}
}
