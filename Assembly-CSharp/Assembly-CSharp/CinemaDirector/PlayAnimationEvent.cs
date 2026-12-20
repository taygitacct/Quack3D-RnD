using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000852 RID: 2130
	[CutsceneItem("Animation", "Play Animation", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class PlayAnimationEvent : CinemaActorAction
	{
		// Token: 0x06003A67 RID: 14951 RVA: 0x00190850 File Offset: 0x0018EA50
		public void Update()
		{
			if (this.wrapMode != WrapMode.Loop && this.wrapMode != WrapMode.PingPong && this.animationClip && base.Duration > this.animationClip.length)
			{
				base.Duration = this.animationClip.length;
			}
		}

		// Token: 0x06003A68 RID: 14952 RVA: 0x001908A0 File Offset: 0x0018EAA0
		public override void Trigger(GameObject Actor)
		{
			Animation component = Actor.GetComponent<Animation>();
			if (!this.animationClip || !component)
			{
				return;
			}
			component.wrapMode = this.wrapMode;
		}

		// Token: 0x06003A69 RID: 14953 RVA: 0x001908D8 File Offset: 0x0018EAD8
		public override void UpdateTime(GameObject Actor, float runningTime, float deltaTime)
		{
			Animation component = Actor.GetComponent<Animation>();
			if (!component || this.animationClip == null)
			{
				return;
			}
			if (component[this.animationClip.name] == null)
			{
				component.AddClip(this.animationClip, this.animationClip.name);
			}
			AnimationState animationState = component[this.animationClip.name];
			if (!component.IsPlaying(this.animationClip.name))
			{
				component.wrapMode = this.wrapMode;
				component.Play(this.animationClip.name);
			}
			animationState.time = runningTime;
			animationState.enabled = true;
			component.Sample();
			animationState.enabled = false;
		}

		// Token: 0x06003A6A RID: 14954 RVA: 0x00190994 File Offset: 0x0018EB94
		public override void End(GameObject Actor)
		{
			Animation component = Actor.GetComponent<Animation>();
			if (component)
			{
				component.Stop();
			}
		}

		// Token: 0x04003995 RID: 14741
		public AnimationClip animationClip;

		// Token: 0x04003996 RID: 14742
		public WrapMode wrapMode;
	}
}
