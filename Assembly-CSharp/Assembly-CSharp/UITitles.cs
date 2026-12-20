using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000618 RID: 1560
public class UITitles : MonoBehaviour
{
	// Token: 0x060027AD RID: 10157 RVA: 0x000E9DA0 File Offset: 0x000E7FA0
	private void Awake()
	{
		this.Init();
	}

	// Token: 0x060027AE RID: 10158 RVA: 0x000E9DA8 File Offset: 0x000E7FA8
	private void OnEnable()
	{
		Entities.Instance.me.TitleUpdated += this.OnTitleUpdated;
		this.scrollView.ResetPosition();
	}

	// Token: 0x060027AF RID: 10159 RVA: 0x000E9DD0 File Offset: 0x000E7FD0
	private void OnTitleUpdated(int badgeID, string title)
	{
		foreach (UITitleClick uititleClick in this.titles)
		{
			uititleClick.CheckMark.SetActive(uititleClick.badge.ID == badgeID);
		}
	}

	// Token: 0x060027B0 RID: 10160 RVA: 0x000E9E38 File Offset: 0x000E8038
	private void OnDisable()
	{
		Entities.Instance.me.TitleUpdated -= this.OnTitleUpdated;
	}

	// Token: 0x060027B1 RID: 10161 RVA: 0x000E9E55 File Offset: 0x000E8055
	private void Init()
	{
		this.TitleCell.SetActive(false);
		this.LockedCell.SetActive(false);
		this.Refresh();
	}

	// Token: 0x060027B2 RID: 10162 RVA: 0x000E9E75 File Offset: 0x000E8075
	private void BadgeLoaded()
	{
		Badges.BadgesLoaded -= this.BadgeLoaded;
		this.Refresh();
	}

	// Token: 0x060027B3 RID: 10163 RVA: 0x000E9E90 File Offset: 0x000E8090
	public void Refresh()
	{
		this.titles = new List<UITitleClick>();
		IEnumerable<Badge> enumerable = (from b in Badges.map.Values
		where b.ID == 0 || b.IsVisible
		orderby b.Category.SortOrder
		select b).ThenByDescending(new Func<Badge, bool>(Session.MyPlayerData.HasBadge)).ThenBy((Badge b) => b.Title);
		int num = 0;
		foreach (Badge badge in enumerable)
		{
			if (num != badge.TitleCategoryID)
			{
				num = badge.TitleCategoryID;
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.HeadingCell);
				gameObject.GetComponent<UITableHeading>().Init(badge.Category.Name);
				gameObject.transform.SetParent(this.Title, false);
				gameObject.SetActive(true);
			}
			GameObject gameObject2 = Session.MyPlayerData.HasBadge(badge) ? UnityEngine.Object.Instantiate<GameObject>(this.TitleCell) : UnityEngine.Object.Instantiate<GameObject>(this.LockedCell);
			gameObject2.transform.SetParent(this.Title, false);
			gameObject2.SetActive(true);
			UITitleClick component = gameObject2.GetComponent<UITitleClick>();
			component.badge = badge;
			component.UITitles = this;
			string str = Session.MyPlayerData.HasBadge(badge) ? "[FFFFFF]" : "[B4B4B4]";
			component.Title.text = str + badge.Title + "[-]";
			if (Entities.Instance.me.Title == badge.ID)
			{
				component.CheckMark.SetActive(true);
				this.SetTitle(component);
			}
			if (!Session.MyPlayerData.HasBadge(badge))
			{
				gameObject2.GetComponent<UIButton>().enabled = false;
				component.Lock.SetActive(true);
			}
			component.ShowNotif();
			this.titles.Add(component);
		}
		this.Title.GetComponent<UITable>().Reposition();
	}

	// Token: 0x060027B4 RID: 10164 RVA: 0x000EA0CC File Offset: 0x000E82CC
	public void SetTitle(UITitleClick newSelection)
	{
		if (this.currentSelection != null)
		{
			this.currentSelection.BG.color = UITitles.Default;
		}
		this.currentSelection = newSelection;
		this.currentSelection.BG.color = UITitles.Selected;
		this.LabelName.text = newSelection.badge.Name;
		this.LabelDesc.text = newSelection.badge.Description;
	}

	// Token: 0x060027B5 RID: 10165 RVA: 0x000EA150 File Offset: 0x000E8350
	public void Save()
	{
		if (Session.MyPlayerData.HasBadge(this.currentSelection.badge))
		{
			Game.Instance.SendEntityTitleUpdateRequest(this.currentSelection.badge.ID);
			return;
		}
		Notification.ShowText("Title has not been unlocked yet", 3f);
	}

	// Token: 0x04002591 RID: 9617
	private static Color32 Default = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	// Token: 0x04002592 RID: 9618
	private static Color32 Selected = new Color32(166, 166, 166, byte.MaxValue);

	// Token: 0x04002593 RID: 9619
	public UIScrollView scrollView;

	// Token: 0x04002594 RID: 9620
	public Transform Title;

	// Token: 0x04002595 RID: 9621
	public GameObject HeadingCell;

	// Token: 0x04002596 RID: 9622
	public GameObject TitleCell;

	// Token: 0x04002597 RID: 9623
	public GameObject LockedCell;

	// Token: 0x04002598 RID: 9624
	private UITitleClick currentSelection;

	// Token: 0x04002599 RID: 9625
	public UILabel LabelDesc;

	// Token: 0x0400259A RID: 9626
	public UILabel LabelName;

	// Token: 0x0400259B RID: 9627
	private List<UITitleClick> titles;
}
