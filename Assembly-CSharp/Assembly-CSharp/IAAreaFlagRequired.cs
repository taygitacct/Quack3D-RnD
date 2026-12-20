using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000F5 RID: 245
[AddComponentMenu("Interactivity/Requirements/IA Area Flag Required")]
public class IAAreaFlagRequired : InteractionRequirement
{
	// Token: 0x0600040A RID: 1034 RVA: 0x00014E0C File Offset: 0x0001300C
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		foreach (KeyValuePair<string, string> keyValuePair in Game.Instance.AreaData.areaFlags)
		{
			if (keyValuePair.Key == this.key)
			{
				if (keyValuePair.Value == this.value)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x00014E90 File Offset: 0x00013090
	public void OnEnable()
	{
		Game.Instance.AreaFlagUpdated += this.OnAreaFlagUpdated;
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x00014EA8 File Offset: 0x000130A8
	public void OnDisable()
	{
		Game.Instance.AreaFlagUpdated -= this.OnAreaFlagUpdated;
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x00014EC0 File Offset: 0x000130C0
	private void OnAreaFlagUpdated(string key, string value)
	{
		if (this.key == key && this.value == value)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x04000339 RID: 825
	public string key;

	// Token: 0x0400033A RID: 826
	public string value;
}
