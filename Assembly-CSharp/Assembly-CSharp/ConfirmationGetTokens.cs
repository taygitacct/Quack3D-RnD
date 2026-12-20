using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200061F RID: 1567
public class ConfirmationGetTokens : ModalWindow
{
	// Token: 0x060027FD RID: 10237 RVA: 0x000EB270 File Offset: 0x000E9470
	private void Awake()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.TravelButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnTravelClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BuyButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBuyClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.CloseButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
	}

	// Token: 0x060027FE RID: 10238 RVA: 0x000EB310 File Offset: 0x000E9510
	public void RefreshToGetClass(CombatClass combatClass)
	{
		this.combatClass = combatClass;
		this.TitleLabel.text = "Unlock Class";
		this.Balance.SetActive(true);
		this.BuyButton.gameObject.SetActive(true);
		Vector3 localPosition = this.TravelButton.transform.localPosition;
		localPosition.x = -86f;
		this.TravelButton.transform.localPosition = localPosition;
		int inventoryItemCount = Session.MyPlayerData.GetInventoryItemCount(combatClass.ClassTokenID);
		int num = combatClass.ClassTokenCost - inventoryItemCount;
		int classCostInDCs = Session.MyPlayerData.GetClassCostInDCs(combatClass);
		if (!Session.MyPlayerData.MeetsClassUnlockReqs(combatClass.ID))
		{
			this.TravelButton.gameObject.SetActive(false);
			localPosition = this.BuyButton.transform.localPosition;
			localPosition.x = 0f;
			this.BuyButton.transform.localPosition = localPosition;
			this.MessageLabel.text = string.Concat(new string[]
			{
				"Complete all [FFCD5C]Token Requirements[-], then collect ",
				combatClass.Name,
				" Tokens to unlock this class. You may also use [486995]",
				classCostInDCs.ToString(),
				" Dragon Crystals[-] to unlock ",
				combatClass.Name,
				" now!"
			});
		}
		else if (!combatClass.NeedsTokensToUnlock || !combatClass.HasClassTrainer)
		{
			this.TravelButton.gameObject.SetActive(false);
			localPosition = this.BuyButton.transform.localPosition;
			localPosition.x = 0f;
			this.BuyButton.transform.localPosition = localPosition;
			this.MessageLabel.text = "Class trainer not available yet. Class can be unlocked now for [486995]" + classCostInDCs.ToString() + " Dragon Crystals[-]!";
		}
		else
		{
			this.TravelButton.gameObject.SetActive(true);
			localPosition = this.BuyButton.transform.localPosition;
			localPosition.x = 92f;
			this.BuyButton.transform.localPosition = localPosition;
			this.MessageLabel.text = string.Concat(new string[]
			{
				"Unlock ",
				combatClass.Name,
				" by visiting [FFCD5C]",
				combatClass.GetTokensNpcName,
				"[-] and completing daily quests for ",
				combatClass.Name,
				" Tokens, or use [486995]Dragon Crystals[-] to buy the remaining ",
				num.ToString(),
				" Tokens and unlock the class now!"
			});
			this.travelToMapID = combatClass.GetTokensMapID;
		}
		this.CostLabel.text = classCostInDCs.ToString();
		this.GemsLabel.text = Session.MyPlayerData.MC.ToString("n0");
	}

	// Token: 0x060027FF RID: 10239 RVA: 0x000EB5A8 File Offset: 0x000E97A8
	public void RefreshToTravel(CombatClass combatClass, bool redirectedFromSpendTokens = false)
	{
		this.combatClass = combatClass;
		if (combatClass.GetTokensNpcName == null || combatClass.GetTokensMapName == null)
		{
			this.Close();
			MessageBox.Show("Coming Soon", "Tokens not yet available for this class.", null);
			return;
		}
		this.Balance.SetActive(false);
		this.BuyButton.gameObject.SetActive(false);
		Vector3 localPosition = this.TravelButton.transform.localPosition;
		localPosition.x = 0f;
		this.TravelButton.transform.localPosition = localPosition;
		this.TitleLabel.text = (redirectedFromSpendTokens ? "No Tokens" : "Get Tokens");
		this.MessageLabel.text = string.Concat(new string[]
		{
			"Travel to [FFCD5C]",
			combatClass.GetTokensMapName,
			"[-], then speak to [FFCD5C]",
			combatClass.GetTokensNpcName,
			"[-] and complete daily quests to obtain more ",
			combatClass.Name,
			" Tokens!"
		});
		if (redirectedFromSpendTokens)
		{
			this.MessageLabel.text = "You have no tokens to spend. " + this.MessageLabel.text;
		}
		this.travelToMapID = combatClass.GetTokensMapID;
	}

	// Token: 0x06002800 RID: 10240 RVA: 0x000EB6C8 File Offset: 0x000E98C8
	protected void OnTravelClick(GameObject go)
	{
		Game.Instance.SendTransferMapRequest(this.travelToMapID, 1, 1, false);
		this.Close();
	}

	// Token: 0x06002801 RID: 10241 RVA: 0x000EB6E4 File Offset: 0x000E98E4
	protected void OnBuyClick(GameObject go)
	{
		int classCostInDCs = Session.MyPlayerData.GetClassCostInDCs(this.combatClass);
		if (Session.MyPlayerData.MC >= classCostInDCs)
		{
			Game.Instance.SendClassAddRequest(this.combatClass.ID);
		}
		else
		{
			Confirmation.Show("Insuffient funds", "You do not have enough [486995]Dragon Crystals[-] to unlock this class.", delegate(bool yes)
			{
				if (yes)
				{
					UIIAPStore.Show(false);
				}
			}, false, true, false);
		}
		this.Close();
	}

	// Token: 0x06002802 RID: 10242 RVA: 0x000EB75D File Offset: 0x000E995D
	protected void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06002803 RID: 10243 RVA: 0x000EB765 File Offset: 0x000E9965
	protected override void Close()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x040025D0 RID: 9680
	public UILabel TitleLabel;

	// Token: 0x040025D1 RID: 9681
	[FormerlySerializedAs("Message")]
	public UILabel MessageLabel;

	// Token: 0x040025D2 RID: 9682
	public UIButton BuyButton;

	// Token: 0x040025D3 RID: 9683
	public UIButton CloseButton;

	// Token: 0x040025D4 RID: 9684
	public UIButton TravelButton;

	// Token: 0x040025D5 RID: 9685
	[FormerlySerializedAs("lblCost")]
	public UILabel CostLabel;

	// Token: 0x040025D6 RID: 9686
	[FormerlySerializedAs("lblMyGems")]
	public UILabel GemsLabel;

	// Token: 0x040025D7 RID: 9687
	public GameObject Balance;

	// Token: 0x040025D8 RID: 9688
	private CombatClass combatClass;

	// Token: 0x040025D9 RID: 9689
	private string travelLocation;

	// Token: 0x040025DA RID: 9690
	private int travelToMapID;
}
