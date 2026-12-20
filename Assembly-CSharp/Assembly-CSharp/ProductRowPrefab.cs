using System;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000038 RID: 56
public class ProductRowPrefab : MonoBehaviour
{
	// Token: 0x06000184 RID: 388 RVA: 0x0000C2CE File Offset: 0x0000A4CE
	private void Awake()
	{
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000C2D0 File Offset: 0x0000A4D0
	public void OnLogBtnClick()
	{
		this._logScroller.Log(this._product.ToString());
	}

	// Token: 0x06000186 RID: 390 RVA: 0x0000C2E8 File Offset: 0x0000A4E8
	public void OnPurchaseBtnClick()
	{
		this._parentScript.MakePurchase(this._product);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000C2FC File Offset: 0x0000A4FC
	public void Initialize(PurchasePage parentScript, LogScroller logScroller, Product product)
	{
		this._parentScript = parentScript;
		this._logScroller = logScroller;
		this._product = product;
		this._titleText.text = product.Title;
		this._productIdText.text = product.ProductID;
		this._buyBtn.transform.GetChild(0).GetComponent<Text>().text = product.Price;
		this.SetThumb(product.ProductID, product.ImageURI);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000C373 File Offset: 0x0000A573
	private void SetThumb(string productId, string url)
	{
		base.StartCoroutine(Utility.GetTexture(productId, url, delegate(Texture texture)
		{
			this._thumbImg.texture = texture;
		}));
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000C38F File Offset: 0x0000A58F
	private void LogText(string text)
	{
		this._logScroller.Log(text);
	}

	// Token: 0x0400013F RID: 319
	[SerializeField]
	private RawImage _thumbImg;

	// Token: 0x04000140 RID: 320
	[SerializeField]
	private Text _titleText;

	// Token: 0x04000141 RID: 321
	[SerializeField]
	private Text _productIdText;

	// Token: 0x04000142 RID: 322
	[SerializeField]
	private GameObject _buyBtn;

	// Token: 0x04000143 RID: 323
	private Product _product;

	// Token: 0x04000144 RID: 324
	private LogScroller _logScroller;

	// Token: 0x04000145 RID: 325
	private PurchasePage _parentScript;
}
