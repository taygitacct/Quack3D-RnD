using System;
using UnityEngine;

// Token: 0x02000275 RID: 629
public class ChangeParameterOnStateEvent : StateMachineBehaviour
{
	// Token: 0x06001108 RID: 4360 RVA: 0x00063A20 File Offset: 0x00061C20
	public void SetParameterValue(Animator animator, AnimatorStateInfo animatorStateInfo)
	{
		if (this.changeParameterValueType == ChangeParameterOnStateEvent.ChangeParameterValueType.Integer)
		{
			animator.SetInteger(this.parameterName, this.integerTargetParameterValue);
			return;
		}
		if (this.changeParameterValueType == ChangeParameterOnStateEvent.ChangeParameterValueType.Boolean)
		{
			animator.SetBool(this.parameterName, this.booleanTargetParameterValue);
			return;
		}
		if (this.changeParameterValueType == ChangeParameterOnStateEvent.ChangeParameterValueType.Float)
		{
			if (this.parameterChangeDuration <= 0f)
			{
				this.parameterChangeLerp = 1f;
				animator.SetFloat(this.parameterName, this.floatTargetParameterValue);
				return;
			}
			this.currentParameterValue = animator.GetFloat(this.parameterName);
			this.parameterChangeLerp = 0f;
		}
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x00063AB8 File Offset: 0x00061CB8
	public override void OnStateEnter(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		if (animator.GetLayerWeight(layerIndex) < this.layerWeightThresholdToTrigger)
		{
			return;
		}
		this.transitionHashToThisState = animator.GetAnimatorTransitionInfo(layerIndex).fullPathHash;
		if (this.stateEventWhenToChangeParameterValue == ChangeParameterOnStateEvent.StateEventWhenToChangeParameterValue.OnStateEnter)
		{
			if (this.delayToManageParameterMin == 0f)
			{
				this.SetParameterValue(animator, animatorStateInfo);
				this.manageParameterStarted = false;
				return;
			}
			if (this.randomizeDelayBetweenTwoValues)
			{
				this.timeToManageParameter = Time.time + UnityEngine.Random.Range(this.delayToManageParameterMin, this.delayToManageParameterMax);
			}
			else
			{
				this.timeToManageParameter = Time.time + this.delayToManageParameterMin;
			}
			this.manageParameterStarted = true;
		}
	}

	// Token: 0x0600110A RID: 4362 RVA: 0x00063B4F File Offset: 0x00061D4F
	public override void OnStateExit(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		if (animator.GetLayerWeight(layerIndex) < this.layerWeightThresholdToTrigger)
		{
			return;
		}
		if (this.stateEventWhenToChangeParameterValue == ChangeParameterOnStateEvent.StateEventWhenToChangeParameterValue.OnStateExit || (this.parameterChangeLerp > 0f && this.parameterChangeLerp < 1f))
		{
			this.SetParameterValue(animator, animatorStateInfo);
		}
	}

	// Token: 0x0600110B RID: 4363 RVA: 0x00063B8C File Offset: 0x00061D8C
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
	{
		if (animator.GetLayerWeight(layerIndex) < this.layerWeightThresholdToTrigger)
		{
			return;
		}
		if (this.stateEventWhenToChangeParameterValue == ChangeParameterOnStateEvent.StateEventWhenToChangeParameterValue.OnStateEnter && Time.time > this.timeToManageParameter)
		{
			this.currentTransitionHash = animator.GetAnimatorTransitionInfo(layerIndex).fullPathHash;
			if (this.changeParameterValueType == ChangeParameterOnStateEvent.ChangeParameterValueType.Float && this.parameterChangeDuration > 0f)
			{
				if (this.parameterChangeLerp < 1f && (this.currentTransitionHash == 0 || this.currentTransitionHash == this.transitionHashToThisState))
				{
					this.parameterChangeLerp += Time.deltaTime / this.parameterChangeDuration;
					animator.SetFloat(this.parameterName, Mathf.Lerp(this.currentParameterValue, this.floatTargetParameterValue, this.parameterChangeLerp));
					return;
				}
			}
			else if (this.changeParameterValueType == ChangeParameterOnStateEvent.ChangeParameterValueType.Integer)
			{
				this.SetParameterValue(animator, animatorStateInfo);
			}
		}
	}

	// Token: 0x04000CAE RID: 3246
	public ChangeParameterOnStateEvent.StateEventWhenToChangeParameterValue stateEventWhenToChangeParameterValue;

	// Token: 0x04000CAF RID: 3247
	public ChangeParameterOnStateEvent.ChangeParameterValueType changeParameterValueType;

	// Token: 0x04000CB0 RID: 3248
	public string parameterName = "";

	// Token: 0x04000CB1 RID: 3249
	public string parameterType = "";

	// Token: 0x04000CB2 RID: 3250
	public string parameterDefaultValue = "";

	// Token: 0x04000CB3 RID: 3251
	public int integerTargetParameterValue;

	// Token: 0x04000CB4 RID: 3252
	public float floatTargetParameterValue;

	// Token: 0x04000CB5 RID: 3253
	public bool booleanTargetParameterValue;

	// Token: 0x04000CB6 RID: 3254
	public float parameterChangeDuration;

	// Token: 0x04000CB7 RID: 3255
	private float parameterChangeLerp;

	// Token: 0x04000CB8 RID: 3256
	private float currentParameterValue;

	// Token: 0x04000CB9 RID: 3257
	private int transitionHashToThisState;

	// Token: 0x04000CBA RID: 3258
	private int currentTransitionHash;

	// Token: 0x04000CBB RID: 3259
	public float delayToManageParameterMin;

	// Token: 0x04000CBC RID: 3260
	public bool randomizeDelayBetweenTwoValues;

	// Token: 0x04000CBD RID: 3261
	public float delayToManageParameterMax;

	// Token: 0x04000CBE RID: 3262
	private float timeToManageParameter;

	// Token: 0x04000CBF RID: 3263
	private bool manageParameterStarted;

	// Token: 0x04000CC0 RID: 3264
	public float layerWeightThresholdToTrigger;

	// Token: 0x020009CE RID: 2510
	public enum StateEventWhenToChangeParameterValue
	{
		// Token: 0x04003E7B RID: 15995
		OnStateEnter,
		// Token: 0x04003E7C RID: 15996
		OnStateExit
	}

	// Token: 0x020009CF RID: 2511
	public enum ChangeParameterValueType
	{
		// Token: 0x04003E7E RID: 15998
		Boolean,
		// Token: 0x04003E7F RID: 15999
		Integer,
		// Token: 0x04003E80 RID: 16000
		Float
	}
}
