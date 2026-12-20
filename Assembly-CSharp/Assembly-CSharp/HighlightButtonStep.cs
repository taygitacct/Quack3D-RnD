using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005AE RID: 1454
[CreateAssetMenu(fileName = "X_HighlightButton", menuName = "Tutorial/Step/Highlight Button", order = 1)]
public class HighlightButtonStep : TutorialStep
{
	// Token: 0x06002461 RID: 9313 RVA: 0x000D6440 File Offset: 0x000D4640
	public override IEnumerator Start()
	{
		if (this.Timeout <= 0f)
		{
			UITutorialHighlighter.ShowFadeOnly();
		}
		while (this.buttonGO == null)
		{
			this.buttonGO = HighlightTargets.Get(this.ButtonName);
			yield return new WaitForEndOfFrame();
		}
		base.IsStarted = true;
		this.uibutton = this.buttonGO.GetComponentInChildren<UIButton>(true);
		if (this.uibutton != null)
		{
			if (this.ButtonName == HighlightTargetName.CloseButton && this.uibutton.GetComponentInParent<UIWindow>() != null)
			{
				UIWindow.OnClearWindows += this.OnClearWindows;
			}
			else
			{
				UIEventListener uieventListener = UIEventListener.Get(this.uibutton.gameObject);
				uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
			}
		}
		else
		{
			this.uiItem = this.buttonGO.GetComponentInChildren<UIItem>(true);
			this.uiItem.Clicked += this.OnClick;
		}
		UITutorialHighlighter.ShowFadeAndHighlightTarget(this.buttonGO, this.PointerLocation, this.PointerOffset, this.Timeout);
		yield break;
	}

	// Token: 0x06002462 RID: 9314 RVA: 0x000D644F File Offset: 0x000D464F
	private void OnClearWindows()
	{
		UIWindow.OnClearWindows -= this.OnClearWindows;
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

	// Token: 0x06002463 RID: 9315 RVA: 0x000D647C File Offset: 0x000D467C
	private void OnClick(GameObject gameObject)
	{
		UIEventListener uieventListener = UIEventListener.Get(this.uibutton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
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

	// Token: 0x06002464 RID: 9316 RVA: 0x000D64D4 File Offset: 0x000D46D4
	private void OnClick(UIItem item)
	{
		item.Clicked -= this.OnClick;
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

	// Token: 0x04002298 RID: 8856
	public HighlightTargetName ButtonName;

	// Token: 0x04002299 RID: 8857
	public HighlightPointerLocation PointerLocation;

	// Token: 0x0400229A RID: 8858
	public Vector2 PointerOffset;

	// Token: 0x0400229B RID: 8859
	public bool DontCloseHighlight;

	// Token: 0x0400229C RID: 8860
	public float Timeout = -1f;

	// Token: 0x0400229D RID: 8861
	private GameObject buttonGO;

	// Token: 0x0400229E RID: 8862
	private UIButton uibutton;

	// Token: 0x0400229F RID: 8863
	private UIItem uiItem;
}
