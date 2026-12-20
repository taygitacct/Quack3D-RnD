using System;
using StatCurves;
using UnityEngine;

// Token: 0x02000622 RID: 1570
public class ConfirmationSpendTokens : ModalWindow
{
	// Token: 0x0600281F RID: 10271 RVA: 0x000EC354 File Offset: 0x000EA554
	private void Awake()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.SpendButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSpendClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.CloseButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
	}

	// Token: 0x06002820 RID: 10272 RVA: 0x000EC3C4 File Offset: 0x000EA5C4
	public void Refresh(CombatClass combatClass)
	{
		if (!combatClass.HasClassTokens)
		{
			this.Close();
			MessageBox.Show("Coming Soon", "Tokens not yet available for this class.", null);
			return;
		}
		this.ClassID = combatClass.ID;
		this.DescLabel.text = "Spend Class Tokens\nand get " + 4.ToString() + " Class XP for each.";
		int inventoryItemCount = Session.MyPlayerData.GetInventoryItemCount(combatClass.ClassTokenID);
		this.TokensLabel.text = inventoryItemCount.ToString();
		this.ClassIcon.spriteName = combatClass.Icon;
		int num = ClassRanks.GetMaxClassXP() - combatClass.ToCharClass().ClassXP;
		this.maxValue = Mathf.CeilToInt((float)num / 4f);
		this.maxValue = Mathf.Min(new int[]
		{
			this.maxValue,
			inventoryItemCount,
			this.maxValue
		});
		if (this.maxValue <= 0)
		{
			this.Close();
			MessageBox.Show("Already Max Rank", "This class already has the maximum Class Rank. You cannot spend anymore tokens on Class XP for this class.", null);
			return;
		}
		this.QuantitySlider.numberOfSteps = this.maxValue;
		this.QuantitySlider.value = 0f;
		this.SetQty();
	}

	// Token: 0x06002821 RID: 10273 RVA: 0x000EC4E8 File Offset: 0x000EA6E8
	public void SetQty()
	{
		int num = Mathf.RoundToInt((float)(this.maxValue - 1) * this.QuantitySlider.value) + 1;
		this.QuantityLabel.text = num.ToString() + "/" + this.maxValue.ToString();
		this.ClassXPLabel.text = "Class EXP +" + (num * 4).ToString();
	}

	// Token: 0x06002822 RID: 10274 RVA: 0x000EC559 File Offset: 0x000EA759
	private void OnSpendClick(GameObject go)
	{
		Mathf.RoundToInt((float)(this.maxValue - 1) * this.QuantitySlider.value);
		this.Close();
	}

	// Token: 0x06002823 RID: 10275 RVA: 0x000EC57C File Offset: 0x000EA77C
	private void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06002824 RID: 10276 RVA: 0x000EC584 File Offset: 0x000EA784
	protected override void Close()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04002601 RID: 9729
	public UILabel QuantityLabel;

	// Token: 0x04002602 RID: 9730
	public UILabel ClassXPLabel;

	// Token: 0x04002603 RID: 9731
	public UILabel DescLabel;

	// Token: 0x04002604 RID: 9732
	public UISlider QuantitySlider;

	// Token: 0x04002605 RID: 9733
	public UILabel TokensLabel;

	// Token: 0x04002606 RID: 9734
	public UIButton SpendButton;

	// Token: 0x04002607 RID: 9735
	public UIButton CloseButton;

	// Token: 0x04002608 RID: 9736
	public UISprite ClassIcon;

	// Token: 0x04002609 RID: 9737
	private int maxValue;

	// Token: 0x0400260A RID: 9738
	private int ClassID;
}
