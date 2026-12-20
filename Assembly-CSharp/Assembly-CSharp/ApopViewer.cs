using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002D4 RID: 724
public static class ApopViewer
{
	// Token: 0x060015BE RID: 5566 RVA: 0x00083F20 File Offset: 0x00082120
	public static void Show(int apopID)
	{
		ApopViewer.requestedApopID = apopID;
		NPCIA apop = ApopMap.GetApop(ApopViewer.requestedApopID);
		if (apop == null)
		{
			ApopDownloader.GetApops(new List<int>
			{
				ApopViewer.requestedApopID
			}, new Action<List<NPCIA>>(ApopViewer.OnLoadEndHandler));
			return;
		}
		ApopViewer.LoadApop(apop);
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x00083F69 File Offset: 0x00082169
	private static void OnClearWindowsHandler()
	{
		UIWindow.OnClearWindows -= ApopViewer.OnClearWindowsHandler;
		UIWindow.ClearWindows();
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x00083F84 File Offset: 0x00082184
	private static void OnLoadEndHandler(List<NPCIA> loadedApops)
	{
		if (loadedApops == null || loadedApops.Count == 0)
		{
			Debug.LogError("Fix in admin. Apop not found: " + ApopViewer.requestedApopID.ToString());
			return;
		}
		if (loadedApops[0].ID != ApopViewer.requestedApopID)
		{
			return;
		}
		NPCIA apop = ApopMap.GetApop(ApopViewer.requestedApopID);
		if (apop != null)
		{
			ApopDownloader.LoadEnd -= ApopViewer.OnLoadEndHandler;
			ApopViewer.LoadApop(apop);
		}
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x00083FEF File Offset: 0x000821EF
	private static void LoadApop(NPCIA apopToOpen)
	{
		UINPCDialog.Load(new List<NPCIA>
		{
			apopToOpen
		}, apopToOpen.Title, null, null, false);
	}

	// Token: 0x04001065 RID: 4197
	private static int requestedApopID;
}
