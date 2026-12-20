using System;

// Token: 0x02000698 RID: 1688
public class UILootItem : UIItem
{
	// Token: 0x06002EC6 RID: 11974 RVA: 0x0012D596 File Offset: 0x0012B796
	public void InitLoot(ComLoot lootBag)
	{
		this.lootBag = lootBag;
	}

	// Token: 0x06002EC7 RID: 11975 RVA: 0x0012D5A0 File Offset: 0x0012B7A0
	public void Update()
	{
		if (this.lootBag == null)
		{
			return;
		}
		float timeRemaining = this.lootBag.TimeRemaining;
		this.CD.fillAmount = 1f - timeRemaining / this.lootBag.Duration;
	}

	// Token: 0x04002CCE RID: 11470
	public UISprite CD;

	// Token: 0x04002CCF RID: 11471
	private ComLoot lootBag;
}
