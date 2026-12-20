using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020000AC RID: 172
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA NPCIA")]
public class CTANPCIA : ClientTriggerAction
{
	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06000334 RID: 820 RVA: 0x000121AC File Offset: 0x000103AC
	// (remove) Token: 0x06000335 RID: 821 RVA: 0x000121E4 File Offset: 0x000103E4
	public event Action<NPCIA> ApopsLoaded;

	// Token: 0x06000336 RID: 822 RVA: 0x00012219 File Offset: 0x00010419
	private void Start()
	{
		if (this.ApopIds != null && this.ApopIds.Count > 0)
		{
			ApopDownloader.GetApops(this.ApopIds, new Action<List<NPCIA>>(this.Instance_LoadEnd));
		}
	}

	// Token: 0x06000337 RID: 823 RVA: 0x00012248 File Offset: 0x00010448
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

	// Token: 0x06000338 RID: 824 RVA: 0x00012298 File Offset: 0x00010498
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

	// Token: 0x0400028B RID: 651
	public string Title;

	// Token: 0x0400028C RID: 652
	public Transform CameraSpot;

	// Token: 0x0400028D RID: 653
	public Transform FocusSpot;

	// Token: 0x0400028E RID: 654
	public List<NPCIA> Apops = new List<NPCIA>();

	// Token: 0x0400028F RID: 655
	public List<int> ApopIds = new List<int>();

	// Token: 0x04000291 RID: 657
	private bool loaded;

	// Token: 0x04000292 RID: 658
	private bool executed;
}
