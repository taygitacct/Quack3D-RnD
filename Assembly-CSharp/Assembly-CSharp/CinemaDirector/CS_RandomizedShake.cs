using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008DC RID: 2268
	[CutsceneItem("Artix", "Ranomized Shake", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class CS_RandomizedShake : CinemaActorAction
	{
		// Token: 0x06003D59 RID: 15705 RVA: 0x001997AE File Offset: 0x001979AE
		public override void Trigger(GameObject Actor)
		{
			this.startingPos = Actor.transform.position;
		}

		// Token: 0x06003D5A RID: 15706 RVA: 0x001997C1 File Offset: 0x001979C1
		public override void End(GameObject Actor)
		{
			Actor.transform.position = this.startingPos;
		}

		// Token: 0x06003D5B RID: 15707 RVA: 0x001997D4 File Offset: 0x001979D4
		public override void ReverseEnd(GameObject Actor)
		{
			this.startingPos = Actor.transform.position;
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x001997E7 File Offset: 0x001979E7
		public override void ReverseTrigger(GameObject Actor)
		{
			Actor.transform.position = this.startingPos;
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x001997FA File Offset: 0x001979FA
		public override void Stop(GameObject Actor)
		{
			Actor.transform.position = this.startingPos;
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x00199810 File Offset: 0x00197A10
		public override void UpdateTime(GameObject Actor, float time, float deltaTime)
		{
			this.randVec = new Vector3(UnityEngine.Random.Range(-this.CameraShakeIntensity.x, this.CameraShakeIntensity.x), UnityEngine.Random.Range(-this.CameraShakeIntensity.y, this.CameraShakeIntensity.y), UnityEngine.Random.Range(-this.CameraShakeIntensity.z, this.CameraShakeIntensity.z));
			Actor.transform.position = this.startingPos + this.randVec * this.intensityCurve.Evaluate(time / base.Duration);
		}

		// Token: 0x04003B06 RID: 15110
		public AnimationCurve intensityCurve;

		// Token: 0x04003B07 RID: 15111
		public Vector3 CameraShakeIntensity = Vector3.one;

		// Token: 0x04003B08 RID: 15112
		private Vector3 startingPos;

		// Token: 0x04003B09 RID: 15113
		private Vector3 randVec;
	}
}
