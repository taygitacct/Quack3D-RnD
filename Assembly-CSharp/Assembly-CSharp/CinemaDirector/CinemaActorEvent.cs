using System;
using System.Collections.Generic;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008BB RID: 2235
	[ExecuteInEditMode]
	public abstract class CinemaActorEvent : TimelineItem
	{
		// Token: 0x06003CAF RID: 15535
		public abstract void Trigger(GameObject Actor);

		// Token: 0x06003CB0 RID: 15536 RVA: 0x00196F88 File Offset: 0x00195188
		public virtual void Reverse(GameObject Actor)
		{
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x00196F8A File Offset: 0x0019518A
		public virtual void SetTimeTo(float deltaTime)
		{
		}

		// Token: 0x06003CB2 RID: 15538 RVA: 0x00196F8C File Offset: 0x0019518C
		public virtual void Pause()
		{
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x00196F8E File Offset: 0x0019518E
		public virtual void Resume()
		{
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x00196F90 File Offset: 0x00195190
		public virtual void Initialize(GameObject Actor)
		{
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x00196F92 File Offset: 0x00195192
		public virtual void Stop(GameObject Actor)
		{
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x00196F94 File Offset: 0x00195194
		public virtual List<Transform> GetActors()
		{
			IMultiActorTrack multiActorTrack = base.TimelineTrack as IMultiActorTrack;
			if (multiActorTrack != null)
			{
				return multiActorTrack.Actors;
			}
			return null;
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06003CB7 RID: 15543 RVA: 0x00196FB8 File Offset: 0x001951B8
		public ActorTrackGroup ActorTrackGroup
		{
			get
			{
				return base.TimelineTrack.TrackGroup as ActorTrackGroup;
			}
		}
	}
}
