using System;

// Token: 0x0200060B RID: 1547
public class ResourceDetails
{
	// Token: 0x06002717 RID: 10007 RVA: 0x000E68BD File Offset: 0x000E4ABD
	public void Init(CombatClass combatClass)
	{
		this.Icon.spriteName = "Icon-Passive";
		this.ResourceName.text = combatClass.GetResourceString(2);
		this.ResourceDescription.text = "";
	}

	// Token: 0x040024F2 RID: 9458
	public UISprite Icon;

	// Token: 0x040024F3 RID: 9459
	public UILabel ResourceName;

	// Token: 0x040024F4 RID: 9460
	public UILabel ResourceDescription;
}
