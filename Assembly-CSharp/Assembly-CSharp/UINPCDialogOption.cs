using System;
using UnityEngine;

// Token: 0x020006AB RID: 1707
public class UINPCDialogOption : MonoBehaviour
{
	// Token: 0x140000E0 RID: 224
	// (add) Token: 0x06003078 RID: 12408 RVA: 0x0014DE6C File Offset: 0x0014C06C
	// (remove) Token: 0x06003079 RID: 12409 RVA: 0x0014DEA4 File Offset: 0x0014C0A4
	public virtual event Action<UINPCDialogOption> Clicked;

	// Token: 0x0600307A RID: 12410 RVA: 0x0014DED9 File Offset: 0x0014C0D9
	public virtual void OnClick()
	{
		if (this.Clicked != null)
		{
			this.Clicked(this);
		}
	}

	// Token: 0x04002E73 RID: 11891
	public NPCIA npcia;

	// Token: 0x04002E74 RID: 11892
	public UILabel buttonTitle;

	// Token: 0x04002E75 RID: 11893
	public UISprite icon;

	// Token: 0x04002E76 RID: 11894
	public UISprite GuideIcon;

	// Token: 0x04002E77 RID: 11895
	public PulseColor pulse;

	// Token: 0x04002E78 RID: 11896
	public UISprite Lock;
}
