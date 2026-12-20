using System;
using UnityEngine;

// Token: 0x0200067F RID: 1663
public class UIImageWindowButton : MonoBehaviour
{
	// Token: 0x140000D8 RID: 216
	// (add) Token: 0x06002D32 RID: 11570 RVA: 0x0011ED10 File Offset: 0x0011CF10
	// (remove) Token: 0x06002D33 RID: 11571 RVA: 0x0011ED48 File Offset: 0x0011CF48
	public event Action Clicked;

	// Token: 0x06002D34 RID: 11572 RVA: 0x0011ED7D File Offset: 0x0011CF7D
	private void OnClick()
	{
		if (this.MyAction != null)
		{
			this.MyAction.Execute();
		}
		if (this.Clicked != null)
		{
			this.Clicked();
		}
	}

	// Token: 0x06002D35 RID: 11573 RVA: 0x0011EDAB File Offset: 0x0011CFAB
	public void Init(ClientTriggerAction a, string label)
	{
		this.MyAction = a;
		if (this.Label != null)
		{
			this.Label.text = label;
		}
	}

	// Token: 0x04002B17 RID: 11031
	public int ID;

	// Token: 0x04002B18 RID: 11032
	public UILabel Label;

	// Token: 0x04002B19 RID: 11033
	public UISprite Icon;

	// Token: 0x04002B1A RID: 11034
	public UIImageWindow ParentScreen;

	// Token: 0x04002B1B RID: 11035
	public ClientTriggerAction MyAction;
}
