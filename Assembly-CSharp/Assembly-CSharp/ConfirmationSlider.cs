using System;
using System.Linq;
using UnityEngine;

// Token: 0x02000620 RID: 1568
public class ConfirmationSlider : ModalWindow
{
	// Token: 0x17000486 RID: 1158
	// (get) Token: 0x06002805 RID: 10245 RVA: 0x000EB77C File Offset: 0x000E997C
	public static ConfirmationSlider Instance
	{
		get
		{
			if (ConfirmationSlider.mInstance == null)
			{
				ConfirmationSlider.mInstance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("ConfirmationSlider"), UIManager.Instance.transform).GetComponent<ConfirmationSlider>();
				ConfirmationSlider.mInstance.name = "Confirmation";
				ConfirmationSlider.mInstance.Init();
			}
			return ConfirmationSlider.mInstance;
		}
	}

	// Token: 0x06002806 RID: 10246 RVA: 0x000EB7D7 File Offset: 0x000E99D7
	private void Awake()
	{
		ConfirmationSlider.mInstance = this;
	}

	// Token: 0x06002807 RID: 10247 RVA: 0x000EB7E0 File Offset: 0x000E99E0
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnYes.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onYesClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnNo.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onNoClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
		EventDelegate.Add(this.amountInput.onChange, new EventDelegate.Callback(this.OnInputChanged));
	}

	// Token: 0x06002808 RID: 10248 RVA: 0x000EB8A0 File Offset: 0x000E9AA0
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnYes.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onYesClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnNo.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onNoClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
		EventDelegate.Remove(this.amountInput.onChange, new EventDelegate.Callback(this.OnInputChanged));
	}

	// Token: 0x06002809 RID: 10249 RVA: 0x000EB95D File Offset: 0x000E9B5D
	private void OnDestroy()
	{
		ConfirmationSlider.mInstance = null;
	}

	// Token: 0x0600280A RID: 10250 RVA: 0x000EB968 File Offset: 0x000E9B68
	private void ShowConfirmation(string title, string message, string icon, int cost, int balance, int max, ConfirmationSlider.ActionType action, Action<bool, int> callback, ShopItem item)
	{
		this.Title.text = title;
		this.Message.text = message;
		this.callback = callback;
		this.Action = action;
		this.MaxQty = max;
		this.Cost = cost;
		this.slider.numberOfSteps = Math.Clamp(this.MaxQty, 1, 100);
		this.slider.value = 0f;
		this.Balance = balance;
		this.BtnLabel.text = action.ToString();
		UISprite currencySprite = this.CurrencySprite;
		this.sprMyCoin.spriteName = icon;
		currencySprite.spriteName = icon;
		this.lblMyGems.text = balance.ToString("n0");
		this.shopItem = item;
		if (item != null)
		{
			GameObject gameObject = GameObject.Find("TokenShopClassIconOverlay");
			GameObject gameObject2 = GameObject.Find("TokenShopClassIconOverlay2");
			if (gameObject != null && gameObject2 != null)
			{
				if (item.TokenID > 0)
				{
					gameObject.SetActive(true);
					gameObject2.SetActive(true);
					if (!string.IsNullOrEmpty(Items.Get(item.TokenID).IconFg))
					{
						gameObject.GetComponent<UISprite>().spriteName = Items.Get(item.TokenID).IconFg;
						gameObject2.GetComponent<UISprite>().spriteName = Items.Get(item.TokenID).IconFg;
						return;
					}
				}
				else
				{
					gameObject.SetActive(false);
					gameObject2.SetActive(false);
				}
			}
		}
	}

	// Token: 0x0600280B RID: 10251 RVA: 0x000EBAD8 File Offset: 0x000E9CD8
	private void onYesClick(GameObject go)
	{
		if (this.Action == ConfirmationSlider.ActionType.Buy && this.Balance < this.Cost * this.Qty)
		{
			Notification.ShowText("Insufficient funds", 3f);
			return;
		}
		this.callback(true, this.Qty);
		this.Close();
	}

	// Token: 0x0600280C RID: 10252 RVA: 0x000EBB2A File Offset: 0x000E9D2A
	private void onNoClick(GameObject go)
	{
		this.callback(false, 0);
		this.Close();
	}

	// Token: 0x0600280D RID: 10253 RVA: 0x000EBB3F File Offset: 0x000E9D3F
	private void onCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x0600280E RID: 10254 RVA: 0x000EBB47 File Offset: 0x000E9D47
	protected override void Close()
	{
		this.callback = null;
		base.Close();
	}

	// Token: 0x0600280F RID: 10255 RVA: 0x000EBB58 File Offset: 0x000E9D58
	private void OnInputChanged()
	{
		if (!int.TryParse(this.amountInput.value, out this.Qty))
		{
			this.Qty = 0;
		}
		if (this.shopItem.IsUnique)
		{
			this.Qty = Math.Clamp(this.Qty, 0, this.MaxQty);
		}
		this.amountInput.value = this.Qty.ToString();
		this.ignoreSliderChange = true;
		this.slider.value = Mathf.Clamp((float)this.Qty / (float)this.MaxQty, 0f, (float)this.MaxQty);
		this.QtyLabel.text = this.Qty.ToString();
		this.TotalCost = this.Cost * this.Qty;
		this.CostLabel.text = this.TotalCost.ToString("n0");
	}

	// Token: 0x06002810 RID: 10256 RVA: 0x000EBC38 File Offset: 0x000E9E38
	public void SetQty()
	{
		if (this.ignoreSliderChange)
		{
			this.ignoreSliderChange = false;
			return;
		}
		int num = Math.Clamp(this.MaxQty, 0, 100);
		this.Qty = Mathf.RoundToInt((float)(num - 1) * this.slider.value) + 1;
		this.QtyLabel.text = this.Qty.ToString();
		this.TotalCost = this.Cost * this.Qty;
		this.CostLabel.text = this.TotalCost.ToString("n0");
	}

	// Token: 0x06002811 RID: 10257 RVA: 0x000EBCC8 File Offset: 0x000E9EC8
	public static void Show(string title, string message, string currency, int cost, int max, ConfirmationSlider.ActionType action, Action<bool, int> callback)
	{
		string icon = (currency == "Gold") ? "Coin" : "DragonGem";
		int balance = (currency == "Gold") ? Session.MyPlayerData.Gold : Session.MyPlayerData.MC;
		ConfirmationSlider.Instance.ShowConfirmation(title, message, icon, cost, balance, max, action, callback, null);
	}

	// Token: 0x06002812 RID: 10258 RVA: 0x000EBD2C File Offset: 0x000E9F2C
	public static void ConfirmBuy(ShopItem item, ConfirmationSlider.ActionType action, Action<bool, int> callback, string extraMessage = "")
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
		int num;
		if (item.TakesBagSpace)
		{
			if (!Session.MyPlayerData.HasSlotsAvailableInInventory(1))
			{
				num = Mathf.Min(item.MaxStack, (from x in Session.MyPlayerData.items
				where x.ID == item.ID && x.Qty <= item.MaxStack
				select x).Sum((InventoryItem x) => x.MaxStack - x.Qty));
			}
			else
			{
				num = item.MaxStack;
			}
		}
		else
		{
			num = item.MaxStack - Session.MyPlayerData.GetItemCount(item.ID);
		}
		int max = num;
		if (item.IsUnique)
		{
			max = item.MaxStack - Session.MyPlayerData.GetItemCount(item.ID);
		}
		ConfirmationSlider.Instance.ShowConfirmation("Confirm", string.Concat(new string[]
		{
			"How many [",
			item.RarityColorDarkBG,
			"]'",
			item.Name,
			"'[-] would you like to buy?",
			extraMessage
		}), item.CurrencyIcon, item.CurrencyCost, balance, max, action, callback, item);
	}

	// Token: 0x06002813 RID: 10259 RVA: 0x000EBED0 File Offset: 0x000EA0D0
	public static void ConfirmSell(InventoryItem item, ConfirmationSlider.ActionType action, Action<bool, int> callback)
	{
		ConfirmationSlider.Instance.ShowConfirmation("Sell Stack?", string.Concat(new string[]
		{
			"How many [",
			item.RarityColorDarkBG,
			"]'",
			item.Name,
			"'[-] would you like to sell?"
		}), "Coin", item.SellPrice, Session.MyPlayerData.Gold, item.Qty, action, callback, null);
	}

	// Token: 0x040025DB RID: 9691
	private static ConfirmationSlider mInstance;

	// Token: 0x040025DC RID: 9692
	private Action<bool, int> callback;

	// Token: 0x040025DD RID: 9693
	public UILabel Title;

	// Token: 0x040025DE RID: 9694
	public UILabel Message;

	// Token: 0x040025DF RID: 9695
	public UILabel QtyLabel;

	// Token: 0x040025E0 RID: 9696
	public UILabel CostLabel;

	// Token: 0x040025E1 RID: 9697
	public UILabel BtnLabel;

	// Token: 0x040025E2 RID: 9698
	public UILabel lblMyGems;

	// Token: 0x040025E3 RID: 9699
	public UISprite CurrencySprite;

	// Token: 0x040025E4 RID: 9700
	public UISprite sprMyCoin;

	// Token: 0x040025E5 RID: 9701
	public UIButton BtnYes;

	// Token: 0x040025E6 RID: 9702
	public UIButton BtnNo;

	// Token: 0x040025E7 RID: 9703
	public UIButton BtnClose;

	// Token: 0x040025E8 RID: 9704
	public UISlider slider;

	// Token: 0x040025E9 RID: 9705
	public UIInput amountInput;

	// Token: 0x040025EA RID: 9706
	public int Qty;

	// Token: 0x040025EB RID: 9707
	public int MaxQty;

	// Token: 0x040025EC RID: 9708
	public int Cost = 10;

	// Token: 0x040025ED RID: 9709
	public int Balance;

	// Token: 0x040025EE RID: 9710
	public int TotalCost;

	// Token: 0x040025EF RID: 9711
	private ShopItem shopItem;

	// Token: 0x040025F0 RID: 9712
	public ConfirmationSlider.ActionType Action;

	// Token: 0x040025F1 RID: 9713
	private bool ignoreSliderChange;

	// Token: 0x02000BFC RID: 3068
	public enum ActionType
	{
		// Token: 0x040049D5 RID: 18901
		Buy,
		// Token: 0x040049D6 RID: 18902
		Sell
	}
}
