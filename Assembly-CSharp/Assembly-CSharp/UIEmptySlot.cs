using System;
using UnityEngine;

// Token: 0x0200074B RID: 1867
public class UIEmptySlot : MonoBehaviour
{
	// Token: 0x060035D6 RID: 13782 RVA: 0x00179BF0 File Offset: 0x00177DF0
	public void Init(UIInventory.FilterType filterType)
	{
		this.NameLabel.text = "No " + filterType.ToString() + " Equipped";
		this.InfoLabel.text = "Make a selection";
		this.Icon.spriteName = "Icon-" + filterType.ToString();
	}

	// Token: 0x040033B0 RID: 13232
	public UILabel NameLabel;

	// Token: 0x040033B1 RID: 13233
	public UILabel InfoLabel;

	// Token: 0x040033B2 RID: 13234
	public UISprite Icon;
}
