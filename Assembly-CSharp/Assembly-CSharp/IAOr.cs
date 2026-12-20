using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200010F RID: 271
[AddComponentMenu("Interactivity/Requirements/IA Or")]
public class IAOr : InteractionRequirement
{
	// Token: 0x06000482 RID: 1154 RVA: 0x000160C8 File Offset: 0x000142C8
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = this.isRequirementMet(myPlayerData);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x000160EC File Offset: 0x000142EC
	public bool isRequirementMet(MyPlayerData myPlayerData)
	{
		using (List<InteractionRequirement>.Enumerator enumerator = this.Requirements.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsRequirementMet(myPlayerData))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x00016148 File Offset: 0x00014348
	public void OnEnable()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated += this.OnChildRequirementUpdated;
		}
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x000161A4 File Offset: 0x000143A4
	private void OnChildRequirementUpdated()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x06000486 RID: 1158 RVA: 0x000161AC File Offset: 0x000143AC
	public void OnDisable()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated -= this.OnChildRequirementUpdated;
		}
	}

	// Token: 0x04000379 RID: 889
	public List<InteractionRequirement> Requirements = new List<InteractionRequirement>();

	// Token: 0x0400037A RID: 890
	public bool Not;
}
