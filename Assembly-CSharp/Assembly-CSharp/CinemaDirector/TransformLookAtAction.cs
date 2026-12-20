using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000886 RID: 2182
	[CutsceneItem("Transform", "Look At", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.TransformItem
	})]
	public class TransformLookAtAction : CinemaActorAction, IRevertable
	{
		// Token: 0x06003B43 RID: 15171 RVA: 0x001925A0 File Offset: 0x001907A0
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

		// Token: 0x06003B44 RID: 15172 RVA: 0x00192618 File Offset: 0x00190818
		public override void Trigger(GameObject actor)
		{
			if (actor == null || this.LookAtTarget == null)
			{
				return;
			}
			actor.transform.LookAt(this.LookAtTarget.transform);
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x00192648 File Offset: 0x00190848
		public override void UpdateTime(GameObject actor, float runningTime, float deltaTime)
		{
			if (actor == null || this.LookAtTarget == null)
			{
				return;
			}
			actor.transform.LookAt(this.LookAtTarget.transform);
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x00192678 File Offset: 0x00190878
		public override void End(GameObject actor)
		{
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06003B47 RID: 15175 RVA: 0x0019267A File Offset: 0x0019087A
		// (set) Token: 0x06003B48 RID: 15176 RVA: 0x00192682 File Offset: 0x00190882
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

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06003B49 RID: 15177 RVA: 0x0019268B File Offset: 0x0019088B
		// (set) Token: 0x06003B4A RID: 15178 RVA: 0x00192693 File Offset: 0x00190893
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

		// Token: 0x04003A0C RID: 14860
		[SerializeField]
		[Tooltip("The target that the Actor should look at.")]
		public GameObject LookAtTarget;

		// Token: 0x04003A0D RID: 14861
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A0E RID: 14862
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
