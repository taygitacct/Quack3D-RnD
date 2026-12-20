using System;
using System.Collections.Generic;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008B9 RID: 2233
	[ExecuteInEditMode]
	public abstract class CinemaActorAction : TimelineAction
	{
		// Token: 0x06003C94 RID: 15508
		public abstract void Trigger(GameObject Actor);

		// Token: 0x06003C95 RID: 15509 RVA: 0x00196701 File Offset: 0x00194901
		public virtual void UpdateTime(GameObject Actor, float time, float deltaTime)
		{
		}

		// Token: 0x06003C96 RID: 15510
		public abstract void End(GameObject Actor);

		// Token: 0x06003C97 RID: 15511 RVA: 0x00196703 File Offset: 0x00194903
		public virtual void Stop(GameObject Actor)
		{
		}

		// Token: 0x06003C98 RID: 15512 RVA: 0x00196705 File Offset: 0x00194905
		public virtual void SetTime(GameObject Actor, float time, float deltaTime)
		{
		}

		// Token: 0x06003C99 RID: 15513 RVA: 0x00196707 File Offset: 0x00194907
		public virtual void ReverseTrigger(GameObject Actor)
		{
		}

		// Token: 0x06003C9A RID: 15514 RVA: 0x00196709 File Offset: 0x00194909
		public virtual void ReverseEnd(GameObject Actor)
		{
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x0019670B File Offset: 0x0019490B
		public virtual void Pause(GameObject Actor)
		{
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x0019670D File Offset: 0x0019490D
		public virtual void Resume(GameObject Actor)
		{
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x0019670F File Offset: 0x0019490F
		public int CompareTo(object other)
		{
			return (int)(((CinemaGlobalAction)other).Firetime - base.Firetime);
		}

		// Token: 0x06003C9E RID: 15518 RVA: 0x00196724 File Offset: 0x00194924
		public virtual List<Transform> GetActors()
		{
			IMultiActorTrack multiActorTrack = base.TimelineTrack as IMultiActorTrack;
			if (multiActorTrack != null)
			{
				return multiActorTrack.Actors;
			}
			return null;
		}

		// Token: 0x06003C9F RID: 15519 RVA: 0x00196748 File Offset: 0x00194948
		[Obsolete("Use SetTime with Actor")]
		public virtual void SetTime(float time, float deltaTime)
		{
		}

		// Token: 0x06003CA0 RID: 15520 RVA: 0x0019674A File Offset: 0x0019494A
		[Obsolete("Use ReverseTrigger with Actor")]
		public virtual void ReverseTrigger()
		{
		}

		// Token: 0x06003CA1 RID: 15521 RVA: 0x0019674C File Offset: 0x0019494C
		[Obsolete("Use ReverseEnd with Actor")]
		public virtual void ReverseEnd()
		{
		}
	}
}
