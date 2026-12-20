using System;
using UnityEngine;

// Token: 0x02000603 RID: 1539
public class QuestListItem : MonoBehaviour
{
	// Token: 0x060026F9 RID: 9977 RVA: 0x000E6214 File Offset: 0x000E4414
	private void OnClick()
	{
		if (this.onClick != null)
		{
			this.onClick(base.gameObject);
		}
	}

	// Token: 0x040024E1 RID: 9441
	public Quest quest;

	// Token: 0x040024E2 RID: 9442
	public UIEventListener.VoidDelegate onClick;
}
