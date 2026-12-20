using System;
using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200003E RID: 62
public class PurchasePage : MonoBehaviour
{
	// Token: 0x060001B3 RID: 435 RVA: 0x0000CC18 File Offset: 0x0000AE18
	private void Awake()
	{
		this._logScroller = base.transform.root.GetComponent<UIState>().logScroller;
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000CC35 File Offset: 0x0000AE35
	public void CheckReady()
	{
		this.LogText("Checking Ready");
		FBGamingServices.OnIAPReady(delegate(IIAPReadyResult result)
		{
			if (result.Error == null && result.ResultDictionary != null)
			{
				this._loadProductsBtn.interactable = true;
				this._loadPurchasesBtn.interactable = true;
				this.LogText("IAP Ready");
				return;
			}
			this.LogText("ERR: IAP not ready" + result.Error.ToString());
		});
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000CC54 File Offset: 0x0000AE54
	public void ConsumePurchase(Purchase purchase, Action<bool> callback)
	{
		this.LogText("Consuming " + purchase.PurchaseToken + " : " + purchase.ProductID);
		callback(true);
		FBGamingServices.ConsumePurchase(purchase.PurchaseToken, delegate(IConsumePurchaseResult result)
		{
			if (result.Error == null && result.ResultDictionary != null)
			{
				this.LogText("Consumed purchase " + purchase.PurchaseToken + " : " + purchase.ProductID);
				callback(true);
				return;
			}
			this.LogText(string.Format("ERR: Failed to consume purchase {0} : {1}\n{2}", purchase.PurchaseToken, purchase.ProductID, result.Error.ToString()));
			callback(false);
		});
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000CCD0 File Offset: 0x0000AED0
	public void LoadProducts()
	{
		this.LogText("Loading Products");
		foreach (object obj in this._productScrollTransform)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		FBGamingServices.GetCatalog(delegate(ICatalogResult result)
		{
			if (result.Error == null && result.ResultDictionary != null)
			{
				this._products = result.Products;
				this.LogText(string.Format("Got {0} products", result.Products.Count));
				using (IEnumerator<Product> enumerator2 = this._products.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Product product = enumerator2.Current;
						UnityEngine.Object.Instantiate<GameObject>(this._productRowPrefab, this._productScrollTransform).GetComponent<ProductRowPrefab>().Initialize(this, this._logScroller, product);
					}
					return;
				}
			}
			this.LogText(string.Format("ERR: Failed to get products\n{0}", result.Error));
		});
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000CD48 File Offset: 0x0000AF48
	public void LoadPurchases()
	{
		this.LogText("Loading Purchases");
		foreach (object obj in this._purchaseScrollTransform)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		FBGamingServices.GetPurchases(delegate(IPurchasesResult result)
		{
			if (result.Error == null && result.ResultDictionary != null)
			{
				this.LogText(string.Format("Got {0} purchases", result.Purchases.Count));
				using (IEnumerator<Purchase> enumerator2 = result.Purchases.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Purchase purchase = enumerator2.Current;
						this.AddPurchase(purchase, false);
					}
					return;
				}
			}
			this.LogText("ERR: Failed to get purchases\n" + result.Error);
		});
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000CDC0 File Offset: 0x0000AFC0
	public void MakePurchase(Product product)
	{
		this.LogText("Purchasing " + product.ProductID);
		FBGamingServices.Purchase(product.ProductID, delegate(IPurchaseResult result)
		{
			if (result.Error == null && result.ResultDictionary != null)
			{
				this.LogText(string.Format("Purchased {0} | {1}", result.Purchase.ProductID, result.Purchase.PurchaseToken));
				this.AddPurchase(result.Purchase, true);
				return;
			}
			if (result.Cancelled)
			{
				this.LogText("Cancelled purchase");
				return;
			}
			this.LogText(string.Format("ERR: Failed to purchase {0}\n{1}", product.ProductID, result.Error.ToString()));
		}, "");
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000CE20 File Offset: 0x0000B020
	public void ToggleShowConsumedClicked(bool show)
	{
		foreach (object obj in this._purchaseScrollTransform)
		{
			((Transform)obj).gameObject.SetActive(show);
		}
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000CE7C File Offset: 0x0000B07C
	private void AddPurchase(Purchase purchase, bool setToTop)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._purchaseRowPrefab, this._purchaseScrollTransform);
		gameObject.GetComponent<PurchaseRowPrefab>().Initialize(this, this._logScroller, purchase);
		if (setToTop)
		{
			gameObject.transform.SetSiblingIndex(0);
		}
	}

	// Token: 0x060001BB RID: 443 RVA: 0x0000CEBD File Offset: 0x0000B0BD
	private void LogText(string text)
	{
		this._logScroller.Log(text);
	}

	// Token: 0x04000161 RID: 353
	[SerializeField]
	private Button _loadProductsBtn;

	// Token: 0x04000162 RID: 354
	[SerializeField]
	private Button _loadPurchasesBtn;

	// Token: 0x04000163 RID: 355
	[SerializeField]
	private GameObject _productRowPrefab;

	// Token: 0x04000164 RID: 356
	[SerializeField]
	private Transform _productScrollTransform;

	// Token: 0x04000165 RID: 357
	[SerializeField]
	private GameObject _purchaseRowPrefab;

	// Token: 0x04000166 RID: 358
	[SerializeField]
	private Transform _purchaseScrollTransform;

	// Token: 0x04000167 RID: 359
	private LogScroller _logScroller;

	// Token: 0x04000168 RID: 360
	private IList<Product> _products = new List<Product>();
}
