using System;
using System.Collections;
using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200004E RID: 78
public class FBWindowsPurchaseManager : MonoBehaviour
{
	// Token: 0x0600020B RID: 523 RVA: 0x0000E4A3 File Offset: 0x0000C6A3
	public void GetCatalogButton()
	{
		if (FB.IsLoggedIn)
		{
			this.Logger.DebugLog("GetCatalog");
			FB.GetCatalog(new FacebookDelegate<ICatalogResult>(this.ProcessGetCatalog));
			return;
		}
		this.Logger.DebugWarningLog("Login First");
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0000E4E0 File Offset: 0x0000C6E0
	private void ProcessGetCatalog(ICatalogResult result)
	{
		foreach (object obj in this.CatalogPanelTarnsform)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (FB.IsLoggedIn)
		{
			this.Logger.DebugLog("Processing Catalog");
			if (result.Error != null)
			{
				this.Logger.DebugErrorLog(result.Error);
				return;
			}
			using (IEnumerator<Product> enumerator2 = result.Products.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Product item = enumerator2.Current;
					string text = item.Title + "\n";
					text = text + item.Description + "\n";
					text += item.Price;
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ProductGameObject, this.CatalogPanelTarnsform);
					gameObject.GetComponentInChildren<Text>().text = text;
					gameObject.GetComponentInChildren<Button>().onClick.AddListener(delegate()
					{
						FB.Purchase(item.ProductID, new FacebookDelegate<IPurchaseResult>(this.ProcessPurchase), "FB_PayLoad");
					});
					if (item.ImageURI != "")
					{
						base.StartCoroutine(this.LoadPictureFromUrl(item.ImageURI, gameObject.GetComponentInChildren<RawImage>()));
					}
				}
				return;
			}
		}
		this.Logger.DebugWarningLog("Login First");
	}

	// Token: 0x0600020D RID: 525 RVA: 0x0000E684 File Offset: 0x0000C884
	private IEnumerator LoadPictureFromUrl(string url, RawImage itemImage)
	{
		Texture2D UserPicture = new Texture2D(32, 32);
		WWW www = new WWW(url);
		yield return www;
		www.LoadImageIntoTexture(UserPicture);
		www.Dispose();
		www = null;
		itemImage.texture = UserPicture;
		yield break;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0000E69C File Offset: 0x0000C89C
	private void ProcessPurchase(IPurchaseResult result)
	{
		this.Logger.DebugLog("Purchase result");
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog(result.Error);
		}
		else
		{
			this.Logger.DebugLog("Product Purchased: " + result.Purchase.ProductID);
			this.Logger.DebugLog("----------------------------------");
			this.Logger.DebugLog("ProductID: " + result.Purchase.ProductID);
			this.Logger.DebugLog("IsConsumed: " + result.Purchase.IsConsumed.ToString());
			this.Logger.DebugLog("DeveloperPayload: " + result.Purchase.DeveloperPayload);
			this.Logger.DebugLog("PaymentID: " + result.Purchase.PaymentID);
			this.Logger.DebugLog("PaymentActionType: " + result.Purchase.PaymentActionType);
			this.Logger.DebugLog("PurchasePlatform: " + result.Purchase.PurchasePlatform);
			this.Logger.DebugLog("PurchasePrice.Amount: " + result.Purchase.PurchasePrice.Amount);
			this.Logger.DebugLog("PurchasePrice.Currency: " + result.Purchase.PurchasePrice.Currency);
			this.Logger.DebugLog("PurchaseTime: " + result.Purchase.PurchaseTime.ToString());
			this.Logger.DebugLog("PurchaseToken: " + result.Purchase.PurchaseToken);
			this.Logger.DebugLog("SignedRequest: " + result.Purchase.SignedRequest);
			this.Logger.DebugLog("----------------------------------");
		}
		this.GetPurchases();
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0000E897 File Offset: 0x0000CA97
	public void GetPurchases()
	{
		this.Logger.DebugLog("Getting purchases...");
		FB.GetPurchases(new FacebookDelegate<IPurchasesResult>(this.processPurchases));
	}

	// Token: 0x06000210 RID: 528 RVA: 0x0000E8BC File Offset: 0x0000CABC
	private void processPurchases(IPurchasesResult result)
	{
		foreach (object obj in this.PurchasesPanelTarnsform)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		if (FB.IsLoggedIn)
		{
			this.Logger.DebugLog("Processing Purchases...");
			if (result.Error != null)
			{
				this.Logger.DebugErrorLog(result.Error);
				return;
			}
			if (result.Purchases != null)
			{
				using (IEnumerator<Purchase> enumerator2 = result.Purchases.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Purchase item = enumerator2.Current;
						string text = item.ProductID + "\n";
						text = text + item.PurchasePlatform + "\n";
						text += item.PurchaseToken;
						GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ProductGameObject, this.PurchasesPanelTarnsform);
						gameObject.GetComponentInChildren<Text>().text = text;
						FacebookDelegate<IConsumePurchaseResult> <>9__1;
						gameObject.GetComponentInChildren<Button>().onClick.AddListener(delegate()
						{
							string purchaseToken = item.PurchaseToken;
							FacebookDelegate<IConsumePurchaseResult> callback;
							if ((callback = <>9__1) == null)
							{
								callback = (<>9__1 = delegate(IConsumePurchaseResult consumeResult)
								{
									if (consumeResult.Error != null)
									{
										this.Logger.DebugErrorLog(consumeResult.Error);
									}
									else
									{
										this.Logger.DebugLog("Product consumed correctly! ProductID:" + item.ProductID);
									}
									this.GetPurchases();
								});
							}
							FB.ConsumePurchase(purchaseToken, callback);
						});
					}
					return;
				}
			}
			this.Logger.DebugLog("No purchases");
			return;
		}
		else
		{
			this.Logger.DebugWarningLog("Login First");
		}
	}

	// Token: 0x04000191 RID: 401
	public FBWindowsLogsManager Logger;

	// Token: 0x04000192 RID: 402
	public GameObject ProductGameObject;

	// Token: 0x04000193 RID: 403
	public Transform CatalogPanelTarnsform;

	// Token: 0x04000194 RID: 404
	public Transform PurchasesPanelTarnsform;
}
