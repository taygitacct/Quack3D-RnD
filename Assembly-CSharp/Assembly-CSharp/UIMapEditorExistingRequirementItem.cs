using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006A2 RID: 1698
public class UIMapEditorExistingRequirementItem : MonoBehaviour
{
	// Token: 0x06002F98 RID: 12184 RVA: 0x00145AB1 File Offset: 0x00143CB1
	public void DeleteEntry()
	{
		UIMapEditor.Instance.DeleteRequirementEntry(this.RequirementClassName, this.index);
	}

	// Token: 0x06002F99 RID: 12185 RVA: 0x00145AC9 File Offset: 0x00143CC9
	public void SaveEntry()
	{
		UIMapEditor.Instance.UpdateRequirementEntry(this.RequirementClassName, this.PropertyEditItems, this.index);
	}

	// Token: 0x04002DAD RID: 11693
	public UILabel LabelTitle;

	// Token: 0x04002DAE RID: 11694
	public string RequirementClassName;

	// Token: 0x04002DAF RID: 11695
	public List<UINPCEditItem> PropertyEditItems = new List<UINPCEditItem>();

	// Token: 0x04002DB0 RID: 11696
	public int index;
}
