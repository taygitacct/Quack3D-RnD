using System;
using UnityEngine;

// Token: 0x020006C1 RID: 1729
public class UIPromoItem35k : MonoBehaviour
{
	// Token: 0x06003202 RID: 12802 RVA: 0x00160262 File Offset: 0x0015E462
	private void OnDestroy()
	{
		if (Session.MyPlayerData != null)
		{
			Items.OnItemAddedToMap = (Action<Item>)Delegate.Remove(Items.OnItemAddedToMap, new Action<Item>(this.OnItemAdd));
		}
	}

	// Token: 0x06003203 RID: 12803 RVA: 0x0016028C File Offset: 0x0015E48C
	private void OnItemAdd(Item item)
	{
		Item promoItem35kDC = Session.MyPlayerData.PromoItem35kDC;
		if (promoItem35kDC == null || promoItem35kDC.ID != item.ID)
		{
			return;
		}
		this.PromoParent.SetActive(false);
		Session.MyPlayerData.PromoItem35kDC = null;
	}

	// Token: 0x06003204 RID: 12804 RVA: 0x001602D0 File Offset: 0x0015E4D0
	private void Awake()
	{
		if (Session.MyPlayerData == null)
		{
			return;
		}
		Item promoItem35kDC = Session.MyPlayerData.PromoItem35kDC;
		if (promoItem35kDC == null)
		{
			return;
		}
		Items.OnItemAddedToMap = (Action<Item>)Delegate.Combine(Items.OnItemAddedToMap, new Action<Item>(this.OnItemAdd));
		this.PromoParent.SetActive(true);
		this.PromoItemText.text = string.Concat(new string[]
		{
			"Includes '[",
			promoItem35kDC.ChatRarityColor,
			"]",
			promoItem35kDC.Name,
			"[-]'\n",
			promoItem35kDC.GetTypeText()
		});
		this.PromoItemIcon.spriteName = promoItem35kDC.Icon;
	}

	// Token: 0x04002FF5 RID: 12277
	public UILabel PromoItemText;

	// Token: 0x04002FF6 RID: 12278
	public UISprite PromoItemIcon;

	// Token: 0x04002FF7 RID: 12279
	public GameObject PromoParent;
}
