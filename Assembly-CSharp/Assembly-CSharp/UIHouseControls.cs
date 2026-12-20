using System;
using Assets.Scripts.Housing;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x02000675 RID: 1653
public class UIHouseControls : MonoBehaviour
{
	// Token: 0x06002C83 RID: 11395 RVA: 0x0011AA15 File Offset: 0x00118C15
	private void Start()
	{
	}

	// Token: 0x06002C84 RID: 11396 RVA: 0x0011AA18 File Offset: 0x00118C18
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnInv.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnInventoryClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnEdit.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnEditClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnFinishEdit.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnFinishEditClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.BtnSave.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnSaveClicked));
		UIEventListener uieventListener5 = UIEventListener.Get(this.BtnExit.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnExitClicked));
		HousingManager.Instance.OnHouseRoleUpdate += this.OnHouseRoleUpdate;
		HousingManager.Instance.OnHouseBuildDataRecieved += this.OnHouseBuildDataRecieved;
		HousingManager.Instance.OnEditModeChanged += this.OnEditModeChanged;
	}

	// Token: 0x06002C85 RID: 11397 RVA: 0x0011AB5C File Offset: 0x00118D5C
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnInv.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnInventoryClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnEdit.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnEditClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnFinishEdit.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnFinishEditClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.BtnSave.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnSaveClicked));
		UIEventListener uieventListener5 = UIEventListener.Get(this.BtnExit.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnExitClicked));
		HousingManager.Instance.OnHouseRoleUpdate -= this.OnHouseRoleUpdate;
		HousingManager.Instance.OnHouseBuildDataRecieved -= this.OnHouseBuildDataRecieved;
		HousingManager.Instance.OnEditModeChanged -= this.OnEditModeChanged;
	}

	// Token: 0x06002C86 RID: 11398 RVA: 0x0011ACA0 File Offset: 0x00118EA0
	public void HideControls()
	{
		this.BtnExit.transform.parent.gameObject.SetActive(false);
		this.BtnInv.transform.parent.gameObject.SetActive(false);
		this.BtnEdit.transform.parent.gameObject.SetActive(false);
		this.BtnSave.transform.parent.gameObject.SetActive(false);
		this.BtnFinishEdit.transform.parent.gameObject.SetActive(false);
		this.Grid.Reposition();
	}

	// Token: 0x06002C87 RID: 11399 RVA: 0x0011AD3F File Offset: 0x00118F3F
	private void OnEditModeChanged(bool isEditing)
	{
		this.refresh();
	}

	// Token: 0x06002C88 RID: 11400 RVA: 0x0011AD47 File Offset: 0x00118F47
	private void OnHouseBuildDataRecieved(ComHouseBuildData buildData)
	{
		this.refresh();
	}

	// Token: 0x06002C89 RID: 11401 RVA: 0x0011AD4F File Offset: 0x00118F4F
	private void OnHouseRoleUpdate(HouseRole role)
	{
		this.refresh();
	}

	// Token: 0x06002C8A RID: 11402 RVA: 0x0011AD58 File Offset: 0x00118F58
	private void refresh()
	{
		this.HideControls();
		if (HousingManager.Instance.houseInstance == null)
		{
			return;
		}
		bool active = HousingManager.Instance.houseInstance.IsOwner(Entities.Instance.me);
		bool isEditing = HousingManager.Instance.houseInstance.IsEditing;
		this.BtnExit.transform.parent.gameObject.SetActive(true);
		this.BtnSave.transform.parent.gameObject.SetActive(active);
		if (HousingManager.Instance.houseInstance.IsBuilder(Entities.Instance.me))
		{
			this.BtnEdit.transform.parent.gameObject.SetActive(!isEditing);
			this.BtnFinishEdit.transform.parent.gameObject.SetActive(isEditing);
			if (HousingManager.Instance.houseInstance.CanUseInventory())
			{
				this.BtnInv.transform.parent.gameObject.SetActive(true);
			}
			else
			{
				this.BtnInv.transform.parent.gameObject.SetActive(false);
			}
		}
		this.Grid.Reposition();
	}

	// Token: 0x06002C8B RID: 11403 RVA: 0x0011AE89 File Offset: 0x00119089
	public void OnInventoryClicked(GameObject obj)
	{
		UIHouseItemList.Show(HousingManager.Instance.houseInstance.BuildData.BuildInventory, true);
	}

	// Token: 0x06002C8C RID: 11404 RVA: 0x0011AEA5 File Offset: 0x001190A5
	public void OnEditClicked(GameObject obj)
	{
		HousingManager.Instance.HandleEditModeChanged(true);
	}

	// Token: 0x06002C8D RID: 11405 RVA: 0x0011AEB2 File Offset: 0x001190B2
	public void OnFinishEditClicked(GameObject obj)
	{
		HousingManager.Instance.HandleEditModeChanged(false);
	}

	// Token: 0x06002C8E RID: 11406 RVA: 0x0011AEBF File Offset: 0x001190BF
	public void OnSaveClicked(GameObject obj)
	{
		HousingManager.Instance.houseInstance.RequestSave();
	}

	// Token: 0x06002C8F RID: 11407 RVA: 0x0011AED0 File Offset: 0x001190D0
	public void OnSettingsClicked(GameObject obj)
	{
	}

	// Token: 0x06002C90 RID: 11408 RVA: 0x0011AED2 File Offset: 0x001190D2
	public void OnAdminClicked(GameObject obj)
	{
	}

	// Token: 0x06002C91 RID: 11409 RVA: 0x0011AED4 File Offset: 0x001190D4
	public void OnExitClicked(GameObject obj)
	{
		HousingManager.Instance.houseInstance.RequestExit();
	}

	// Token: 0x06002C92 RID: 11410 RVA: 0x0011AEE5 File Offset: 0x001190E5
	private void Update()
	{
	}

	// Token: 0x04002A83 RID: 10883
	private static UIHouseControls instance;

	// Token: 0x04002A84 RID: 10884
	public UIWidget ScaledWidget;

	// Token: 0x04002A85 RID: 10885
	public UIButton BtnInv;

	// Token: 0x04002A86 RID: 10886
	public UIButton BtnEdit;

	// Token: 0x04002A87 RID: 10887
	public UIButton BtnFinishEdit;

	// Token: 0x04002A88 RID: 10888
	public UIButton BtnSave;

	// Token: 0x04002A89 RID: 10889
	public UIButton BtnSettings;

	// Token: 0x04002A8A RID: 10890
	public UIButton BtnAdmin;

	// Token: 0x04002A8B RID: 10891
	public UIButton BtnExit;

	// Token: 0x04002A8C RID: 10892
	public UIGrid Grid;
}
