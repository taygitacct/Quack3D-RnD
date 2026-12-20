using System;
using Assets.Scripts.IAPStore;
using UnityEngine;

// Token: 0x0200037D RID: 893
public static class IAPStore
{
	// Token: 0x06001E52 RID: 7762 RVA: 0x000BC3DC File Offset: 0x000BA5DC
	static IAPStore()
	{
		if (!IAPStore.IsInitialized)
		{
			IAPStore.Strategy = new GameObject("IAP").AddComponent<StrategySteam>();
			BillingStrategy strategy = IAPStore.Strategy;
			strategy.OnInitSuccess = (Action)Delegate.Combine(strategy.OnInitSuccess, new Action(IAPStore.OnInitSuccess));
			BillingStrategy strategy2 = IAPStore.Strategy;
			strategy2.OnInitFailed = (Action)Delegate.Combine(strategy2.OnInitFailed, new Action(IAPStore.OnInitFailed));
			BillingStrategy strategy3 = IAPStore.Strategy;
			strategy3.OnRequestProductFailed = (Action<string>)Delegate.Combine(strategy3.OnRequestProductFailed, new Action<string>(IAPStore.ProductsReceivedFailed));
			BillingStrategy strategy4 = IAPStore.Strategy;
			strategy4.OnValidateFailed = (Action)Delegate.Combine(strategy4.OnValidateFailed, new Action(IAPStore.ValidateFailed));
			BillingStrategy strategy5 = IAPStore.Strategy;
			strategy5.OnValidateSuccess = (Action<string>)Delegate.Combine(strategy5.OnValidateSuccess, new Action<string>(IAPStore.ValidateSuccess));
			BillingStrategy strategy6 = IAPStore.Strategy;
			strategy6.OnPurchaseSuccess = (Action<ITransaction>)Delegate.Combine(strategy6.OnPurchaseSuccess, new Action<ITransaction>(IAPStore.PurchaseSuccess));
			BillingStrategy strategy7 = IAPStore.Strategy;
			strategy7.OnPurchaseCancelled = (Action)Delegate.Combine(strategy7.OnPurchaseCancelled, new Action(IAPStore.PurchaseCancelled));
			IAPStore.Strategy.PurchaseFailed += IAPStore.PurchaseFailed;
			BillingStrategy strategy8 = IAPStore.Strategy;
			strategy8.OnConsumeFailed = (Action)Delegate.Combine(strategy8.OnConsumeFailed, new Action(IAPStore.ConsumeFailed));
			BillingStrategy strategy9 = IAPStore.Strategy;
			strategy9.OnConsumeSuccess = (Action<ITransaction, IAPDataSync>)Delegate.Combine(strategy9.OnConsumeSuccess, new Action<ITransaction, IAPDataSync>(IAPStore.ConsumeSuccess));
			BillingStrategy strategy10 = IAPStore.Strategy;
			strategy10.OnRestoreFinished = (Action)Delegate.Combine(strategy10.OnRestoreFinished, new Action(IAPStore.RestoreFinished));
			BillingStrategy strategy11 = IAPStore.Strategy;
			strategy11.OnRestoreFailed = (Action)Delegate.Combine(strategy11.OnRestoreFailed, new Action(IAPStore.RestoreFailed));
		}
	}

	// Token: 0x06001E53 RID: 7763 RVA: 0x000BC5BF File Offset: 0x000BA7BF
	public static void Init()
	{
		if (!IAPStore.IsInitialized)
		{
			IAPStore.Strategy.Init();
			IAPStore.IsInitialized = true;
			return;
		}
		IAPStore.OnInitSuccess();
	}

	// Token: 0x06001E54 RID: 7764 RVA: 0x000BC5DE File Offset: 0x000BA7DE
	public static string GetLocalizedPriceString(string productID)
	{
		return IAPStore.Strategy.GetLocalizedPriceString(productID);
	}

	// Token: 0x06001E55 RID: 7765 RVA: 0x000BC5EB File Offset: 0x000BA7EB
	public static decimal GetLocalizedPrice(string productID)
	{
		return IAPStore.Strategy.GetLocalizedPrice(productID);
	}

	// Token: 0x06001E56 RID: 7766 RVA: 0x000BC5F8 File Offset: 0x000BA7F8
	public static string GetISOCurrencyCode(string productID)
	{
		return IAPStore.Strategy.GetISOCurrencyCode(productID);
	}

	// Token: 0x06001E57 RID: 7767 RVA: 0x000BC605 File Offset: 0x000BA805
	public static void OnInitSuccess()
	{
		Debug.Log("Store Init Success Retrieving product Info");
		IAPStore.IsInitialized = true;
		if (IAPStore.OnInitComplete != null)
		{
			IAPStore.OnInitComplete();
		}
	}

	// Token: 0x06001E58 RID: 7768 RVA: 0x000BC628 File Offset: 0x000BA828
	public static void OnInitFailed()
	{
		Debug.Log("Store Init Failed");
	}

