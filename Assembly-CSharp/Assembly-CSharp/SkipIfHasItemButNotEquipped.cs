using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005B4 RID: 1460
[CreateAssetMenu(fileName = "X_SkipIfHasItemButNotEquipped", menuName = "Tutorial/Step/Skip If Has Item But Not Equipped", order = 1)]
public class SkipIfHasItemButNotEquipped : TutorialStep
{
	// Token: 0x06002476 RID: 9334 RVA: 0x000D6685 File Offset: 0x000D4885
	public override IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		base.IsStarted = true;
		if (Session.MyPlayerData.HasItemInInventory(this.ItemID) && !Session.MyPlayerData.IsItemEquipped(this.ItemID))
		{
			TutorialSequenceManager.SkipToStep(this.SkipTo);
		}
		else
		{
			TutorialSequenceManager.NextStep();
		}
		yield break;
	}

	// Token: 0x040022B4 RID: 8884
	public int SkipTo;

	// Token: 0x040022B5 RID: 8885
	public int ItemID;
}
