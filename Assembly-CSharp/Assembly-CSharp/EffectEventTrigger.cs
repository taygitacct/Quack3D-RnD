using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000277 RID: 631
[RequireComponent(typeof(EffectTrigger))]
public class EffectEventTrigger : MonoBehaviour
{
	// Token: 0x0600110F RID: 4367 RVA: 0x00063C94 File Offset: 0x00061E94
	public void PlayStartEffects()
	{
		foreach (EffectEventTrigger.EffectEvent effect in this.startEffects)
		{
			base.StartCoroutine(this.CheckDelayAndExecute(effect));
		}
		this.PlayLoopEffects();
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x00063CF4 File Offset: 0x00061EF4
	public void PlayLoopEffects()
	{
		foreach (EffectEventTrigger.EffectEvent effect in this.loopEffects)
		{
			base.StartCoroutine(this.CheckDelayAndExecute(effect));
		}
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x00063D50 File Offset: 0x00061F50
	public void PlayEndEffects()
	{
		foreach (EffectEventTrigger.EffectEvent effect in this.endEffects)
		{
			base.StartCoroutine(this.CheckDelayAndExecute(effect));
		}
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x00063DAC File Offset: 0x00061FAC
	public void ForceEffectsEnd()
	{
		base.StopAllCoroutines();
		foreach (EffectEventTrigger.EffectEvent effectEvent in this.loopEffects)
		{
			effectEvent.StopEffect();
		}
		foreach (EffectEventTrigger.EffectEvent effect in this.endEffects)
		{
			base.StartCoroutine(this.CheckDelayAndExecute(effect));
		}
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x00063E4C File Offset: 0x0006204C
	public IEnumerator CheckDelayAndExecute(EffectEventTrigger.EffectEvent effect)
	{
		float seconds;
		if (effect.targetType == EffectEventTrigger.EffectEvent.TargetType.ParticleSystem && effect.psAction == EffectEventTrigger.EffectEvent.ParticleActions.Pause)
		{
			seconds = effect.startDelay + effect.pauseTime;
		}
		else
		{
			seconds = effect.startDelay;
		}
		yield return new WaitForSeconds(seconds);
		effect.ExecuteEffect();
		yield break;
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x00063E5B File Offset: 0x0006205B
	public IEnumerator EventTimeline()
	{
		this.PlayStartEffects();
		yield return new WaitForSeconds(this.lifetime);
		this.PlayEndEffects();
		yield break;
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x00063E6A File Offset: 0x0006206A
	public void SetLifetime(float newLifetime)
	{
		this.lifetime = newLifetime;
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x00063E73 File Offset: 0x00062073
	public void Init(float duration)
	{
		if (this.effectEvents.Count <= 0)
		{
			return;
		}
		this.SetLifetime(duration);
		base.StartCoroutine("EventTimeline");
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x00063E97 File Offset: 0x00062097
	public void Init()
	{
		this.Init(this.lifetime);
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x00063EA5 File Offset: 0x000620A5
	public void Start()
	{
		if (this.autoStart)
		{
			this.Init(this.lifetime);
		}
	}

	// Token: 0x04000CC1 RID: 3265
	[Tooltip("After Starting events are called, how long in seconds should the system wait to play all Ending events.")]
	public float lifetime;

	// Token: 0x04000CC2 RID: 3266
	[Tooltip("Play automatically? Should be true for SpellFX or Aura effects and false for anything stored on a monster's Prefab.")]
	public bool autoStart = true;

	// Token: 0x04000CC3 RID: 3267
	public List<EffectEventTrigger.EffectEvent> effectEvents = new List<EffectEventTrigger.EffectEvent>();

	// Token: 0x04000CC4 RID: 3268
	public List<EffectEventTrigger.EffectEvent> startEffects = new List<EffectEventTrigger.EffectEvent>();

	// Token: 0x04000CC5 RID: 3269
	public List<EffectEventTrigger.EffectEvent> loopEffects = new List<EffectEventTrigger.EffectEvent>();

	// Token: 0x04000CC6 RID: 3270
	public List<EffectEventTrigger.EffectEvent> endEffects = new List<EffectEventTrigger.EffectEvent>();

	// Token: 0x020009D0 RID: 2512
	[Serializable]
	public class EffectEvent
	{
		// Token: 0x06004042 RID: 16450 RVA: 0x0019EC5D File Offset: 0x0019CE5D
		public EffectEvent(EffectTrigger trigger)
		{
			this.et = trigger;
		}

		// Token: 0x06004043 RID: 16451 RVA: 0x0019EC6C File Offset: 0x0019CE6C
		public void ExecuteEffect()
		{
			switch (this.targetType)
			{
			case EffectEventTrigger.EffectEvent.TargetType.ParticleSystem:
				switch (this.psAction)
				{
				case EffectEventTrigger.EffectEvent.ParticleActions.Play:
					this.et.PlayEffectByInt(this.selectedParticle);
					return;
				case EffectEventTrigger.EffectEvent.ParticleActions.Pause:
					this.et.PauseEffectByInt(this.selectedParticle);
					return;
				case EffectEventTrigger.EffectEvent.ParticleActions.Stop:
					this.et.StopEffectByInt(this.selectedParticle);
					return;
				default:
					return;
				}
				break;
			case EffectEventTrigger.EffectEvent.TargetType.Animator:
				switch (this.animAction)
				{
				case EffectEventTrigger.EffectEvent.AnimatorActions.Play:
					this.selectedAnimator.Play(this.stateName);
					break;
				case EffectEventTrigger.EffectEvent.AnimatorActions.CrossFade:
					this.selectedAnimator.CrossFadeInFixedTime(this.stateName, this.cfTime);
					break;
				case EffectEventTrigger.EffectEvent.AnimatorActions.SetFloat:
					this.selectedAnimator.SetFloat(this.parameterName, this.fltParam);
					break;
				case EffectEventTrigger.EffectEvent.AnimatorActions.SetTrigger:
					this.selectedAnimator.SetTrigger(this.parameterName);
					break;
				case EffectEventTrigger.EffectEvent.AnimatorActions.SetInt:
					this.selectedAnimator.SetInteger(this.parameterName, this.intParam);
					break;
				}
				if (this.disableAfter)
				{
					this.et.DisableObjectAfterTimeInit(this.selectedAnimator.gameObject, this.disableAfterTime);
					return;
				}
				break;
			case EffectEventTrigger.EffectEvent.TargetType.GameObject:
			{
				EffectEventTrigger.EffectEvent.GameObjectActions gameObjectActions = this.goAction;
				if (gameObjectActions == EffectEventTrigger.EffectEvent.GameObjectActions.Enable)
				{
					this.selectedGO.SetActive(true);
					return;
				}
				if (gameObjectActions != EffectEventTrigger.EffectEvent.GameObjectActions.Disable)
				{
					return;
				}
				this.selectedGO.SetActive(false);
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06004044 RID: 16452 RVA: 0x0019EDC5 File Offset: 0x0019CFC5
		public void StopEffect()
		{
			if (this.targetType == EffectEventTrigger.EffectEvent.TargetType.ParticleSystem)
			{
				this.et.StopEffectByInt(this.selectedParticle);
			}
		}

		// Token: 0x06004045 RID: 16453 RVA: 0x0019EDE0 File Offset: 0x0019CFE0
		public IEnumerator DisableAnimatorObject()
		{
			yield return new WaitForSeconds(this.disableAfterTime);
			this.selectedAnimator.gameObject.SetActive(false);
			yield break;
		}

		// Token: 0x04003E81 RID: 16001
		public EffectTrigger et;

		// Token: 0x04003E82 RID: 16002
		public EffectEventTrigger.EffectEvent.TargetType targetType;

		// Token: 0x04003E83 RID: 16003
		public EffectEventTrigger.EffectEvent.AnimatorActions animAction;

		// Token: 0x04003E84 RID: 16004
		public EffectEventTrigger.EffectEvent.ParticleActions psAction;

		// Token: 0x04003E85 RID: 16005
		public EffectEventTrigger.EffectEvent.GameObjectActions goAction;

		// Token: 0x04003E86 RID: 16006
		public EffectEventTrigger.EffectEvent.EventType eventType;

		// Token: 0x04003E87 RID: 16007
		public int selectedParticle;

		// Token: 0x04003E88 RID: 16008
		public Animator selectedAnimator;

		// Token: 0x04003E89 RID: 16009
		public GameObject selectedGO;

		// Token: 0x04003E8A RID: 16010
		public bool disableAfter;

		// Token: 0x04003E8B RID: 16011
		public float disableAfterTime;

		// Token: 0x04003E8C RID: 16012
		public float startDelay;

		// Token: 0x04003E8D RID: 16013
		public string stateName;

		// Token: 0x04003E8E RID: 16014
		public float cfTime;

		// Token: 0x04003E8F RID: 16015
		public float pauseTime;

		// Token: 0x04003E90 RID: 16016
		public int particleIndex;

		// Token: 0x04003E91 RID: 16017
		public int intParam;

		// Token: 0x04003E92 RID: 16018
		public float fltParam;

		// Token: 0x04003E93 RID: 16019
		public string parameterName;

		// Token: 0x02000E74 RID: 3700
		public enum TargetType
		{
			// Token: 0x040054CB RID: 21707
			ParticleSystem,
			// Token: 0x040054CC RID: 21708
			Animator,
			// Token: 0x040054CD RID: 21709
			GameObject
		}

		// Token: 0x02000E75 RID: 3701
		public enum AnimatorActions
		{
			// Token: 0x040054CF RID: 21711
			Play,
			// Token: 0x040054D0 RID: 21712
			CrossFade,
			// Token: 0x040054D1 RID: 21713
			SetFloat,
			// Token: 0x040054D2 RID: 21714
			SetTrigger,
			// Token: 0x040054D3 RID: 21715
			SetInt
		}

		// Token: 0x02000E76 RID: 3702
		public enum ParticleActions
		{
			// Token: 0x040054D5 RID: 21717
			Play,
			// Token: 0x040054D6 RID: 21718
			Pause,
			// Token: 0x040054D7 RID: 21719
			Stop
		}

		// Token: 0x02000E77 RID: 3703
		public enum GameObjectActions
		{
			// Token: 0x040054D9 RID: 21721
			Enable,
			// Token: 0x040054DA RID: 21722
			Disable
		}

		// Token: 0x02000E78 RID: 3704
		public enum EventType
		{
			// Token: 0x040054DC RID: 21724
			Any,
			// Token: 0x040054DD RID: 21725
			Starting,
			// Token: 0x040054DE RID: 21726
			Looping,
			// Token: 0x040054DF RID: 21727
			Ending
		}
	}
}
