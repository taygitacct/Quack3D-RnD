using System;
using UnityEngine;

// Token: 0x02000293 RID: 659
public class SheatheCompletedBehaviour : StateMachineBehaviour
{
	// Token: 0x1400001E RID: 30
	// (add) Token: 0x06001308 RID: 4872 RVA: 0x0006F57C File Offset: 0x0006D77C
	// (remove) Token: 0x06001309 RID: 4873 RVA: 0x0006F5B4 File Offset: 0x0006D7B4
	public event Action ActionCompleted;

	// Token: 0x0600130A RID: 4874 RVA: 0x0006F5E9 File Offset: 0x0006D7E9
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.ResetTrigger("CancelAction");
		if (this.ActionCompleted != null)
		{
			this.ActionCompleted();
		}
	}
}
