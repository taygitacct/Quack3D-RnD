using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200010E RID: 270
[AddComponentMenu("Interactivity/Requirements/IA Not")]
public class IANot : InteractionRequirement
{
	// Token: 0x0600047D RID: 1149 RVA: 0x00015F98 File Offset: 0x00014198
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		using (List<InteractionRequirement>.Enumerator enumerator = this.Requirements.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsRequirementMet(myPlayerData))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600047E RID: 1150 RVA: 0x00015FF4 File Offset: 0x000141F4
	public void OnEnable()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated += this.OnChildRequirementUpdated;
		}
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x00016050 File Offset: 0x00014250
	private void OnChildRequirementUpdated()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x06000480 RID: 1152 RVA: 0x00016058 File Offset: 0x00014258
	public void OnDisable()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated -= this.OnChildRequirementUpdated;
		}
	}

	// Token: 0x04000378 RID: 888
	public List<InteractionRequirement> Requirements = new List<InteractionRequirement>();
}
