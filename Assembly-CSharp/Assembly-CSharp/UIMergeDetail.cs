using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006A6 RID: 1702
public class UIMergeDetail : MonoBehaviour
{
	// Token: 0x140000DF RID: 223
	// (add) Token: 0x06002FB8 RID: 12216 RVA: 0x00146740 File Offset: 0x00144940
	// (remove) Token: 0x06002FB9 RID: 12217 RVA: 0x00146774 File Offset: 0x00144974
	public static event Action CraftingCompleted;

	// Token: 0x06002FBA RID: 12218 RVA: 0x001467A8 File Offset: 0x001449A8
	public void LoadMerge(Merge m, int shopID)
	{
		this.Visible = true;
		this.currentShopID = shopID;
		this.merge = m;
		List<MergeItem> list = (from p in this.merge.MergeItems
		orderby p.SortOrder
		select p).ToList<MergeItem>();
		this.MergeListItemTemplate.SetActive(false);
		foreach (UIMergeListItem uimergeListItem in this.mergeItems)
		{
			uimergeListItem.gameObject.SetActive(false);
			UnityEngine.Object.Destroy(uimergeListItem.gameObject);
		}
		this.mergeItems.Clear();
		foreach (MergeItem item in list)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.MergeListItemTemplate);
			gameObject.transform.SetParent(this.tblItems.gameObject.transform, false);
			UIMergeListItem component = gameObject.GetComponent<UIMergeListItem>();
			component.Init(this, item);
			this.mergeItems.Add(component);
		}
		this.SprGuardian.gameObject.SetActive(m.IsGuardian);
		this.SprIcon.spriteName = m.Icon;
		this.lblName.text = string.Concat(new string[]
		{
			"[",
			m.RarityColor,
			"]",
			m.Name,
			"[-]"
		});
		if (m.MaxStack > 1)
		{
			UILabel uilabel = this.lblName;
			uilabel.text = string.Concat(new string[]
			{
				uilabel.text,
				" [",
				m.RarityColor,
				"]x",
				m.Qty.ToString(),
				"[-]"
			});
		}
		this.lblRequirement.gameObject.SetActive(false);
		if (m.IsAvailable() && m.DisplayLevel != m.Level)
		{
			this.lblRequirement.text = "[005900]Craft scaled to Level " + m.DisplayLevel.ToString() + "[-]";
			this.lblRequirement.gameObject.SetActive(true);
		}
		else if (!m.IsAvailable())
		{
			string lockInfo = m.GetLockInfo();
			if (!string.IsNullOrEmpty(lockInfo))
			{
				this.lblRequirement.text = "[ad0000]" + lockInfo + "[-]";
				this.lblRequirement.gameObject.SetActive(true);
			}
		}
		this.lblLevel.text = m.GetTagline(false);
		this.lblStats.gameObject.SetActive(m.HasStats);
		this.lblStats.text = Session.MyPlayerData.GetComparisonStatText(m);
		if (m.HasStats)
		{
			this.InfusionParent.SetActive(true);
			this.lblInfusionCap.text = m.PowerOffset.ToString() + "/" + m.DisplayTimesInfusable.ToString();
		}
		else
		{
			this.InfusionParent.SetActive(false);
		}
		this.lblDesc.text = m.GetDescription();
		if (m.GetCombatPower() > 0)
		{
			this.PowerParent.SetActive(true);
			this.lblPowerNumeric.text = m.GetCombatPower().ToString();
			this.lblPowerText.ResetAndUpdateAnchors();
		}
		else if (m.GetTradeSkillPower() > 0)
		{
			this.PowerParent.SetActive(true);
			this.lblPowerNumeric.text = m.GetTradeSkillPower().ToString();
			this.lblPowerText.ResetAndUpdateAnchors();
		}
		else
		{
			this.PowerParent.SetActive(false);
		}
		this.lblBuyCost.text = this.merge.Cost.ToString();
		this.lblCraftCost.text = this.merge.MergeCost.ToString();
		this.btnPreview.gameObject.SetActive(this.merge.HasPreview);
		if (this.lblTime != null && this.merge != null)
		{
			int num = (int)(this.merge.MergeMinutes * 60f);
			this.lblTime.text = "Craft Time: " + ArtixString.FormatDuration((float)num);
			UILabel uilabel2 = this.lblTime;
			uilabel2.text += "\nSpeed up: ";
			UILabel uilabel3 = this.lblTime;
			uilabel3.text += ((this.merge.IsSpeedUpDisabled || this.merge.CurrencyCost <= 0) ? "Not Available" : ((this.merge.CurrencyCost / 2).ToString() + " " + this.merge.CurrencyString + "[-]"));
		}
		base.CancelInvoke("Tick");
		if (this.merge.TSComplete == null)
		{
			this.TimeBar.gameObject.SetActive(false);
			this.btnCraft.gameObject.SetActive(true);
			if (this.merge.IsCraftOnly)
			{
				this.btnCraft.transform.localPosition = new Vector3(0f, -70f, 0f);
				this.btnBuy.gameObject.SetActive(false);
			}
			else
			{
				this.btnCraft.transform.localPosition = new Vector3(-90f, -70f, 0f);
				this.btnBuy.gameObject.SetActive(true);
			}
		}
		else
		{
			this.TimeBar.gameObject.SetActive(true);
			this.TimeBar.Init(this.merge);
			this.btnCraft.gameObject.SetActive(false);
			this.btnBuy.gameObject.SetActive(false);
			base.InvokeRepeating("Tick", 0f, 1f);
		}
		if (this.merge.IsSpeedUpDisabled)
		{
			this.btnSpeedUp.gameObject.SetActive(false);
		}
		this.tblItems.Reposition();
		this.tblView.Reposition();
		this.scrollView.ResetPosition();
	}

	// Token: 0x170004D1 RID: 1233
	// (get) Token: 0x06002FBB RID: 12219 RVA: 0x00146DF4 File Offset: 0x00144FF4
	// (set) Token: 0x06002FBC RID: 12220 RVA: 0x00146DFC File Offset: 0x00144FFC
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				base.gameObject.SetActive(this.visible);
			}
		}
	}

	// Token: 0x06002FBD RID: 12221 RVA: 0x00146E1F File Offset: 0x0014501F
	public void Hide()
	{
		this.Visible = false;
	}

	// Token: 0x06002FBE RID: 12222 RVA: 0x00146E28 File Offset: 0x00145028
	public void OnPreviewClick()
	{
		UIPreview.Show(this.merge);
	}

	// Token: 0x170004D2 RID: 1234
	// (get) Token: 0x06002FBF RID: 12223 RVA: 0x00146E35 File Offset: 0x00145035
	public int MergeID
	{
		get
		{
			return this.merge.MergeID;
		}
	}

	// Token: 0x06002FC0 RID: 12224 RVA: 0x00146E44 File Offset: 0x00145044
	public void OnCraftClick(GameObject go)
	{
		if (!this.merge.IsMC)
		{
			MessageBox.Show("DATA ERROR", "Item is not eligible for crafting", null);
			return;
		}
		if (this.merge.IsGuardian && !Session.MyPlayerData.IsGuardian())
		{
			Confirmation.Show("Guardian Only", "You need to be a Guardian to use this item, would you like to become a Guardian?", delegate(bool b)
			{
				if (b)
				{
					UIIAPStore.Show(false);
				}
			}, false, true, false);
			return;
		}
		if (!this.merge.IsAvailable())
		{
			string text = this.merge.GetLockInfo();
			if (!string.IsNullOrEmpty(text))
			{
				text = "You do not meet this item's crafting requirements!";
			}
			MessageBox.Show("Cannot Craft Yet", text, null);
			return;
		}
		string text2 = Session.MyPlayerData.CanCraft(this.merge);
		if (!string.IsNullOrEmpty(text2))
		{
			Notification.ShowText(text2, 3f);
			return;
		}
		Game.Instance.SendMergeRequest(this.currentShopID, this.MergeID);
	}

	// Token: 0x06002FC1 RID: 12225 RVA: 0x00146F2C File Offset: 0x0014512C
	public void OnBuyClick(GameObject go)
	{
		if (!this.merge.IsMC)
		{
			MessageBox.Show("Error", "Item is not eligible for crafting!", null);
			return;
		}
		if (this.merge.IsGuardian && !Session.MyPlayerData.IsGuardian())
		{
			Confirmation.Show("Guardian Only", "You need to be a Guardian to use this item, would you like to become a Guardian?", delegate(bool b)
			{
				if (b)
				{
					UIIAPStore.Show(false);
				}
			}, false, true, false);
			return;
		}
		if (!this.merge.IsAvailable())
		{
			string text = this.merge.GetLockInfo();
			if (!string.IsNullOrEmpty(text))
			{
				text = "You do not meet this item's crafting requirements!";
			}
			MessageBox.Show("Cannot Craft Yet", text, null);
			return;
		}
		string text2 = Session.MyPlayerData.CanAddItem(this.merge);
		if (text2 != "")
		{
			Notification.ShowText(text2, 3f);
			return;
		}
		if (Session.MyPlayerData.MC < this.merge.Cost)
		{
			Confirmation.Show("Insufficient Fund", "You do not have sufficient Dragon Crystals to purchase the item. Would you like to buy Dragon Crystals?", new Action<bool>(this.ConfirmationCallbackBuyMC), false, true, false);
			return;
		}
		ConfirmationSpend.Show("Confirm", string.Concat(new string[]
		{
			"Purchase '",
			this.merge.Name,
			"' for ",
			this.merge.Cost.ToString(),
			" Crystals?"
		}), this.merge.CurrencyString, this.merge.Cost, "Buy", delegate(bool b)
		{
			if (b)
			{
				Game.Instance.SendMergeBuyOutRequest(this.currentShopID, this.merge.MergeID);
			}
		}, false);
	}

	// Token: 0x06002FC2 RID: 12226 RVA: 0x001470AC File Offset: 0x001452AC
	private void Tick()
	{
		bool flag = this.merge.MergeMinutes <= 0f || (this.merge.TSComplete.Value - GameTime.ServerTime).TotalSeconds <= 0.0;
		this.btnSpeedUp.gameObject.SetActive(!flag && !this.merge.IsSpeedUpDisabled);
		this.btnClaim.gameObject.SetActive(flag);
		this.lblSpeedUpCost.text = this.Cost.ToString();
		if (flag)
		{
			if (UIMergeDetail.CraftingCompleted != null)
			{
				UIMergeDetail.CraftingCompleted();
			}
			base.CancelInvoke("Tick");
		}
	}

	// Token: 0x06002FC3 RID: 12227 RVA: 0x00147170 File Offset: 0x00145370
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnCraft.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCraftClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnBuy.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBuyClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnSpeedUp.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnSpeedUpClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnClaim.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnClaimClick));
	}

	// Token: 0x06002FC4 RID: 12228 RVA: 0x00147244 File Offset: 0x00145444
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnCraft.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCraftClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnBuy.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBuyClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnSpeedUp.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnSpeedUpClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnClaim.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnClaimClick));
	}

	// Token: 0x06002FC5 RID: 12229 RVA: 0x00147315 File Offset: 0x00145515
	private void ConfirmationCallbackBuyMC(bool confirm)
	{
		if (confirm)
		{
			UIIAPStore.Show(false);
		}
	}

	// Token: 0x06002FC6 RID: 12230 RVA: 0x00147320 File Offset: 0x00145520
	private void OnClaimClick(GameObject go)
	{
		string text = Session.MyPlayerData.CanAddItem(this.merge);
		if (text != "")
		{
			Notification.ShowText(text, 3f);
			return;
		}
		Game.Instance.SendMergeClaimRequest(this.merge.MergeID);
	}

	// Token: 0x06002FC7 RID: 12231 RVA: 0x0014736C File Offset: 0x0014556C
	private void OnSpeedUpClick(GameObject go)
	{
		if (this.merge.IsSpeedUpDisabled)
		{
			Notification.ShowText("No", 3f);
			return;
		}
		if (!this.merge.IsMC)
		{
			MessageBox.Show("DATA ERROR", "Item is not eligible for crafting", null);
			return;
		}
		if (this.merge.MergeMinutes <= 0f)
		{
			return;
		}
		string text = Session.MyPlayerData.CanAddItem(this.merge);
		if (text != "")
		{
			Notification.ShowText(text, 3f);
			return;
		}
		if (Session.MyPlayerData.MC < this.Cost)
		{
			Confirmation.Show("Insufficient Fund", "You do not have sufficient DragonGems to purchase the item. Would you like to buy DragonGems?", new Action<bool>(this.ConfirmationCallbackBuyMC), false, true, false);
			return;
		}
		ConfirmationSpend.Show("Confirm", "Speed up this item for " + this.Cost.ToString() + " Gems?", this.merge.CurrencyString, this.Cost, "Speed up", delegate(bool b)
		{
			if (b)
			{
				Game.Instance.SendMergeSpeedupRequest(this.merge.MergeID);
			}
		}, false);
	}

	// Token: 0x170004D3 RID: 1235
	// (get) Token: 0x06002FC8 RID: 12232 RVA: 0x00147470 File Offset: 0x00145670
	private int Cost
	{
		get
		{
			if (this.merge.MergeMinutes == 0f)
			{
				return 0;
			}
			decimal num = (decimal)(this.merge.TSComplete.Value - GameTime.ServerTime).TotalSeconds / 60m / (decimal)this.merge.MergeMinutes;
			num = Math.Ceiling(num * 10m) / 10m;
			if (num <= 0.1m)
			{
				num = 0.1m;
			}
			else if (num >= 1m)
			{
				num = 1m;
			}
			return (int)Math.Ceiling(Math.Ceiling(this.merge.Cost * 0.5m) * num);
		}
	}

	// Token: 0x04002DCB RID: 11723
	public UIScrollView scrollView;

	// Token: 0x04002DCC RID: 11724
	public UIGrid tblItems;

	// Token: 0x04002DCD RID: 11725
	public UITable tblView;

	// Token: 0x04002DCE RID: 11726
	public UILabel lblName;

	// Token: 0x04002DCF RID: 11727
	public UILabel lblLevel;

	// Token: 0x04002DD0 RID: 11728
	public UILabel lblStats;

	// Token: 0x04002DD1 RID: 11729
	public UILabel lblDesc;

	// Token: 0x04002DD2 RID: 11730
	public UILabel lblBuyCost;

	// Token: 0x04002DD3 RID: 11731
	public UILabel lblTime;

	// Token: 0x04002DD4 RID: 11732
	public UILabel lblCraftCost;

	// Token: 0x04002DD5 RID: 11733
	public UILabel lblSpeedUpCost;

	// Token: 0x04002DD6 RID: 11734
	public UILabel lblRequirement;

	// Token: 0x04002DD7 RID: 11735
	public UILabel lblPowerNumeric;

	// Token: 0x04002DD8 RID: 11736
	public UILabel lblPowerText;

	// Token: 0x04002DD9 RID: 11737
	public UILabel lblInfusionCap;

	// Token: 0x04002DDA RID: 11738
	public UIButton btnCraft;

	// Token: 0x04002DDB RID: 11739
	public UIButton btnBuy;

	// Token: 0x04002DDC RID: 11740
	public UIButton btnPreview;

	// Token: 0x04002DDD RID: 11741
	public UIButton btnClaim;

	// Token: 0x04002DDE RID: 11742
	public UIButton btnSpeedUp;

	// Token: 0x04002DDF RID: 11743
	public Merge merge;

	// Token: 0x04002DE0 RID: 11744
	public UISprite SprIcon;

	// Token: 0x04002DE1 RID: 11745
	public UISprite SprGuardian;

	// Token: 0x04002DE2 RID: 11746
	private List<UIMergeListItem> mergeItems = new List<UIMergeListItem>();

	// Token: 0x04002DE3 RID: 11747
	public GameObject MergeListItemTemplate;

	// Token: 0x04002DE4 RID: 11748
	public GameObject PowerParent;

	// Token: 0x04002DE5 RID: 11749
	public GameObject InfusionParent;

	// Token: 0x04002DE6 RID: 11750
	public UIMergeTimer TimeBar;

	// Token: 0x04002DE7 RID: 11751
	private int currentShopID;

	// Token: 0x04002DE9 RID: 11753
	private bool visible = true;
}
