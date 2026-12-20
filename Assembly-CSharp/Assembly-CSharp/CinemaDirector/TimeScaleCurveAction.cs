using System;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000899 RID: 2201
	[CutsceneItem("Time", "Time Scale Curve", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class TimeScaleCurveAction : CinemaGlobalAction, IRevertable
	{
		// Token: 0x06003BBC RID: 15292 RVA: 0x001935C8 File Offset: 0x001917C8
		public RevertInfo[] CacheState()
		{
			return new RevertInfo[]
			{
				new RevertInfo(this, typeof(Time), "timeScale", Time.timeScale)
			};
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x001935F2 File Offset: 0x001917F2
		public override void Trigger()
		{
			this.previousScale = Time.timeScale;
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x001935FF File Offset: 0x001917FF
		public override void UpdateTime(float time, float deltaTime)
		{
			if (this.Curve != null)
			{
				Time.timeScale = this.Curve.Evaluate(time);
			}
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x0019361A File Offset: 0x0019181A
		public override void End()
		{
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x0019361C File Offset: 0x0019181C
		public override void ReverseTrigger()
		{
			Time.timeScale = this.previousScale;
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06003BC1 RID: 15297 RVA: 0x00193629 File Offset: 0x00191829
		// (set) Token: 0x06003BC2 RID: 15298 RVA: 0x00193631 File Offset: 0x00191831
		public RevertMode EditorRevertMode
		{
			get
			{
				return this.editorRevertMode;
			}
			set
			{
				this.editorRevertMode = value;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06003BC3 RID: 15299 RVA: 0x0019363A File Offset: 0x0019183A
		// (set) Token: 0x06003BC4 RID: 15300 RVA: 0x00193642 File Offset: 0x00191842
		public RevertMode RuntimeRevertMode
		{
			get
			{
				return this.runtimeRevertMode;
			}
			set
			{
				this.runtimeRevertMode = value;
			}
		}

		// Token: 0x04003A3C RID: 14908
		public AnimationCurve Curve;

		// Token: 0x04003A3D RID: 14909
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A3E RID: 14910
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x04003A3F RID: 14911
		private float previousScale;
	}
}
