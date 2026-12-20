using System;
using UnityEngine;

// Token: 0x020000F9 RID: 249
[AddComponentMenu("Interactivity/Requirements/IA Class Equipped Required")]
public class IAClassEquippedRequired : InteractionRequirement
{
	// Token: 0x0600041E RID: 1054 RVA: 0x00015108 File Offset: 0x00013308
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.CurrentClass.ClassID == this.ClassID;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x00015137 File Offset: 0x00013337
	private void OnEnable()
	{
		Session.MyPlayerData.ClassEquipped += this.OnClassEquipped;
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x0001514F File Offset: 0x0001334F
	private void OnClassEquipped(int id)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x00015157 File Offset: 0x00013357
	private void OnDisable()
	{
		Session.MyPlayerData.ClassEquipped -= this.OnClassEquipped;
	}

	// Token: 0x04000342 RID: 834
	public int ClassID;

	// Token: 0x04000343 RID: 835
	public bool Not;
}
