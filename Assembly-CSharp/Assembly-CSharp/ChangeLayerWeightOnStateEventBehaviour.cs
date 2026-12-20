using System;
using UnityEngine;

// Token: 0x02000274 RID: 628
public class ChangeLayerWeightOnStateEventBehaviour : StateMachineBehaviour
{
	// Token: 0x06001103 RID: 4355 RVA: 0x0006382C File Offset: 0x00061A2C
	public void ChangeLayerWeight(Animator animator, AnimatorStateInfo animatorStateInfo)
	{
		if (animator.GetLayerIndex(this.layerNameToChangeWeightOnStateEvent) == -1)
		{
			Debug.Log(animator.gameObject.name + " tried to Change Layer Weight of the " + this.layerNameToChangeWeightOnStateEvent + " but the layer was not found.");
			return;
		}
		if (this.layerChangeDuration <= 0f || this.stateEventWhenToChangeLayerWeight == StateEventWhenToChangeLayerWeight.OnStateExit)
		{
			this.layerWeightChangeLerp = 1f;
			animator.SetLayerWeight(animator.GetLayerIndex(this.layerNameToChangeWeightOnStateEvent), this.layerWeightToChangeOnStateEvent);
			return;
		}
		this.currentLayerWeight = animator.GetLayerWeight(animator.GetLayerIndex(this.layerNameToChangeWeightOnStateEvent));
		this.layerWeightChangeLerp = 0f;
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x000638CB File Offset: 0x00061ACB
	public override void OnStateExit(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		if (animator.GetLayerWeight(layerIndex) < this.layerWeightThresholdToTrigger)
		{
			return;
		}
		if (this.stateEventWhenToChangeLayerWeight == StateEventWhenToChangeLayerWeight.OnStateExit || (this.layerWeightChangeLerp > 0f && this.layerWeightChangeLerp < 1f))
		{
			this.ChangeLayerWeight(animator, animatorStateInfo);
		}
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x00063908 File Offset: 0x00061B08
	public override void OnStateEnter(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		if (animator.GetLayerWeight(layerIndex) < this.layerWeightThresholdToTrigger)
		{
			return;
		}
		this.startTime = Time.time + this.layerChangeDelay;
		this.transitionHashToThisState = animator.GetAnimatorTransitionInfo(layerIndex).fullPathHash;
		if (this.stateEventWhenToChangeLayerWeight == StateEventWhenToChangeLayerWeight.OnStateEnter)
		{
			this.ChangeLayerWeight(animator, animatorStateInfo);
		}
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x0006395C File Offset: 0x00061B5C
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.layerChangeDelay > 0f && Time.time < this.startTime)
		{
			return;
		}
		if (this.stateEventWhenToChangeLayerWeight == StateEventWhenToChangeLayerWeight.OnStateEnter && this.layerChangeDuration > 0f)
		{
			this.currentTransitionHash = animator.GetAnimatorTransitionInfo(layerIndex).fullPathHash;
			if (this.layerWeightChangeLerp < 1f && (this.currentTransitionHash == 0 || this.currentTransitionHash == this.transitionHashToThisState))
			{
				this.layerWeightChangeLerp += Time.deltaTime / this.layerChangeDuration;
				animator.SetLayerWeight(animator.GetLayerIndex(this.layerNameToChangeWeightOnStateEvent), Mathf.Lerp(this.currentLayerWeight, this.layerWeightToChangeOnStateEvent, this.layerWeightChangeLerp));
			}
		}
	}

	// Token: 0x04000CA2 RID: 3234
	public StateEventWhenToChangeLayerWeight stateEventWhenToChangeLayerWeight;

	// Token: 0x04000CA3 RID: 3235
	public string layerNameToChangeWeightOnStateEvent;

	// Token: 0x04000CA4 RID: 3236
	public float layerWeightToChangeOnStateEvent;

	// Token: 0x04000CA5 RID: 3237
	public float layerChangeDuration;

	// Token: 0x04000CA6 RID: 3238
	public float layerChangeDelay;

	// Token: 0x04000CA7 RID: 3239
	private float startTime;

	// Token: 0x04000CA8 RID: 3240
	private float currentLayerWeight;

	// Token: 0x04000CA9 RID: 3241
	private float layerWeightChangeLerp;

	// Token: 0x04000CAA RID: 3242
	public int selectedLayerNameIndex;

	// Token: 0x04000CAB RID: 3243
	private int transitionHashToThisState;

	// Token: 0x04000CAC RID: 3244
	private int currentTransitionHash;

	// Token: 0x04000CAD RID: 3245
	public float layerWeightThresholdToTrigger;
}
