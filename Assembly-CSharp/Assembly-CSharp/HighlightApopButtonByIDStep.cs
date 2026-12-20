using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005A9 RID: 1449
[CreateAssetMenu(fileName = "X_HighlightApopByIDButton", menuName = "Tutorial/Step/Highlight Apop By ID Button", order = 1)]
public class HighlightApopButtonByIDStep : TutorialStep
{
	// Token: 0x06002452 RID: 9298 RVA: 0x000D623C File Offset: 0x000D443C
	public override IEnumerator Start()
	{
		if (this.Timeout <= 0f)
		{
			UITutorialHighlighter.ShowFadeOnly();
		}
		while (this.buttonGO == null)
		{
			this.buttonGO = HighlightTargets.Get(HighlightTargetName.ApopButton, (GameObject x) => x.GetComponent<UINPCDialogOption>().npcia.ID == this.ApopID);
			yield return new WaitForEndOfFrame();
		}
		base.IsStarted = true;
		this.uiApop = this.buttonGO.GetComponentInChildren<UINPCDialogOption>(true);
		this.uiApop.Clicked += this.OnClick;
		UITutorialHighlighter.ShowFadeAndHighlightTarget(this.buttonGO, this.PointerLocation, this.PointerOffset, this.Timeout);
		yield break;
	}

	// Token: 0x06002453 RID: 9299 RVA: 0x000D624B File Offset: 0x000D444B
	private void OnClick(UINPCDialogOption option)
	{
		option.Clicked -= this.OnClick;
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

	// Token: 0x04002270 RID: 8816
	public int ApopID;

	// Token: 0x04002271 RID: 8817
	public HighlightPointerLocation PointerLocation;

	// Token: 0x04002272 RID: 8818
	public Vector2 PointerOffset;

	// Token: 0x04002273 RID: 8819
	public bool DontCloseHighlight;

	// Token: 0x04002274 RID: 8820
	public float Timeout = -1f;

	// Token: 0x04002275 RID: 8821
	private GameObject buttonGO;

	// Token: 0x04002276 RID: 8822
	private UINPCDialogOption uiApop;
}
