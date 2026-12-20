using System;
using UnityEngine;

// Token: 0x020006B8 RID: 1720
public class UINewsOption : MonoBehaviour
{
	// Token: 0x140000E2 RID: 226
	// (add) Token: 0x06003197 RID: 12695 RVA: 0x0015D074 File Offset: 0x0015B274
	// (remove) Token: 0x06003198 RID: 12696 RVA: 0x0015D0AC File Offset: 0x0015B2AC
	public event Action<UINewsOption> Clicked;

	// Token: 0x06003199 RID: 12697 RVA: 0x0015D0E1 File Offset: 0x0015B2E1
	public void OnClick()
	{
		if (this.Clicked != null)
		{
			this.Clicked(this);
		}
	}

	// Token: 0x04002F8F RID: 12175
	[HideInInspector]
	public NPCIA npcia;

	// Token: 0x04002F90 RID: 12176
	public UILabel label;

	// Token: 0x04002F91 RID: 12177
	public GameObject selected;
}
