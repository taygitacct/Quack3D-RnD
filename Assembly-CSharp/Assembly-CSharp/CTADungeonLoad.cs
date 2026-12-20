using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000A0 RID: 160
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Dungeon Load")]
public class CTADungeonLoad : ClientTriggerAction
{
	// Token: 0x06000318 RID: 792 RVA: 0x00011FB5 File Offset: 0x000101B5
	private void Awake()
	{
		this.transferPad = base.gameObject.AddComponent<TransferPadControl>();
		this.transferPad.UniqueID = this.UniqueID;
	}

	// Token: 0x06000319 RID: 793 RVA: 0x00011FDC File Offset: 0x000101DC
	private void OnDestroy()
	{
		if (this.transferPad != null && Game.Instance != null && Game.Instance.transferPads != null && Game.Instance.transferPads.Contains(this.transferPad))
		{
			Game.Instance.transferPads.Remove(this.transferPad);
		}
	}

	// Token: 0x0600031A RID: 794 RVA: 0x0001203D File Offset: 0x0001023D
	protected override void OnExecute()
	{
		UIDungeons.Load(this.DungeonIDs);
	}

	// Token: 0x0600031B RID: 795 RVA: 0x0001204A File Offset: 0x0001024A
	public void UpdateTransferPadMapID()
	{
		this.transferPad.Areas.AddRange(this.DungeonIDs);
	}

	// Token: 0x04000279 RID: 633
	[HideInInspector]
	public int ID;

	// Token: 0x0400027A RID: 634
	[ReadOnly]
	public string UniqueID;

	// Token: 0x0400027B RID: 635
	public List<int> DungeonIDs = new List<int>();

	// Token: 0x0400027C RID: 636
	public TransferPadControl transferPad;
}
