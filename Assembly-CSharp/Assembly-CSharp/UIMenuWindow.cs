using System;
using UnityEngine;

// Token: 0x020006A4 RID: 1700
public abstract class UIMenuWindow : UIStackingWindow
{
	// Token: 0x06002FA1 RID: 12193 RVA: 0x00145E6C File Offset: 0x0014406C
	protected override void Init()
	{
		base.Init();
		if (this.btnClose != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		}
		if (this.btnBack != null)
		{
			UIEventListener uieventListener2 = UIEventListener.Get(this.btnBack.gameObject);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBackClick));
		}
		if (this.btnMCAdd != null)
		{
			UIEventListener uieventListener3 = UIEventListener.Get(this.btnMCAdd.gameObject);
			uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnMCAddClick));
		}
		Session.MyPlayerData.CurrencyUpdated += this.OnCurrencyUpdated;
		if (this.lblGold != null)
		{
			this.lblGold.text = Session.MyPlayerData.Gold.ToString("n0");
		}
		if (this.lblMC != null)
		{
			this.lblMC.text = Session.MyPlayerData.MC.ToString("n0");
		}
	}

	// Token: 0x06002FA2 RID: 12194 RVA: 0x00145FAE File Offset: 0x001441AE
	public virtual void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06002FA3 RID: 12195 RVA: 0x00145FB6 File Offset: 0x001441B6
	public virtual void OnBackClick(GameObject go)
	{
		this.Back();
	}

	// Token: 0x06002FA4 RID: 12196 RVA: 0x00145FBE File Offset: 0x001441BE
	public void OnMCAddClick(GameObject go)
	{
		UIIAPStore.Show(false);
	}

	// Token: 0x06002FA5 RID: 12197 RVA: 0x00145FC8 File Offset: 0x001441C8
	private void OnCurrencyUpdated()
	{
		if (this.lblGold != null)
		{
			this.lblGold.text = Session.MyPlayerData.Gold.ToString("n0");
		}
		if (this.lblMC != null)
		{
			this.lblMC.text = Session.MyPlayerData.MC.ToString("n0");
		}
	}

	// Token: 0x06002FA6 RID: 12198 RVA: 0x0014602F File Offset: 0x0014422F
	protected override void Destroy()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.CurrencyUpdated -= this.OnCurrencyUpdated;
		}
		base.Destroy();
	}

	// Token: 0x04002DB8 RID: 11704
	public UIButton btnClose;

	// Token: 0x04002DB9 RID: 11705
	public UIButton btnBack;

	// Token: 0x04002DBA RID: 11706
	public UIButton btnMCAdd;

	// Token: 0x04002DBB RID: 11707
	public UILabel lblGold;

	// Token: 0x04002DBC RID: 11708
	public UILabel lblMC;
}
