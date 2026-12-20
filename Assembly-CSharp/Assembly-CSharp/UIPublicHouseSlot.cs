using System;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x020006C3 RID: 1731
public class UIPublicHouseSlot : MonoBehaviour
{
	// Token: 0x170004E8 RID: 1256
	// (get) Token: 0x06003212 RID: 12818 RVA: 0x0016090B File Offset: 0x0015EB0B
	// (set) Token: 0x06003213 RID: 12819 RVA: 0x00160913 File Offset: 0x0015EB13
	public HouseData HouseData { get; private set; }

	// Token: 0x06003214 RID: 12820 RVA: 0x0016091C File Offset: 0x0015EB1C
	public void Init(HouseData hData, UIPublicHouseChooser publicHouseChooser)
	{
		this.HouseData = hData;
		this.publicHouseChooser = publicHouseChooser;
		this.HouseName.text = this.HouseData.Name;
	}

	// Token: 0x06003215 RID: 12821 RVA: 0x00160944 File Offset: 0x0015EB44
	public void SetHouseDataAndRefresh(HouseData hData)
	{
		this.HouseData = hData;
		this.HouseName.text = "  " + hData.Name;
		this.MapName.text = "  " + hData.MapName;
		this.PlayerCount.text = string.Format("  {0} / {1}", hData.CurrentPlayers, hData.MaxPlayers);
		this.OwnerName.text = "  " + hData.OwnerName;
		this.LikesCount.text = string.Format("  {0}", hData.Likes);
	}

	// Token: 0x06003216 RID: 12822 RVA: 0x001609F4 File Offset: 0x0015EBF4
	private void OnShowDetailClicked(GameObject go)
	{
		UIPublicHouseChooser.Instance.ShowDetail(this);
	}

	// Token: 0x06003217 RID: 12823 RVA: 0x00160A01 File Offset: 0x0015EC01
	private void OnEnterHouseClicked(GameObject go)
	{
		AEC.getInstance().sendRequest(new RequestHouseJoin(this.HouseData));
	}

	// Token: 0x06003218 RID: 12824 RVA: 0x00160A18 File Offset: 0x0015EC18
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ShowDetailBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnShowDetailClicked));
	}

	// Token: 0x06003219 RID: 12825 RVA: 0x00160A4B File Offset: 0x0015EC4B
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ShowDetailBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnShowDetailClicked));
	}

	// Token: 0x04003003 RID: 12291
	public UILabel HouseName;

	// Token: 0x04003004 RID: 12292
	public UILabel OwnerName;

	// Token: 0x04003005 RID: 12293
	public UILabel PlayerCount;

	// Token: 0x04003006 RID: 12294
	public UILabel MapName;

	// Token: 0x04003007 RID: 12295
	public UILabel LikesCount;

	// Token: 0x04003008 RID: 12296
	public UIButton ShowDetailBtn;

	// Token: 0x04003009 RID: 12297
	public UIButton EnterHouseBtn;

	// Token: 0x0400300A RID: 12298
	public UITexture BackgroundTexture;

	// Token: 0x0400300B RID: 12299
	public Action<UIPublicHouseSlot> ShowDetailClicked;

	// Token: 0x0400300D RID: 12301
	private UIPublicHouseChooser publicHouseChooser;
}
