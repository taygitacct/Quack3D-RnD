using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000880 RID: 2176
	[CutsceneItem("Transform", "Rotate to Follow", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.TransformItem
	})]
	public class RotateFollow : CinemaActorAction, IRevertable
	{
		// Token: 0x06003B17 RID: 15127 RVA: 0x00191FD8 File Offset: 0x001901D8
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					Transform component = transform.GetComponent<Transform>();
					if (component != null)
					{
						list2.Add(new RevertInfo(this, component, "localRotation", component.localRotation));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x00192050 File Offset: 0x00190250
		public override void Trigger(GameObject actor)
		{
			if (actor == null || this.LookAtTarget == null)
			{
				return;
			}
			this.initialRotation = actor.transform.rotation;
			this.updateRotation(actor, 0f);
		}

		// Token: 0x06003B19 RID: 15129 RVA: 0x00192087 File Offset: 0x00190287
		public override void UpdateTime(GameObject actor, float runningTime, float deltaTime)
		{
			if (actor == null || this.LookAtTarget == null)
			{
				return;
			}
			this.updateRotation(actor, runningTime);
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x001920A9 File Offset: 0x001902A9
		public override void End(GameObject actor)
		{
			if (actor == null || this.LookAtTarget == null)
			{
				return;
			}
			this.updateRotation(actor, base.Duration);
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06003B1B RID: 15131 RVA: 0x001920D0 File Offset: 0x001902D0
		// (set) Token: 0x06003B1C RID: 15132 RVA: 0x001920D8 File Offset: 0x001902D8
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

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06003B1D RID: 15133 RVA: 0x001920E1 File Offset: 0x001902E1
		// (set) Token: 0x06003B1E RID: 15134 RVA: 0x001920E9 File Offset: 0x001902E9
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

		// Token: 0x06003B1F RID: 15135 RVA: 0x001920F4 File Offset: 0x001902F4
		private void updateRotation(GameObject actor, float runningTime)
		{
			Quaternion b = Quaternion.LookRotation(this.LookAtTarget.transform.position - actor.transform.position);
			float t = runningTime / base.Duration;
			actor.transform.rotation = Quaternion.Slerp(this.initialRotation, b, t);
		}

		// Token: 0x040039F8 RID: 14840
		[SerializeField]
		[Tooltip("The target that the Actor should look at.")]
		public GameObject LookAtTarget;

		// Token: 0x040039F9 RID: 14841
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039FA RID: 14842
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x040039FB RID: 14843
		private Quaternion initialRotation;
	}
}
