using System;
using UnityEngine;

// Token: 0x02000148 RID: 328
[AddComponentMenu("Interactivity/Machine Actions/MA Set CT State")]
public class MASetCTState : ListenerAction
{
	// Token: 0x0400042A RID: 1066
	public ClientTrigger clientTrigger;

	// Token: 0x0400042B RID: 1067
	public byte state;

	// Token: 0x0400042C RID: 1068
	public bool onlyUser;
}
