using System;
using Assets.Scripts.IAPStore;
using Steamworks;
using UnityEngine;

// Token: 0x0200038F RID: 911
public class StrategySteam : BillingStrategy
{
	// Token: 0x06001E8E RID: 7822 RVA: 0x000BCC96 File Offset: 0x000BAE96
	private void Awake()
	{
		StrategySteam.Instance = this;
	}

	// Token: 0x06001E8F RID: 7823 RVA: 0x000BCC9E File Offset: 0x000BAE9E
	public override void ConsumeProduct(string sku)
	{
	}

	// Token: 0x06001E90 RID: 7824 RVA: 0x000BCCA0 File Offset: 0x000BAEA0
	public override void Init()
	{
		if (this.OnInitSuccess != null)
		{
			this.OnInitSuccess();
		}
	}

	// Token: 0x06001E91 RID: 7825 RVA: 0x000BCCB8 File Offset: 0x000BAEB8
	public override void PurchaseProduct(ProductDetail product)
	{
		try
		{
			if (!SteamUtils.IsOverlayEnabled())
			{
				SteamStore.NewTxnResponse.response = new InitTxnR
				{
					error = new InitTxnResponseError
					{
						errorcode = -99,
						errordesc = "Steam overlay is currently disabled. Please enable Steam overlay in your Steam settings to allow purchases."
					}
				};
				this.SteamPurchaseFailed(SteamStore.NewTxnResponse.response.error.errordesc);
			}
			else
			{
				SteamSystem.StartTransaction(product.SteamProductID, Session.Account.UserID, SteamUser.GetSteamID().ToString());
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			SteamStore.NewTxnResponse.response = new InitTxnR
			{
				error = new InitTxnResponseError
				{
					errorcode = -20,
					errordesc = "Code: -20: Steam was not initialized"
				}
			};
			this.SteamPurchaseFailed(SteamStore.NewTxnResponse.response.error.errordesc);
		}
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x000BCDA0 File Offset: 0x000BAFA0
	public override void RequestProductData()
	{
	}

	// Token: 0x06001E93 RID: 7827 RVA: 0x000BCDA2 File Offset: 0x000BAFA2
	public override void RestoreTransactions()
	{
	}

	// Token: 0x06001E94 RID: 7828 RVA: 0x000BCDA4 File Offset: 0x000BAFA4
	public override void ValidatePurchase(ITransaction t)
	{
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x000BCDA6 File Offset: 0x000BAFA6
	public void SteamPurchaseFailed(string response)
	{
		base.OnPurchaseFailed(response);
	}

	// Token: 0x06001E96 RID: 7830 RVA: 0x000BCDAF File Offset: 0x000BAFAF
	public void PurchaseSuccess(ITransaction txn)
	{
		if (this.OnPurchaseSuccess != null)
		{
			this.OnPurchaseSuccess(txn);
		}
	}

	// Token: 0x06001E97 RID: 7831 RVA: 0x000BCDC5 File Offset: 0x000BAFC5
	public void ConsumeSuccess(ITransaction txn, IAPDataSync data)
	{
		if (this.OnConsumeSuccess != null)
		{
			this.OnConsumeSuccess(txn, data);
		}
	}

	// Token: 0x06001E98 RID: 7832 RVA: 0x000BCDDC File Offset: 0x000BAFDC
	public void ConsumeFailed(string msg)
	{
		if (this.OnConsumeFailed != null)
		{
			this.OnConsumeFailed();
		}
	}

	// Token: 0x06001E99 RID: 7833 RVA: 0x000BCDF1 File Offset: 0x000BAFF1
	public override string GetLocalizedPriceString(string productID)
	{
		return null;
	}

	// Token: 0x06001E9A RID: 7834 RVA: 0x000BCDF4 File Offset: 0x000BAFF4
	public override decimal GetLocalizedPrice(string productID)
	{
		return 0m;
	}

	// Token: 0x06001E9B RID: 7835 RVA: 0x000BCDFB File Offset: 0x000BAFFB
	public override string GetISOCurrencyCode(string productID)
	{
		return null;
	}

	// Token: 0x040017DC RID: 6108
	public static StrategySteam Instance;
}
