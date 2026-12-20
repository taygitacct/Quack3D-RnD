using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006A1 RID: 1697
public class UIMapEditorExistingActionItem : MonoBehaviour
{
	// Token: 0x06002F95 RID: 12181 RVA: 0x00145A68 File Offset: 0x00143C68
	public void DeleteEntry()
	{
		UIMapEditor.Instance.DeleteActionEntry(this.ActionClassName, this.index);
	}

	// Token: 0x06002F96 RID: 12182 RVA: 0x00145A80 File Offset: 0x00143C80
	public void SaveEntry()
	{
		UIMapEditor.Instance.UpdateActionEntry(this.ActionClassName, this.PropertyEditItems, this.index);
	}

	// Token: 0x04002DA9 RID: 11689
	public UILabel LabelTitle;

	// Token: 0x04002DAA RID: 11690
	public string ActionClassName;

	// Token: 0x04002DAB RID: 11691
	public List<UINPCEditItem> PropertyEditItems = new List<UINPCEditItem>();

	// Token: 0x04002DAC RID: 11692
	public int index;
}
