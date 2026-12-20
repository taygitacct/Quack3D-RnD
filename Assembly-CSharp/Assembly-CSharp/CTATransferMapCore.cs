using System;
using UnityEngine;

// Token: 0x020000E0 RID: 224
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Transfer Map")]
public class CTATransferMapCore : ClientTriggerActionCore
{
	// Token: 0x060003B1 RID: 945 RVA: 0x00013803 File Offset: 0x00011A03
	private void Awake()
	{
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x00013808 File Offset: 0x00011A08
	private void OnDestroy()
	{
		if (this.transferPad != null && Game.Instance != null && Game.Instance.transferPads != null && Game.Instance.transferPads.Contains(this.transferPad))
		{
			Game.Instance.transferPads.Remove(this.transferPad);
		}
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x00013869 File Offset: 0x00011A69
	protected override void OnExecute()
	{
		Game.Instance.SendTransferMapRequest(this.MapID, this.CellID, this.SpawnID, this.ShowConfirmation);
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x0001388D File Offset: 0x00011A8D
	public void UpdateTransferPadMapID()
	{
	}

	// Token: 0x0400030C RID: 780
	[HideInInspector]
	public int ID;

	// Token: 0x0400030D RID: 781
	[ReadOnly]
	public string UniqueID;

	// Token: 0x0400030E RID: 782
	public int MapID;

	// Token: 0x0400030F RID: 783
	public int CellID;

	// Token: 0x04000310 RID: 784
	public int SpawnID;

	// Token: 0x04000311 RID: 785
	public bool ShowConfirmation;

	// Token: 0x04000312 RID: 786
	public TransferPadControl transferPad;
}
