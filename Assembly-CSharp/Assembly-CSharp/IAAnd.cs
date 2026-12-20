using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000F4 RID: 244
[AddComponentMenu("Interactivity/Requirements/IA And")]
public class IAAnd : InteractionRequirement
{
	// Token: 0x06000404 RID: 1028 RVA: 0x00014CB8 File Offset: 0x00012EB8
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = this.isRequirementMet(myPlayerData);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x00014CDC File Offset: 0x00012EDC
	public bool isRequirementMet(MyPlayerData myPlayerData)
	{
		using (List<InteractionRequirement>.Enumerator enumerator = this.Requirements.GetEnumerator())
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

	// Token: 0x06000406 RID: 1030 RVA: 0x00014D38 File Offset: 0x00012F38
	public void OnEnable()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated += this.OnChildRequirementUpdated;
		}
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x00014D94 File Offset: 0x00012F94
	private void OnChildRequirementUpdated()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x00014D9C File Offset: 0x00012F9C
	public void OnDisable()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated -= this.OnChildRequirementUpdated;
		}
	}

	// Token: 0x04000337 RID: 823
	public List<InteractionRequirement> Requirements = new List<InteractionRequirement>();

	// Token: 0x04000338 RID: 824
	public bool Not;
}
