using System;
using System.Collections.Generic;

namespace CinemaDirector
{
	// Token: 0x020008D1 RID: 2257
	[AttributeUsage(AttributeTargets.Class)]
	public class TrackGroupAttribute : Attribute
	{
		// Token: 0x06003D34 RID: 15668 RVA: 0x00198EDC File Offset: 0x001970DC
		public TrackGroupAttribute(string label, params TimelineTrackGenre[] TrackGenres)
		{
			this.label = label;
			this.trackGenres.AddRange(TrackGenres);
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06003D35 RID: 15669 RVA: 0x00198F02 File Offset: 0x00197102
		public string Label
		{
			get
			{
				return this.label;
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06003D36 RID: 15670 RVA: 0x00198F0A File Offset: 0x0019710A
		public TimelineTrackGenre[] AllowedTrackGenres
		{
			get
			{
				return this.trackGenres.ToArray();
			}
		}

		// Token: 0x04003AE4 RID: 15076
		private string label;

		// Token: 0x04003AE5 RID: 15077
		private List<TimelineTrackGenre> trackGenres = new List<TimelineTrackGenre>();
	}
}
