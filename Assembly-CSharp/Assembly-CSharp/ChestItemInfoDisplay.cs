using System;
using UnityEngine;

// Token: 0x0200001D RID: 29
public class ChestItemInfoDisplay : MonoBehaviour
{
	// Token: 0x060000B8 RID: 184 RVA: 0x00007E86 File Offset: 0x00006086
	private void Start()
	{
		this.UIItem.Clicked += this.ShowInfo;
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00007E9F File Offset: 0x0000609F
	private void ShowInfo(UIItem item)
	{
		this.Details.Show();
		this.Details.LoadInventoryItem(item.Item);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00007EBD File Offset: 0x000060BD
	private void OnDestroy()
	{
		this.UIItem.Clicked -= this.ShowInfo;
	}

	// Token: 0x040000C5 RID: 197
	public UIItem UIItem;

	// Token: 0x040000C6 RID: 198
	public UIItemDetails Details;
}
