using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x0200088A RID: 2186
	[CutsceneItem("uGUI", "Interactable", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetIsInteractable : CinemaActorEvent, IRevertable
	{
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06003B64 RID: 15204 RVA: 0x00192BC6 File Offset: 0x00190DC6
		// (set) Token: 0x06003B65 RID: 15205 RVA: 0x00192BCE File Offset: 0x00190DCE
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

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06003B66 RID: 15206 RVA: 0x00192BD7 File Offset: 0x00190DD7
		// (set) Token: 0x06003B67 RID: 15207 RVA: 0x00192BDF File Offset: 0x00190DDF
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

		// Token: 0x06003B68 RID: 15208 RVA: 0x00192BE8 File Offset: 0x00190DE8
		public override void Trigger(GameObject actor)
		{
			Selectable component = actor.GetComponent<Selectable>();
			if (component != null)
			{
				component.interactable = !component.interactable;
			}
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x00192C14 File Offset: 0x00190E14
		public override void Reverse(GameObject actor)
		{
			Selectable component = actor.GetComponent<Selectable>();
			if (component != null && this.runtimeRevertMode == RevertMode.Revert && Application.isPlaying)
			{
				component.interactable = !component.interactable;
			}
			if (component != null && this.editorRevertMode == RevertMode.Revert && Application.isEditor && !Application.isPlaying)
			{
				component.interactable = !component.interactable;
			}
		}

		// Token: 0x06003B6A RID: 15210 RVA: 0x00192C80 File Offset: 0x00190E80
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					Selectable component = transform.GetComponent<Selectable>();
					if (component != null)
					{
						list2.Add(new RevertInfo(this, component, "interactable", component.interactable));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x04003A1A RID: 14874
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A1B RID: 14875
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
