using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Game;
using StatCurves;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x0200065B RID: 1627
public class UIClassSummaryTab : MonoBehaviour, IRefreshable
{
	// Token: 0x06002A54 RID: 10836 RVA: 0x000F8304 File Offset: 0x000F6504
	private void OnEnable()
	{
		Session.MyPlayerData.ClassXPUpdated += this.OnClassXPUpdated;
		UIEventListener uieventListener = UIEventListener.Get(this.EquipButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnEquipButtonClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.GetTokensButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnGetTokensButtonClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.SpendTokensButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnSpendTokensButtonClicked));
		this.LoadClassImage();
	}

	// Token: 0x06002A55 RID: 10837 RVA: 0x000F83C0 File Offset: 0x000F65C0
	private void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.ClassXPUpdated -= this.OnClassXPUpdated;
		}
		UIEventListener uieventListener = UIEventListener.Get(this.EquipButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnEquipButtonClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.GetTokensButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnGetTokensButtonClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.SpendTokensButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnSpendTokensButtonClicked));
	}

	// Token: 0x06002A56 RID: 10838 RVA: 0x000F847D File Offset: 0x000F667D
	private void OnClassXPUpdated(int classID, int classXP)
	{
		this.RefreshClassXPBar();
	}

	// Token: 0x06002A57 RID: 10839 RVA: 0x000F8488 File Offset: 0x000F6688
	public void OnEquipButtonClick(GameObject go)
	{
		if (this.combatClass == null)
		{
			return;
		}
		if (Session.MyPlayerData.OwnsClass(this.combatClass.ID))
		{
			Entity.State serverState = Entities.Instance.me.serverState;
			if (serverState == Entity.State.InCombat)
			{
				Notification.ShowText("Cannot equip during combat", 3f);
				return;
			}
			if (serverState != Entity.State.Dead)
			{
				Game.Instance.SendClassEquipRequest(this.combatClass.ID);
				return;
			}
			Notification.ShowText("Cannot equip while dead", 3f);
			return;
		}
		else if (Session.MyPlayerData.IsClassAvailable(this.combatClass))
		{
			int inventoryItemCount = Session.MyPlayerData.GetInventoryItemCount(this.combatClass.ClassTokenID);
			bool flag = this.combatClass.HasToken && inventoryItemCount < this.combatClass.ClassTokenCost;
			if (this.combatClass.IsSkin && !Session.MyPlayerData.MeetsClassUnlockReqs(this.combatClass.ID))
			{
				Notification.ShowText("You don't meet the requirements!", 3f);
				return;
			}
			if (flag || !Session.MyPlayerData.MeetsClassUnlockReqs(this.combatClass.ID))
			{
				this.ConfirmationGetTokens.gameObject.SetActive(true);
				this.ConfirmationGetTokens.RefreshToGetClass(this.combatClass);
				return;
			}
			Game.Instance.SendClassAddRequest(this.combatClass.ID);
			return;
		}
		else
		{
			if (this.combatClass.BitFlagName == "iu0" && this.combatClass.BitFlagIndex == 6)
			{
				Confirmation.Show("Guardian Only", "You need to be a Guardian to use this class, would you like to become a Guardian?", delegate(bool b)
				{
					if (b)
					{
						UIIAPStore.Show(false);
					}
				}, false, true, false);
				return;
			}
			MessageBox.Show("Locked!", this.combatClass.RequirementText, null);
			return;
		}
	}

	// Token: 0x06002A58 RID: 10840 RVA: 0x000F8644 File Offset: 0x000F6844
	private void OnGetTokensButtonClicked(GameObject button)
	{
		if (Entities.Instance.me.Level > 5)
		{
			this.ConfirmationGetTokens.gameObject.SetActive(true);
			this.ConfirmationGetTokens.RefreshToTravel(this.combatClass, false);
			return;
		}
		MessageBox.Show("Cannot Travel Yet", "You must be level 5 before you can travel to Class Trainers.", null);
	}

	// Token: 0x06002A59 RID: 10841 RVA: 0x000F8698 File Offset: 0x000F6898
	private void OnSpendTokensButtonClicked(GameObject button)
	{
		if (Session.MyPlayerData.GetInventoryItemCount(this.combatClass.ClassTokenID) > 0)
		{
			this.ConfirmationSpendTokens.gameObject.SetActive(true);
			this.ConfirmationSpendTokens.Refresh(this.combatClass);
			return;
		}
		this.ConfirmationGetTokens.gameObject.SetActive(true);
		this.ConfirmationGetTokens.RefreshToTravel(this.combatClass, true);
	}

	// Token: 0x06002A5A RID: 10842 RVA: 0x000F8704 File Offset: 0x000F6904
	public void Refresh(CharClass charClass)
	{
		this.combatClass = charClass.ToCombatClass();
		this.ClassDescription.text = this.combatClass.Description;
		this.TokenIcon1.spriteName = this.combatClass.Icon;
		this.TokenIcon2.spriteName = this.TokenIcon1.spriteName;
		this.TokenLabel1.text = this.combatClass.Name.ToUpper() + " TOKENS";
		this.TokenLabel2.text = this.combatClass.Name.ToUpper() + " TOKENS";
		int classTokenID = this.combatClass.ClassTokenID;
		int inventoryItemCount = Session.MyPlayerData.GetInventoryItemCount(classTokenID);
		this.TokenQuantityLabel1.text = inventoryItemCount.ToString() + "/" + this.combatClass.ClassTokenCost.ToString();
		this.TokenQuantityLabel2.text = inventoryItemCount.ToString();
		this.charClass = charClass;
		this.combatClass = charClass.ToCombatClass();
		this.ClassIcon.spriteName = this.combatClass.Icon;
		this.Tokens.SetActive(false);
		this.GetTokensButton.gameObject.SetActive(false);
		this.UnlockSlider.gameObject.SetActive(false);
		this.ClassRankXPBar.gameObject.SetActive(false);
		this.UnlockRequirements.SetActive(false);
		float y = -280f;
		this.UnlockInfo.text = "[875A00]Complete requirements to unlock " + this.combatClass.Name + " Tokens[-]";
		if (Session.MyPlayerData.OwnsClass(this.combatClass.ID))
		{
			if (this.combatClass.HasClassTokens)
			{
				this.Tokens.SetActive(true);
				this.GetTokensButton.gameObject.SetActive(true);
			}
			this.RefreshClassXPBar();
		}
		else if (!Session.MyPlayerData.MeetsClassUnlockReqs(this.combatClass.ID))
		{
			y = -280f;
		}
		else if (this.combatClass.HasClassTokens && !this.combatClass.IsClassFree)
		{
			this.RefreshUnlockSlider();
			y = -220f;
		}
		else
		{
			y = -165f;
		}
		Vector3 localPosition = this.EquipButton.transform.localPosition;
		localPosition.y = y;
		this.EquipButton.transform.localPosition = localPosition;
		this.ClassTokensLabel.text = "x" + Session.MyPlayerData.GetItemCount(this.combatClass.ClassTokenID).ToString();
		this.CheckIfEquipped(charClass);
		this.LoadClassImage();
		if (this.combatClass.IsSkin)
		{
			this.ClassRankLabel.text = "Skins don't count towards Total Rank";
		}
		else if (charClass.ClassRank >= 100)
		{
			this.ClassRankLabel.text = "MAX RANK";
		}
		else
		{
			this.ClassRankLabel.text = "RANK " + charClass.ClassRank.ToString();
		}
		this.CosmeticIcon.spriteName = ItemIcons.GetCosmeticIconBySlot(this.combatClass.WeaponRequired);
		for (int i = 0; i < this.Stars.Length; i++)
		{
			this.Stars[i].SetActive(i < this.combatClass.Difficulty);
		}
		if (this.combatClass.UnlockReqs.Count > 0 && !Session.MyPlayerData.MeetsClassUnlockReqs(this.combatClass.ID) && !Session.MyPlayerData.OwnsClass(charClass.ClassID))
		{
			this.UnlockRequirements.SetActive(true);
			foreach (GameObject obj in this.ChecklistObjects)
			{
				UnityEngine.Object.Destroy(obj);
			}
			foreach (ClassUnlockReq classUnlockReq in this.combatClass.UnlockReqs)
			{
				this.MakeNewChecklistItem(classUnlockReq.Description, classUnlockReq.PlayerMeetsReq());
			}
			this.CheckListTable.Reposition();
		}
	}

	// Token: 0x06002A5B RID: 10843 RVA: 0x000F8B48 File Offset: 0x000F6D48
	private void LoadClassImage()
	{
		this.ClassImage.gameObject.SetActive(false);
		this.LoadingIcon.SetActive(true);
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.LoadTexture(this.charClass.ToCombatClass().Name, Entities.Instance.me.baseAsset.gender));
		}
	}

	// Token: 0x06002A5C RID: 10844 RVA: 0x000F8BB0 File Offset: 0x000F6DB0
	private void MakeNewChecklistItem(string reqText, bool isComplete)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ChecklistItemPrefab);
		this.ChecklistObjects.Add(gameObject);
		gameObject.transform.SetParent(this.ChecklistTransform.transform, false);
		UnlockReqUI component = gameObject.GetComponent<UnlockReqUI>();
		component.UpdateLabel(reqText);
		component.UILabel.color = (isComplete ? Color.grey : Color.black);
		component.ChekForCheckbox.gameObject.SetActive(isComplete);
		gameObject.SetActive(true);
	}

	// Token: 0x06002A5D RID: 10845 RVA: 0x000F8C2A File Offset: 0x000F6E2A
	public IEnumerator LoadTexture(string className, string gender)
	{
		string str = (gender == "M") ? "_Male" : "_Female";
		string text = className + str + ".jpg";
		using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(Main.APPLICATION_PATH + "/gamefiles/images/classes/" + text))
		{
			string errorTitle = "Unable to LoadTexture: " + text;
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "Image: " + text;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				this.ClassImage.mainTexture = DownloadHandlerTexture.GetContent(www);
			}
			this.LoadingIcon.SetActive(false);
			this.ClassImage.gameObject.SetActive(true);
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002A5E RID: 10846 RVA: 0x000F8C48 File Offset: 0x000F6E48
	public void CheckIfEquipped(CharClass charClass)
	{
		if (Session.MyPlayerData.OwnsClass(charClass.ClassID))
		{
			if (charClass.ClassID == Session.MyPlayerData.CurrentClass.ClassID)
			{
				this.BuyLabel.text = "EQUIPPED";
				this.EquipButton.isEnabled = false;
				this.ButtonGlow.SetActive(false);
			}
			else
			{
				this.BuyLabel.text = "EQUIP CLASS";
				this.EquipButton.isEnabled = true;
				this.ButtonGlow.SetActive(true);
			}
			this.UnlockRequirements.SetActive(false);
			return;
		}
		this.EquipButton.isEnabled = true;
		CombatClass combatClass = charClass.ToCombatClass();
		bool flag = Session.MyPlayerData.IsClassAvailable(combatClass);
		bool flag2 = combatClass.ClassTokenID > 0 && combatClass.ClassTokenCost <= 0;
		this.BuyLabel.text = ((flag && flag2) ? "GET CLASS" : "UNLOCK CLASS");
		this.ButtonGlow.SetActive(true);
	}

	// Token: 0x06002A5F RID: 10847 RVA: 0x000F8D3D File Offset: 0x000F6F3D
	private void RefreshUnlockSlider()
	{
		this.UnlockSlider.gameObject.SetActive(true);
		this.UnlockSlider.Refresh(this.charClass);
	}

	// Token: 0x06002A60 RID: 10848 RVA: 0x000F8D64 File Offset: 0x000F6F64
	public void RefreshClassXPBar()
	{
		this.ClassRankXPBar.gameObject.SetActive(true);
		int classRank = this.charClass.ClassRank;
		this.ClassRankLabel.text = "Rank " + classRank.ToString();
		int num = this.charClass.ClassXP - ClassRanks.GetTotalXPToRankUp(classRank - 1);
		int num2 = ClassRanks.GetTotalXPToRankUp(classRank) - ClassRanks.GetTotalXPToRankUp(classRank - 1);
		float num3 = (float)num / (float)num2;
		this.ClassRankXPBar.value = ((classRank == 100) ? 1f : num3);
		this.ClassRankXPLabel.text = ArtixString.AddCommas(num) + " / " + ArtixString.AddCommas(num2) + " XP";
		this.ClassRankXPLabel.gameObject.SetActive(classRank < 100 && !this.combatClass.IsSkin);
	}

	// Token: 0x06002A61 RID: 10849 RVA: 0x000F8E39 File Offset: 0x000F7039
	public void Refresh()
	{
		this.Refresh(this.charClass);
	}

	// Token: 0x04002826 RID: 10278
	public UILabel ClassDescription;

	// Token: 0x04002827 RID: 10279
	public UILabel UnlockInfo;

	// Token: 0x04002828 RID: 10280
	public UISprite TokenIcon1;

	// Token: 0x04002829 RID: 10281
	public UILabel TokenLabel1;

	// Token: 0x0400282A RID: 10282
	public UILabel TokenQuantityLabel1;

	// Token: 0x0400282B RID: 10283
	public UISprite TokenIcon2;

	// Token: 0x0400282C RID: 10284
	public UILabel TokenLabel2;

	// Token: 0x0400282D RID: 10285
	public UILabel TokenQuantityLabel2;

	// Token: 0x0400282E RID: 10286
	public UISprite CosmeticIcon;

	// Token: 0x0400282F RID: 10287
	public UILabel ClassRankLabel;

	// Token: 0x04002830 RID: 10288
	public UILabel ClassRankXPLabel;

	// Token: 0x04002831 RID: 10289
	public UILabel ClassTokensLabel;

	// Token: 0x04002832 RID: 10290
	public UISlider ClassRankXPBar;

	// Token: 0x04002833 RID: 10291
	public UIButton GetTokensButton;

	// Token: 0x04002834 RID: 10292
	public UIButton SpendTokensButton;

	// Token: 0x04002835 RID: 10293
	public UISprite ClassIcon;

	// Token: 0x04002836 RID: 10294
	public ConfirmationGetTokens ConfirmationGetTokens;

	// Token: 0x04002837 RID: 10295
	public ConfirmationSpendTokens ConfirmationSpendTokens;

	// Token: 0x04002838 RID: 10296
	public GameObject Tokens;

	// Token: 0x04002839 RID: 10297
	public UIButton EquipButton;

	// Token: 0x0400283A RID: 10298
	public UILabel BuyLabel;

	// Token: 0x0400283B RID: 10299
	public UITexture ClassImage;

	// Token: 0x0400283C RID: 10300
	public GameObject LoadingIcon;

	// Token: 0x0400283D RID: 10301
	public UICharClassesUnlockSlider UnlockSlider;

	// Token: 0x0400283E RID: 10302
	public GameObject ChecklistItemPrefab;

	// Token: 0x0400283F RID: 10303
	public GameObject ChecklistTransform;

	// Token: 0x04002840 RID: 10304
	public GameObject UnlockRequirements;

	// Token: 0x04002841 RID: 10305
	public GameObject[] Stars = new GameObject[3];

	// Token: 0x04002842 RID: 10306
	public UITable CheckListTable;

	// Token: 0x04002843 RID: 10307
	public GameObject ButtonGlow;

	// Token: 0x04002844 RID: 10308
	private CharClass charClass;

	// Token: 0x04002845 RID: 10309
	private CombatClass combatClass;

	// Token: 0x04002846 RID: 10310
	private List<GameObject> ChecklistObjects = new List<GameObject>();
}
