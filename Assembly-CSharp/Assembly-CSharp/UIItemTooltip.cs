using System;
using UnityEngine;

// Token: 0x02000695 RID: 1685
public class UIItemTooltip : MonoBehaviour
{
	// Token: 0x06002EAC RID: 11948 RVA: 0x0012CAE3 File Offset: 0x0012ACE3
	public void SetItem(Item item)
	{
		this.item = item;
	}

	// Token: 0x06002EAD RID: 11949 RVA: 0x0012CAEC File Offset: 0x0012ACEC
	public void OnTooltip(bool show)
	{
		if (this.item != null)
		{
			if (show)
			{
				Tooltip.ShowAtMousePosition(this.item.GetToolTip(true), UIWidget.Pivot.BottomRight, null);
				return;
			}
			Tooltip.Hide();
		}
	}

	// Token: 0x04002CC0 RID: 11456
	public Item item;
}
