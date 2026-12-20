using System;
using UnityEngine;

// Token: 0x0200027A RID: 634
public class EndEmoteFxStateMachineBehaviour : StateMachineBehaviour
{
	// Token: 0x06001143 RID: 4419 RVA: 0x00064BF8 File Offset: 0x00062DF8
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.gameObject.GetComponentInParent<PlayerAssetController>() != null;
	}
}
