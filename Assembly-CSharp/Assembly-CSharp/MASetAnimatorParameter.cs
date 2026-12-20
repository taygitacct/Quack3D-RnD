using System;
using UnityEngine;

// Token: 0x02000145 RID: 325
[AddComponentMenu("Interactivity/Machine Actions/MA Set Animator Parameter")]
public class MASetAnimatorParameter : ListenerAction
{
	// Token: 0x04000420 RID: 1056
	public NPCSpawn npcSpawn;

	// Token: 0x04000421 RID: 1057
	public AnimatorParameterType animatorParameterType;

	// Token: 0x04000422 RID: 1058
	public string parameterName;

	// Token: 0x04000423 RID: 1059
	public int valueInt;

	// Token: 0x04000424 RID: 1060
	public float valueFloat;

	// Token: 0x04000425 RID: 1061
	public bool valueBool;

	// Token: 0x04000426 RID: 1062
	public bool valueTrigger;
}
