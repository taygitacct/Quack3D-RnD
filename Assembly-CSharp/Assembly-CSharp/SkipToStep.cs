using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005B6 RID: 1462
[CreateAssetMenu(fileName = "X_SkipToStep", menuName = "Tutorial/Step/Skip To Step", order = 1)]
public class SkipToStep : TutorialStep
{
	// Token: 0x0600247A RID: 9338 RVA: 0x000D66B3 File Offset: 0x000D48B3
	public override IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		base.IsStarted = true;
		if (UIGame.ControlScheme == ControlScheme.PC)
		{
			if (this.PCStep != -1)
			{
				TutorialSequenceManager.SkipToStep(this.PCStep);
			}
			else
			{
				TutorialSequenceManager.EndSequence();
			}
		}
		else if (this.MobileStep != -1)
		{
			TutorialSequenceManager.SkipToStep(this.MobileStep);
		}
		else
		{
			TutorialSequenceManager.EndSequence();
		}
		yield break;
	}

	// Token: 0x040022B6 RID: 8886
	public int PCStep;

	// Token: 0x040022B7 RID: 8887
	public int MobileStep;
}
