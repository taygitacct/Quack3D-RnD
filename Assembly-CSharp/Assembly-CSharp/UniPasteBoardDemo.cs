using System;
using UnityEngine;

// Token: 0x02000789 RID: 1929
public class UniPasteBoardDemo : MonoBehaviour
{
	// Token: 0x060037BF RID: 14271 RVA: 0x0018424C File Offset: 0x0018244C
	private void Start()
	{
		this.screenWidth = Screen.width;
	}

	// Token: 0x060037C0 RID: 14272 RVA: 0x0018425C File Offset: 0x0018245C
	private void OnGUI()
	{
		this.s = GUILayout.TextArea(this.s, new GUILayoutOption[]
		{
			GUILayout.Width((float)this.screenWidth),
			GUILayout.MinHeight(200f)
		});
		if (GUILayout.Button("Copy to System paste board", new GUILayoutOption[]
		{
			GUILayout.Height(80f)
		}))
		{
			UniPasteBoard.SetClipBoardString(this.s);
		}
		if (GUILayout.Button("Paste From System paste board", new GUILayoutOption[]
		{
			GUILayout.Height(80f)
		}))
		{
			this.s = UniPasteBoard.GetClipBoardString();
		}
	}

	// Token: 0x040035D6 RID: 13782
	private string s = "Input here...";

	// Token: 0x040035D7 RID: 13783
	private int screenWidth;
}
