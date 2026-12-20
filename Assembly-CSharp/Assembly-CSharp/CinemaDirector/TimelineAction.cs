using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008B6 RID: 2230
	public abstract class TimelineAction : TimelineItem
	{
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06003C7F RID: 15487 RVA: 0x001965B5 File Offset: 0x001947B5
		// (set) Token: 0x06003C80 RID: 15488 RVA: 0x001965BD File Offset: 0x001947BD
		public float Duration
		{
			get
			{
				return this.duration;
			}
			set
			{
				this.duration = value;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06003C81 RID: 15489 RVA: 0x001965C6 File Offset: 0x001947C6
		public float EndTime
		{
			get
			{
				return this.firetime + this.duration;
			}
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x001965D5 File Offset: 0x001947D5
		public override void SetDefaults()
		{
			this.duration = 5f;
		}

		// Token: 0x04003AC4 RID: 15044
		[SerializeField]
		protected float duration;
	}
}
