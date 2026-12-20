using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x02000888 RID: 2184
	[CutsceneItem("uGUI", "Change Color", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class ColorChange : CinemaActorAction, IRevertable
	{
		// Token: 0x06003B50 RID: 15184 RVA: 0x001927A0 File Offset: 0x001909A0
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					Graphic component = transform.GetComponent<Graphic>();
					if (component != null)
					{
						list2.Add(new RevertInfo(this, component, "color", component.color));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003B51 RID: 15185 RVA: 0x00192818 File Offset: 0x00190A18
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Graphic component = actor.GetComponent<Graphic>();
				if (component != null)
				{
					this.initialColor = component.color;
				}
			}
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x0019284A File Offset: 0x00190A4A
		public override void SetTime(GameObject actor, float time, float deltaTime)
		{
			if (actor != null && time > 0f && time <= base.Duration)
			{
				this.UpdateTime(actor, time, deltaTime);
			}
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x00192870 File Offset: 0x00190A70
		public override void UpdateTime(GameObject actor, float runningTime, float deltaTime)
		{
			if (actor != null)
			{
				float t = runningTime / base.Duration;
				Graphic component = actor.GetComponent<Graphic>();
				if (component != null)
				{
					Color color = Color.Lerp(this.initialColor, this.colorValue, t);
					component.color = color;
				}
			}
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x001928BC File Offset: 0x00190ABC
		public override void End(GameObject actor)
		{
			if (actor != null)
			{
				Graphic component = actor.GetComponent<Graphic>();
				if (component != null)
				{
					component.color = this.colorValue;
				}
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06003B55 RID: 15189 RVA: 0x001928EE File Offset: 0x00190AEE
		// (set) Token: 0x06003B56 RID: 15190 RVA: 0x001928F6 File Offset: 0x00190AF6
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

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06003B57 RID: 15191 RVA: 0x001928FF File Offset: 0x00190AFF
		// (set) Token: 0x06003B58 RID: 15192 RVA: 0x00192907 File Offset: 0x00190B07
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

		// Token: 0x04003A11 RID: 14865
		[SerializeField]
		private Color colorValue = Color.white;

		// Token: 0x04003A12 RID: 14866
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A13 RID: 14867
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x04003A14 RID: 14868
		private Color initialColor;
	}
}
