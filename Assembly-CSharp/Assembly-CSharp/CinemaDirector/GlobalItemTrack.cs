using System;

namespace CinemaDirector
{
	// Token: 0x020008C7 RID: 2247
	[TimelineTrack("Global Track", TimelineTrackGenre.GlobalTrack, new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class GlobalItemTrack : TimelineTrack
	{
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06003D04 RID: 15620 RVA: 0x00198697 File Offset: 0x00196897
		public CinemaGlobalEvent[] Events
		{
			get
			{
				return base.GetComponentsInChildren<CinemaGlobalEvent>();
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06003D05 RID: 15621 RVA: 0x0019869F File Offset: 0x0019689F
		public CinemaGlobalAction[] Actions
		{
			get
			{
				return base.GetComponentsInChildren<CinemaGlobalAction>();
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06003D06 RID: 15622 RVA: 0x001986A8 File Offset: 0x001968A8
		public override TimelineItem[] TimelineItems
		{
			get
			{
				CinemaGlobalEvent[] events = this.Events;
				CinemaGlobalAction[] actions = this.Actions;
				TimelineItem[] array = new TimelineItem[events.Length + actions.Length];
				for (int i = 0; i < events.Length; i++)
				{
					array[i] = events[i];
				}
				for (int j = 0; j < actions.Length; j++)
				{
					array[j + events.Length] = actions[j];
				}
				return array;
			}
		}
	}
}
