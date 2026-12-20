using System;
using UnityEngine;

// Token: 0x0200072B RID: 1835
public class WindowResizeListener : MonoBehaviour
{
	// Token: 0x060034F4 RID: 13556 RVA: 0x00172C43 File Offset: 0x00170E43
	public void Start()
	{
		this.lastWidth = Screen.width;
		this.lastHeight = Screen.height;
	}

	// Token: 0x060034F5 RID: 13557 RVA: 0x00172C5C File Offset: 0x00170E5C
	public void Update()
	{
		float num = (float)SettingsManager.CurrentResolution.width / (float)SettingsManager.CurrentResolution.height;
		int num2 = Screen.width;
		int num3 = Screen.height;
		if (this.lastWidth != num2)
		{
			num3 = (int)Mathf.Round((float)num2 / num);
			Screen.SetResolution(num2, num3, false);
		}
		else if (this.lastHeight != num3)
		{
			num2 = (int)Mathf.Round((float)num3 * num);
			Screen.SetResolution(num2, num3, false);
		}
		this.lastWidth = num2;
		this.lastHeight = num3;
	}

	// Token: 0x04003297 RID: 12951
	private int lastWidth;

	// Token: 0x04003298 RID: 12952
	private int lastHeight;
}
