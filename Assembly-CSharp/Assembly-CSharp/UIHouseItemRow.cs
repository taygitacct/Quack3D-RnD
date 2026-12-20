using System;
using System.Linq;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x0200067A RID: 1658
public class UIHouseItemRow : MonoBehaviour
{
	// Token: 0x170004B4 RID: 1204
	// (get) Token: 0x06002CDF RID: 11487 RVA: 0x0011CCC6 File Offset: 0x0011AEC6
	public int HouseItemID
	{
		get
		{
			return this.rowData.ID;
		}
	}

	// Token: 0x06002CE0 RID: 11488 RVA: 0x0011CCD3 File Offset: 0x0011AED3
	public void Init(ComHouseItemListData rowData)
	{
		this.rowData = rowData;
		this.refresh();
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002CE1 RID: 11489 RVA: 0x0011CCF0 File Offset: 0x0011AEF0
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.SelectBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSelectBtnClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.ItemRemoveBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnItemRemoveBtnClick));
	}

	// Token: 0x06002CE2 RID: 11490 RVA: 0x0011CD60 File Offset: 0x0011AF60
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.SelectBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSelectBtnClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.ItemRemoveBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnItemRemoveBtnClick));
	}

	// Token: 0x06002CE3 RID: 11491 RVA: 0x0011CDD0 File Offset: 0x0011AFD0
	private void refresh()
	{
		HouseData houseData = HousingManager.Instance.PersonalHouseData[this.rowData.HouseID];
		this.ItemText.text = houseData.Name;
		ServerInfo serverInfo = (from server in ServerInfo.Servers
		where server.ID == houseData.ServerID
		select server).First<ServerInfo>();
		this.ServerName.text = serverInfo.Name;
		if (serverInfo.ID != AEC.getInstance().ServerID)
		{
			this.ItemRemoveBtn.gameObject.SetActive(false);
			this.ServerName.gameObject.SetActive(true);
			return;
		}
		this.ItemRemoveBtn.gameObject.SetActive(true);
		this.ServerName.gameObject.SetActive(false);
	}

	// Token: 0x06002CE4 RID: 11492 RVA: 0x0011CEA0 File Offset: 0x0011B0A0
	private void OnSelectBtnClick(GameObject obj)
	{
		House houseInstance = HousingManager.Instance.houseInstance;
		if (houseInstance != null && houseInstance.houseData.HouseID == this.rowData.HouseID)
		{
			houseInstance.SelectItem(this.rowData.ID);
		}
	}

	// Token: 0x06002CE5 RID: 11493 RVA: 0x0011CEEC File Offset: 0x0011B0EC
	private void OnItemRemoveBtnClick(GameObject obj)
	{
		AEC instance = AEC.getInstance();
		Com.CmdHousing command = Com.CmdHousing.HouseItemForceRemove;
		int id = this.rowData.ID;
		instance.sendRequest(new RequestHouseCommand(command, this.rowData.HouseID, this.rowData.ItemID, id, 0));
	}

	// Token: 0x04002AD7 RID: 10967
	public UILabel ItemText;

	// Token: 0x04002AD8 RID: 10968
	public UILabel ServerName;

	// Token: 0x04002AD9 RID: 10969
	public UIButton SelectBtn;

	// Token: 0x04002ADA RID: 10970
	public UIButton ItemRemoveBtn;

	// Token: 0x04002ADB RID: 10971
	private ComHouseItemListData rowData;
}
