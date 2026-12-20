using System;

namespace CinemaDirector
{
	// Token: 0x020008CD RID: 2253
	[TimelineTrack("Shot Track", TimelineTrackGenre.GlobalTrack, new CutsceneItemGenre[]
	{
		CutsceneItemGenre.CameraShot
	})]
	public class ShotTrack : TimelineTrack
	{
		// Token: 0x140000F1 RID: 241
		// (add) Token: 0x06003D18 RID: 15640 RVA: 0x00198818 File Offset: 0x00196A18
		// (remove) Token: 0x06003D19 RID: 15641 RVA: 0x00198850 File Offset: 0x00196A50
		public event ShotEndsEventHandler ShotEnds;

		// Token: 0x140000F2 RID: 242
		// (add) Token: 0x06003D1A RID: 15642 RVA: 0x00198888 File Offset: 0x00196A88
		// (remove) Token: 0x06003D1B RID: 15643 RVA: 0x001988C0 File Offset: 0x00196AC0
		public event ShotBeginsEventHandler ShotBegins;

		// Token: 0x06003D1C RID: 15644 RVA: 0x001988F8 File Offset: 0x00196AF8
		public override void Initialize()
		{
			this.elapsedTime = 0f;
			CinemaGlobalAction cinemaGlobalAction = null;
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				(timelineItems[i] as CinemaGlobalAction).Initialize();
			}
			for (int j = 0; j < timelineItems.Length; j++)
			{
				CinemaGlobalAction cinemaGlobalAction2 = timelineItems[j] as CinemaGlobalAction;
				if (cinemaGlobalAction2.Firetime == 0f)
				{
					cinemaGlobalAction = cinemaGlobalAction2;
				}
				else
				{
					cinemaGlobalAction2.End();
				}
			}
			if (cinemaGlobalAction != null)
			{
				cinemaGlobalAction.Trigger();
				if (this.ShotBegins != null)
				{
					this.ShotBegins(this, new ShotEventArgs(cinemaGlobalAction));
				}
			}
		}

		// Token: 0x06003D1D RID: 15645 RVA: 0x00198990 File Offset: 0x00196B90
		public override void UpdateTrack(float time, float deltaTime)
		{
			float elapsedTime = this.elapsedTime;
			this.elapsedTime = time;
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaGlobalAction cinemaGlobalAction = timelineItems[i] as CinemaGlobalAction;
				float num = cinemaGlobalAction.Firetime + cinemaGlobalAction.Duration;
				if (elapsedTime <= cinemaGlobalAction.Firetime && this.elapsedTime >= cinemaGlobalAction.Firetime && this.elapsedTime < num)
				{
					cinemaGlobalAction.Trigger();
					if (this.ShotBegins != null)
					{
						this.ShotBegins(this, new ShotEventArgs(cinemaGlobalAction));
					}
				}
				else if (elapsedTime >= num && this.elapsedTime < num && this.elapsedTime >= cinemaGlobalAction.Firetime)
				{
					cinemaGlobalAction.Trigger();
					if (this.ShotBegins != null)
					{
						this.ShotBegins(this, new ShotEventArgs(cinemaGlobalAction));
					}
				}
				else if (elapsedTime >= cinemaGlobalAction.Firetime && elapsedTime < num && this.elapsedTime >= num)
				{
					cinemaGlobalAction.End();
					if (this.ShotEnds != null)
					{
						this.ShotEnds(this, new ShotEventArgs(cinemaGlobalAction));
					}
				}
				else if (elapsedTime > cinemaGlobalAction.Firetime && elapsedTime < num && this.elapsedTime < cinemaGlobalAction.Firetime)
				{
					cinemaGlobalAction.End();
					if (this.ShotEnds != null)
					{
						this.ShotEnds(this, new ShotEventArgs(cinemaGlobalAction));
					}
				}
			}
		}

		// Token: 0x06003D1E RID: 15646 RVA: 0x00198AE0 File Offset: 0x00196CE0
		public override void SetTime(float time)
		{
			CinemaGlobalAction cinemaGlobalAction = null;
			CinemaGlobalAction cinemaGlobalAction2 = null;
			TimelineItem[] timelineItems = base.GetTimelineItems();
			for (int i = 0; i < timelineItems.Length; i++)
			{
				CinemaGlobalAction cinemaGlobalAction3 = timelineItems[i] as CinemaGlobalAction;
				float num = cinemaGlobalAction3.Firetime + cinemaGlobalAction3.Duration;
				if (this.elapsedTime >= cinemaGlobalAction3.Firetime && this.elapsedTime < num)
				{
					cinemaGlobalAction = cinemaGlobalAction3;
				}
				if (time >= cinemaGlobalAction3.Firetime && time < num)
				{
					cinemaGlobalAction2 = cinemaGlobalAction3;
				}
			}
			if (cinemaGlobalAction2 != cinemaGlobalAction)
			{
				if (cinemaGlobalAction != null)
				{
					cinemaGlobalAction.End();
					if (this.ShotEnds != null)
					{
						this.ShotEnds(this, new ShotEventArgs(cinemaGlobalAction));
					}
				}
				if (cinemaGlobalAction2 != null)
				{
					cinemaGlobalAction2.Trigger();
					if (this.ShotBegins != null)
					{
						this.ShotBegins(this, new ShotEventArgs(cinemaGlobalAction2));
					}
				}
			}
			this.elapsedTime = time;
		}
	}
}
