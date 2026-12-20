using System;
using UnityEngine;

// Token: 0x020005B8 RID: 1464
public class BankTab : MonoBehaviour
{
	// Token: 0x06002482 RID: 9346 RVA: 0x000D67AF File Offset: 0x000D49AF
	public void OnClick()
	{
		this.bg.BroadcastClick(this.ID);
	}

	// Token: 0x06002483 RID: 9347 RVA: 0x000D67C2 File Offset: 0x000D49C2
	private void OnDisable()
	{
		BankTabGroup bankTabGroup = this.bg;
		bankTabGroup.SelectTabAction = (Action<int>)Delegate.Remove(bankTabGroup.SelectTabAction, new Action<int>(this.SelectedBank));
	}

	// Token: 0x06002484 RID: 9348 RVA: 0x000D67EC File Offset: 0x000D49EC
	public void Init(BankTabGroup group, int id, bool isSelected = false)
	{
		this.bg = group;
		this.ID = id;
		this.BankNumber.text = id.ToString();
		if (!this.didInit)
		{
			BankTabGroup bankTabGroup = this.bg;
			bankTabGroup.SelectTabAction = (Action<int>)Delegate.Combine(bankTabGroup.SelectTabAction, new Action<int>(this.SelectedBank));
		}
		this.didInit = true;
	}

	// Token: 0x06002485 RID: 9349 RVA: 0x000D684F File Offset: 0x000D4A4F
	public void SelectedBank(int BankID)
	{
	}

	// Token: 0x040022BA RID: 8890
	public int ID;

	// Token: 0x040022BB RID: 8891
	public UILabel BankNumber;

	// Token: 0x040022BC RID: 8892
	private BankTabGroup bg;

	// Token: 0x040022BD RID: 8893
	private bool didInit;
}
