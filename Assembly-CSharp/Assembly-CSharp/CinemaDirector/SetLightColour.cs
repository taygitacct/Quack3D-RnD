using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000870 RID: 2160
	[CutsceneItem("Light", "Set Light Colour", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetLightColour : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003AD1 RID: 15057 RVA: 0x0019175C File Offset: 0x0018F95C
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					Light component = transform.GetComponent<Light>();
					if (component != null)
					{
						list2.Add(new RevertInfo(this, component, "color", component.color));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003AD2 RID: 15058 RVA: 0x001917D4 File Offset: 0x0018F9D4
		public override void Initialize(GameObject actor)
		{
			Light component = actor.GetComponent<Light>();
			if (component != null)
			{
				this.previousColor = component.color;
			}
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x00191800 File Offset: 0x0018FA00
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Light component = actor.GetComponent<Light>();
				if (component != null)
				{
					this.previousColor = component.color;
					component.color = this.Color;
				}
			}
		}

		// Token: 0x06003AD4 RID: 15060 RVA: 0x00191840 File Offset: 0x0018FA40
		public override void Reverse(GameObject actor)
		{
			if (actor != null)
			{
				Light component = actor.GetComponent<Light>();
				if (component != null)
				{
					component.color = this.previousColor;
				}
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06003AD5 RID: 15061 RVA: 0x00191872 File Offset: 0x0018FA72
		// (set) Token: 0x06003AD6 RID: 15062 RVA: 0x0019187A File Offset: 0x0018FA7A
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

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06003AD7 RID: 15063 RVA: 0x00191883 File Offset: 0x0018FA83
		// (set) Token: 0x06003AD8 RID: 15064 RVA: 0x0019188B File Offset: 0x0018FA8B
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

		// Token: 0x040039E0 RID: 14816
		public Color Color;

		// Token: 0x040039E1 RID: 14817
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039E2 RID: 14818
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x040039E3 RID: 14819
		private Color previousColor;
	}
}
