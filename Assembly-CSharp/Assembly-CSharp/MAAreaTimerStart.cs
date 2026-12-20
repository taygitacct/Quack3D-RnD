using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200012D RID: 301
[AddComponentMenu("Interactivity/Machine Actions/MA Area Timer Start")]
public class MAAreaTimerStart : ListenerAction
{
	// Token: 0x040003DB RID: 987
	public string description;

	// Token: 0x040003DC RID: 988
	public float time;

	// Token: 0x040003DD RID: 989
	public bool showUI;

	// Token: 0x040003DE RID: 990
	public List<Machine> machines;
}
