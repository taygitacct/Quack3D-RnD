using System;
using Assets.Scripts.NetworkClient.CommClasses;
using UnityEngine;

// Token: 0x0200061E RID: 1566
public class ConfirmationBuyBagSpace : ModalWindow
{
	// Token: 0x060027EA RID: 10218 RVA: 0x000EABA4 File Offset: 0x000E8DA4
	private void Awake()
	{
		ConfirmationBuyBagSpace.mInstance = this;
	}

	// Token: 0x060027EB RID: 10219 RVA: 0x000EABAC File Offset: 0x000E8DAC
	private void Start()
	{
		Session.MyPlayerData.BagSpaceUpdated += this.onBagSpaceUpdate;
		Session.MyPlayerData.BitFlagUpdated += this.onBitFlagUpdate;
	}

	// Token: 0x060027EC RID: 10220 RVA: 0x000EABDA File Offset: 0x000E8DDA
	private void OnDestroy()
	{
		ConfirmationBuyBagSpace.mInstance = null;
		Session.MyPlayerData.BagSpaceUpdated -= this.onBagSpaceUpdate;
		Session.MyPlayerData.BitFlagUpdated -= this.onBitFlagUpdate;
	}

	// Token: 0x060027ED RID: 10221 RVA: 0x000EAC10 File Offset: 0x000E8E10
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnBundle.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onBundleClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnIndividual.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onIndividualClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
	}

	// Token: 0x060027EE RID: 10222 RVA: 0x000EACB0 File Offset: 0x000E8EB0
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnBundle.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onBundleClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnIndividual.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onIndividualClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
	}

	// Token: 0x060027EF RID: 10223 RVA: 0x000EAD50 File Offset: 0x000E8F50
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.X))
		{
			this.Close();
		}
	}

	// Token: 0x060027F0 RID: 10224 RVA: 0x000EAD6A File Offset: 0x000E8F6A
	private string TrailingS(int count)
	{
		if (count > 1)
		{
			return "s";
		}
		return "";
	}

	// Token: 0x060027F1 RID: 10225 RVA: 0x000EAD7C File Offset: 0x000E8F7C
	protected void ShowConfirmation(BagSpacePurchaseSettings pInfo)
	{
		this.purchaseInfo = pInfo;
		this.LblIndividualCost.text = pInfo.IndividualCost.ToString("N0");
		this.LblBundleAmount.text = "+" + pInfo.SlotsPerBundlePurchase.ToString("N0") + " Bag Slot" + this.TrailingS(pInfo.SlotsPerBundlePurchase);
		this.LblIndividualAmount.text = "+" + pInfo.SlotsPerIndividualPurchase.ToString("N0") + " Bag Slot" + this.TrailingS(pInfo.SlotsPerIndividualPurchase);
		if (pInfo.HasPurchasedBundle)
		{
			this.LblBundleCost.text = pInfo.BundleCost.ToString("N0");
			this.LblBundleCrossedOutCost.transform.parent.gameObject.SetActive(false);
			this.DiscountMessage.SetActive(false);
			this.DCSprite.leftAnchor.target = this.LblBundleCost.transform;
			this.DCSprite.rightAnchor.target = this.LblBundleCost.transform;
		}
		else
		{
			this.LblBundleCrossedOutCost.text = pInfo.BundleCost.ToString("N0");
			this.LblBundleCost.text = pInfo.FirstTimeBundleCost.ToString("N0") + " ";
			this.LblBundleCrossedOutCost.transform.parent.gameObject.SetActive(true);
			this.DCSprite.leftAnchor.target = this.LblBundleCrossedOutCost.transform;
			this.DCSprite.rightAnchor.target = this.LblBundleCrossedOutCost.transform;
			this.DiscountMessage.SetActive(true);
		}
		this.DCSprite.ResetAndUpdateAnchors();
		if (Session.MyPlayerData.PurchasedBagSlots + pInfo.SlotsPerBundlePurchase > pInfo.AdditionalBagSlotLimit)
		{
			this.BundleOffer.SetActive(false);
		}
		else
		{
			this.BundleOffer.SetActive(true);
		}
		if (Session.MyPlayerData.PurchasedBagSlots + pInfo.SlotsPerIndividualPurchase > pInfo.AdditionalBagSlotLimit)
		{
			this.IndividualOffer.SetActive(false);
		}
		else
		{
			this.IndividualOffer.SetActive(true);
		}
		this.CostGrid.Reposition();
	}

	// Token: 0x060027F2 RID: 10226 RVA: 0x000EAFB8 File Offset: 0x000E91B8
	protected void onBitFlagUpdate(string flag, byte index, bool value)
	{
		Badge badge = Badges.Get(this.purchaseInfo.FirstTimePurchaseBadgeID);
		if (badge.BitFlagName == flag && badge.BitFlagIndex == (int)index)
		{
			this.ShowConfirmation(this.purchaseInfo);
		}
	}

	// Token: 0x060027F3 RID: 10227 RVA: 0x000EAFF9 File Offset: 0x000E91F9
	protected void onBagSpaceUpdate(int bagSlotsAdded)
	{
		this.ShowConfirmation(this.purchaseInfo);
	}

	// Token: 0x060027F4 RID: 10228 RVA: 0x000EB008 File Offset: 0x000E9208
	protected void onBundleClick(GameObject go)
	{
		ConfirmationSpend.Show(string.Format("Buy {0} Slot{1}", this.purchaseInfo.SlotsPerBundlePurchase, this.TrailingS(this.purchaseInfo.SlotsPerBundlePurchase)), string.Format("Are you sure you want to buy {0} bag slot{1}?", this.purchaseInfo.SlotsPerBundlePurchase, this.TrailingS(this.purchaseInfo.SlotsPerBundlePurchase)), "DragonGem", this.purchaseInfo.HasPurchasedBundle ? this.purchaseInfo.BundleCost : this.purchaseInfo.FirstTimeBundleCost, "Purchase", delegate(bool wantsToPurchase)
		{
			if (wantsToPurchase)
			{
				Session.MyPlayerData.PurchasedBagSlots += this.purchaseInfo.SlotsPerBundlePurchase;
				if (!this.purchaseInfo.HasPurchasedBundle)
				{
					Session.MyPlayerData.SetBitFlag(this.purchaseInfo.BundleBadge.BitFlagName, (byte)this.purchaseInfo.BundleBadge.BitFlagIndex, true);
				}
				else
				{
					this.ShowConfirmation(this.purchaseInfo);
				}
				AEC.getInstance().sendRequest(new RequestPurchaseBagSpace(true));
			}
		}, false);
	}

	// Token: 0x060027F5 RID: 10229 RVA: 0x000EB0AC File Offset: 0x000E92AC
	protected void onIndividualClick(GameObject go)
	{
		ConfirmationSpend.Show(string.Format("Buy {0} Slot{1}", this.purchaseInfo.SlotsPerIndividualPurchase, this.TrailingS(this.purchaseInfo.SlotsPerIndividualPurchase)), string.Format("Are you sure you want to buy {0} bag slot{1}?", this.purchaseInfo.SlotsPerIndividualPurchase, this.TrailingS(this.purchaseInfo.SlotsPerIndividualPurchase)), "DragonGem", this.purchaseInfo.IndividualCost, "Purchase", delegate(bool wantsToPurchase)
		{
			if (wantsToPurchase)
			{
				Session.MyPlayerData.PurchasedBagSlots += this.purchaseInfo.SlotsPerIndividualPurchase;
				this.ShowConfirmation(this.purchaseInfo);
				AEC.getInstance().sendRequest(new RequestPurchaseBagSpace(false));
			}
		}, false);
	}

	// Token: 0x060027F6 RID: 10230 RVA: 0x000EB136 File Offset: 0x000E9336
	protected void onCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x060027F7 RID: 10231 RVA: 0x000EB13E File Offset: 0x000E933E
	protected override void Close()
	{
		base.Close();
	}

	// Token: 0x060027F8 RID: 10232 RVA: 0x000EB146 File Offset: 0x000E9346
	public static void Show(BagSpacePurchaseSettings pInfo)
	{
		if (ConfirmationBuyBagSpace.mInstance == null)
		{
			ConfirmationBuyBagSpace.mInstance = ConfirmationBuyBagSpace.CreateInstance();
		}
		ConfirmationBuyBagSpace.mInstance.ShowConfirmation(pInfo);
		ConfirmationBuyBagSpace.mInstance.Init();
	}

	// Token: 0x060027F9 RID: 10233 RVA: 0x000EB174 File Offset: 0x000E9374
	private static ConfirmationBuyBagSpace CreateInstance()
	{
		string text = "ConfirmationBagSpace";
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(text), UIManager.Instance.transform);
		gameObject.name = text;
		return gameObject.GetComponent<ConfirmationBuyBagSpace>();
	}

	// Token: 0x040025C1 RID: 9665
	protected static ConfirmationBuyBagSpace mInstance;

	// Token: 0x040025C2 RID: 9666
	public UIButton BtnBundle;

	// Token: 0x040025C3 RID: 9667
	public UIButton BtnIndividual;

	// Token: 0x040025C4 RID: 9668
	public UIButton BtnClose;

	// Token: 0x040025C5 RID: 9669
	public UILabel LblBundleAmount;

	// Token: 0x040025C6 RID: 9670
	public UILabel LblBundleCost;

	// Token: 0x040025C7 RID: 9671
	public UILabel LblBundleCrossedOutCost;

	// Token: 0x040025C8 RID: 9672
	public UILabel LblIndividualAmount;

	// Token: 0x040025C9 RID: 9673
	public UILabel LblIndividualCost;

	// Token: 0x040025CA RID: 9674
	public GameObject DiscountMessage;

	// Token: 0x040025CB RID: 9675
	public GameObject BundleOffer;

	// Token: 0x040025CC RID: 9676
	public GameObject IndividualOffer;

	// Token: 0x040025CD RID: 9677
	public UIGrid CostGrid;

	// Token: 0x040025CE RID: 9678
	public UISprite DCSprite;

	// Token: 0x040025CF RID: 9679
	private BagSpacePurchaseSettings purchaseInfo;

	// Token: 0x02000BFA RID: 3066
	public enum BagSpacePurchaseType
	{
		// Token: 0x040049D0 RID: 18896
		Bundle,
		// Token: 0x040049D1 RID: 18897
		Individual
	}
}
