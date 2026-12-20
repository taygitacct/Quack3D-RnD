using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008D7 RID: 2263
	[CutsceneItem("Artix", "Move Towards", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class CS_MoveTowards : CinemaActorAction
	{
		// Token: 0x06003D4A RID: 15690 RVA: 0x001994B5 File Offset: 0x001976B5
		public override void Trigger(GameObject Actor)
		{
			this.startingPos = Actor.transform.position;
			this.startHeading = Actor.transform.forward;
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x001994D9 File Offset: 0x001976D9
		public override void ReverseTrigger(GameObject Actor)
		{
			Actor.transform.position = this.startingPos;
			Actor.transform.forward = this.startHeading;
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x001994FD File Offset: 0x001976FD
		public override void End(GameObject Actor)
		{
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x001994FF File Offset: 0x001976FF
		public override void Stop(GameObject Actor)
		{
			Actor.transform.position = this.startingPos;
			Actor.transform.forward = this.startHeading;
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x00199524 File Offset: 0x00197724
		public override void UpdateTime(GameObject Actor, float time, float deltaTime)
		{
			this.heading = this.target.position - Actor.transform.position;
			this.heading /= this.heading.magnitude;
			float t;
			if (this.useCurve)
			{
				t = this.intensityCurve.Evaluate(time / base.Duration);
			}
			else
			{
				t = time / base.Duration;
			}
			Actor.transform.position = Vector3.Lerp(this.startingPos, this.target.position - this.heading * this.stoppingDistance, t);
			if (this.faceTarget)
			{
				Actor.transform.forward = this.heading;
			}
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x001995E8 File Offset: 0x001977E8
		public override void SetTime(GameObject Actor, float time, float deltaTime)
		{
			if (time > 0f && time < base.Duration)
			{
				this.UpdateTime(Actor, time, deltaTime);
			}
			if (time > base.Duration)
			{
				this.UpdateTime(Actor, base.Duration, deltaTime);
			}
			if (time < 0f)
			{
				this.startingPos = Actor.transform.position;
				this.startHeading = Actor.transform.forward;
			}
		}

		// Token: 0x04003AF6 RID: 15094
		public bool useCurve;

		// Token: 0x04003AF7 RID: 15095
		public AnimationCurve intensityCurve;

		// Token: 0x04003AF8 RID: 15096
		public Transform target;

		// Token: 0x04003AF9 RID: 15097
		public float stoppingDistance = 1f;

		// Token: 0x04003AFA RID: 15098
		public bool faceTarget;

		// Token: 0x04003AFB RID: 15099
		private Vector3 startingPos;

		// Token: 0x04003AFC RID: 15100
		private Vector3 heading;

		// Token: 0x04003AFD RID: 15101
		private Vector3 startHeading;
	}
}
