using System;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x02000763 RID: 1891
public class UIPublicHouseDetail : MonoBehaviour
{
	// Token: 0x060036DF RID: 14047 RVA: 0x001801A4 File Offset: 0x0017E3A4
	public void Init(HouseData data, UIPublicHouseChooser publicHouseChooser)
	{
		this.data = data;
		this.publicHouseChooser = publicHouseChooser;
		this.HouseTitle.text = data.Name;
		this.MapName.text = data.MapName;
		this.OwnerName.text = data.OwnerName;
		this.Players.text = string.Format("{0} / {1}", data.CurrentPlayers, data.MaxPlayers);
		if (Session.MyPlayerData.HasBadgeID(133))
		{
			this.ModHouseID.transform.parent.gameObject.SetActive(true);
			this.ModOwnerID.transform.parent.gameObject.SetActive(true);
			this.ModHouseID.text = data.HouseID.ToString();
			this.ModOwnerID.text = data.OwnerID.ToString();
		}
		if (HousingManager.Instance.HouseLikes.Contains(data.HouseID))
		{
			this.UnlikeBtn.gameObject.SetActive(true);
			this.LikeBtn.gameObject.SetActive(false);
			return;
		}
		this.LikeBtn.gameObject.SetActive(true);
		this.UnlikeBtn.gameObject.SetActive(false);
	}

	// Token: 0x060036E0 RID: 14048 RVA: 0x001802EC File Offset: 0x0017E4EC
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ReportBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnReportBtnClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.JoinBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnJoinBtnClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnCloseBtnClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.LikeBtn.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnLikeBtnClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.UnlikeBtn.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnUnlikeBtnClick));
		HousingManager.Instance.OnHouseLiked += this.OnHouseLiked;
		HousingManager.Instance.OnHouseUnliked += this.OnHouseUnliked;
	}

	// Token: 0x060036E1 RID: 14049 RVA: 0x0018041C File Offset: 0x0017E61C
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ReportBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnReportBtnClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.JoinBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnJoinBtnClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnCloseBtnClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.LikeBtn.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnLikeBtnClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.UnlikeBtn.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnUnlikeBtnClick));
		HousingManager.Instance.OnHouseLiked -= this.OnHouseLiked;
		HousingManager.Instance.OnHouseUnliked -= this.OnHouseUnliked;
	}

	// Token: 0x060036E2 RID: 14050 RVA: 0x0018054A File Offset: 0x0017E74A
	private void OnJoinBtnClick(GameObject go)
	{
		AEC.getInstance().sendRequest(new RequestHouseJoin(this.data));
	}

	// Token: 0x060036E3 RID: 14051 RVA: 0x00180561 File Offset: 0x0017E761
	private void OnReportBtnClick(GameObject go)
	{
		UICharReport.Show(this.data.OwnerName, string.Format("HousingReport: HouseID: {0} OwnerID {1}", this.data.HouseID, this.data.OwnerID), 1, 0);
	}

	// Token: 0x060036E4 RID: 14052 RVA: 0x001805A0 File Offset: 0x0017E7A0
	private void OnHouseLiked(int houseID)
	{
		if (this.data.HouseID != houseID)
		{
			return;
		}
		this.LikeBtn.gameObject.SetActive(false);
		this.UnlikeBtn.gameObject.SetActive(true);
		this.publicHouseChooser.LikedHouse(houseID);
		if (Entities.Instance.me.Level < 10)
		{
			MessageBox.Show("House Liked!", "This house has been added to your likes. This like will contribute towards this house's total once you reach level 10.", null);
			return;
		}
		Notification.ShowText("House Liked!", 3f);
	}

	// Token: 0x060036E5 RID: 14053 RVA: 0x0018061D File Offset: 0x0017E81D
	private void OnHouseUnliked(int houseID)
	{
		if (this.data.HouseID != houseID)
		{
			return;
		}
		this.LikeBtn.gameObject.SetActive(true);
		this.UnlikeBtn.gameObject.SetActive(false);
		this.publicHouseChooser.UnlikedHouse(houseID);
	}

	// Token: 0x060036E6 RID: 14054 RVA: 0x0018065C File Offset: 0x0017E85C
	private void OnLikeBtnClick(GameObject go)
	{
		RequestHouseCommand r = new RequestHouseCommand(Com.CmdHousing.HouseLike, this.data.HouseID, 0, 0, 0);
		AEC.getInstance().sendRequest(r);
	}

	// Token: 0x060036E7 RID: 14055 RVA: 0x0018068C File Offset: 0x0017E88C
	private void OnUnlikeBtnClick(GameObject go)
	{
		RequestHouseCommand r = new RequestHouseCommand(Com.CmdHousing.HouseUnlike, this.data.HouseID, 0, 0, 0);
		AEC.getInstance().sendRequest(r);
	}

	// Token: 0x060036E8 RID: 14056 RVA: 0x001806BA File Offset: 0x0017E8BA
	private void OnCloseBtnClick(GameObject go)
	{
		this.publicHouseChooser.CloseDetail();
	}

	// Token: 0x040034AF RID: 13487
	public UILabel HouseTitle;

	// Token: 0x040034B0 RID: 13488
	public UILabel MapName;

	// Token: 0x040034B1 RID: 13489
	public UILabel OwnerName;

	// Token: 0x040034B2 RID: 13490
	public UILabel Players;

	// Token: 0x040034B3 RID: 13491
	public UIButton CloseBtn;

	// Token: 0x040034B4 RID: 13492
	public UIButton JoinBtn;

	// Token: 0x040034B5 RID: 13493
	public UIButton ReportBtn;

	// Token: 0x040034B6 RID: 13494
	public UIButton LikeBtn;

	// Token: 0x040034B7 RID: 13495
	public UIButton UnlikeBtn;

	// Token: 0x040034B8 RID: 13496
	public UILabel ModHouseID;

	// Token: 0x040034B9 RID: 13497
	public UILabel ModOwnerID;

	// Token: 0x040034BA RID: 13498
	public UITexture backgroundTex;

	// Token: 0x040034BB RID: 13499
	private HouseData data;

	// Token: 0x040034BC RID: 13500
	private UIPublicHouseChooser publicHouseChooser;
}
