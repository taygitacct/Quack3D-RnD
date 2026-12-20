using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200086E RID: 2158
	[CutsceneItem("Game Object", "Temporary Enable", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class EnableGameObjectAction : CinemaActorAction, IRevertable
	{
		// Token: 0x06003AC4 RID: 15044 RVA: 0x00191584 File Offset: 0x0018F784
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					list2.Add(new RevertInfo(this, transform.gameObject, "SetActive", transform.gameObject.activeSelf));
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x001915F2 File Offset: 0x0018F7F2
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				actor.SetActive(true);
			}
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x00191604 File Offset: 0x0018F804
		public override void End(GameObject actor)
		{
			if (actor != null)
			{
				actor.SetActive(false);
			}
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x00191616 File Offset: 0x0018F816
		public override void ReverseTrigger(GameObject Actor)
		{
			this.End(Actor);
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x0019161F File Offset: 0x0018F81F
		public override void ReverseEnd(GameObject Actor)
		{
			this.Trigger(Actor);
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x00191628 File Offset: 0x0018F828
		public override void SetTime(GameObject actor, float time, float deltaTime)
		{
			if (actor != null)
			{
				actor.SetActive(time >= 0f && time < base.Duration);
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06003ACA RID: 15050 RVA: 0x0019164D File Offset: 0x0018F84D
		// (set) Token: 0x06003ACB RID: 15051 RVA: 0x00191655 File Offset: 0x0018F855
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

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06003ACC RID: 15052 RVA: 0x0019165E File Offset: 0x0018F85E
		// (set) Token: 0x06003ACD RID: 15053 RVA: 0x00191666 File Offset: 0x0018F866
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

		// Token: 0x040039D5 RID: 14805
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039D6 RID: 14806
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
