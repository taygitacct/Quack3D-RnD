using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008CF RID: 2255
	[TrackGroup("Actor Track Group", new TimelineTrackGenre[]
	{
		TimelineTrackGenre.ActorTrack
	})]
	public class ActorTrackGroup : TrackGroup
	{
		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06003D21 RID: 15649 RVA: 0x00198BC1 File Offset: 0x00196DC1
		// (set) Token: 0x06003D22 RID: 15650 RVA: 0x00198BC9 File Offset: 0x00196DC9
		public Transform Actor
		{
			get
			{
				return this.actor;
			}
			set
			{
				this.actor = value;
			}
		}

		// Token: 0x04003ADE RID: 15070
		[SerializeField]
		private Transform actor;
	}
}
