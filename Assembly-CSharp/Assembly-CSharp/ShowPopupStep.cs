using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005B3 RID: 1459
[CreateAssetMenu(fileName = "X_ShowPopup", menuName = "Tutorial/Step/Popup", order = 1)]
public class ShowPopupStep : TutorialStep
{
	// Token: 0x06002474 RID: 9332 RVA: 0x000D6663 File Offset: 0x000D4863
	public override IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		base.IsStarted = true;
		UITutorialPopup.Show(this.Tutorial, delegate(bool success)
		{
			if (success)
			{
				TutorialSequenceManager.NextStep();
				return;
			}
			TutorialSequenceManager.EndSequence();
		}, this.Timeout);
		yield break;
	}

	// Token: 0x040022B2 RID: 8882
	public Tutorial Tutorial;

	// Token: 0x040022B3 RID: 8883
	public float Timeout = -1f;
}
