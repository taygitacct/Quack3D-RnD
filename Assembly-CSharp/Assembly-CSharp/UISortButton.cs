using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000784 RID: 1924
public class UISortButton : MonoBehaviour
{
	// Token: 0x0600379D RID: 14237 RVA: 0x00183A76 File Offset: 0x00181C76
	private void Start()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
	}

	// Token: 0x0600379E RID: 14238 RVA: 0x00183AA9 File Offset: 0x00181CA9
	public void Init()
	{
		this.maxState = this.entries.Count;
		this.refresh(this.currentState);
	}

	// Token: 0x0600379F RID: 14239 RVA: 0x00183AC8 File Offset: 0x00181CC8
	public void SetButtonState(int state)
	{
		this.currentState = state;
		this.refresh(this.currentState);
	}

	// Token: 0x060037A0 RID: 14240 RVA: 0x00183ADD File Offset: 0x00181CDD
	public void ResetButtonState()
	{
		this.currentState = 0;
		this.refresh(this.currentState);
	}

	// Token: 0x060037A1 RID: 14241 RVA: 0x00183AF4 File Offset: 0x00181CF4
	private void refresh(int currentState)
	{
		if (currentState == 0)
		{
			this.highlight.gameObject.SetActive(false);
			if (this.labelRef != null)
			{
				this.labelRef.text = this.entries[0].ButtonLabel;
			}
			using (List<UISortButton.SortButtonEntry>.Enumerator enumerator = this.entries.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					UISortButton.SortButtonEntry sortButtonEntry = enumerator.Current;
					if (sortButtonEntry.Sprite != null)
					{
						sortButtonEntry.Sprite.color = Color.gray;
					}
				}
				return;
			}
		}
		this.highlight.gameObject.SetActive(true);
		if (this.labelRef != null)
		{
			this.labelRef.text = this.entries[currentState - 1].ButtonLabel;
		}
		if (this.entries[currentState - 1].Sprite != null)
		{
			this.entries[currentState - 1].Sprite.color = Color.gray;
		}
	}

	// Token: 0x060037A2 RID: 14242 RVA: 0x00183C18 File Offset: 0x00181E18
	private void OnClick(GameObject go)
	{
		this.currentState++;
		if (this.currentState > this.maxState)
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
		Action<UIInventory.SortType> action2 = this.onClick;
		if (action2 == null)
		{
			return;
		}
		action2(this.entries[this.currentState - 1].SortType);
	}

	// Token: 0x040035BC RID: 13756
	private int currentState;

	// Token: 0x040035BD RID: 13757
	private int maxState;

	// Token: 0x040035BE RID: 13758
	public UIButton button;

	// Token: 0x040035BF RID: 13759
	public UILabel labelRef;

	// Token: 0x040035C0 RID: 13760
	public UISprite highlight;

	// Token: 0x040035C1 RID: 13761
	public Action onResetAll;

	// Token: 0x040035C2 RID: 13762
	public Action<UIInventory.SortType> onClick;

	// Token: 0x040035C3 RID: 13763
	public List<UISortButton.SortButtonEntry> entries = new List<UISortButton.SortButtonEntry>();

	// Token: 0x02000E29 RID: 3625
	[Serializable]
	public class SortButtonEntry
	{
		// Token: 0x040053AD RID: 21421
		public UIInventory.SortType SortType;

		// Token: 0x040053AE RID: 21422
		public string ButtonLabel;

		// Token: 0x040053AF RID: 21423
		public UISprite Sprite;
	}
}
