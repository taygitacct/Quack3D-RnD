using System;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class SettingsMenu : MonoBehaviour
{
	// Token: 0x060001CA RID: 458 RVA: 0x0000D37D File Offset: 0x0000B57D
	public void ToggleActive()
	{
		this.showSettings = !this.showSettings;
		base.gameObject.SetActive(this.showSettings);
	}

	// Token: 0x04000170 RID: 368
	private bool showSettings;
}
