using System;
using CinemaSuite.Common;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200086A RID: 2154
	[CutsceneItem("Game Object", "Disable Behaviour", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class DisableBehaviour : CinemaActorEvent
	{
		// Token: 0x06003AA5 RID: 15013 RVA: 0x001911DC File Offset: 0x0018F3DC
		public override void Trigger(GameObject actor)
		{
			if (actor.GetComponent(this.Behaviour.GetType()) != null)
			{
				ReflectionHelper.GetProperty(this.Behaviour.GetType(), "enabled").SetValue(this.Behaviour, false, null);
			}
		}

		// Token: 0x06003AA6 RID: 15014 RVA: 0x0019122C File Offset: 0x0018F42C
		public override void Reverse(GameObject actor)
		{
			Component component = actor.GetComponent(this.Behaviour.GetType());
			if (component != null)
			{
				ReflectionHelper.GetProperty(this.Behaviour.GetType(), "enabled").SetValue(component, true, null);
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06003AA7 RID: 15015 RVA: 0x00191276 File Offset: 0x0018F476
		// (set) Token: 0x06003AA8 RID: 15016 RVA: 0x0019127E File Offset: 0x0018F47E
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

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06003AA9 RID: 15017 RVA: 0x00191287 File Offset: 0x0018F487
		// (set) Token: 0x06003AAA RID: 15018 RVA: 0x0019128F File Offset: 0x0018F48F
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

		// Token: 0x040039CB RID: 14795
		public Component Behaviour;

		// Token: 0x040039CC RID: 14796
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039CD RID: 14797
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
