using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020002DC RID: 732
public class Badge : IUIItem
{
	// Token: 0x170002AB RID: 683
	// (get) Token: 0x060015F0 RID: 5616 RVA: 0x000877F4 File Offset: 0x000859F4
	public bool IsVisible
	{
		get
		{
			return !string.IsNullOrEmpty(this.Title) && (!this.HideWhenLocked || Session.MyPlayerData.HasBadge(this));
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x060015F1 RID: 5617 RVA: 0x0008781A File Offset: 0x00085A1A
	public bool IsHidden
	{
		get
		{
			return this.BadgeCategoryID == 6;
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x060015F2 RID: 5618 RVA: 0x00087828 File Offset: 0x00085A28
	public virtual string ToolTipText
	{
		get
		{
			string text = "[894600]" + this.Name + "[-]";
			if (!string.IsNullOrEmpty(this.Description))
			{
				text = text + "\n[000000]" + this.Description + "[-]";
			}
			return text;
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x060015F3 RID: 5619 RVA: 0x00087870 File Offset: 0x00085A70
	public string Icon
	{
		get
		{
			return "";
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x060015F4 RID: 5620 RVA: 0x00087878 File Offset: 0x00085A78
	public BadgeTitleCategory Category
	{
		get
		{
			BadgeTitleCategory result;
			if (!Badges.Categories.TryGetValue(this.TitleCategoryID, out result))
			{
				return Badges.Categories.First<KeyValuePair<int, BadgeTitleCategory>>().Value;
			}
			return result;
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x060015F5 RID: 5621 RVA: 0x000878AD File Offset: 0x00085AAD
	public bool IsDaily
	{
		get
		{
			return !string.IsNullOrEmpty(this.BitFlagName) && this.BitFlagName.Substring(0, 2) == "id";
		}
	}

	// Token: 0x040010BF RID: 4287
	public int ID;

	// Token: 0x040010C0 RID: 4288
	public string Name;

	// Token: 0x040010C1 RID: 4289
	public string Description;

	// Token: 0x040010C2 RID: 4290
	public string BitFlagName;

	// Token: 0x040010C3 RID: 4291
	public int BitFlagIndex;

	// Token: 0x040010C4 RID: 4292
	public int BadgeCategoryID;

	// Token: 0x040010C5 RID: 4293
	public int TitleCategoryID;

	// Token: 0x040010C6 RID: 4294
	public string ImageUrl;

	// Token: 0x040010C7 RID: 4295
	public string Title;

	// Token: 0x040010C8 RID: 4296
	public bool HideWhenLocked;

	// Token: 0x040010C9 RID: 4297
	public bool isNew;
}
