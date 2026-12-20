using System;
using UnityEngine;

// Token: 0x020000AF RID: 175
public class CTAOpenNearestLootBag : ClientTriggerAction
{
	// Token: 0x0600033E RID: 830 RVA: 0x000123C5 File Offset: 0x000105C5
	protected override void OnExecute()
	{
		base.InvokeRepeating("CheckForLoot", 0f, 0.5f);
	}

	// Token: 0x0600033F RID: 831 RVA: 0x000123DC File Offset: 0x000105DC
	private void CheckForLoot()
	{
		ComLoot comLoot = null;
		float num = float.MaxValue;
		foreach (ComLoot comLoot2 in LootBags.Bags.Values)
		{
			float num2 = Vector3.Distance(base.transform.position, comLoot2.Position);
			if (num2 < num)
			{
				comLoot = comLoot2;
				num = num2;
			}
		}
		if (comLoot != null)
		{
			base.CancelInvoke("CheckForLoot");
			UILoot.Load(comLoot);
		}
	}
}
