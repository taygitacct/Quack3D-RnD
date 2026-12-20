using System;
using System.Collections.Generic;

// Token: 0x0200006C RID: 108
public class IAAndCore : IARequiredCore
{
	// Token: 0x0600028E RID: 654 RVA: 0x000108E0 File Offset: 0x0000EAE0
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = this.isRequirementMet(myPlayerData);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00010904 File Offset: 0x0000EB04
	public bool isRequirementMet(MyPlayerData myPlayerData)
	{
		using (List<IARequiredCore>.Enumerator enumerator = this.Requirements.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.IsRequirementMet(myPlayerData))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x04000207 RID: 519
	public List<IARequiredCore> Requirements = new List<IARequiredCore>();

	// Token: 0x04000208 RID: 520
	public bool Not;
}
