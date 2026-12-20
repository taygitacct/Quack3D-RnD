using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008B8 RID: 2232
	[ExecuteInEditMode]
	public abstract class TimelineItem : MonoBehaviour
	{
		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06003C8B RID: 15499 RVA: 0x00196656 File Offset: 0x00194856
		// (set) Token: 0x06003C8C RID: 15500 RVA: 0x0019665E File Offset: 0x0019485E
		public float Firetime
		{
			get
			{
				return this.firetime;
			}
			set
			{
				this.firetime = value;
				if (this.firetime < 0f)
				{
					this.firetime = 0f;
				}
			}
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x0019667F File Offset: 0x0019487F
		public virtual void Initialize()
		{
		}

		// Token: 0x06003C8E RID: 15502 RVA: 0x00196681 File Offset: 0x00194881
		public virtual void Stop()
		{
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x00196683 File Offset: 0x00194883
		public virtual void SetDefaults()
		{
		}

		// Token: 0x06003C90 RID: 15504 RVA: 0x00196685 File Offset: 0x00194885
		public virtual void SetDefaults(UnityEngine.Object PairedItem)
		{
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06003C91 RID: 15505 RVA: 0x00196687 File Offset: 0x00194887
		public Cutscene Cutscene
		{
			get
			{
				if (!(this.TimelineTrack == null))
				{
					return this.TimelineTrack.Cutscene;
				}
				return null;
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06003C92 RID: 15506 RVA: 0x001966A4 File Offset: 0x001948A4
		public TimelineTrack TimelineTrack
		{
			get
			{
				TimelineTrack timelineTrack = null;
				if (base.transform.parent != null)
				{
					timelineTrack = base.transform.parent.GetComponentInParent<TimelineTrack>();
					if (timelineTrack == null)
					{
						Debug.LogError("No TimelineTrack found on parent!", this);
					}
				}
				else
				{
					Debug.LogError("Timeline Item has no parent!", this);
				}
				return timelineTrack;
			}
		}

		// Token: 0x04003AC8 RID: 15048
		[SerializeField]
		protected float firetime;
	}
}
