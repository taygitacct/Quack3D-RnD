using System;
using System.Linq;
using Assets.Scripts.Game;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x0200067B RID: 1659
public class UIHouseSlot : MonoBehaviour
{
	// Token: 0x06002CE7 RID: 11495 RVA: 0x0011CF36 File Offset: 0x0011B136
	public void Init(HouseData hData, UIHouseChooser hChooser, AssetLoader<Texture2D> imgDownloader)
	{
		this.houseData = hData;
		this.houseChooser = hChooser;
		this.imageDownloader = imgDownloader;
		this.RefreshFromHouseData();
	}

	// Token: 0x06002CE8 RID: 11496 RVA: 0x0011CF54 File Offset: 0x0011B154
	public void RefreshFromHouseData()
	{
		this.HouseName.text = this.houseData.Name;
		switch (this.houseData.Visibility)
		{
		case HouseVisibility.Private:
			this.PublicPrivate.text = "Private";
			break;
		case HouseVisibility.Public:
		{
			ServerInfo serverInfo = (from x in ServerInfo.Servers
			where x.ID == this.houseData.ServerID
			select x).First<ServerInfo>();
			this.PublicPrivate.text = "Public - Server: " + serverInfo.Name;
			break;
		}
		case HouseVisibility.FriendsOnly:
			this.PublicPrivate.text = "Friends Only";
			break;
		case HouseVisibility.GuildOnly:
			this.PublicPrivate.text = "Guild Only";
			break;
		}
		Item item = Items.Get(this.houseData.MapItemID);
		this.MapName.text = item.Name;
		this.SetImage(item);
	}

	// Token: 0x06002CE9 RID: 11497 RVA: 0x0011D031 File Offset: 0x0011B231
	public void SetImage(Item item)
	{
		this.imageDownloader.Get(item.AssetName, item.bundle, delegate(Texture2D tex)
		{
			this.BackgroundTexture.mainTexture = tex;
		}, true);
	}

	// Token: 0x06002CEA RID: 11498 RVA: 0x0011D058 File Offset: 0x0011B258
	private void WrongServerMessage()
	{
		ServerInfo serverInfo = (from x in ServerInfo.Servers
		where x.ID == this.houseData.ServerID
		select x).First<ServerInfo>();
		MessageBox.Show("House is on " + serverInfo.Name + "!", "You cannot edit or join a public house from a different server. Please join " + serverInfo.Name + " if you'd like to enter or make edits!", null);
	}

	// Token: 0x06002CEB RID: 11499 RVA: 0x0011D0B1 File Offset: 0x0011B2B1
	private void OnShowDetailClicked(GameObject go)
	{
		if (this.houseData.Visibility == HouseVisibility.Public && AEC.getInstance().ServerID != this.houseData.ServerID)
		{
			this.WrongServerMessage();
			return;
		}
		UIHouseChooser.Instance.ShowDetail(this.houseData, this);
	}

	// Token: 0x06002CEC RID: 11500 RVA: 0x0011D0F0 File Offset: 0x0011B2F0
	private void OnEnterHouseClicked(GameObject go)
	{
		if (this.houseData.Visibility == HouseVisibility.Public && AEC.getInstance().ServerID != this.houseData.ServerID)
		{
			this.WrongServerMessage();
			return;
		}
		AEC.getInstance().sendRequest(new RequestHouseJoin(this.houseData));
	}

	// Token: 0x06002CED RID: 11501 RVA: 0x0011D13E File Offset: 0x0011B33E
	private void OnHouseUpdate(HouseData hData)
	{
		if (this.houseData == null)
		{
			return;
		}
		if (this.houseData.HouseID != hData.HouseID)
		{
			return;
		}
		this.houseData = hData;
		this.RefreshFromHouseData();
	}

	// Token: 0x06002CEE RID: 11502 RVA: 0x0011D16C File Offset: 0x0011B36C
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ShowDetailBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnShowDetailClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.EnterHouseBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnEnterHouseClicked));
		HousingManager.Instance.OnHouseUpdate += this.OnHouseUpdate;
	}

	// Token: 0x06002CEF RID: 11503 RVA: 0x0011D1F4 File Offset: 0x0011B3F4
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ShowDetailBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnShowDetailClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.EnterHouseBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnEnterHouseClicked));
		HousingManager.Instance.OnHouseUpdate -= this.OnHouseUpdate;
	}

	// Token: 0x04002ADC RID: 10972
	public UILabel HouseName;

	// Token: 0x04002ADD RID: 10973
	public UILabel PublicPrivate;

	// Token: 0x04002ADE RID: 10974
	public UILabel MapName;

	// Token: 0x04002ADF RID: 10975
	public UIButton ShowDetailBtn;

	// Token: 0x04002AE0 RID: 10976
	public UIButton EnterHouseBtn;

	// Token: 0x04002AE1 RID: 10977
	public UITexture BackgroundTexture;

	// Token: 0x04002AE2 RID: 10978
	private HouseData houseData;

	// Token: 0x04002AE3 RID: 10979
	private UIHouseChooser houseChooser;

	// Token: 0x04002AE4 RID: 10980
	private AssetLoader<Texture2D> imageDownloader;
}
