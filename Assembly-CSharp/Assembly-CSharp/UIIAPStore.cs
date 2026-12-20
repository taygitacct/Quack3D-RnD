using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.IAPStore;
using GameAnalyticsSDK;
using UnityEngine;

// Token: 0x0200067D RID: 1661
public class UIIAPStore : UIFullscreenWindow
{
	// Token: 0x06002D15 RID: 11541 RVA: 0x0011E160 File Offset: 0x0011C360
	public static void Show(bool showDCPage = false)
	{
		if (UIIAPStore.instance == null)
		{
			UIWindow.ClearWindows();
			UIIAPStore.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/IAPStoreUI"), UIManager.Instance.transform).GetComponent<UIIAPStore>();
			BusyDialog.Show("Initializing Store", false);
			if (showDCPage)
			{
				UIIAPStore.instance.DCTab.startsActive = true;
				UIIAPStore.instance.BundlesTab.startsActive = false;
			}
			UIIAPStore.instance.Init();
		}
	}

	// Token: 0x06002D16 RID: 11542 RVA: 0x0011E1DC File Offset: 0x0011C3DC
	protected override void Init()
	{
		base.Init();
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		foreach (ProductButton productButton in this.ProductButtons)
		{
			productButton.Clicked += this.OnProductClicked;
			productButton.Removed += this.OnProductRemoved;
		}
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.CurrencyUpdated += this.OnCurrencyUpdated;
			Session.MyPlayerData.DataSynced += this.OnDataSync;
		}
		IAPStore.OnInitComplete = (Action)Delegate.Combine(IAPStore.OnInitComplete, new Action(this.OnStoreInit));
		IAPStore.OnPurchaseSuccess = (Action<ITransaction>)Delegate.Combine(IAPStore.OnPurchaseSuccess, new Action<ITransaction>(this.OnPurchaseSuccess));
		IAPStore.OnValidateSuccess = (Action<string>)Delegate.Combine(IAPStore.OnValidateSuccess, new Action<string>(this.OnValidateSuccess));
		IAPStore.OnValidateFailed = (Action)Delegate.Combine(IAPStore.OnValidateFailed, new Action(this.OnValidateFailed));
		IAPStore.OnConsumeSuccess = (Action<ProductDetail, IAPDataSync>)Delegate.Combine(IAPStore.OnConsumeSuccess, new Action<ProductDetail, IAPDataSync>(this.OnConsumption));
		IAPStore.OnPurchaseFailed = (Action<string>)Delegate.Combine(IAPStore.OnPurchaseFailed, new Action<string>(this.OnPurchaseFailed));
		IAPStore.OnPurchaseCancelled = (Action<string>)Delegate.Combine(IAPStore.OnPurchaseCancelled, new Action<string>(this.OnPurchaseFailed));
		IAPStore.OnConsumeFailed = (Action<string>)Delegate.Combine(IAPStore.OnConsumeFailed, new Action<string>(this.OnPurchaseFailed));
		IAPStore.OnRestoreFailed = (Action<string>)Delegate.Combine(IAPStore.OnRestoreFailed, new Action<string>(this.OnRestoreFinished));
		IAPStore.OnRestoreFinished = (Action<string>)Delegate.Combine(IAPStore.OnRestoreFinished, new Action<string>(this.OnRestoreFinished));
		IAPStore.Init();
		this.OnCurrencyUpdated();
		this.scrollViewBundles.transform.parent.gameObject.SetActive(true);
		this.scrollViewDC.transform.parent.gameObject.SetActive(true);
		foreach (ProductButton productButton2 in this.ProductButtons)
		{
			productButton2.Init();
		}
		this.gridBundles.Reposition();
		this.scrollViewBundles.ResetPosition();
		this.gridDC.Reposition();
		this.scrollViewDC.ResetPosition();
	}

	// Token: 0x06002D17 RID: 11543 RVA: 0x0011E4A4 File Offset: 0x0011C6A4
	private void OnProductRemoved(ProductButton productButton)
	{
		this.gridBundles.Reposition();
		this.scrollViewBundles.ResetPosition();
	}

	// Token: 0x06002D18 RID: 11544 RVA: 0x0011E4BC File Offset: 0x0011C6BC
	private void OnPurchaseConfirmed(ProductButton productButton)
	{
		BusyDialog.Show("Purchasing " + productButton.Title, false);
		this.dataSyncComplete = false;
		IAPStore.PurchaseProduct(Products.ProductPackages[productButton.ProductID]);
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x0011E4F0 File Offset: 0x0011C6F0
	private void OnProductClicked(ProductButton productButton)
	{
		if (Main.IsPTR)
		{
			MessageBox.Show("PURCHASE FAILED", "Payment is not currently enabled on PTR.", null);
			return;
		}
		if (Session.IsGuest)
		{
			UIAccountCreate.Instance.ShowConvertGuest("", "", false);
			return;
		}
		if (productButton.ProductID == ProductID.COLLECTORS_GUARDIAN || productButton.ProductID == ProductID.COLLECTOR_UPGRADE)
		{
			Confirmation.Show("Purchase", "Would you like to purchase this product? It applies to all current and future characters tied to this account!", delegate(bool choseYes)
			{
				if (choseYes)
				{
					this.OnPurchaseConfirmed(productButton);
				}
			}, false, true, false);
			return;
		}
		if (productButton.ProductID == ProductID.GUARDIAN || productButton.ProductID == ProductID.ADVENTURERS_PACK)
		{
			Confirmation.Show("Purchase", "Would you like to purchase this product? It applies to \"" + Session.Account.SelectedCharacter.name + "\" only! The Dragon Crystals are applied to the account.", delegate(bool choseYes)
			{
				if (choseYes)
				{
					this.OnPurchaseConfirmed(productButton);
				}
			}, false, true, false);
			return;
		}
		this.OnPurchaseConfirmed(productButton);
	}

	// Token: 0x06002D1A RID: 11546 RVA: 0x0011E5E5 File Offset: 0x0011C7E5
	public virtual void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06002D1B RID: 11547 RVA: 0x0011E5F0 File Offset: 0x0011C7F0
	private void OnCurrencyUpdated()
	{
		if (Session.MyPlayerData != null)
		{
			this.lblMC.text = Session.MyPlayerData.MC.ToString("n0");
			return;
		}
		this.lblMC.text = Session.Account.MicroCurrency.ToString("n0");
	}

	// Token: 0x06002D1C RID: 11548 RVA: 0x0011E643 File Offset: 0x0011C843
	public void OnStoreInit()
	{
		this.UpdateProductPrice();
		BusyDialog.Close();
	}

	// Token: 0x06002D1D RID: 11549 RVA: 0x0011E650 File Offset: 0x0011C850
	public void UpdateProductPrice()
	{
		foreach (ProductButton productButton in this.ProductButtons)
		{
			string localizedPriceString = IAPStore.GetLocalizedPriceString(Products.ProductPackages[productButton.ProductID].StoreProductID);
			if (!string.IsNullOrEmpty(localizedPriceString))
			{
				productButton.SetPrice(localizedPriceString);
			}
		}
	}

	// Token: 0x06002D1E RID: 11550 RVA: 0x0011E6C8 File Offset: 0x0011C8C8
	public void OnPurchaseSuccess(ITransaction t)
	{
		BusyDialog.Close();
		Debug.Log("OnPurchaseSuccess");
	}

	// Token: 0x06002D1F RID: 11551 RVA: 0x0011E6D9 File Offset: 0x0011C8D9
	public void OnValidateSuccess(string productID)
	{
		BusyDialog.Close();
		Debug.Log("OnValidateSuccess");
	}

	// Token: 0x06002D20 RID: 11552 RVA: 0x0011E6EA File Offset: 0x0011C8EA
	public void OnValidateFailed()
	{
		BusyDialog.Close();
	}

	// Token: 0x06002D21 RID: 11553 RVA: 0x0011E6F1 File Offset: 0x0011C8F1
	public void OnPurchaseFailed(string message)
	{
		BusyDialog.Close();
		MessageBox.Show("Purchase Failed", message, null);
	}

	// Token: 0x06002D22 RID: 11554 RVA: 0x0011E704 File Offset: 0x0011C904
	public void OnConsumption(ProductDetail productDetail, IAPDataSync data)
	{
		GameAnalytics.NewBusinessEvent("USD", (int)productDetail.DollarPrice * 100, productDetail.Type, productDetail.StoreProductID, "");
		if (Session.MyPlayerData != null)
		{
			if (!this.dataSyncComplete)
			{
				base.StartCoroutine("ResyncTimeout");
				return;
			}
		}
		else if (data != null)
		{
			Session.Account.iu0 = data.iu0;
			Session.Account.iu1 = data.iu1;
			Session.Account.MicroCurrency = data.DCs;
			if (data.GuardianCharIDs != null)
			{
				foreach (int key in data.GuardianCharIDs)
				{
					Session.Account.chars[key].IsGuardian = true;
				}
			}
			if (!Util.BitGet(Session.Account.iu0, 6))
			{
				Debug.LogError("Guardian was not given to character yet");
				Debug.LogError(string.Format("Data.iu0 is {0}", data.iu0));
			}
			this.OnDataSync();
		}
	}

	// Token: 0x06002D23 RID: 11555 RVA: 0x0011E828 File Offset: 0x0011CA28
	public void OnRestoreFinished(string message)
	{
		MessageBox.Show("Restore Purchases", "Finished Restoring Purchases", null);
	}

	// Token: 0x06002D24 RID: 11556 RVA: 0x0011E83C File Offset: 0x0011CA3C
	public void OnDataSync()
	{
		this.dataSyncComplete = true;
		this.isSyncing = false;
		base.StopCoroutine("ResyncTimeout");
		BusyDialog.Close();
		MessageBox.Show("Purchase Successful", "Congratulations! Your order was successful and the package has been added to your account.", null);
		this.OnCurrencyUpdated();
		foreach (ProductButton productButton in this.ProductButtons)
		{
			productButton.Refresh();
		}
		this.gridBundles.Reposition();
		this.scrollViewBundles.ResetPosition();
	}

	// Token: 0x06002D25 RID: 11557 RVA: 0x0011E8D8 File Offset: 0x0011CAD8
	protected override void Destroy()
	{
		foreach (ProductButton productButton in this.ProductButtons)
		{
			productButton.Clicked -= this.OnProductClicked;
			productButton.Removed -= this.OnProductRemoved;
		}
		IAPStore.OnInitComplete = (Action)Delegate.Remove(IAPStore.OnInitComplete, new Action(this.OnStoreInit));
		IAPStore.OnPurchaseSuccess = (Action<ITransaction>)Delegate.Remove(IAPStore.OnPurchaseSuccess, new Action<ITransaction>(this.OnPurchaseSuccess));
		IAPStore.OnValidateSuccess = (Action<string>)Delegate.Remove(IAPStore.OnValidateSuccess, new Action<string>(this.OnValidateSuccess));
		IAPStore.OnValidateFailed = (Action)Delegate.Remove(IAPStore.OnValidateFailed, new Action(this.OnValidateFailed));
		IAPStore.OnConsumeSuccess = (Action<ProductDetail, IAPDataSync>)Delegate.Remove(IAPStore.OnConsumeSuccess, new Action<ProductDetail, IAPDataSync>(this.OnConsumption));
		IAPStore.OnPurchaseFailed = (Action<string>)Delegate.Remove(IAPStore.OnPurchaseFailed, new Action<string>(this.OnPurchaseFailed));
		IAPStore.OnPurchaseCancelled = (Action<string>)Delegate.Remove(IAPStore.OnPurchaseCancelled, new Action<string>(this.OnPurchaseFailed));
		IAPStore.OnConsumeFailed = (Action<string>)Delegate.Remove(IAPStore.OnConsumeFailed, new Action<string>(this.OnPurchaseFailed));
		IAPStore.OnRestoreFailed = (Action<string>)Delegate.Remove(IAPStore.OnRestoreFailed, new Action<string>(this.OnRestoreFinished));
		IAPStore.OnRestoreFinished = (Action<string>)Delegate.Remove(IAPStore.OnRestoreFinished, new Action<string>(this.OnRestoreFinished));
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.CurrencyUpdated -= this.OnCurrencyUpdated;
			Session.MyPlayerData.DataSynced -= this.OnDataSync;
		}
		base.Destroy();
		UIIAPStore.instance = null;
	}

	// Token: 0x06002D26 RID: 11558 RVA: 0x0011EAC8 File Offset: 0x0011CCC8
	private IEnumerator ResyncTimeout()
	{
		BusyDialog.Show("Validating Purchase", false);
		this.isSyncing = true;
		yield return new WaitForSeconds(10f);
		if (this.isSyncing)
		{
			BusyDialog.Close();
			MessageBox.Show("Timeout", "Purchase was successful, but the server timed out.  Please re-login now to get your items.", "", delegate()
			{
				Game.Instance.Logout();
			});
		}
		yield break;
	}

	// Token: 0x04002B03 RID: 11011
	public UIScrollView scrollViewDC;

	// Token: 0x04002B04 RID: 11012
	public UIScrollView scrollViewBundles;

	// Token: 0x04002B05 RID: 11013
	public UIGrid gridDC;

	// Token: 0x04002B06 RID: 11014
	public UIGrid gridBundles;

	// Token: 0x04002B07 RID: 11015
	public UIButton btnClose;

	// Token: 0x04002B08 RID: 11016
	public UILabel lblMC;

	// Token: 0x04002B09 RID: 11017
	public List<ProductButton> ProductButtons;

	// Token: 0x04002B0A RID: 11018
	public UIToggle DCTab;

	// Token: 0x04002B0B RID: 11019
	public UIToggle BundlesTab;

	// Token: 0x04002B0C RID: 11020
	private static UIIAPStore instance;

	// Token: 0x04002B0D RID: 11021
	private bool isSyncing;

	// Token: 0x04002B0E RID: 11022
	private bool dataSyncComplete;
}
