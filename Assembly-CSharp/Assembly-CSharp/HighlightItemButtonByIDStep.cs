using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005B1 RID: 1457
[CreateAssetMenu(fileName = "X_HighlightItemByIDButton", menuName = "Tutorial/Step/Highlight Item By ID Button", order = 1)]
public class HighlightItemButtonByIDStep : TutorialStep
{
	// Token: 0x0600246D RID: 9325 RVA: 0x000D65CB File Offset: 0x000D47CB
	public override IEnumerator Start()
	{
		if (this.Timeout <= 0f)
		{
			UITutorialHighlighter.ShowFadeOnly();
		}
		while (this.buttonGO == null)
		{
			this.buttonGO = HighlightTargets.Get(HighlightTargetName.ItemButton, (GameObject x) => x.GetComponent<UIItem>().Item.ID == this.ItemID);
			yield return new WaitForEndOfFrame();
		}
		base.IsStarted = true;
		this.uiItem = this.buttonGO.GetComponentInChildren<UIItem>(true);
		this.uiItem.Clicked += this.OnClick;
		UITutorialHighlighter.ShowFadeAndHighlightTarget(this.buttonGO, this.PointerLocation, this.PointerOffset, this.Timeout);
		yield break;
	}

	// Token: 0x0600246E RID: 9326 RVA: 0x000D65DA File Offset: 0x000D47DA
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

	// Token: 0x040022A9 RID: 8873
	public int ItemID;

	// Token: 0x040022AA RID: 8874
	public HighlightPointerLocation PointerLocation;

	// Token: 0x040022AB RID: 8875
	public Vector2 PointerOffset;

	// Token: 0x040022AC RID: 8876
	public bool DontCloseHighlight;

	// Token: 0x040022AD RID: 8877
	public float Timeout = -1f;

	// Token: 0x040022AE RID: 8878
	private GameObject buttonGO;

	// Token: 0x040022AF RID: 8879
	private UIItem uiItem;
}
