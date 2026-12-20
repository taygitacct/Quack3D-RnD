using System;
using System.Collections.Generic;
using Assets.Scripts.IAPStore;
using UnityEngine;

// Token: 0x0200038E RID: 910
public abstract class BillingStrategy : MonoBehaviour
{
	// Token: 0x140000A0 RID: 160
	// (add) Token: 0x06001E81 RID: 7809 RVA: 0x000BCC00 File Offset: 0x000BAE00
	// (remove) Token: 0x06001E82 RID: 7810 RVA: 0x000BCC38 File Offset: 0x000BAE38
	public event Action<string> PurchaseFailed;

	// Token: 0x06001E83 RID: 7811
	public abstract void Init();

	// Token: 0x06001E84 RID: 7812
	public abstract void RequestProductData();

	// Token: 0x06001E85 RID: 7813
	public abstract void ValidatePurchase(ITransaction t);

	// Token: 0x06001E86 RID: 7814
	public abstract void PurchaseProduct(ProductDetail product);

	// Token: 0x06001E87 RID: 7815
	public abstract void ConsumeProduct(string sku);

	// Token: 0x06001E88 RID: 7816
	public abstract void RestoreTransactions();

	// Token: 0x06001E89 RID: 7817 RVA: 0x000BCC6D File Offset: 0x000BAE6D
	public void OnPurchaseFailed(string message)
	{
		if (this.PurchaseFailed != null)
		{
			this.PurchaseFailed(message);
		}
	}

	// Token: 0x06001E8A RID: 7818
	public abstract string GetLocalizedPriceString(string productID);

	// Token: 0x06001E8B RID: 7819
	public abstract decimal GetLocalizedPrice(string productID);

	// Token: 0x06001E8C RID: 7820
	public abstract string GetISOCurrencyCode(string productID);

	// Token: 0x040017CF RID: 6095
	public List<ITransaction> transactions = new List<ITransaction>();

	// Token: 0x040017D0 RID: 6096
	public Action OnInitSuccess;

	// Token: 0x040017D1 RID: 6097
	public Action OnInitFailed;

	// Token: 0x040017D2 RID: 6098
	public Action<string> OnRequestProductFailed;

	// Token: 0x040017D3 RID: 6099
	public Action OnValidateFailed;

	// Token: 0x040017D4 RID: 6100
	public Action<string> OnValidateSuccess;

	// Token: 0x040017D5 RID: 6101
	public Action<ITransaction> OnPurchaseSuccess;

	// Token: 0x040017D6 RID: 6102
	public Action OnPurchaseCancelled;

	// Token: 0x040017D8 RID: 6104
	public Action OnConsumeFailed;

	// Token: 0x040017D9 RID: 6105
	public Action<ITransaction, IAPDataSync> OnConsumeSuccess;

	// Token: 0x040017DA RID: 6106
	public Action OnRestoreFinished;

	// Token: 0x040017DB RID: 6107
	public Action OnRestoreFailed;
}
