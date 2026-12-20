using System;
using System.Collections.Generic;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008C3 RID: 2243
	public abstract class TimelineTrack : MonoBehaviour, IOptimizable
	{
		// Token: 0x06003CE3 RID: 15587 RVA: 0x00197ED8 File Offset: 0x001960D8
		public virtual void Optimize()
		{
			if (this.canOptimize)
			{
				this.itemCache = this.GetTimelineItems();
				this.hasBeenOptimized = true;
			}
			TimelineItem[] timelineItems = this.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				if (timelineItems[i] is IOptimizable)
				{
					(timelineItems[i] as IOptimizable).Optimize();
				}
			}
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x00197F2C File Offset: 0x0019612C
		public virtual void Initialize()
		{
			this.elapsedTime = 0f;
			TimelineItem[] timelineItems = this.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				timelineItems[i].Initialize();
			}
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x00197F64 File Offset: 0x00196164
		public virtual void UpdateTrack(float runningTime, float deltaTime)
		{
			float num = this.elapsedTime;
			this.elapsedTime = runningTime;
			TimelineItem[] timelineItems = this.GetTimelineItems();
			CinemaGlobalEvent cinemaGlobalEvent = null;
			float num2 = float.PositiveInfinity;
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaGlobalEvent cinemaGlobalEvent2 = timelineItems[i] as CinemaGlobalEvent;
				if (!(cinemaGlobalEvent2 == null) && (num < cinemaGlobalEvent2.Firetime || num <= 0f) && this.elapsedTime >= cinemaGlobalEvent2.Firetime)
				{
					float num3 = this.elapsedTime - cinemaGlobalEvent2.Firetime;
					if (num3 < num2)
					{
						cinemaGlobalEvent = cinemaGlobalEvent2;
						num2 = num3;
					}
				}
			}
			if (cinemaGlobalEvent != null)
			{
				cinemaGlobalEvent.Trigger();
			}
			for (int j = 0; j < timelineItems.Length; j++)
			{
				CinemaGlobalAction cinemaGlobalAction = timelineItems[j] as CinemaGlobalAction;
				if (!(cinemaGlobalAction == null))
				{
					if ((num < cinemaGlobalAction.Firetime || num <= 0f) && this.elapsedTime >= cinemaGlobalAction.Firetime && this.elapsedTime < cinemaGlobalAction.EndTime)
					{
						cinemaGlobalAction.Trigger();
					}
					else if (num <= cinemaGlobalAction.EndTime && this.elapsedTime >= cinemaGlobalAction.EndTime)
					{
						cinemaGlobalAction.End();
					}
					else if (num > cinemaGlobalAction.Firetime && num <= cinemaGlobalAction.EndTime && this.elapsedTime <= cinemaGlobalAction.Firetime)
					{
						cinemaGlobalAction.ReverseTrigger();
					}
					else if ((num > cinemaGlobalAction.EndTime || num >= cinemaGlobalAction.Cutscene.Duration) && this.elapsedTime > cinemaGlobalAction.Firetime && this.elapsedTime <= cinemaGlobalAction.EndTime)
					{
						cinemaGlobalAction.ReverseEnd();
					}
					else if (this.elapsedTime > cinemaGlobalAction.Firetime && this.elapsedTime < cinemaGlobalAction.EndTime)
					{
						float time = runningTime - cinemaGlobalAction.Firetime;
						cinemaGlobalAction.UpdateTime(time, deltaTime);
					}
				}
			}
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x00198130 File Offset: 0x00196330
		public virtual void Pause()
		{
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x00198132 File Offset: 0x00196332
		public virtual void Resume()
		{
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x00198134 File Offset: 0x00196334
		public virtual void SetTime(float time)
		{
			float num = this.elapsedTime;
			this.elapsedTime = time;
			TimelineItem[] timelineItems = this.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaGlobalEvent cinemaGlobalEvent = timelineItems[i] as CinemaGlobalEvent;
				if (cinemaGlobalEvent != null)
				{
					if ((num < cinemaGlobalEvent.Firetime && time >= cinemaGlobalEvent.Firetime) || (cinemaGlobalEvent.Firetime == 0f && num <= cinemaGlobalEvent.Firetime && time > cinemaGlobalEvent.Firetime))
					{
						cinemaGlobalEvent.Trigger();
					}
					else if (num > cinemaGlobalEvent.Firetime && this.elapsedTime <= cinemaGlobalEvent.Firetime)
					{
						cinemaGlobalEvent.Reverse();
					}
				}
				CinemaGlobalAction cinemaGlobalAction = timelineItems[i] as CinemaGlobalAction;
				if (cinemaGlobalAction != null)
				{
					cinemaGlobalAction.SetTime(time - cinemaGlobalAction.Firetime, time - num);
				}
			}
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x001981FC File Offset: 0x001963FC
		public virtual List<float> GetMilestones(float from, float to)
		{
			bool flag = from > to;
			List<float> list = new List<float>();
			TimelineItem[] timelineItems = this.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				if (((!flag && from < timelineItems[i].Firetime && to >= timelineItems[i].Firetime) || (flag && from > timelineItems[i].Firetime && to <= timelineItems[i].Firetime)) && !list.Contains(timelineItems[i].Firetime))
				{
					list.Add(timelineItems[i].Firetime);
				}
				if (timelineItems[i] is TimelineAction)
				{
					float endTime = (timelineItems[i] as TimelineAction).EndTime;
					if (((!flag && from < endTime && to >= endTime) || (flag && from > endTime && to <= endTime)) && !list.Contains(endTime))
					{
						list.Add(endTime);
					}
				}
			}
			list.Sort();
			return list;
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x001982CC File Offset: 0x001964CC
		public virtual void Stop()
		{
			this.elapsedTime = 0f;
			TimelineItem[] timelineItems = this.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				timelineItems[i].Stop();
			}
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x00198301 File Offset: 0x00196501
		public List<Type> GetAllowedCutsceneItems()
		{
			if (this.allowedItemTypes == null)
			{
				this.allowedItemTypes = DirectorRuntimeHelper.GetAllowedItemTypes(this);
			}
			return this.allowedItemTypes;
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06003CEC RID: 15596 RVA: 0x0019831D File Offset: 0x0019651D
		public Cutscene Cutscene
		{
			get
			{
				if (!(this.TrackGroup == null))
				{
					return this.TrackGroup.Cutscene;
				}
				return null;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06003CED RID: 15597 RVA: 0x0019833C File Offset: 0x0019653C
		public TrackGroup TrackGroup
		{
			get
			{
				TrackGroup trackGroup = null;
				if (base.transform.parent != null)
				{
					trackGroup = base.transform.parent.GetComponent<TrackGroup>();
					if (trackGroup == null)
					{
						Debug.LogError("No TrackGroup found on parent.", this);
					}
				}
				else
				{
					Debug.LogError("Track has no parent.", this);
				}
				return trackGroup;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06003CEE RID: 15598 RVA: 0x00198391 File Offset: 0x00196591
		// (set) Token: 0x06003CEF RID: 15599 RVA: 0x00198399 File Offset: 0x00196599
		public int Ordinal
		{
			get
			{
				return this.ordinal;
			}
			set
			{
				this.ordinal = value;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06003CF0 RID: 15600 RVA: 0x001983A2 File Offset: 0x001965A2
		// (set) Token: 0x06003CF1 RID: 15601 RVA: 0x001983AA File Offset: 0x001965AA
		public bool CanOptimize
		{
			get
			{
				return this.canOptimize;
			}
			set
			{
				this.canOptimize = value;
			}
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x001983B4 File Offset: 0x001965B4
		public TimelineItem[] GetTimelineItems()
		{
			if (this.hasBeenOptimized)
			{
				return this.itemCache;
			}
			List<TimelineItem> list = new List<TimelineItem>();
			List<Type> allowedCutsceneItems = this.GetAllowedCutsceneItems();
			for (int i = 0; i < allowedCutsceneItems.Count; i++)
			{
				Component[] componentsInChildren = base.GetComponentsInChildren(allowedCutsceneItems[i]);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					list.Add((TimelineItem)componentsInChildren[j]);
				}
			}
			return list.ToArray();
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06003CF3 RID: 15603 RVA: 0x00198423 File Offset: 0x00196623
		public virtual TimelineItem[] TimelineItems
		{
			get
			{
				return base.GetComponentsInChildren<TimelineItem>();
			}
		}

		// Token: 0x04003ACF RID: 15055
		[SerializeField]
		public bool lockedStatus;

		// Token: 0x04003AD0 RID: 15056
		[SerializeField]
		private int ordinal = -1;

		// Token: 0x04003AD1 RID: 15057
		[SerializeField]
		private bool canOptimize = true;

		// Token: 0x04003AD2 RID: 15058
		public PlaybackMode PlaybackMode = PlaybackMode.RuntimeAndEdit;

		// Token: 0x04003AD3 RID: 15059
		protected float elapsedTime;

		// Token: 0x04003AD4 RID: 15060
		protected TimelineItem[] itemCache;

		// Token: 0x04003AD5 RID: 15061
		protected List<Type> allowedItemTypes;

		// Token: 0x04003AD6 RID: 15062
		private bool hasBeenOptimized;
	}
}
