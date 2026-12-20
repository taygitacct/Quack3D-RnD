using System;
using UnityEngine;

// Token: 0x02000602 RID: 1538
public class ProductButton : MonoBehaviour
{
	// Token: 0x140000CB RID: 203
	// (add) Token: 0x060026EC RID: 9964 RVA: 0x000E5D4C File Offset: 0x000E3F4C
	// (remove) Token: 0x060026ED RID: 9965 RVA: 0x000E5D84 File Offset: 0x000E3F84
	public event Action<ProductButton> Clicked;

	// Token: 0x140000CC RID: 204
	// (add) Token: 0x060026EE RID: 9966 RVA: 0x000E5DBC File Offset: 0x000E3FBC
	// (remove) Token: 0x060026EF RID: 9967 RVA: 0x000E5DF4 File Offset: 0x000E3FF4
	public event Action<ProductButton> Removed;

	// Token: 0x1700047E RID: 1150
	// (get) Token: 0x060026F0 RID: 9968 RVA: 0x000E5E29 File Offset: 0x000E4029
	public string Title
	{
		get
		{
			return Products.ProductPackages[this.ProductID].Title;
		}
	}

	// Token: 0x1700047F RID: 1151
	// (get) Token: 0x060026F1 RID: 9969 RVA: 0x000E5E40 File Offset: 0x000E4040
	public bool IsOwned
	{
		get
		{
			if (Session.MyPlayerData != null)
			{
				return Session.MyPlayerData.OwnsProduct(Products.ProductPackages[this.ProductID]);
			}
			return Session.Account.OwnsProduct(Products.ProductPackages[this.ProductID]);
		}
	}

	// Token: 0x060026F2 RID: 9970 RVA: 0x000E5E7E File Offset: 0x000E407E
	public void SetPrice(string price)
	{
		if (this.IsOwned)
		{
			this.txtPrice.text = "Owned";
			this.btnBuy.isEnabled = false;
			return;
		}
		this.txtPrice.text = price;
	}

	// Token: 0x060026F3 RID: 9971 RVA: 0x000E5EB4 File Offset: 0x000E40B4
	public void Init()
	{
		if (!Products.ProductPackages[this.ProductID].IsDCPackage)
		{
			if (Products.ProductPackages[this.ProductID].HasBadge)
			{
				bool flag;
				if (Session.MyPlayerData != null)
				{
					flag = (Session.MyPlayerData != null && Session.MyPlayerData.CheckBitFlag("iu0", 6) && !Session.MyPlayerData.OwnsProduct(Products.ProductPackages[ProductID.COLLECTORS_GUARDIAN]));
				}
				else
				{
					flag = (Session.Account != null && Session.Account.CheckBitFlag("iu0", 6) && !Session.Account.OwnsProduct(Products.ProductPackages[ProductID.COLLECTORS_GUARDIAN]));
				}
				if (this.ProductID == ProductID.COLLECTORS_GUARDIAN)
				{
					base.gameObject.SetActive(!flag);
				}
				else if (this.ProductID == ProductID.COLLECTOR_UPGRADE)
				{
					base.gameObject.SetActive(flag);
				}
				bool flag2 = Session.MyPlayerData != null && Session.MyPlayerData.OwnsProduct(Products.ProductPackages[ProductID.SPECIAL_EVENT_COLLECTION]) && !Session.MyPlayerData.OwnsProduct(Products.ProductPackages[ProductID.VIP_SPECIAL_EVENT_COLLECTION]);
				if (this.ProductID == ProductID.VIP_SPECIAL_EVENT_COLLECTION)
				{
					base.gameObject.SetActive(!flag2);
				}
				else if (this.ProductID == ProductID.VIP_SPECIAL_EVENT_UPGRADE)
				{
					base.gameObject.SetActive(flag2);
				}
				if (this.IsOwned)
				{
					this.txtPrice.text = "Owned";
					this.btnBuy.isEnabled = false;
					if (this.Offer != null)
					{
						this.Offer.SetActive(false);
					}
					base.transform.SetAsLastSibling();
				}
				else if (this.ProductID == ProductID.ADVENTURERS_PACK)
				{
					ProductOffer productOffer = null;
					if (Session.MyPlayerData != null && Session.MyPlayerData.ProductOffers.ContainsKey(ProductID.ADVENTURERS_PACK))
					{
						productOffer = Session.MyPlayerData.ProductOffers[ProductID.ADVENTURERS_PACK];
					}
					bool flag3 = productOffer != null && productOffer.ExpireUTC > GameTime.ServerTime;
					base.gameObject.SetActive(flag3);
					if (flag3)
					{
						float time = (float)(productOffer.ExpireUTC - GameTime.ServerTime).TotalSeconds;
						base.Invoke("Hide", time);
						base.GetComponentInChildren<CountdownTimer>().SetTime(time);
					}
				}
				if ((this.ProductID == ProductID.SPECIAL_EVENT_COLLECTION || this.ProductID == ProductID.VIP_SPECIAL_EVENT_COLLECTION || this.ProductID == ProductID.VIP_SPECIAL_EVENT_UPGRADE) && (Products.ProductPackages[this.ProductID].startDate > DateTime.UtcNow || Products.ProductPackages[this.ProductID].endDate < DateTime.UtcNow))
				{
					this.Hide();
				}
			}
			return;
		}
		if (Session.Account.IsDcPromotion)
		{
			this.Offer.SetActive(true);
			this.txtPrice.transform.localPosition = new Vector3(144f, 34f, 0f);
			return;
		}
		this.Offer.SetActive(false);
		this.txtPrice.transform.localPosition = new Vector3(144f, 46f, 0f);
	}

	// Token: 0x060026F4 RID: 9972 RVA: 0x000E61BE File Offset: 0x000E43BE
	public void Refresh()
	{
		base.CancelInvoke();
		this.Init();
	}

	// Token: 0x060026F5 RID: 9973 RVA: 0x000E61CC File Offset: 0x000E43CC
	private void Hide()
	{
		base.gameObject.SetActive(false);
		if (this.Removed != null)
		{
			this.Removed(this);
		}
	}

	// Token: 0x060026F6 RID: 9974 RVA: 0x000E61EE File Offset: 0x000E43EE
	public void OnClick()
	{
		if (this.Clicked != null)
		{
			this.Clicked(this);
		}
	}

	// Token: 0x060026F7 RID: 9975 RVA: 0x000E6204 File Offset: 0x000E4404
	public void OnDestroy()
	{
		base.CancelInvoke();
	}

	// Token: 0x040024DB RID: 9435
	public ProductID ProductID;

	// Token: 0x040024DC RID: 9436
	public UILabel txtPrice;

	// Token: 0x040024DD RID: 9437
	public UIButton btnBuy;

	// Token: 0x040024DE RID: 9438
	public GameObject Offer;
}
