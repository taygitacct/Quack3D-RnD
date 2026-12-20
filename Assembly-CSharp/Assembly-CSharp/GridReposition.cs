using System;
using UnityEngine;

// Token: 0x020005D6 RID: 1494
public class GridReposition : MonoBehaviour
{
	// Token: 0x06002562 RID: 9570 RVA: 0x000DAE2C File Offset: 0x000D902C
	private void OnEnable()
	{
		this.grid.Reposition();
	}

	// Token: 0x06002563 RID: 9571 RVA: 0x000DAE39 File Offset: 0x000D9039
	private void OnDisable()
	{
		this.grid.Reposition();
	}

	// Token: 0x0400235B RID: 9051
	public UIGrid grid;
}
