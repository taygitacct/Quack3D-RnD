using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000752 RID: 1874
public class UIHouseDataSortButton : MonoBehaviour
{
	// Token: 0x06003645 RID: 13893 RVA: 0x0017D472 File Offset: 0x0017B672
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSortClicked));
	}

	// Token: 0x06003646 RID: 13894 RVA: 0x0017D4A5 File Offset: 0x0017B6A5
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSortClicked));
	}

	// Token: 0x06003647 RID: 13895 RVA: 0x0017D4D8 File Offset: 0x0017B6D8
	public void Init()
	{
		this.maxState = this.entries.Count;
		this.refresh(this.currentState);
	}

	// Token: 0x06003648 RID: 13896 RVA: 0x0017D4F7 File Offset: 0x0017B6F7
	public void SetButtonState(int state)
	{
		this.currentState = state;
		this.refresh(this.currentState);
	}

	// Token: 0x06003649 RID: 13897 RVA: 0x0017D50C File Offset: 0x0017B70C
	public void ResetButtonState()
	{
		this.currentState = 0;
		this.refresh(this.currentState);
	}

	// Token: 0x0600364A RID: 13898 RVA: 0x0017D524 File Offset: 0x0017B724
	private void refresh(int currentState)
	{
		foreach (UIHouseDataSortButton.SortButtonEntry sortButtonEntry in this.entries)
		{
			if (sortButtonEntry.Sprite != null)
			{
				sortButtonEntry.Sprite.color = Color.gray;
			}
		}
		if (currentState == 0)
		{
			this.highlight.gameObject.SetActive(false);
			if (this.labelRef != null)
			{
				this.labelRef.text = this.entries[0].ButtonLabel;
				return;
			}
		}
		else
		{
			this.highlight.gameObject.SetActive(true);
			if (this.labelRef != null)
			{
				this.labelRef.text = this.entries[currentState - 1].ButtonLabel;
			}
			if (this.entries[currentState - 1].Sprite != null)
			{
				this.entries[currentState - 1].Sprite.color = Color.white;
			}
		}
	}

	// Token: 0x0600364B RID: 13899 RVA: 0x0017D648 File Offset: 0x0017B848
	private void OnSortClicked(GameObject go)
	{
		this.currentState++;
		if (this.currentState > this.entries.Count)
		{
			this.currentState = 1;
		}
		int num = this.currentState;
		Action action = this.onResetAll;
		if (action != null)
		{
			action();
		}
		this.currentState = num;
		this.refresh(this.currentState);
		Action<HouseDataCategory, bool> action2 = this.onClick;
		if (action2 == null)
		{
			return;
		}
		action2(this.entries[this.currentState - 1].SortType, this.currentState == 2);
	}

	// Token: 0x0400342D RID: 13357
	private int currentState;

	// Token: 0x0400342E RID: 13358
	private int maxState;

	// Token: 0x0400342F RID: 13359
	public UIButton button;

	// Token: 0x04003430 RID: 13360
	public UILabel labelRef;

	// Token: 0x04003431 RID: 13361
	public UISprite highlight;

	// Token: 0x04003432 RID: 13362
	public Action onResetAll;

	// Token: 0x04003433 RID: 13363
	public Action<HouseDataCategory, bool> onClick;

	// Token: 0x04003434 RID: 13364
	public List<UIHouseDataSortButton.SortButtonEntry> entries = new List<UIHouseDataSortButton.SortButtonEntry>();

	// Token: 0x02000DFD RID: 3581
	[Serializable]
	public class SortButtonEntry
	{
		// Token: 0x0400532B RID: 21291
		public HouseDataCategory SortType;

		// Token: 0x0400532C RID: 21292
		public string ButtonLabel;

		// Token: 0x0400532D RID: 21293
		public UISprite Sprite;
	}
}
