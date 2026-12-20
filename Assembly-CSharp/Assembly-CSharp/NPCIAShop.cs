using System;

// Token: 0x020001BA RID: 442
public class NPCIAShop : NPCIA
{
	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000776 RID: 1910 RVA: 0x00025856 File Offset: 0x00023A56
	public override string Icon
	{
		get
		{
			return "Icon-Shop";
		}
	}

	// Token: 0x06000777 RID: 1911 RVA: 0x0002585D File Offset: 0x00023A5D
	protected override void Init()
	{
		base.Init();
	}

	// Token: 0x0400064C RID: 1612
	public int ShopID;
}
