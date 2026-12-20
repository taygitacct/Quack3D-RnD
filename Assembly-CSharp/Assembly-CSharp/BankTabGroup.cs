using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005B9 RID: 1465
public class BankTabGroup : MonoBehaviour
{
	// Token: 0x06002487 RID: 9351 RVA: 0x000D685C File Offset: 0x000D4A5C
	public void Init(int bankCount, int selectedBank, bool scrollToBottom = false)
	{
		if (this.banks.Count > 0)
		{
			foreach (GameObject gameObject in this.banks)
			{
				gameObject.SetActive(false);
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.btnAddBankSlot.gameObject.SetActive(Session.MyPlayerData.BankVaultCount < 100);
		this.banks.Clear();
		if (Session.MyPlayerData.CurrentBankVault > 0)
		{
			for (int i = 1; i <= Session.MyPlayerData.CurrentBankVault; i++)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.BankTabObject);
				gameObject2.transform.SetParent(this.GridTransform, false);
				gameObject2.SetActive(true);
				BankTab component = gameObject2.GetComponent<BankTab>();
				bool flag = (selectedBank == 0 && i == 1) || (selectedBank != 0 && i == selectedBank);
				component.Init(this, i, flag);
				gameObject2.GetComponent<UIToggle>().value = flag;
				this.banks.Add(gameObject2);
			}
			if (Session.MyPlayerData.BankVaultCount < 100)
			{
				this.btnAddBankSlot.transform.SetAsLastSibling();
			}
			this.GridTransform.gameObject.GetComponent<UIGrid>().Reposition();
			this.scrollview.ResetPosition();
			if (scrollToBottom && this.scrollview.shouldMoveVertically)
			{
				this.scrollview.SetDragAmount(0f, 1f, false);
			}
		}
	}

	// Token: 0x06002488 RID: 9352 RVA: 0x000D69D4 File Offset: 0x000D4BD4
	public void BroadcastClick(int BankID)
	{
		if (this.SelectTabAction != null)
		{
			this.SelectTabAction(BankID);
		}
	}

	// Token: 0x040022BE RID: 8894
	public GameObject BankTabObject;

	// Token: 0x040022BF RID: 8895
	public Transform GridTransform;

	// Token: 0x040022C0 RID: 8896
	public Action<int> SelectTabAction;

	// Token: 0x040022C1 RID: 8897
	private List<GameObject> banks = new List<GameObject>();

	// Token: 0x040022C2 RID: 8898
	public UIButton btnAddBankSlot;

	// Token: 0x040022C3 RID: 8899
	public UIScrollView scrollview;
}
