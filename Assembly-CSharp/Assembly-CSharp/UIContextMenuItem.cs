using System;
using UnityEngine;

// Token: 0x02000744 RID: 1860
public class UIContextMenuItem : MonoBehaviour
{
	// Token: 0x0600357C RID: 13692 RVA: 0x00176B09 File Offset: 0x00174D09
	public void Init(int i, string s)
	{
		this.Index = i;
		this.Label.text = s;
	}

	// Token: 0x0600357D RID: 13693 RVA: 0x00176B1E File Offset: 0x00174D1E
	private void OnClick()
	{
		if (this.parent != null)
		{
			this.parent.ContextSelect(this.Index);
		}
	}

	// Token: 0x0400334D RID: 13133
	public UIContextMenu parent;

	// Token: 0x0400334E RID: 13134
	public int Index;

	// Token: 0x0400334F RID: 13135
	public UILabel Label;
}
