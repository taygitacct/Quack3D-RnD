using System;
using System.Collections.Generic;

namespace CinemaDirector
{
	// Token: 0x020008C4 RID: 2244
	[AttributeUsage(AttributeTargets.Class)]
	public class TimelineTrackAttribute : Attribute
	{
		// Token: 0x06003CF5 RID: 15605 RVA: 0x00198448 File Offset: 0x00196648
		public TimelineTrackAttribute(string label, TimelineTrackGenre[] TrackGenres, params CutsceneItemGenre[] AllowedItemGenres)
		{
			this.label = label;
			this.trackGenres.AddRange(TrackGenres);
			this.itemGenres.AddRange(AllowedItemGenres);
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x00198485 File Offset: 0x00196685
		public TimelineTrackAttribute(string label, TimelineTrackGenre TrackGenre, params CutsceneItemGenre[] AllowedItemGenres)
		{
			this.label = label;
			this.trackGenres.Add(TrackGenre);
			this.itemGenres.AddRange(AllowedItemGenres);
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06003CF7 RID: 15607 RVA: 0x001984C2 File Offset: 0x001966C2
		public string Label
		{
			get
			{
				return this.label;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06003CF8 RID: 15608 RVA: 0x001984CA File Offset: 0x001966CA
		public TimelineTrackGenre[] TrackGenres
		{
			get
			{
				return this.trackGenres.ToArray();
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06003CF9 RID: 15609 RVA: 0x001984D7 File Offset: 0x001966D7
		public CutsceneItemGenre[] AllowedItemGenres
		{
			get
			{
				return this.itemGenres.ToArray();
			}
		}

		// Token: 0x04003AD7 RID: 15063
		private string label;

		// Token: 0x04003AD8 RID: 15064
		private List<TimelineTrackGenre> trackGenres = new List<TimelineTrackGenre>();

		// Token: 0x04003AD9 RID: 15065
		private List<CutsceneItemGenre> itemGenres = new List<CutsceneItemGenre>();
	}
}
