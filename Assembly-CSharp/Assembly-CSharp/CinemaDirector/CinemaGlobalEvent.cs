using System;

namespace CinemaDirector
{
	// Token: 0x020008BD RID: 2237
	public abstract class CinemaGlobalEvent : TimelineItem
	{
		// Token: 0x06003CC3 RID: 15555
		public abstract void Trigger();

		// Token: 0x06003CC4 RID: 15556 RVA: 0x00196FFB File Offset: 0x001951FB
		public virtual void Reverse()
		{
		}
	}
}
