using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000871 RID: 2161
	[CutsceneItem("Light", "Set Intensity", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetIntensityLight : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003ADA RID: 15066 RVA: 0x0019189C File Offset: 0x0018FA9C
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
						list2.Add(new RevertInfo(this, component, "intensity", component.intensity));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003ADB RID: 15067 RVA: 0x00191914 File Offset: 0x0018FB14
		public override void Initialize(GameObject actor)
		{
			Light component = actor.GetComponent<Light>();
			if (component != null)
			{
				this.previousIntensity = component.intensity;
			}
		}

		// Token: 0x06003ADC RID: 15068 RVA: 0x00191940 File Offset: 0x0018FB40
		public override void Trigger(GameObject actor)
		{
			Light component = actor.GetComponent<Light>();
			if (component != null)
			{
				this.previousIntensity = component.intensity;
				component.intensity = this.Intensity;
			}
		}

		// Token: 0x06003ADD RID: 15069 RVA: 0x00191978 File Offset: 0x0018FB78
		public override void Reverse(GameObject actor)
		{
			Light component = actor.GetComponent<Light>();
			if (component != null)
			{
				component.intensity = this.previousIntensity;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06003ADE RID: 15070 RVA: 0x001919A1 File Offset: 0x0018FBA1
		// (set) Token: 0x06003ADF RID: 15071 RVA: 0x001919A9 File Offset: 0x0018FBA9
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

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06003AE0 RID: 15072 RVA: 0x001919B2 File Offset: 0x0018FBB2
		// (set) Token: 0x06003AE1 RID: 15073 RVA: 0x001919BA File Offset: 0x0018FBBA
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

		// Token: 0x040039E4 RID: 14820
		public float Intensity;

		// Token: 0x040039E5 RID: 14821
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039E6 RID: 14822
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x040039E7 RID: 14823
		private float previousIntensity;
	}
}
