using System;
using UnityEngine;

// Token: 0x0200026E RID: 622
public class ActionStateMachineBehaviour : StateMachineBehaviour
{
	// Token: 0x14000015 RID: 21
	// (add) Token: 0x06001075 RID: 4213 RVA: 0x00060234 File Offset: 0x0005E434
	// (remove) Token: 0x06001076 RID: 4214 RVA: 0x0006026C File Offset: 0x0005E46C
	public event Action ActionCompleted;

	// Token: 0x06001077 RID: 4215 RVA: 0x000602A1 File Offset: 0x0005E4A1
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.ResetTrigger("CancelAction");
		if (this.ActionCompleted != null)
		{
			this.ActionCompleted();
		}
	}
}
