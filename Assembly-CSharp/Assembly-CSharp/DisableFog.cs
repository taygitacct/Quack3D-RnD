using System;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class DisableFog : MonoBehaviour
{
	// Token: 0x06000181 RID: 385 RVA: 0x0000C2A6 File Offset: 0x0000A4A6
	private void OnPreRender()
	{
		this.isFogEnabled = RenderSettings.fog;
		RenderSettings.fog = false;
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000C2B9 File Offset: 0x0000A4B9
	private void OnPostRender()
	{
		RenderSettings.fog = this.isFogEnabled;
	}

	// Token: 0x0400013E RID: 318
	private bool isFogEnabled;
}
