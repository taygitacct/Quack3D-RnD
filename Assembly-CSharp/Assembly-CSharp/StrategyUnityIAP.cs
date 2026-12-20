using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

// Token: 0x02000390 RID: 912
public class StrategyUnityIAP : BillingStrategy, IStoreListener
{
	// Token: 0x06001E9D RID: 7837 RVA: 0x000BCE06 File Offset: 0x000BB006
	public override void Init()
	{
		this.RequestProductData();
		UnityPurchasing.Initialize(this, this.builder);
	}

	// Token: 0x06001E9E RID: 7838 RVA: 0x000BCE1A File Offset: 0x000BB01A
	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		this.m_StoreController = controller;
		this.m_StoreExtensionProvider = extensions;
		if (this.OnInitSuccess != null)
		{
			this.OnInitSuccess();
		}
	}

	// Token: 0x06001E9F RID: 7839 RVA: 0x000BCE3D File Offset: 0x000BB03D
	public bool IsInitialized()
	{
		return this.m_StoreController != null && this.m_StoreExtensionProvider != null;
	}

	// Token: 0x06001EA0 RID: 7840 RVA: 0x000BCE54 File Offset: 0x000BB054
	public override string GetLocalizedPriceString(string productID)
	{
		if (this.m_StoreController == null)
		{
			return null;
		}
		Product product = (from p in this.m_StoreController.products.all
		where p.definition.id == productID
		select p).FirstOrDefault<Product>();
		if (product != null)
		{
			return product.metadata.localizedPriceString;
		}
		return null;
	}

	// Token: 0x06001EA1 RID: 7841 RVA: 0x000BCEB0 File Offset: 0x000BB0B0
	public override decimal GetLocalizedPrice(string productID)
	{
		if (this.m_StoreController == null)
		{
			return 0m;
		}
		Product product = (from p in this.m_StoreController.products.all
		where p.definition.id == productID
		select p).FirstOrDefault<Product>();
		if (product != null)
		{
			return product.metadata.localizedPrice;
		}
		return 0m;
	}

	// Token: 0x06001EA2 RID: 7842 RVA: 0x000BCF14 File Offset: 0x000BB114
	public override string GetISOCurrencyCode(string productID)
	{
		if (this.m_StoreController == null)
		{
			return null;
		}
		Product product = (from p in this.m_StoreController.products.all
		where p.definition.id == productID
		select p).FirstOrDefault<Product>();
		if (product != null)
		{
			return product.metadata.isoCurrencyCode;
		}
		return null;
	}

	// Token: 0x06001EA3 RID: 7843 RVA: 0x000BCF70 File Offset: 0x000BB170
	public override void RequestProductData()
	{
		StandardPurchasingModule first = StandardPurchasingModule.Instance();
		this.builder = ConfigurationBuilder.Instance(first, Array.Empty<IPurchasingModule>());
		foreach (string id in from p in Products.ProductPackages.Values
		select p.StoreProductID)
		{
			this.builder.AddProduct(id, ProductType.Consumable);
		}
	}

	// Token: 0x06001EA4 RID: 7844 RVA: 0x000BD004 File Offset: 0x000BB204
	public override void ValidatePurchase(ITransaction t)
	{
	}

	// Token: 0x06001EA5 RID: 7845 RVA: 0x000BD008 File Offset: 0x000BB208
	public override void PurchaseProduct(ProductDetail productdetail)
	{
		try
		{
			if (!this.IsInitialized())
			{
				Debug.Log("BuyProductID FAIL. Not initialized.");
				base.OnPurchaseFailed("Store not initialized.");
			}
			else
			{
				Product product = this.m_StoreController.products.WithID(productdetail.StoreProductID);
				if (product == null)
				{
					Debug.Log("BuyProductID: FAIL. product not found");
					base.OnPurchaseFailed("Product not found.");
				}
				else if (this.IsProductPending(product))
				{
					Debug.Log("BuyProductID: FAIL. product pending.. Let's try to complete.");
					base.StartCoroutine(this.ValidateTransaction(product));
				}
				else if (!product.availableToPurchase)
				{
					Debug.Log("BuyProductID: FAIL. product not available for purchase");
					base.OnPurchaseFailed("Product not available for purchase.");
				}
				else
				{
					Debug.Log("Purchasing product asychronously: " + product.definition.id + " " + product.availableToPurchase.ToString());
					this.m_StoreController.InitiatePurchase(product);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			string str = "BuyProductID: FAIL. Exception during purchase. ";
			Exception ex2 = ex;
			Debug.Log(str + ((ex2 != null) ? ex2.ToString() : null));
			base.OnPurchaseFailed("Could not initiate purchase transaction. Error: " + ex.Message);
		}
	}

	// Token: 0x06001EA6 RID: 7846 RVA: 0x000BD130 File Offset: 0x000BB330
	private bool IsProductPending(Product product)
	{
		return StrategyUnityIAP.PendingTransactions.Contains(product.definition.id) && product.hasReceipt;
	}

	// Token: 0x06001EA7 RID: 7847 RVA: 0x000BD151 File Offset: 0x000BB351
	public override void ConsumeProduct(string sku)
	{
		Debug.Log("Consume Product: " + sku);
	}

	// Token: 0x06001EA8 RID: 7848 RVA: 0x000BD164 File Offset: 0x000BB364
	public override void RestoreTransactions()
	{
		Debug.Log("RestoreTransactions - Query inventory and fire purchase events for google platform.");
		try
		{
			this.ValidateTransactions();
			if (this.OnRestoreFinished != null)
			{
				this.OnRestoreFinished();
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			if (this.OnRestoreFailed != null)
			{
				this.OnRestoreFailed();
			}
		}
	}

	// Token: 0x06001EA9 RID: 7849 RVA: 0x000BD1C0 File Offset: 0x000BB3C0
	public void ValidateTransactions()
	{
		if (this.transactions.Count > 0)
		{
			int count = this.transactions.Count;
			for (int i = 0; i < count; i++)
			{
				this.ValidatePurchase(this.transactions[i]);
			}
		}
	}

	// Token: 0x06001EAA RID: 7850 RVA: 0x000BD205 File Offset: 0x000BB405
	public void OnInitializeFailed(InitializationFailureReason error)
	{
		Debug.LogWarning(string.Format("InitializationFailureReason: {0}", error));
		throw new NotImplementedException();
	}

	// Token: 0x06001EAB RID: 7851 RVA: 0x000BD221 File Offset: 0x000BB421
	public void OnInitializeFailed(InitializationFailureReason error, string message)
	{
		Debug.LogWarning(string.Format("InitializationFailureReason: {0}", error));
		Debug.LogWarning("message: " + message);
		throw new NotImplementedException();
	}

	// Token: 0x06001EAC RID: 7852 RVA: 0x000BD24D File Offset: 0x000BB44D
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		base.StartCoroutine(this.ValidateTransaction(e.purchasedProduct));
		StrategyUnityIAP.PendingTransactions.Add(e.purchasedProduct.definition.id);
		return PurchaseProcessingResult.Pending;
	}

	// Token: 0x06001EAD RID: 7853 RVA: 0x000BD27E File Offset: 0x000BB47E
	private IEnumerator ValidateTransaction(Product product)
	{
		string productID = product.definition.id;
		int userID = Session.Account.UserID;
		string strToken = Session.Account.strToken;
		int selectedCharID = Session.Account.SelectedCharID;
		string uri = Main.WebServiceURL + "/Game/ValidateReceipt";
		string value = (string)JObject.Parse(product.receipt)["Payload"];
		WWWForm postForm = new WWWForm();
		postForm.AddField("Platform", "apple");
		postForm.AddField("Receipt", value);
		postForm.AddField("CID", selectedCharID);
		postForm.AddField("UID", userID);
		postForm.AddField("Token", strToken);
		using (UnityWebRequest www = UnityWebRequest.Post(uri, postForm))
		{
			string errorTitle = "Purchase Failed";
			string friendlyMsg = "Failed to Validate Transaction. Please try again or contact support at " + Main.SupportURL;
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, postForm, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				this.OnValidateFailed();
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, postForm, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				this.OnValidateFailed();
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, postForm, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				this.OnValidateFailed();
			}
			else
			{
				friendlyMsg = "Transaction cound not be validated!";
				customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
				try
				{
					APIResponseIAPDataSync apiresponseIAPDataSync = JsonConvert.DeserializeObject<APIResponseIAPDataSync>(www.downloadHandler.text);
					if (apiresponseIAPDataSync.Message == "Success")
					{
						if (this.OnValidateSuccess != null)
						{
							this.OnValidateSuccess(productID);
						}
						if (product.definition.type == ProductType.Consumable)
						{
							if (this.OnConsumeSuccess != null)
							{
								this.OnConsumeSuccess(null, apiresponseIAPDataSync.Data);
							}
							StrategyUnityIAP.PendingTransactions.Remove(product.definition.id);
							this.m_StoreController.ConfirmPendingPurchase(product);
						}
					}
					else
					{
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, apiresponseIAPDataSync.Message, postForm, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
						this.OnValidateFailed();
					}
				}
				catch (Exception ex)
				{
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, postForm, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
					this.OnValidateFailed();
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06001EAE RID: 7854 RVA: 0x000BD294 File Offset: 0x000BB494
	void IStoreListener.OnPurchaseFailed(Product i, PurchaseFailureReason p)
	{
		Debug.LogError("StratefyUnityIAP.OnPurchaseFailed() => " + p.ToString());
		if (p.ToString() != "Unknown")
		{
			base.OnPurchaseFailed("Could not complete transaction. Error Code: " + p.ToString());
		}
	}

	// Token: 0x040017DD RID: 6109
	public const string platform = "apple";

	// Token: 0x040017DE RID: 6110
	private IStoreController m_StoreController;

	// Token: 0x040017DF RID: 6111
	private IExtensionProvider m_StoreExtensionProvider;

	// Token: 0x040017E0 RID: 6112
	private ConfigurationBuilder builder;

	// Token: 0x040017E1 RID: 6113
	private static HashSet<string> PendingTransactions = new HashSet<string>();
}
