using System;
using UnityEngine;

// Token: 0x02000621 RID: 1569
public class ConfirmationSpend : ModalWindow
{
	// Token: 0x17000487 RID: 1159
	// (get) Token: 0x06002815 RID: 10261 RVA: 0x000EBF50 File Offset: 0x000EA150
	public static ConfirmationSpend Instance
	{
		get
		{
			if (ConfirmationSpend.mInstance == null)
			{
				ConfirmationSpend.mInstance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("ConfirmationSpend"), UIManager.Instance.transform).GetComponent<ConfirmationSpend>();
				ConfirmationSpend.mInstance.name = "ConfirmationSpend";
				ConfirmationSpend.mInstance.Init();
			}
			return ConfirmationSpend.mInstance;
		}
	}

	// Token: 0x06002816 RID: 10262 RVA: 0x000EBFAC File Offset: 0x000EA1AC
	private void Awake()
	{
		ConfirmationSpend.mInstance = this;
		UIEventListener uieventListener = UIEventListener.Get(this.BtnAction.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onYesClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
	}

	// Token: 0x06002817 RID: 10263 RVA: 0x000EC021 File Offset: 0x000EA221
	private void OnDestroy()
	{
		ConfirmationSpend.mInstance = null;
	}

	// Token: 0x06002818 RID: 10264 RVA: 0x000EC02C File Offset: 0x000EA22C
	protected void ShowConfirmationSpend(string title, string message, string icon, int cost, int balance, string action, Action<bool> callback, ShopItem item, bool isCollection)
	{
		this.Title.text = title;
		this.Message.text = "[000000]" + message + "[-]";
		this.lblCost.text = cost.ToString("n0");
		UISprite uisprite = this.icon;
		this.sprMyCoin.spriteName = icon;
		uisprite.spriteName = icon;
		this.lblMyGems.text = balance.ToString("n0");
		this.lblButton.text = action;
		this.callback = callback;
		if (isCollection)
		{
			this.DragonSprite.SetActive(false);
			this.CollectionSprite.SetActive(true);
		}
		if (item == null || item.TokenID <= 0)
		{
			return;
		}
		Item item2 = Items.Get(item.TokenID);
		string text = (item2 != null) ? item2.IconFg : null;
		if (!string.IsNullOrEmpty(text))
		{
			this.ClassIconOverlayCost.spriteName = text;
			this.ClassIconOverlayCurrent.spriteName = text;
			this.ClassIconOverlayCost.gameObject.SetActive(true);
			this.ClassIconOverlayCurrent.gameObject.SetActive(true);
			return;
		}
		this.ClassIconOverlayCost.gameObject.SetActive(false);
		this.ClassIconOverlayCurrent.gameObject.SetActive(false);
	}

	// Token: 0x06002819 RID: 10265 RVA: 0x000EC166 File Offset: 0x000EA366
	protected void onYesClick(GameObject go)
	{
		this.callback(true);
		this.Close();
	}

	// Token: 0x0600281A RID: 10266 RVA: 0x000EC17A File Offset: 0x000EA37A
	protected void onCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x0600281B RID: 10267 RVA: 0x000EC182 File Offset: 0x000EA382
	protected override void Close()
	{
		this.callback = null;
		base.Close();
	}

	// Token: 0x0600281C RID: 10268 RVA: 0x000EC194 File Offset: 0x000EA394
	public static void Show(string title, string message, string currency, int cost, string action, Action<bool> callback, bool isCollection = false)
	{
		string text = (currency == "Gold") ? "Coin" : "DragonGem";
		int num = (currency == "Gold") ? Session.MyPlayerData.Gold : Session.MyPlayerData.MC;
		if (currency != "Gold" && num < cost)
		{
			ConfirmationSpend.Instance.ShowConfirmationSpend("Insufficient funds!", "Would you like to purchase more DCs?", text, cost, num, "Buy DCs", delegate(bool isYes)
			{
				UIIAPStore.Show(true);
			}, null, isCollection);
			return;
		}
		ConfirmationSpend.Instance.ShowConfirmationSpend(title, message, text, cost, num, action, callback, null, isCollection);
	}

	// Token: 0x0600281D RID: 10269 RVA: 0x000EC248 File Offset: 0x000EA448
	public static void ConfirmBuy(ShopItem item, Action<bool> callback, string extraMessage = "", bool isCollection = false)
	{
		int balance;
		if (item.TokenID > 0)
		{
			balance = Session.MyPlayerData.GetItemCount(item.TokenID);
		}
		else
		{
			balance = (item.IsMC ? Session.MyPlayerData.MC : Session.MyPlayerData.Gold);
		}
		string text = string.Concat(new string[]
		{
			"[",
			Item.GetRarityColor(item.Rarity, false),
			"]",
			item.Name,
			"[-]"
		});
		string text2 = (item.CurrencyCost * item.Qty).ToString() + " " + item.CurrencyString;
		string message = string.Concat(new string[]
		{
			"Purchase ",
			text,
			" for ",
			text2,
			"? ",
			extraMessage
		});
		ConfirmationSpend.Instance.ShowConfirmationSpend("Confirm", message, item.CurrencyIcon, item.CurrencyCost, balance, "Buy", callback, item, isCollection);
	}

	// Token: 0x040025F2 RID: 9714
	protected static ConfirmationSpend mInstance;

	// Token: 0x040025F3 RID: 9715
	protected Action<bool> callback;

	// Token: 0x040025F4 RID: 9716
	public UILabel Title;

	// Token: 0x040025F5 RID: 9717
	public UILabel Message;

	// Token: 0x040025F6 RID: 9718
	public UIButton BtnAction;

	// Token: 0x040025F7 RID: 9719
	public UIButton BtnClose;

	// Token: 0x040025F8 RID: 9720
	public UISprite icon;

	// Token: 0x040025F9 RID: 9721
	public UISprite sprMyCoin;

	// Token: 0x040025FA RID: 9722
	public UILabel lblCost;

	// Token: 0x040025FB RID: 9723
	public UILabel lblMyGems;

	// Token: 0x040025FC RID: 9724
	public UILabel lblButton;

	// Token: 0x040025FD RID: 9725
	public UISprite ClassIconOverlayCost;

	// Token: 0x040025FE RID: 9726
	public UISprite ClassIconOverlayCurrent;

	// Token: 0x040025FF RID: 9727
	public GameObject DragonSprite;

	// Token: 0x04002600 RID: 9728
	public GameObject CollectionSprite;
}
