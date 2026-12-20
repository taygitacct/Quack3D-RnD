using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008B7 RID: 2231
	public abstract class TimelineActionFixed : TimelineAction
	{
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06003C84 RID: 15492 RVA: 0x001965EA File Offset: 0x001947EA
		// (set) Token: 0x06003C85 RID: 15493 RVA: 0x001965F2 File Offset: 0x001947F2
		public float InTime
		{
			get
			{
				return this.inTime;
			}
			set
			{
				this.inTime = value;
				base.Duration = this.outTime - this.inTime;
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06003C86 RID: 15494 RVA: 0x0019660E File Offset: 0x0019480E
		// (set) Token: 0x06003C87 RID: 15495 RVA: 0x00196616 File Offset: 0x00194816
		public float OutTime
		{
			get
			{
				return this.outTime;
			}
			set
			{
				this.outTime = value;
				base.Duration = this.outTime - this.inTime;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06003C88 RID: 15496 RVA: 0x00196632 File Offset: 0x00194832
		// (set) Token: 0x06003C89 RID: 15497 RVA: 0x0019663A File Offset: 0x0019483A
		public float ItemLength
		{
			get
			{
				return this.itemLength;
			}
			set
			{
				this.itemLength = value;
			}
		}

		// Token: 0x04003AC5 RID: 15045
		[SerializeField]
		private float inTime;

		// Token: 0x04003AC6 RID: 15046
		[SerializeField]
		private float outTime = 1f;

		// Token: 0x04003AC7 RID: 15047
		[SerializeField]
		private float itemLength;
	}
}
