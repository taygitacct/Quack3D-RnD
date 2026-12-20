using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005B2 RID: 1458
[CreateAssetMenu(fileName = "X_ShowMessageBox", menuName = "Tutorial/Step/Message Box", order = 1)]
public class ShowMessageBoxStep : TutorialStep
{
	// Token: 0x06002471 RID: 9329 RVA: 0x000D6635 File Offset: 0x000D4835
	public override IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		base.IsStarted = true;
		Game.Instance.DisableControls();
		MessageBox.Show(this.Title, this.Message, delegate()
		{
			UIWindow.ClearWindows();
			Game.Instance.EnableControls();
			base.Complete();
		});
		yield break;
	}

	// Token: 0x040022B0 RID: 8880
	public string Title;

	// Token: 0x040022B1 RID: 8881
	public string Message;
}
