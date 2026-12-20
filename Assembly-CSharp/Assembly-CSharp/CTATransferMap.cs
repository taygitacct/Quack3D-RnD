using System;
using UnityEngine;

// Token: 0x020000BD RID: 189
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Transfer Map")]
public class CTATransferMap : ClientTriggerAction
{
	// Token: 0x0600035F RID: 863 RVA: 0x00012A14 File Offset: 0x00010C14
	private void Awake()
	{
		this.transferPad = base.gameObject.AddComponent<TransferPadControl>();
		this.transferPad.UniqueID = this.UniqueID;
	}

	// Token: 0x06000360 RID: 864 RVA: 0x00012A38 File Offset: 0x00010C38
	private void OnDestroy()
	{
		if (this.transferPad != null && Game.Instance != null && Game.Instance.transferPads != null && Game.Instance.transferPads.Contains(this.transferPad))
		{
			Game.Instance.transferPads.Remove(this.transferPad);
		}
	}

	// Token: 0x06000361 RID: 865 RVA: 0x00012A99 File Offset: 0x00010C99
	protected override void OnExecute()
	{
		Game.Instance.SendTransferMapRequest(this.MapID, this.CellID, this.SpawnID, this.ShowConfirmation);
	}

	// Token: 0x06000362 RID: 866 RVA: 0x00012ABD File Offset: 0x00010CBD
	public void UpdateTransferPadMapID()
	{
		this.transferPad.Areas.Add(this.MapID);
	}

	// Token: 0x040002C0 RID: 704
	[HideInInspector]
	public int ID;

	// Token: 0x040002C1 RID: 705
	[ReadOnly]
	public string UniqueID;

	// Token: 0x040002C2 RID: 706
	public int MapID;

	// Token: 0x040002C3 RID: 707
	public int CellID;

	// Token: 0x040002C4 RID: 708
	public int SpawnID;

	// Token: 0x040002C5 RID: 709
	public bool ShowConfirmation;

	// Token: 0x040002C6 RID: 710
	public TransferPadControl transferPad;
}
