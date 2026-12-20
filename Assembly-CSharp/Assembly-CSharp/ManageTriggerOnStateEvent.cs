using System;
using UnityEngine;

// Token: 0x02000282 RID: 642
public class ManageTriggerOnStateEvent : StateMachineBehaviour
{
	// Token: 0x060011DC RID: 4572 RVA: 0x0006837D File Offset: 0x0006657D
	public void SetTrigger(Animator animator)
	{
		animator.SetTrigger(this.parameterToTriggerOnStateEvent);
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x0006838B File Offset: 0x0006658B
	public void ResetTrigger(Animator animator)
	{
		animator.ResetTrigger(this.parameterToTriggerOnStateEvent);
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x00068399 File Offset: 0x00066599
	public void ProcessTrigger(Animator animator)
	{
		if (this.triggerActionToManageOnStateEvent == TriggerActionToManageOnStateEvent.SetTrigger)
		{
			animator.SetTrigger(this.parameterToTriggerOnStateEvent);
			return;
		}
		if (this.triggerActionToManageOnStateEvent == TriggerActionToManageOnStateEvent.ResetTrigger)
		{
			animator.SetTrigger(this.parameterToTriggerOnStateEvent);
		}
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x000683C8 File Offset: 0x000665C8
	public override void OnStateEnter(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		if (animator.GetLayerWeight(layerIndex) < this.layerWeightThresholdToTrigger)
		{
			return;
		}
		if (this.stateEventWhenToManageTrigger == StateEventWhenToManageTrigger.OnStateEnter)
		{
			if (this.delayToManageTriggerMin == 0f)
			{
				this.ProcessTrigger(animator);
				this.manageTriggerStarted = false;
				return;
			}
			if (this.randomizeDelayBetweenTwoValues)
			{
				this.timeToManageTrigger = Time.time + UnityEngine.Random.Range(this.delayToManageTriggerMin, this.delayToManageTriggerMax);
			}
			else
			{
				this.timeToManageTrigger = Time.time + this.delayToManageTriggerMin;
			}
			this.manageTriggerStarted = true;
		}
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x00068449 File Offset: 0x00066649
	public override void OnStateExit(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		if (animator.GetLayerWeight(layerIndex) < this.layerWeightThresholdToTrigger)
		{
			return;
		}
		if (this.stateEventWhenToManageTrigger == StateEventWhenToManageTrigger.OnStateExit)
		{
			this.SetTrigger(animator);
		}
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x0006846C File Offset: 0x0006666C
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		if (animator.GetLayerWeight(layerIndex) < this.layerWeightThresholdToTrigger)
		{
			return;
		}
		if (this.stateEventWhenToManageTrigger == StateEventWhenToManageTrigger.OnStateUpdate && Time.time > this.timeToManageTrigger)
		{
			this.ProcessTrigger(animator);
			return;
		}
		if (this.manageTriggerStarted && Time.time > this.timeToManageTrigger)
		{
			this.manageTriggerStarted = false;
			this.ProcessTrigger(animator);
		}
	}

	// Token: 0x04000D2E RID: 3374
	public StateEventWhenToManageTrigger stateEventWhenToManageTrigger;

	// Token: 0x04000D2F RID: 3375
	public TriggerActionToManageOnStateEvent triggerActionToManageOnStateEvent;

	// Token: 0x04000D30 RID: 3376
	public string parameterToTriggerOnStateEvent = "";

	// Token: 0x04000D31 RID: 3377
	public float delayToManageTriggerMin;

	// Token: 0x04000D32 RID: 3378
	public bool randomizeDelayBetweenTwoValues;

	// Token: 0x04000D33 RID: 3379
	public float delayToManageTriggerMax;

	// Token: 0x04000D34 RID: 3380
	private float timeToManageTrigger;

	// Token: 0x04000D35 RID: 3381
	public float layerWeightThresholdToTrigger;

	// Token: 0x04000D36 RID: 3382
	private bool manageTriggerStarted;
}
