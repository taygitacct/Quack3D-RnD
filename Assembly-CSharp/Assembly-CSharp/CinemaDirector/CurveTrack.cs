using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008C5 RID: 2245
	[TimelineTrack("Curve Track", TimelineTrackGenre.ActorTrack, new CutsceneItemGenre[]
	{
		CutsceneItemGenre.CurveClipItem
	})]
	public class CurveTrack : TimelineTrack, IActorTrack
	{
		// Token: 0x06003CFA RID: 15610 RVA: 0x001984E4 File Offset: 0x001966E4
		public override void UpdateTrack(float time, float deltaTime)
		{
			this.elapsedTime = time;
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaActorClipCurve cinemaActorClipCurve = timelineItems[i] as CinemaActorClipCurve;
				if (cinemaActorClipCurve != null)
				{
					cinemaActorClipCurve.SampleTime(time);
				}
			}
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x00198528 File Offset: 0x00196728
		public override void SetTime(float time)
		{
			this.elapsedTime = time;
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaActorClipCurve cinemaActorClipCurve = timelineItems[i] as CinemaActorClipCurve;
				if (cinemaActorClipCurve != null)
				{
					cinemaActorClipCurve.SampleTime(time);
				}
			}
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x0019856C File Offset: 0x0019676C
		public override void Stop()
		{
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaActorClipCurve cinemaActorClipCurve = timelineItems[i] as CinemaActorClipCurve;
				if (cinemaActorClipCurve != null)
				{
					cinemaActorClipCurve.Reset();
				}
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06003CFD RID: 15613 RVA: 0x001985A8 File Offset: 0x001967A8
		public Transform Actor
		{
			get
			{
				ActorTrackGroup actorTrackGroup = base.TrackGroup as ActorTrackGroup;
				if (actorTrackGroup == null)
				{
					Debug.LogError("No ActorTrackGroup found on parent.", this);
					return null;
				}
				return actorTrackGroup.Actor;
			}
		}
	}
}
