using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020000D8 RID: 216
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA NPCIA")]
public class CTANPCIACore : ClientTriggerActionCore
{
	// Token: 0x14000004 RID: 4
	// (add) Token: 0x0600039C RID: 924 RVA: 0x000134A0 File Offset: 0x000116A0
	// (remove) Token: 0x0600039D RID: 925 RVA: 0x000134D8 File Offset: 0x000116D8
	public event Action<NPCIA> ApopsLoaded;

	// Token: 0x0600039E RID: 926 RVA: 0x0001350D File Offset: 0x0001170D
	private void Start()
	{
		if (this.ApopIds != null && this.ApopIds.Count > 0)
		{
			ApopDownloader.GetApops(this.ApopIds, new Action<List<NPCIA>>(this.Instance_LoadEnd));
		}
	}

	// Token: 0x0600039F RID: 927 RVA: 0x0001353C File Offset: 0x0001173C
	protected override void OnExecute()
	{
		if (this.Apops != null && this.Apops.Count > 0)
		{
			UINPCDialog.Load(this.Apops, this.Title, this.CameraSpot, this.FocusSpot, true);
		}
		if (!this.loaded)
		{
			this.executed = true;
		}
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x0001358C File Offset: 0x0001178C
	private void Instance_LoadEnd(List<NPCIA> loadedApops)
	{
		if (loadedApops == null || loadedApops.Count == 0)
		{
			string str = string.Join(",", (from x in this.ApopIds
			select x.ToString()).ToArray<string>());
			Debug.LogError("Fix in admin. Apops not found: " + str);
			return;
		}
		NPCIA apop = ApopMap.GetApop(this.ApopIds[0]);
		if (apop != null && apop == loadedApops[0])
		{
			this.loaded = true;
			this.Apops = loadedApops;
			if (this.ApopsLoaded != null)
			{
				this.ApopsLoaded(apop);
			}
			if (this.executed)
			{
				this.OnExecute();
			}
		}
	}

	// Token: 0x040002FA RID: 762
	public string Title;

	// Token: 0x040002FB RID: 763
	public Transform CameraSpot;

	// Token: 0x040002FC RID: 764
	public Transform FocusSpot;

	// Token: 0x040002FD RID: 765
	public List<NPCIA> Apops = new List<NPCIA>();

	// Token: 0x040002FE RID: 766
	public List<int> ApopIds = new List<int>();

	// Token: 0x04000300 RID: 768
	private bool loaded;

	// Token: 0x04000301 RID: 769
	private bool executed;
}
