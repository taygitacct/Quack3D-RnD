using System;
using System.Collections.Generic;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008D4 RID: 2260
	[TrackGroup("MultiActor Track Group", new TimelineTrackGenre[]
	{
		TimelineTrackGenre.MultiActorTrack
	})]
	public class MultiActorTrackGroup : TrackGroup
	{
		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06003D43 RID: 15683 RVA: 0x0019941C File Offset: 0x0019761C
		// (set) Token: 0x06003D44 RID: 15684 RVA: 0x00199424 File Offset: 0x00197624
		public List<Transform> Actors
		{
			get
			{
				return this.actors;
			}
			set
			{
				this.actors = value;
			}
		}

		// Token: 0x04003AE9 RID: 15081
		[SerializeField]
		private List<Transform> actors = new List<Transform>();
	}
}
