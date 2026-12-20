using System;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000898 RID: 2200
	[CutsceneItem("Time", "Set Time Scale", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class SetTimeScaleEvent : CinemaGlobalEvent, IRevertable
	{
		// Token: 0x06003BB4 RID: 15284 RVA: 0x00193539 File Offset: 0x00191739
		public RevertInfo[] CacheState()
		{
			return new RevertInfo[]
			{
				new RevertInfo(this, typeof(Time), "timeScale", Time.timeScale)
			};
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x00193563 File Offset: 0x00191763
		public override void Trigger()
		{
			this.previousTimescale = Time.timeScale;
			Time.timeScale = this.TimeScale;
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x0019357B File Offset: 0x0019177B
		public override void Reverse()
		{
			Time.timeScale = this.previousTimescale;
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06003BB7 RID: 15287 RVA: 0x00193588 File Offset: 0x00191788
		// (set) Token: 0x06003BB8 RID: 15288 RVA: 0x00193590 File Offset: 0x00191790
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

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06003BB9 RID: 15289 RVA: 0x00193599 File Offset: 0x00191799
		// (set) Token: 0x06003BBA RID: 15290 RVA: 0x001935A1 File Offset: 0x001917A1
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

		// Token: 0x04003A38 RID: 14904
		public float TimeScale = 1f;

		// Token: 0x04003A39 RID: 14905
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A3A RID: 14906
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x04003A3B RID: 14907
		private float previousTimescale = 1f;
	}
}
