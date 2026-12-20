using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008BF RID: 2239
	[TimelineTrack("Actor Track", new TimelineTrackGenre[]
	{
		TimelineTrackGenre.ActorTrack,
		TimelineTrackGenre.MultiActorTrack
	}, new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class ActorItemTrack : TimelineTrack, IActorTrack, IMultiActorTrack
	{
		// Token: 0x06003CCF RID: 15567 RVA: 0x00197450 File Offset: 0x00195650
		public override void Initialize()
		{
			base.Initialize();
			for (int i = 0; i < this.ActorEvents.Length; i++)
			{
				for (int j = 0; j < this.Actors.Count; j++)
				{
					if (this.Actors[j] != null)
					{
						this.ActorEvents[i].Initialize(this.Actors[j].gameObject);
					}
				}
			}
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x001974C0 File Offset: 0x001956C0
		public override void SetTime(float time)
		{
			float elapsedTime = this.elapsedTime;
			base.SetTime(time);
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaActorEvent cinemaActorEvent = timelineItems[i] as CinemaActorEvent;
				if (cinemaActorEvent != null)
				{
					if ((elapsedTime < cinemaActorEvent.Firetime && time >= cinemaActorEvent.Firetime) || (cinemaActorEvent.Firetime == 0f && elapsedTime <= cinemaActorEvent.Firetime && time > cinemaActorEvent.Firetime))
					{
						for (int j = 0; j < this.Actors.Count; j++)
						{
							if (this.Actors[j] != null)
							{
								cinemaActorEvent.Trigger(this.Actors[j].gameObject);
							}
						}
					}
					else if (elapsedTime > cinemaActorEvent.Firetime && time <= cinemaActorEvent.Firetime)
					{
						for (int k = 0; k < this.Actors.Count; k++)
						{
							if (this.Actors[k] != null)
							{
								cinemaActorEvent.Reverse(this.Actors[k].gameObject);
							}
						}
					}
				}
				CinemaActorAction cinemaActorAction = timelineItems[i] as CinemaActorAction;
				if (cinemaActorAction != null)
				{
					for (int l = 0; l < this.Actors.Count; l++)
					{
						if (this.Actors[l] != null)
						{
							cinemaActorAction.SetTime(this.Actors[l].gameObject, time - cinemaActorAction.Firetime, time - elapsedTime);
						}
					}
				}
			}
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x00197648 File Offset: 0x00195848
		public override void UpdateTrack(float time, float deltaTime)
		{
			float elapsedTime = this.elapsedTime;
			base.UpdateTrack(time, deltaTime);
			TimelineItem[] array = (from p in base.GetTimelineItems()
			orderby p.Firetime
			select p).ToArray<TimelineItem>();
			for (int i = 0; i < array.Length; i++)
			{
				CinemaActorEvent cinemaActorEvent = array[i] as CinemaActorEvent;
				if (cinemaActorEvent != null)
				{
					if ((elapsedTime < cinemaActorEvent.Firetime && time >= cinemaActorEvent.Firetime) || (cinemaActorEvent.Firetime == 0f && elapsedTime <= cinemaActorEvent.Firetime && time > cinemaActorEvent.Firetime))
					{
						for (int j = 0; j < this.Actors.Count; j++)
						{
							if (this.Actors[j] != null)
							{
								cinemaActorEvent.Trigger(this.Actors[j].gameObject);
							}
						}
					}
					else if (elapsedTime >= cinemaActorEvent.Firetime && this.elapsedTime <= cinemaActorEvent.Firetime)
					{
						for (int k = 0; k < this.Actors.Count; k++)
						{
							if (this.Actors[k] != null)
							{
								cinemaActorEvent.Reverse(this.Actors[k].gameObject);
							}
						}
					}
				}
				CinemaActorAction cinemaActorAction = array[i] as CinemaActorAction;
				if (cinemaActorAction != null)
				{
					if ((elapsedTime < cinemaActorAction.Firetime || elapsedTime <= 0f) && this.elapsedTime >= cinemaActorAction.Firetime && this.elapsedTime < cinemaActorAction.EndTime)
					{
						for (int l = 0; l < this.Actors.Count; l++)
						{
							if (this.Actors[l] != null)
							{
								cinemaActorAction.Trigger(this.Actors[l].gameObject);
							}
						}
					}
					else if (elapsedTime < cinemaActorAction.EndTime && this.elapsedTime >= cinemaActorAction.EndTime)
					{
						for (int m = 0; m < this.Actors.Count; m++)
						{
							if (this.Actors[m] != null)
							{
								cinemaActorAction.End(this.Actors[m].gameObject);
							}
						}
					}
					else if (elapsedTime >= cinemaActorAction.Firetime && elapsedTime < cinemaActorAction.EndTime && this.elapsedTime <= cinemaActorAction.Firetime)
					{
						for (int n = 0; n < this.Actors.Count; n++)
						{
							if (this.Actors[n] != null)
							{
								cinemaActorAction.ReverseTrigger(this.Actors[n].gameObject);
							}
						}
					}
					else if ((elapsedTime > cinemaActorAction.EndTime || elapsedTime >= cinemaActorAction.Cutscene.Duration) && this.elapsedTime > cinemaActorAction.Firetime && this.elapsedTime <= cinemaActorAction.EndTime)
					{
						for (int num = 0; num < this.Actors.Count; num++)
						{
							if (this.Actors[num] != null)
							{
								cinemaActorAction.ReverseEnd(this.Actors[num].gameObject);
							}
						}
					}
					else if (this.elapsedTime > cinemaActorAction.Firetime && this.elapsedTime <= cinemaActorAction.EndTime)
					{
						for (int num2 = 0; num2 < this.Actors.Count; num2++)
						{
							if (this.Actors[num2] != null)
							{
								float time2 = time - cinemaActorAction.Firetime;
								cinemaActorAction.UpdateTime(this.Actors[num2].gameObject, time2, deltaTime);
							}
						}
					}
				}
			}
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x001979F4 File Offset: 0x00195BF4
		public override void Pause()
		{
			base.Pause();
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaActorAction cinemaActorAction = timelineItems[i] as CinemaActorAction;
				if (cinemaActorAction != null && this.elapsedTime > cinemaActorAction.Firetime && this.elapsedTime < cinemaActorAction.Firetime + cinemaActorAction.Duration)
				{
					for (int j = 0; j < this.Actors.Count; j++)
					{
						if (this.Actors[j] != null)
						{
							cinemaActorAction.Pause(this.Actors[j].gameObject);
						}
					}
				}
			}
		}

		// Token: 0x06003CD3 RID: 15571 RVA: 0x00197A94 File Offset: 0x00195C94
		public override void Resume()
		{
			base.Resume();
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaActorAction cinemaActorAction = timelineItems[i] as CinemaActorAction;
				if (cinemaActorAction != null && this.elapsedTime > cinemaActorAction.Firetime && this.elapsedTime < cinemaActorAction.Firetime + cinemaActorAction.Duration)
				{
					for (int j = 0; j < this.Actors.Count; j++)
					{
						if (this.Actors[j] != null)
						{
							cinemaActorAction.Resume(this.Actors[j].gameObject);
						}
					}
				}
			}
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x00197B34 File Offset: 0x00195D34
		public override void Stop()
		{
			base.Stop();
			this.elapsedTime = 0f;
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaActorEvent cinemaActorEvent = timelineItems[i] as CinemaActorEvent;
				if (cinemaActorEvent != null)
				{
					for (int j = 0; j < this.Actors.Count; j++)
					{
						if (this.Actors[j] != null)
						{
							cinemaActorEvent.Stop(this.Actors[j].gameObject);
						}
					}
				}
				CinemaActorAction cinemaActorAction = timelineItems[i] as CinemaActorAction;
				if (cinemaActorAction != null)
				{
					for (int k = 0; k < this.Actors.Count; k++)
					{
						if (this.Actors[k] != null)
						{
							cinemaActorAction.Stop(this.Actors[k].gameObject);
						}
					}
				}
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06003CD5 RID: 15573 RVA: 0x00197C20 File Offset: 0x00195E20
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

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06003CD6 RID: 15574 RVA: 0x00197C58 File Offset: 0x00195E58
		public List<Transform> Actors
		{
			get
			{
				ActorTrackGroup actorTrackGroup = base.TrackGroup as ActorTrackGroup;
				if (actorTrackGroup != null)
				{
					return new List<Transform>
					{
						actorTrackGroup.Actor
					};
				}
				MultiActorTrackGroup multiActorTrackGroup = base.TrackGroup as MultiActorTrackGroup;
				if (multiActorTrackGroup != null)
				{
					return multiActorTrackGroup.Actors;
				}
				return null;
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06003CD7 RID: 15575 RVA: 0x00197CA9 File Offset: 0x00195EA9
		public CinemaActorEvent[] ActorEvents
		{
			get
			{
				return base.GetComponentsInChildren<CinemaActorEvent>();
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06003CD8 RID: 15576 RVA: 0x00197CB1 File Offset: 0x00195EB1
		public CinemaActorAction[] ActorActions
		{
			get
			{
				return base.GetComponentsInChildren<CinemaActorAction>();
			}
		}
	}
}
