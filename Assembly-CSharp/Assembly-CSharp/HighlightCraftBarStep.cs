using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005B0 RID: 1456
[CreateAssetMenu(fileName = "X_HighlightCraftBar", menuName = "Tutorial/Step/Highlight Craft Bar", order = 1)]
public class HighlightCraftBarStep : TutorialStep
{
	// Token: 0x0600246A RID: 9322 RVA: 0x000D6587 File Offset: 0x000D4787
	public override IEnumerator Start()
	{
		UITutorialHighlighter.ShowFadeOnly();
		while (this.targetGO == null)
		{
			this.targetGO = HighlightTargets.Get(HighlightTargetName.CraftBar);
			yield return new WaitForEndOfFrame();
		}
		base.IsStarted = true;
		UIMergeDetail.CraftingCompleted += this.OnCraftingCompleted;
		UITutorialHighlighter.ShowFadeAndHighlightTarget(this.targetGO);
		yield break;
	}

	// Token: 0x0600246B RID: 9323 RVA: 0x000D6596 File Offset: 0x000D4796
	private void OnCraftingCompleted()
	{
		UIMergeDetail.CraftingCompleted -= this.OnCraftingCompleted;
		if (!this.DontCloseHighlight)
		{
			UITutorialHighlighter.Close();
		}
		else
		{
			UITutorialHighlighter.HidePointer();
		}
		base.Complete();
	}

	// Token: 0x040022A7 RID: 8871
	public bool DontCloseHighlight;

	// Token: 0x040022A8 RID: 8872
	private GameObject targetGO;
}
