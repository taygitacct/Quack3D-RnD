using System;
using UnityEngine;

// Token: 0x02000696 RID: 1686
[RequireComponent(typeof(UIButton))]
public class UIJumpButton : MonoBehaviour
{
	// Token: 0x06002EAF RID: 11951 RVA: 0x0012CB2D File Offset: 0x0012AD2D
	public void OnPress(bool pressed)
	{
		if (pressed)
		{
			Action pressed2 = this.Pressed;
			if (pressed2 == null)
			{
				return;
			}
			pressed2();
		}
	}

	// Token: 0x04002CC1 RID: 11457
	public UIActionBar actionBar;

	// Token: 0x04002CC2 RID: 11458
	public Action Pressed;
}
