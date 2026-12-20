using System;
using System.Globalization;
using UnityEngine;

// Token: 0x0200027B RID: 635
public class EntityAssetData : MonoBehaviour
{
	// Token: 0x06001145 RID: 4421 RVA: 0x00064C14 File Offset: 0x00062E14
	public void StartTrail()
	{
		Action trailStart = this.TrailStart;
		if (trailStart == null)
		{
			return;
		}
		trailStart();
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x00064C26 File Offset: 0x00062E26
	public void EndTrail()
	{
		Action trailEnd = this.TrailEnd;
		if (trailEnd == null)
		{
			return;
		}
		trailEnd();
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x00064C38 File Offset: 0x00062E38
	public void OnRunStepLand()
	{
		Action runStepLand = this.RunStepLand;
		if (runStepLand == null)
		{
			return;
		}
		runStepLand();
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x00064C4A File Offset: 0x00062E4A
	public void OnJumpBegin()
	{
		Action jumpBegin = this.JumpBegin;
		if (jumpBegin == null)
		{
			return;
		}
		jumpBegin();
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x00064C5C File Offset: 0x00062E5C
	public void OnJumpLand()
	{
		Action jumpLand = this.JumpLand;
		if (jumpLand == null)
		{
			return;
		}
		jumpLand();
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x00064C6E File Offset: 0x00062E6E
	public void MountWeapons(AnimationEvent ae)
	{
		Action sheathe = this.Sheathe;
		if (sheathe == null)
		{
			return;
		}
		sheathe();
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x00064C80 File Offset: 0x00062E80
	public void GrabWeapons(AnimationEvent ae)
	{
		Action unsheathe = this.Unsheathe;
		if (unsheathe == null)
		{
			return;
		}
		unsheathe();
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x00064C92 File Offset: 0x00062E92
	public void Animation3DSoundEvent(AnimationEvent ae)
	{
		Action animation3DSoundEventAction = this.Animation3DSoundEventAction;
		if (animation3DSoundEventAction == null)
		{
			return;
		}
		animation3DSoundEventAction();
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x00064CA4 File Offset: 0x00062EA4
	public void Animation2DSoundEvent(AnimationEvent ae)
	{
		Action animation2DSoundEventAction = this.Animation2DSoundEventAction;
		if (animation2DSoundEventAction == null)
		{
			return;
		}
		animation2DSoundEventAction();
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x00064CB6 File Offset: 0x00062EB6
	public void PlayEffect(AnimationEvent ae)
	{
		Action<AnimationEvent> playEffectAction = this.PlayEffectAction;
		if (playEffectAction == null)
		{
			return;
		}
		playEffectAction(ae);
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x00064CC9 File Offset: 0x00062EC9
	public void PlayEmoteEffect(AnimationEvent ae)
	{
		Action<AnimationEvent> playEmoteEffectAction = this.PlayEmoteEffectAction;
		if (playEmoteEffectAction == null)
		{
			return;
		}
		playEmoteEffectAction(ae);
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x00064CDC File Offset: 0x00062EDC
	public void PauseEffect(AnimationEvent ae)
	{
		Action<AnimationEvent> pauseEffectAction = this.PauseEffectAction;
		if (pauseEffectAction == null)
		{
			return;
		}
		pauseEffectAction(ae);
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x00064CEF File Offset: 0x00062EEF
	public void PauseEmoteEffect(AnimationEvent ae)
	{
		Action<AnimationEvent> pauseEmoteEffectAction = this.PauseEmoteEffectAction;
		if (pauseEmoteEffectAction == null)
		{
			return;
		}
		pauseEmoteEffectAction(ae);
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x00064D02 File Offset: 0x00062F02
	public void StopEffect(AnimationEvent ae)
	{
		Action<AnimationEvent> stopEffectAction = this.StopEffectAction;
		if (stopEffectAction == null)
		{
			return;
		}
		stopEffectAction(ae);
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x00064D15 File Offset: 0x00062F15
	public void StopEmoteEffect(AnimationEvent ae)
	{
		Action<AnimationEvent> stopEmoteEffectAction = this.StopEmoteEffectAction;
		if (stopEmoteEffectAction == null)
		{
			return;
		}
		stopEmoteEffectAction(ae);
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x00064D28 File Offset: 0x00062F28
	public void EnableObject(AnimationEvent ae)
	{
		Action<AnimationEvent> enableObjectAction = this.EnableObjectAction;
		if (enableObjectAction == null)
		{
			return;
		}
		enableObjectAction(ae);
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x00064D3B File Offset: 0x00062F3B
	public void EnableEmoteObject(AnimationEvent ae)
	{
		Action<AnimationEvent> enableEmoteObjectAction = this.EnableEmoteObjectAction;
		if (enableEmoteObjectAction == null)
		{
			return;
		}
		enableEmoteObjectAction(ae);
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x00064D4E File Offset: 0x00062F4E
	public void DisableObject(AnimationEvent ae)
	{
		Action<AnimationEvent> disableObjectAction = this.DisableObjectAction;
		if (disableObjectAction == null)
		{
			return;
		}
		disableObjectAction(ae);
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x00064D61 File Offset: 0x00062F61
	public void DisableEmoteObject(AnimationEvent ae)
	{
		Action<AnimationEvent> disableEmoteObjectAction = this.DisableEmoteObjectAction;
		if (disableEmoteObjectAction == null)
		{
			return;
		}
		disableEmoteObjectAction(ae);
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x00064D74 File Offset: 0x00062F74
	public void SubscribeEffectTriggerHandlers(Entity targetHandler)
	{
		this.PlayEmoteEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.PlayEmoteEffectAction, new Action<AnimationEvent>(targetHandler.HandlePlayEmoteEffect));
		this.PauseEmoteEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.PauseEmoteEffectAction, new Action<AnimationEvent>(targetHandler.HandlePauseEmoteEffect));
		this.UnpauseEmoteEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.UnpauseEmoteEffectAction, new Action<AnimationEvent>(targetHandler.HandleUnpauseEmoteEffect));
		this.StopEmoteEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.StopEmoteEffectAction, new Action<AnimationEvent>(targetHandler.HandleStopEmoteEffect));
		this.EnableEmoteObjectAction = (Action<AnimationEvent>)Delegate.Combine(this.EnableEmoteObjectAction, new Action<AnimationEvent>(targetHandler.HandleEnableEmoteObject));
		this.DisableEmoteObjectAction = (Action<AnimationEvent>)Delegate.Combine(this.DisableEmoteObjectAction, new Action<AnimationEvent>(targetHandler.HandleDisableEmoteObject));
		base.TryGetComponent<EffectTrigger>(out this.rootCharEffectTrigger);
		if (this.rootCharEffectTrigger != null)
		{
			this.PlayEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.PlayEffectAction, new Action<AnimationEvent>(this.rootCharEffectTrigger.PlayEffect));
			this.PauseEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.PauseEffectAction, new Action<AnimationEvent>(this.rootCharEffectTrigger.PauseEffect));
			this.UnpauseEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.UnpauseEffectAction, new Action<AnimationEvent>(this.rootCharEffectTrigger.UnpauseEffect));
			this.StopEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.StopEffectAction, new Action<AnimationEvent>(this.rootCharEffectTrigger.StopEffect));
			this.EnableObjectAction = (Action<AnimationEvent>)Delegate.Combine(this.EnableObjectAction, new Action<AnimationEvent>(this.rootCharEffectTrigger.EnableObject));
			this.DisableObjectAction = (Action<AnimationEvent>)Delegate.Combine(this.DisableObjectAction, new Action<AnimationEvent>(this.rootCharEffectTrigger.DisableObject));
			return;
		}
		this.PlayEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.PlayEffectAction, new Action<AnimationEvent>(targetHandler.HandlePlayEffect));
		this.PauseEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.PauseEffectAction, new Action<AnimationEvent>(targetHandler.HandlePauseEffect));
		this.UnpauseEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.UnpauseEffectAction, new Action<AnimationEvent>(targetHandler.HandleUnpauseEffect));
		this.StopEffectAction = (Action<AnimationEvent>)Delegate.Combine(this.StopEffectAction, new Action<AnimationEvent>(targetHandler.HandleStopEffect));
		this.EnableObjectAction = (Action<AnimationEvent>)Delegate.Combine(this.EnableObjectAction, new Action<AnimationEvent>(targetHandler.HandleEnableObject));
		this.DisableObjectAction = (Action<AnimationEvent>)Delegate.Combine(this.DisableObjectAction, new Action<AnimationEvent>(targetHandler.HandleDisableObject));
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x00065024 File Offset: 0x00063224
	public void UnsubscribeAllEventsFromAnimationEventAction(Action<AnimationEvent> handlerObject)
	{
		if (handlerObject == null)
		{
			return;
		}
		Delegate[] invocationList = handlerObject.GetInvocationList();
		if (invocationList.Length == 0)
		{
			return;
		}
		for (int i = 0; i < invocationList.Length; i++)
		{
			handlerObject = (Action<AnimationEvent>)Delegate.Remove(handlerObject, (Action<AnimationEvent>)invocationList[i]);
		}
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x00065064 File Offset: 0x00063264
	public void UnsubcribeAllEventsFromEffectTriggerActions()
	{
		this.UnsubscribeAllEventsFromAnimationEventAction(this.PlayEffectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.PauseEffectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.UnpauseEffectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.StopEffectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.EnableObjectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.DisableObjectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.PlayEmoteEffectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.PauseEmoteEffectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.UnpauseEmoteEffectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.StopEmoteEffectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.EnableEmoteObjectAction);
		this.UnsubscribeAllEventsFromAnimationEventAction(this.DisableEmoteObjectAction);
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x00065104 File Offset: 0x00063304
	public void OnSpellImpact(AnimationEvent animationEvent)
	{
		string stringParameter = animationEvent.stringParameter;
		int num = 1;
		float arg = 1f;
		if (!string.IsNullOrEmpty(stringParameter))
		{
			string[] array = stringParameter.Replace(" ", "").Split(',', StringSplitOptions.None);
			if (array.Length >= 1)
			{
				num = Convert.ToInt32(array[0]);
				if (num < 1)
				{
					num = 1;
				}
				arg = 1f / (float)num;
				if (array.Length > 1)
				{
					arg = Convert.ToSingle(array[1], CultureInfo.InvariantCulture);
				}
			}
		}
		Action<int, int, float> spellImpact = this.SpellImpact;
		if (spellImpact == null)
		{
			return;
		}
		spellImpact(animationEvent.animatorStateInfo.shortNameHash, num, arg);
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x00065194 File Offset: 0x00063394
	public void OnCastFx()
	{
		Action castFx = this.CastFx;
		if (castFx == null)
		{
			return;
		}
		castFx();
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x000651A8 File Offset: 0x000633A8
	public void OnProjectile(AnimationEvent animationEvent)
	{
		string stringParameter = animationEvent.stringParameter;
		int num = 1;
		float arg = 1f;
		if (!string.IsNullOrEmpty(stringParameter))
		{
			string[] array = stringParameter.Replace(" ", "").Split(',', StringSplitOptions.None);
			if (array.Length >= 1)
			{
				num = Convert.ToInt32(array[0], CultureInfo.InvariantCulture);
				if (num < 1)
				{
					num = 1;
				}
				arg = 1f / (float)num;
				if (array.Length > 1)
				{
					try
					{
						arg = Convert.ToSingle(array[1], CultureInfo.InvariantCulture);
					}
					catch (Exception ex)
					{
						Debug.LogError("Invalid impact data in the animation");
						Debug.LogError(ex.ToString());
					}
				}
			}
		}
		Action<int, int, float> makeProjectile = this.MakeProjectile;
		if (makeProjectile == null)
		{
			return;
		}
		makeProjectile(animationEvent.animatorStateInfo.shortNameHash, num, arg);
	}

	// Token: 0x04000CCB RID: 3275
	public Transform HeadSpot;

	// Token: 0x04000CCC RID: 3276
	public Transform HitSpot;

	// Token: 0x04000CCD RID: 3277
	public Transform CastSpot;

	// Token: 0x04000CCE RID: 3278
	public Transform CameraSpot;

	// Token: 0x04000CCF RID: 3279
	public Transform RightWeaponMount;

	// Token: 0x04000CD0 RID: 3280
	public Transform LeftWeaponMount;

	// Token: 0x04000CD1 RID: 3281
	public Transform RightShoulderMount;

	// Token: 0x04000CD2 RID: 3282
	public Transform LeftShoulderMount;

	// Token: 0x04000CD3 RID: 3283
	public Transform HelmetMount;

	// Token: 0x04000CD4 RID: 3284
	public Transform RiderMount;

	// Token: 0x04000CD5 RID: 3285
	public Transform FemaleRiderMount;

	// Token: 0x04000CD6 RID: 3286
	public Transform ProbeAnchor;

	// Token: 0x04000CD7 RID: 3287
	public float Radius = 1f;

	// Token: 0x04000CD8 RID: 3288
	public Action RunStepLand;

	// Token: 0x04000CD9 RID: 3289
	public Action JumpBegin;

	// Token: 0x04000CDA RID: 3290
	public Action JumpLand;

	// Token: 0x04000CDB RID: 3291
	public Action CastFx;

	// Token: 0x04000CDC RID: 3292
	public Action<int, int, float> MakeProjectile;

	// Token: 0x04000CDD RID: 3293
	public Action<int, int, float> SpellImpact;

	// Token: 0x04000CDE RID: 3294
	public Action TrailStart;

	// Token: 0x04000CDF RID: 3295
	public Action TrailEnd;

	// Token: 0x04000CE0 RID: 3296
	public Action Sheathe;

	// Token: 0x04000CE1 RID: 3297
	public Action Unsheathe;

	// Token: 0x04000CE2 RID: 3298
	public Action Animation3DSoundEventAction;

	// Token: 0x04000CE3 RID: 3299
	public Action Animation2DSoundEventAction;

	// Token: 0x04000CE4 RID: 3300
	public Action<AnimationEvent> PlayEffectAction;

	// Token: 0x04000CE5 RID: 3301
	public Action<AnimationEvent> PauseEffectAction;

	// Token: 0x04000CE6 RID: 3302
	public Action<AnimationEvent> UnpauseEffectAction;

	// Token: 0x04000CE7 RID: 3303
	public Action<AnimationEvent> StopEffectAction;

	// Token: 0x04000CE8 RID: 3304
	public Action<AnimationEvent> EnableObjectAction;

	// Token: 0x04000CE9 RID: 3305
	public Action<AnimationEvent> DisableObjectAction;

	// Token: 0x04000CEA RID: 3306
	public Action<AnimationEvent> PlayEmoteEffectAction;

	// Token: 0x04000CEB RID: 3307
	public Action<AnimationEvent> PauseEmoteEffectAction;

	// Token: 0x04000CEC RID: 3308
	public Action<AnimationEvent> UnpauseEmoteEffectAction;

	// Token: 0x04000CED RID: 3309
	public Action<AnimationEvent> StopEmoteEffectAction;

	// Token: 0x04000CEE RID: 3310
	public Action<AnimationEvent> EnableEmoteObjectAction;

	// Token: 0x04000CEF RID: 3311
	public Action<AnimationEvent> DisableEmoteObjectAction;

	// Token: 0x04000CF0 RID: 3312
	public EffectTrigger rootCharEffectTrigger;
}
