using System;
using UnityEngine;

// Token: 0x02000692 RID: 1682
public class UIItemDetails : MonoBehaviour
{
	// Token: 0x06002E7A RID: 11898 RVA: 0x0012B2CC File Offset: 0x001294CC
	public void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
	}

	// Token: 0x06002E7B RID: 11899 RVA: 0x0012B300 File Offset: 0x00129500
	public void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
	}

	// Token: 0x06002E7C RID: 11900 RVA: 0x0012B334 File Offset: 0x00129534
	public void Show()
	{
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002E7D RID: 11901 RVA: 0x0012B344 File Offset: 0x00129544
	public void LoadInventoryItem(Item item)
	{
		this.Visible = true;
		this.item = item;
		this.lblName.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name,
			"[-]"
		});
		this.Icon.spriteName = item.Icon;
		this.SprGuardian.gameObject.SetActive(item.IsGuardian);
		this.lblLevel.text = item.GetTagline(false);
		this.lblStats.gameObject.SetActive(item.HasStats);
		this.lblStats.text = Session.MyPlayerData.GetComparisonStatText(item);
		this.lblDesc.text = item.GetDescription();
		this.btnPreview.isEnabled = item.HasPreview;
		this.table.Reposition();
	}

	// Token: 0x170004CA RID: 1226
	// (get) Token: 0x06002E7E RID: 11902 RVA: 0x0012B431 File Offset: 0x00129631
	// (set) Token: 0x06002E7F RID: 11903 RVA: 0x0012B439 File Offset: 0x00129639
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				base.gameObject.SetActive(this.visible);
			}
		}
	}

	// Token: 0x06002E80 RID: 11904 RVA: 0x0012B45C File Offset: 0x0012965C
	public virtual void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06002E81 RID: 11905 RVA: 0x0012B464 File Offset: 0x00129664
	public void Close()
	{
		if (UIPreview.instance != null)
		{
			UIPreview.instance.Close();
		}
		this.Visible = false;
	}

	// Token: 0x06002E82 RID: 11906 RVA: 0x0012B484 File Offset: 0x00129684
	public void OnPreviewClick()
	{
		UIPreview.Show(this.item);
	}

	// Token: 0x06002E83 RID: 11907 RVA: 0x0012B491 File Offset: 0x00129691
	public Item GetItem()
	{
		return this.item;
	}

	// Token: 0x06002E84 RID: 11908 RVA: 0x0012B499 File Offset: 0x00129699
	private void OnItemUpdate(InventoryItem iItem)
	{
		if (this.item == iItem)
		{
			this.LoadInventoryItem(iItem);
		}
	}

	// Token: 0x04002C7F RID: 11391
	public UIButton btnClose;

	// Token: 0x04002C80 RID: 11392
	public UIButton btnPreview;

	// Token: 0x04002C81 RID: 11393
	public UILabel lblName;

	// Token: 0x04002C82 RID: 11394
	public UILabel lblLevel;

	// Token: 0x04002C83 RID: 11395
	public UILabel lblStats;

	// Token: 0x04002C84 RID: 11396
	public UILabel lblDesc;

	// Token: 0x04002C85 RID: 11397
	public UISprite Icon;

	// Token: 0x04002C86 RID: 11398
	public UISprite SprGuardian;

	// Token: 0x04002C87 RID: 11399
	public UITable table;

	// Token: 0x04002C88 RID: 11400
	private Item item;

	// Token: 0x04002C89 RID: 11401
	private UIItemDetails.Mode mode;

	// Token: 0x04002C8A RID: 11402
	private bool visible = true;

	// Token: 0x02000D50 RID: 3408
	private enum Mode
	{
		// Token: 0x04004E0D RID: 19981
		Equip,
		// Token: 0x04004E0E RID: 19982
		Unequip
	}
}
