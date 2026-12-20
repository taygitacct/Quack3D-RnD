using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005AF RID: 1455
[CreateAssetMenu(fileName = "X_HighlightClassItemButton", menuName = "Tutorial/Step/Highlight Class Item Button", order = 1)]
public class HighlightClassItemButtonStep : TutorialStep
{
	// Token: 0x06002466 RID: 9318 RVA: 0x000D6515 File Offset: 0x000D4715
	public override IEnumerator Start()
	{
		UITutorialHighlighter.ShowFadeOnly();
		while (this.buttonGO == null)
		{
			GameObject gameObject = null;
			int num = -1;
			List<GameObject> all = HighlightTargets.GetAll(HighlightTargetName.ItemButton);
			int num2 = 0;
			foreach (GameObject gameObject2 in all)
			{
				UIInventoryClass component = gameObject2.GetComponent<UIInventoryClass>();
				if (!(component == null))
				{
					bool equipped = component.combatClass.Equipped;
					bool flag = Session.MyPlayerData.OwnsClass(component.combatClass.ID);
					bool flag2 = Session.MyPlayerData.IsClassAvailable(component.combatClass);
					int num3 = 0;
					if (!equipped && !flag && flag2 && component.combatClass.ClassTokenCost == 0)
					{
						num3 = 2;
					}
					else if (!equipped && flag)
					{
						num3 = 1;
					}
					if (num3 > num)
					{
						gameObject = gameObject2;
						num = num3;
					}
					num2++;
					if (num2 == HighlightClassItemButtonStep.numClassesToCheck)
					{
						break;
					}
				}
			}
			this.buttonGO = gameObject;
			yield return new WaitForEndOfFrame();
		}
		base.IsStarted = true;
		this.uiItem = this.buttonGO.GetComponentInChildren<UIItem>(true);
		this.uiItem.Clicked += this.OnClick;
		this.dragScrollView = this.buttonGO.GetComponent<UIDragScrollView>();
		if (this.dragScrollView != null)
		{
			this.dragScrollView.enabled = false;
		}
		UITutorialHighlighter.ShowFadeAndHighlightTarget(this.buttonGO, this.PointerLocation, this.PointerOffset, -1f);
		yield break;
	}

	// Token: 0x06002467 RID: 9319 RVA: 0x000D6524 File Offset: 0x000D4724
	private void OnClick(UIItem item)
	{
		if (this.dragScrollView != null)
		{
			this.dragScrollView.enabled = true;
		}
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

	// Token: 0x040022A0 RID: 8864
	private static int numClassesToCheck = 5;

	// Token: 0x040022A1 RID: 8865
	public HighlightPointerLocation PointerLocation;

	// Token: 0x040022A2 RID: 8866
	public Vector2 PointerOffset;

	// Token: 0x040022A3 RID: 8867
	public bool DontCloseHighlight;

	// Token: 0x040022A4 RID: 8868
	private GameObject buttonGO;

	// Token: 0x040022A5 RID: 8869
	private UIItem uiItem;

	// Token: 0x040022A6 RID: 8870
	private UIDragScrollView dragScrollView;
}
