using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x0200075B RID: 1883
public class UIMapItem : MonoBehaviour
{
	// Token: 0x1700051A RID: 1306
	// (get) Token: 0x06003691 RID: 13969 RVA: 0x0017F049 File Offset: 0x0017D249
	// (set) Token: 0x06003692 RID: 13970 RVA: 0x0017F051 File Offset: 0x0017D251
	public InventoryItem MapInventoryItem { get; private set; }

	// Token: 0x06003693 RID: 13971 RVA: 0x0017F05C File Offset: 0x0017D25C
	public void Init(InventoryItem iItem, UIHouseSlotDetail hItemDetail, AssetLoader<Texture2D> imgDownloader)
	{
		this.MapInventoryItem = iItem;
		this.MapNameLabel.text = iItem.Name;
		this.houseSlotDetail = hItemDetail;
		this.imageDownloader = imgDownloader;
		this.imageDownloader.Get(iItem.AssetName, iItem.bundle, delegate(Texture2D tex)
		{
			this.BackgroundTexture.mainTexture = tex;
		}, false);
	}

	// Token: 0x06003694 RID: 13972 RVA: 0x0017F0B3 File Offset: 0x0017D2B3
	public void EnableCheckmark()
	{
		this.checkmarkSprite.gameObject.SetActive(true);
	}

	// Token: 0x06003695 RID: 13973 RVA: 0x0017F0C6 File Offset: 0x0017D2C6
	public void DisableCheckmark()
	{
		this.checkmarkSprite.gameObject.SetActive(false);
	}

	// Token: 0x06003696 RID: 13974 RVA: 0x0017F0D9 File Offset: 0x0017D2D9
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.mainBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnMainBtnClicked));
	}

	// Token: 0x06003697 RID: 13975 RVA: 0x0017F10C File Offset: 0x0017D30C
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.mainBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnMainBtnClicked));
	}

	// Token: 0x06003698 RID: 13976 RVA: 0x0017F13F File Offset: 0x0017D33F
	private void OnMainBtnClicked(GameObject go)
	{
		this.houseSlotDetail.SelectMap(this, this.MapInventoryItem);
		this.EnableCheckmark();
	}

	// Token: 0x0400347D RID: 13437
	public UILabel MapNameLabel;

	// Token: 0x0400347E RID: 13438
	public UIButton mainBtn;

	// Token: 0x0400347F RID: 13439
	public UISprite checkmarkSprite;

	// Token: 0x04003480 RID: 13440
	public UITexture BackgroundTexture;

	// Token: 0x04003482 RID: 13442
	private UIHouseSlotDetail houseSlotDetail;

	// Token: 0x04003483 RID: 13443
	private AssetLoader<Texture2D> imageDownloader;
}
