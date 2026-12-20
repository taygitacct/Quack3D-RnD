using System;
using UnityEngine;

// Token: 0x020006B0 RID: 1712
public class UINPCEventActionItem : MonoBehaviour
{
	// Token: 0x06003162 RID: 12642 RVA: 0x0015C06B File Offset: 0x0015A26B
	private void OnClick()
	{
		if (UINPCEditor.Instance != null)
		{
			UINPCEditor.Instance.SelectEventAction(this.index);
		}
	}

	// Token: 0x04002F57 RID: 12119
	public UILabel LabelTitle;

	// Token: 0x04002F58 RID: 12120
	public GameObject Highlight;

	// Token: 0x04002F59 RID: 12121
	public int index;
}
