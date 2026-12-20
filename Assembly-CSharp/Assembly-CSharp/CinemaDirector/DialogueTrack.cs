using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008C6 RID: 2246
	[TimelineTrack("Dialogue Track", TimelineTrackGenre.CharacterTrack, new CutsceneItemGenre[]
	{
		CutsceneItemGenre.AudioClipItem
	})]
	public class DialogueTrack : AudioTrack, IActorTrack
	{
		// Token: 0x06003CFF RID: 15615 RVA: 0x001985E5 File Offset: 0x001967E5
		public override void Initialize()
		{
			base.Initialize();
			this.setTransform();
		}

		// Token: 0x06003D00 RID: 15616 RVA: 0x001985F3 File Offset: 0x001967F3
		public override void UpdateTrack(float time, float deltaTime)
		{
			this.setTransform();
			base.UpdateTrack(time, deltaTime);
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x00198604 File Offset: 0x00196804
		private void setTransform()
		{
			if (this.anchor != null)
			{
				base.transform.position = this.anchor.position;
				return;
			}
			if (this.Actor != null)
			{
				base.transform.position = this.Actor.transform.position;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06003D02 RID: 15618 RVA: 0x00198660 File Offset: 0x00196860
		public Transform Actor
		{
			get
			{
				ActorTrackGroup component = base.transform.parent.GetComponent<ActorTrackGroup>();
				if (component == null)
				{
					return null;
				}
				return component.Actor;
			}
		}

		// Token: 0x04003ADA RID: 15066
		[SerializeField]
		private Transform anchor;
	}
}
