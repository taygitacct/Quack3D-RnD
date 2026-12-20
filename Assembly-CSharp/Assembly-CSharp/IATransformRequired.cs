using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200011F RID: 287
[AddComponentMenu("Interactivity/Requirements/IA Transform Required")]
public class IATransformRequired : InteractionRequirement
{
	// Token: 0x060004C7 RID: 1223 RVA: 0x00016B00 File Offset: 0x00014D00
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = Entities.Instance.me.overrideAsset != null && this.NPCIDs.Contains(Entities.Instance.me.overrideAsset.NPCID);
		if (this.Not)
		{
			flag = !flag;
		}
		return flag;
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x00016B4F File Offset: 0x00014D4F
	private void OnEnable()
	{
		Player me = Entities.Instance.me;
		me.OverrideAssetUpdated = (Action<EntityAsset>)Delegate.Combine(me.OverrideAssetUpdated, new Action<EntityAsset>(this.OnOverrideAssetUpdated));
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x00016B7C File Offset: 0x00014D7C
	private void OnOverrideAssetUpdated(EntityAsset effect)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x00016B84 File Offset: 0x00014D84
	private void OnDisable()
	{
		Player me = Entities.Instance.me;
		me.OverrideAssetUpdated = (Action<EntityAsset>)Delegate.Remove(me.OverrideAssetUpdated, new Action<EntityAsset>(this.OnOverrideAssetUpdated));
	}

	// Token: 0x0400039A RID: 922
	public List<int> NPCIDs = new List<int>();

	// Token: 0x0400039B RID: 923
	public bool Not;
}
