using System;
using UnityEngine;

// Token: 0x020005BB RID: 1467
public class UIBankBuySpace : MonoBehaviour
{
	// Token: 0x0600248C RID: 9356 RVA: 0x000D6A28 File Offset: 0x000D4C28
	private void Start()
	{
		this.PriceLabel.text = UIBankManager.Instance.BankCost.ToString();
	}

	// Token: 0x0600248D RID: 9357 RVA: 0x000D6A44 File Offset: 0x000D4C44
	private void Update()
	{
	}

	// Token: 0x040022C8 RID: 8904
	public UILabel PriceLabel;
}
