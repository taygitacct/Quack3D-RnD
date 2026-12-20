using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008C9 RID: 2249
	[TimelineTrack("Curve Track", TimelineTrackGenre.MultiActorTrack, new CutsceneItemGenre[]
	{
		CutsceneItemGenre.MultiActorCurveClipItem
	})]
	public class MultiCurveTrack : TimelineTrack, IActorTrack
	{
		// Token: 0x06003D09 RID: 15625 RVA: 0x00198714 File Offset: 0x00196914
		public override void Initialize()
		{
			for (int i = 0; i < this.TimelineItems.Length; i++)
			{
				(this.TimelineItems[i] as CinemaMultiActorCurveClip).Initialize();
			}
		}

		// Token: 0x06003D0A RID: 15626 RVA: 0x00198748 File Offset: 0x00196948
		public override void UpdateTrack(float time, float deltaTime)
		{
			this.elapsedTime = time;
			for (int i = 0; i < this.TimelineItems.Length; i++)
			{
				(this.TimelineItems[i] as CinemaMultiActorCurveClip).SampleTime(time);
			}
		}

		// Token: 0x06003D0B RID: 15627 RVA: 0x00198784 File Offset: 0x00196984
		public override void Stop()
		{
			for (int i = 0; i < this.TimelineItems.Length; i++)
			{
				(this.TimelineItems[i] as CinemaMultiActorCurveClip).Revert();
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06003D0C RID: 15628 RVA: 0x001987B8 File Offset: 0x001969B8
		public override TimelineItem[] TimelineItems
		{
			get
			{
				return base.GetComponentsInChildren<CinemaMultiActorCurveClip>();
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06003D0D RID: 15629 RVA: 0x001987D0 File Offset: 0x001969D0
		public Transform Actor
		{
			get
			{
				ActorTrackGroup component = base.transform.parent.GetComponent<ActorTrackGroup>();
				if (component == null)
				{
					return null;
				}
				return component.Actor;
			}
		}
	}
}
