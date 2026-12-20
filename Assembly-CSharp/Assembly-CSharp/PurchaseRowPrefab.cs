using System;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000039 RID: 57
public class PurchaseRowPrefab : MonoBehaviour
{
	// Token: 0x0600018C RID: 396 RVA: 0x0000C3B3 File Offset: 0x0000A5B3
	public string GetPurchaseToken()
	{
		return this._purchase.PurchaseToken;
	}

	// Token: 0x0600018D RID: 397 RVA: 0x0000C3C0 File Offset: 0x0000A5C0
	public void OnLogBtnClick()
	{
		this._logScroller.Log(this._purchase.ToString());
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000C3D8 File Offset: 0x0000A5D8
	public void OnConsumeBtnClick()
	{
		this._parentScript.ConsumePurchase(this._purchase, delegate(bool success)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		});
	}

	// Token: 0x0600018F RID: 399 RVA: 0x0000C3F8 File Offset: 0x0000A5F8
	public void Initialize(PurchasePage parentScript, LogScroller logScroller, Purchase purchase)
	{
		this._parentScript = parentScript;
		this._logScroller = logScroller;
		this._purchase = purchase;
		this._purchaseTokenText.text = purchase.PurchaseToken;
		this._productIdText.text = purchase.ProductID;
		this._purchaseTimeText.text = purchase.PurchaseTime.ToLocalTime().ToString(this.DATE_FORMAT);
		this.SetConsumeBtnData(purchase.IsConsumed);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0000C46F File Offset: 0x0000A66F
	private void SetConsumeBtnData(bool isConsumed)
	{
		this._consumeBtn.GetComponent<Button>().interactable = !isConsumed;
		this._consumeBtn.transform.GetChild(0).GetComponent<Text>().text = (isConsumed ? "Consumed" : "Consume");
	}

	// Token: 0x04000146 RID: 326
	[SerializeField]
	private Text _purchaseTokenText;

	// Token: 0x04000147 RID: 327
	[SerializeField]
	private Text _productIdText;

	// Token: 0x04000148 RID: 328
	[SerializeField]
	private Text _purchaseTimeText;

	// Token: 0x04000149 RID: 329
	[SerializeField]
	private GameObject _consumeBtn;

	// Token: 0x0400014A RID: 330
	private string DATE_FORMAT = "M/d/yyyy hh:mm:ss tt";

	// Token: 0x0400014B RID: 331
	private Purchase _purchase;

	// Token: 0x0400014C RID: 332
	private LogScroller _logScroller;

	// Token: 0x0400014D RID: 333
	private PurchasePage _parentScript;
}
