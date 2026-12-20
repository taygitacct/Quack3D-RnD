using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000877 RID: 2167
	[CutsceneItem("Renderer", "Apply Texture", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class ApplyTexture : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003AF0 RID: 15088 RVA: 0x00191B30 File Offset: 0x0018FD30
		public override void Trigger(GameObject actor)
		{
			Renderer component = actor.GetComponent<Renderer>();
			if (component != null && this.texture != null)
			{
				this.initialTexture = component.sharedMaterial.mainTexture;
				component.sharedMaterial.mainTexture = this.texture;
			}
		}

		// Token: 0x06003AF1 RID: 15089 RVA: 0x00191B80 File Offset: 0x0018FD80
		public override void Reverse(GameObject actor)
		{
			Renderer component = actor.GetComponent<Renderer>();
			if (component != null && this.texture != null)
			{
				component.sharedMaterial.mainTexture = this.initialTexture;
			}
		}

		// Token: 0x06003AF2 RID: 15090 RVA: 0x00191BBC File Offset: 0x0018FDBC
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Renderer component = list[i].GetComponent<Renderer>();
				if (component != null)
				{
					list2.Add(new RevertInfo(this, component.sharedMaterial, "mainTexture", component.sharedMaterial.mainTexture));
				}
			}
			return list2.ToArray();
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06003AF3 RID: 15091 RVA: 0x00191C2A File Offset: 0x0018FE2A
		// (set) Token: 0x06003AF4 RID: 15092 RVA: 0x00191C32 File Offset: 0x0018FE32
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

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06003AF5 RID: 15093 RVA: 0x00191C3B File Offset: 0x0018FE3B
		// (set) Token: 0x06003AF6 RID: 15094 RVA: 0x00191C43 File Offset: 0x0018FE43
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

		// Token: 0x040039EA RID: 14826
		public Texture texture;

		// Token: 0x040039EB RID: 14827
		private Texture initialTexture;

		// Token: 0x040039EC RID: 14828
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039ED RID: 14829
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
