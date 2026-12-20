using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000857 RID: 2135
	[CutsceneItem("Animator", "Look At Target", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class LookAtTarget : CinemaActorAction
	{
		// Token: 0x06003A77 RID: 14967 RVA: 0x00190B38 File Offset: 0x0018ED38
		public override void Trigger(GameObject Actor)
		{
			this.animator = Actor.GetComponent<Animator>();
			this.animator == null;
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x00190B53 File Offset: 0x0018ED53
		public override void UpdateTime(GameObject Actor, float runningTime, float deltaTime)
		{
			Actor.GetComponent<Animator>() == null;
		}

		// Token: 0x06003A79 RID: 14969 RVA: 0x00190B62 File Offset: 0x0018ED62
		public override void End(GameObject Actor)
		{
			Actor.GetComponent<Animator>();
		}

		// Token: 0x06003A7A RID: 14970 RVA: 0x00190B70 File Offset: 0x0018ED70
		private void OnAnimatorIK()
		{
			this.animator.SetLookAtPosition(this.LookAtPosition.position);
			this.animator.SetLookAtWeight(this.Weight, this.BodyWeight, this.HeadWeight, this.EyesWeight, this.ClampWeight);
		}

		// Token: 0x0400399F RID: 14751
		private Animator animator;

		// Token: 0x040039A0 RID: 14752
		public Transform LookAtPosition;

		// Token: 0x040039A1 RID: 14753
		public float Weight;

		// Token: 0x040039A2 RID: 14754
		public float BodyWeight;

		// Token: 0x040039A3 RID: 14755
		public float HeadWeight = 1f;

		// Token: 0x040039A4 RID: 14756
		public float EyesWeight;

		// Token: 0x040039A5 RID: 14757
		public float ClampWeight = 0.5f;
	}
}
