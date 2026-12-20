using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002D3 RID: 723
public class ApopRequest
{
	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x060015BC RID: 5564 RVA: 0x00083ED0 File Offset: 0x000820D0
	public bool IsOwnerDestroyed
	{
		get
		{
			if (this.SetApops != null)
			{
				UnityEngine.Object @object = this.SetApops.Target as UnityEngine.Object;
				if (@object != null)
				{
					return @object == null;
				}
			}
			return false;
		}
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x00083F02 File Offset: 0x00082102
	public ApopRequest(List<int> apopIds, Action<List<NPCIA>> setApopsAction)
	{
		this.ids = apopIds;
		this.SetApops = setApopsAction;
		this.IsComplete = false;
	}

	// Token: 0x04001062 RID: 4194
	public readonly List<int> ids;

	// Token: 0x04001063 RID: 4195
	public readonly Action<List<NPCIA>> SetApops;

	// Token: 0x04001064 RID: 4196
	public bool IsComplete;
}
