using System;

namespace CinemaDirector
{
	// Token: 0x020008C0 RID: 2240
	[TimelineTrack("Audio Track", TimelineTrackGenre.GlobalTrack, new CutsceneItemGenre[]
	{
		CutsceneItemGenre.AudioClipItem
	})]
	public class AudioTrack : TimelineTrack
	{
		// Token: 0x06003CDA RID: 15578 RVA: 0x00197CC4 File Offset: 0x00195EC4
		public override void SetTime(float time)
		{
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaAudio cinemaAudio = timelineItems[i] as CinemaAudio;
				if (cinemaAudio != null)
				{
					float time2 = time - cinemaAudio.Firetime;
					cinemaAudio.SetTime(time2);
				}
			}
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x00197D08 File Offset: 0x00195F08
		public override void Pause()
		{
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaAudio cinemaAudio = timelineItems[i] as CinemaAudio;
				if (cinemaAudio != null)
				{
					cinemaAudio.Pause();
				}
			}
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x00197D44 File Offset: 0x00195F44
		public override void UpdateTrack(float time, float deltaTime)
		{
			float elapsedTime = this.elapsedTime;
			this.elapsedTime = time;
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaAudio cinemaAudio = timelineItems[i] as CinemaAudio;
				if (cinemaAudio != null)
				{
					if ((elapsedTime < cinemaAudio.Firetime || elapsedTime <= 0f) && this.elapsedTime >= cinemaAudio.Firetime)
					{
						cinemaAudio.Trigger();
					}
					if (this.elapsedTime > cinemaAudio.Firetime && this.elapsedTime <= cinemaAudio.Firetime + cinemaAudio.Duration)
					{
						float time2 = time - cinemaAudio.Firetime;
						cinemaAudio.UpdateTime(time2, deltaTime);
					}
					if (elapsedTime <= cinemaAudio.Firetime + cinemaAudio.Duration && this.elapsedTime > cinemaAudio.Firetime + cinemaAudio.Duration)
					{
						cinemaAudio.End();
					}
				}
			}
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x00197E18 File Offset: 0x00196018
		public override void Resume()
		{
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaAudio cinemaAudio = timelineItems[i] as CinemaAudio;
				if (cinemaAudio != null && base.Cutscene.RunningTime > cinemaAudio.Firetime && base.Cutscene.RunningTime < cinemaAudio.Firetime + cinemaAudio.Duration)
				{
					cinemaAudio.Resume();
				}
			}
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x00197E80 File Offset: 0x00196080
		public override void Stop()
		{
			this.elapsedTime = 0f;
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaAudio cinemaAudio = timelineItems[i] as CinemaAudio;
				if (cinemaAudio != null)
				{
					cinemaAudio.Stop();
				}
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06003CDF RID: 15583 RVA: 0x00197EC5 File Offset: 0x001960C5
		public CinemaAudio[] AudioClips
		{
			get
			{
				return base.GetComponentsInChildren<CinemaAudio>();
			}
		}
	}
}
