using System;
using UnityEngine;

// Token: 0x02000253 RID: 595
public class FishStateMachineBehaviour : StateMachineBehaviour
{
	// Token: 0x06001002 RID: 4098 RVA: 0x0005DC49 File Offset: 0x0005BE49
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (UnityEngine.Random.value <= this.chance)
		{
			animator.Play(this.stateName, -1, 0.1f);
		}
	}

	// Token: 0x04000BCE RID: 3022
	[Range(0f, 1f)]
	public float chance = 0.02f;

	// Token: 0x04000BCF RID: 3023
	public string stateName;
}
