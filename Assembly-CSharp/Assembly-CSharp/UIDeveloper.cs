using System;
using UnityEngine;

// Token: 0x02000610 RID: 1552
public class UIDeveloper : MonoBehaviour
{
	// Token: 0x0600273C RID: 10044 RVA: 0x000E70AE File Offset: 0x000E52AE
	private void OnEnable()
	{
		this.devBtnApop.value = SettingsManager.DevBtnApopID;
		this.alwaysShowDevBtn.value = SettingsManager.DevBtnAlwaysShow;
	}

	// Token: 0x0600273D RID: 10045 RVA: 0x000E70DA File Offset: 0x000E52DA
	public void ResetToDefault()
	{
		this.devBtnApop.value = SettingsManager.DevBtnApopID.Default;
		this.alwaysShowDevBtn.value = SettingsManager.DevBtnAlwaysShow.Default;
	}

	// Token: 0x0600273E RID: 10046 RVA: 0x000E7108 File Offset: 0x000E5308
	public void OnDevBtnApopChanged()
	{
		int num;
		if (int.TryParse(this.devBtnApop.value, out num))
		{
			SettingsManager.DevBtnApopID.Set(this.devBtnApop.value, true, true, true);
		}
	}

	// Token: 0x0600273F RID: 10047 RVA: 0x000E7141 File Offset: 0x000E5341
	public void OnAlwaysShowDevBtnChanged()
	{
		SettingsManager.DevBtnAlwaysShow.Set(this.alwaysShowDevBtn.value, true, true, true);
	}

	// Token: 0x0400250A RID: 9482
	public UIInput devBtnApop;

	// Token: 0x0400250B RID: 9483
	public UIToggle alwaysShowDevBtn;
}
