using System;
using System.Collections;
using System.Linq;
using UnityEngine;

// Token: 0x020005B5 RID: 1461
[CreateAssetMenu(fileName = "X_SkipToClaim", menuName = "Tutorial/Step/Skip To Claim", order = 1)]
public class SkipToClaimStep : TutorialStep
{
	// Token: 0x06002478 RID: 9336 RVA: 0x000D669C File Offset: 0x000D489C
	public override IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		base.IsStarted = true;
		if (Session.MyPlayerData.merges.Any((Merge x) => x.ItemID == 3859))
		{
			TutorialSequenceManager.SkipToStep(4);
		}
		else
		{
			base.Complete();
		}
		yield break;
	}
}
