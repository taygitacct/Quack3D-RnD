using System;
using UnityEngine;

// Token: 0x020006B1 RID: 1713
public class UINPCEventItem : MonoBehaviour
{
	// Token: 0x06003164 RID: 12644 RVA: 0x0015C092 File Offset: 0x0015A292
	private void OnClick()
	{
		if (UINPCEditor.Instance != null)
		{
			UINPCEditor.Instance.SelectEvent(this.index);
		}
	}

	// Token: 0x04002F5A RID: 12122
	public UILabel LabelTitle;

	// Token: 0x04002F5B RID: 12123
	public GameObject Highlight;

	// Token: 0x04002F5C RID: 12124
	public int index;
}
