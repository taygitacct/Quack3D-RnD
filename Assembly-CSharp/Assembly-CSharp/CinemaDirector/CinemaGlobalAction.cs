using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008BC RID: 2236
	[ExecuteInEditMode]
	public abstract class CinemaGlobalAction : TimelineAction, IComparable
	{
		// Token: 0x06003CB9 RID: 15545
		public abstract void Trigger();

		// Token: 0x06003CBA RID: 15546 RVA: 0x00196FD2 File Offset: 0x001951D2
		public virtual void UpdateTime(float time, float deltaTime)
		{
		}

		// Token: 0x06003CBB RID: 15547
		public abstract void End();

		// Token: 0x06003CBC RID: 15548 RVA: 0x00196FD4 File Offset: 0x001951D4
		public virtual void SetTime(float time, float deltaTime)
		{
		}

		// Token: 0x06003CBD RID: 15549 RVA: 0x00196FD6 File Offset: 0x001951D6
		public virtual void Pause()
		{
		}

		// Token: 0x06003CBE RID: 15550 RVA: 0x00196FD8 File Offset: 0x001951D8
		public virtual void Resume()
		{
		}

		// Token: 0x06003CBF RID: 15551 RVA: 0x00196FDA File Offset: 0x001951DA
		public virtual void ReverseTrigger()
		{
		}

		// Token: 0x06003CC0 RID: 15552 RVA: 0x00196FDC File Offset: 0x001951DC
		public virtual void ReverseEnd()
		{
		}

		// Token: 0x06003CC1 RID: 15553 RVA: 0x00196FDE File Offset: 0x001951DE
		public int CompareTo(object other)
		{
			return (int)(((CinemaGlobalAction)other).Firetime - base.Firetime);
		}
	}
}