	// Token: 0x06001E59 RID: 7769 RVA: 0x000BC634 File Offset: 0x000BA834
	public static void PurchaseProduct(ProductDetail product)
	{
		IAPStore.currentProduct = product;
		IAPStore.Strategy.PurchaseProduct(product);
	}

	// Token: 0x06001E5A RID: 7770 RVA: 0x000BC647 File Offset: 0x000BA847
	public static void ProductsReceivedFailed(string message)
	{
		Debug.Log("Failed to receive products. " + message);
	}

	// Token: 0x06001E5B RID: 7771 RVA: 0x000BC659 File Offset: 0x000BA859
	public static void ValidateFailed()
	{
		if (IAPStore.OnValidateFailed != null)
		{
			IAPStore.OnValidateFailed();
		}
	}

	// Token: 0x06001E5C RID: 7772 RVA: 0x000BC66C File Offset: 0x000BA86C
	public static void ValidateSuccess(string productID)
	{
		if (IAPStore.OnValidateSuccess != null)
		{
			IAPStore.OnValidateSuccess(productID);
		}
	}

	// Token: 0x06001E5D RID: 7773 RVA: 0x000BC680 File Offset: 0x000BA880
	public static void ConsumeProduct(string productID)
	{
		IAPStore.Strategy.ConsumeProduct(productID);
	}

	// Token: 0x06001E5E RID: 7774 RVA: 0x000BC68D File Offset: 0x000BA88D
	public static void PurchaseSuccess(ITransaction transaction)
	{
		Debug.Log("Success:  Purchased Product: " + transaction.GetProductID());
		if (IAPStore.OnPurchaseSuccess != null)
		{
			IAPStore.OnPurchaseSuccess(transaction);
		}
	}

	// Token: 0x06001E5F RID: 7775 RVA: 0x000BC6B6 File Offset: 0x000BA8B6
	public static void PurchaseCancelled()
	{
		Debug.Log("Purchase Cancelled");
		if (IAPStore.OnPurchaseCancelled != null)
		{
			IAPStore.OnPurchaseCancelled("Purchase was cancelled by user.");
		}
	}

	// Token: 0x06001E60 RID: 7776 RVA: 0x000BC6D8 File Offset: 0x000BA8D8
	public static void PurchaseFailed(string msg)
	{
		Debug.Log("Purchase Failed - custom");
		if (IAPStore.OnPurchaseFailed != null)
		{
			IAPStore.OnPurchaseFailed(msg);
		}
	}

	// Token: 0x06001E61 RID: 7777 RVA: 0x000BC6F6 File Offset: 0x000BA8F6
	public static void ConsumeFailed()
	{
		Debug.Log("Consume Failed");
		if (IAPStore.OnConsumeFailed != null)
		{
			IAPStore.OnConsumeFailed("Failed to consume purchase.");
		}
	}

	// Token: 0x06001E62 RID: 7778 RVA: 0x000BC718 File Offset: 0x000BA918
	public static void ConsumeSuccess(ITransaction t, IAPDataSync data)
	{
		if (IAPStore.OnConsumeSuccess != null)
		{
			IAPStore.OnConsumeSuccess(IAPStore.currentProduct, data);
		}
	}

	// Token: 0x06001E63 RID: 7779 RVA: 0x000BC731 File Offset: 0x000BA931
	public static void RestoreFinished()
	{
		Debug.Log("Restore Finished");
		if (IAPStore.OnRestoreFinished != null)
		{
			IAPStore.OnRestoreFinished("Finished restoring purchases.");
		}
	}

	// Token: 0x06001E64 RID: 7780 RVA: 0x000BC753 File Offset: 0x000BA953
	public static void RestoreFailed()
	{
		Debug.Log("Restore Failed");
		if (IAPStore.OnRestoreFinished != null)
		{
			IAPStore.OnRestoreFinished("Failed to restore purchases.");
		}
	}

	// Token: 0x04001782 RID: 6018
	private static BillingStrategy Strategy;

	// Token: 0x04001783 RID: 6019
	public static bool IsInitialized;

	// Token: 0x04001784 RID: 6020
	public static Action OnInitComplete;

	// Token: 0x04001785 RID: 6021
	public static Action<ITransaction> OnPurchaseSuccess;

	// Token: 0x04001786 RID: 6022
	public static Action<ProductDetail, IAPDataSync> OnConsumeSuccess;

	// Token: 0x04001787 RID: 6023
	public static Action<string> OnValidateSuccess;

	// Token: 0x04001788 RID: 6024
	public static Action OnValidateFailed;

	// Token: 0x04001789 RID: 6025
	public static Action<string> OnPurchaseFailed;

	// Token: 0x0400178A RID: 6026
	public static Action<string> OnPurchaseCancelled;

	// Token: 0x0400178B RID: 6027
	public static Action<string> OnConsumeFailed;

	// Token: 0x0400178C RID: 6028
	public static Action<string> OnRestoreFailed;

	// Token: 0x0400178D RID: 6029
	public static Action<string> OnRestoreFinished;

	// Token: 0x0400178E RID: 6030
	private static ProductDetail currentProduct;
}
