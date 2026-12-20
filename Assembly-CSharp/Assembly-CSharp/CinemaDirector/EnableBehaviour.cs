using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using CinemaSuite.Common;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200086C RID: 2156
	[CutsceneItem("Game Object", "Enable Behaviour", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class EnableBehaviour : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003AB4 RID: 15028 RVA: 0x0019135C File Offset: 0x0018F55C
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					Component component = transform.GetComponent(this.Behaviour.GetType());
					if (component != null)
					{
						bool flag = (bool)ReflectionHelper.GetProperty(this.Behaviour.GetType(), "enabled").GetValue(component, null);
						list2.Add(new RevertInfo(this, this.Behaviour, "enabled", flag));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x00191404 File Offset: 0x0018F604
		public override void Trigger(GameObject actor)
		{
			if (actor.GetComponent(this.Behaviour.GetType()) != null)
			{
				ReflectionHelper.GetProperty(this.Behaviour.GetType(), "enabled").SetValue(this.Behaviour, true, null);
			}
		}

		// Token: 0x06003AB6 RID: 15030 RVA: 0x00191454 File Offset: 0x0018F654
		public override void Reverse(GameObject actor)
		{
			Component component = actor.GetComponent(this.Behaviour.GetType());
			if (component != null)
			{
				ReflectionHelper.GetProperty(this.Behaviour.GetType(), "enabled").SetValue(component, false, null);
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06003AB7 RID: 15031 RVA: 0x0019149E File Offset: 0x0018F69E
		// (set) Token: 0x06003AB8 RID: 15032 RVA: 0x001914A6 File Offset: 0x0018F6A6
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

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06003AB9 RID: 15033 RVA: 0x001914AF File Offset: 0x0018F6AF
		// (set) Token: 0x06003ABA RID: 15034 RVA: 0x001914B7 File Offset: 0x0018F6B7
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

		// Token: 0x040039D0 RID: 14800
		public Component Behaviour;

		// Token: 0x040039D1 RID: 14801
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039D2 RID: 14802
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
