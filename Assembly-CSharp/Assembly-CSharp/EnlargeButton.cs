using System;
using UnityEngine;

// Token: 0x020005D3 RID: 1491
public class EnlargeButton : MonoBehaviour
{
	// Token: 0x06002536 RID: 9526 RVA: 0x000DA0A8 File Offset: 0x000D82A8
	public void ButtonClick()
	{
		this.opened = !this.opened;
		if (this.opened)
		{
			this.ObjectToDisplay.SetActive(true);
			this.ThisButton.height = this.OpenedHeight;
		}
		else
		{
			this.ObjectToDisplay.SetActive(false);
			this.ThisButton.height = this.ClosedHeight;
		}
		this.grid.Reposition();
	}

	// Token: 0x04002337 RID: 9015
	public UISprite ThisButton;

	// Token: 0x04002338 RID: 9016
	public UILabel InfoToDisplay;

	// Token: 0x04002339 RID: 9017
	public GameObject ObjectToDisplay;

	// Token: 0x0400233A RID: 9018
	public bool opened;

	// Token: 0x0400233B RID: 9019
	public UIGrid grid;

	// Token: 0x0400233C RID: 9020
	public UILabel Value;

	// Token: 0x0400233D RID: 9021
	public int ClosedHeight = 40;

	// Token: 0x0400233E RID: 9022
	public int OpenedHeight = 60;
}
