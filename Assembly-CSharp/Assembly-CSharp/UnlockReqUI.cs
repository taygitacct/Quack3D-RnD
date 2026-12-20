using System;
using UnityEngine;

// Token: 0x020006E0 RID: 1760
public class UnlockReqUI : MonoBehaviour
{
	// Token: 0x06003350 RID: 13136 RVA: 0x001692C2 File Offset: 0x001674C2
	public void UpdateLabel(string newText)
	{
		this.UILabel.text = newText;
	}

	// Token: 0x04003133 RID: 12595
	public UILabel UILabel;

	// Token: 0x04003134 RID: 12596
	public UISprite ChekForCheckbox;
}
