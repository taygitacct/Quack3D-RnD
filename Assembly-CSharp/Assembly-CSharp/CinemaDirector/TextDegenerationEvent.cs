using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x0200088B RID: 2187
	[CutsceneItem("uGUI", "Text Remover", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class TextDegenerationEvent : CinemaActorAction, IRevertable
	{
		// Token: 0x06003B6C RID: 15212 RVA: 0x00192D00 File Offset: 0x00190F00
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					Text componentInChildren = transform.GetComponentInChildren<Text>();
					if (componentInChildren != null)
					{
						list2.Add(new RevertInfo(this, componentInChildren, "text", componentInChildren.text));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x00192D73 File Offset: 0x00190F73
		public override void Trigger(GameObject actor)
		{
			this.textValue = actor.GetComponentInChildren<Text>().text;
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x00192D86 File Offset: 0x00190F86
		public override void SetTime(GameObject actor, float time, float deltaTime)
		{
			if (actor != null && time > 0f && time <= base.Duration)
			{
				this.UpdateTime(actor, time, deltaTime);
			}
		}

		// Token: 0x06003B6F RID: 15215 RVA: 0x00192DAC File Offset: 0x00190FAC
		public override void UpdateTime(GameObject actor, float runningTime, float deltaTime)
		{
			float t = runningTime / base.Duration;
			if (this.textValue != null)
			{
				int length = (int)Mathf.Round(Mathf.Lerp((float)this.textValue.Length, 0f, t));
				actor.GetComponentInChildren<Text>().text = this.textValue.Substring(0, length);
			}
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x00192E00 File Offset: 0x00191000
		public override void End(GameObject actor)
		{
			actor.GetComponentInChildren<Text>().text = "";
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06003B71 RID: 15217 RVA: 0x00192E12 File Offset: 0x00191012
		// (set) Token: 0x06003B72 RID: 15218 RVA: 0x00192E1A File Offset: 0x0019101A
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

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06003B73 RID: 15219 RVA: 0x00192E23 File Offset: 0x00191023
		// (set) Token: 0x06003B74 RID: 15220 RVA: 0x00192E2B File Offset: 0x0019102B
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

		// Token: 0x04003A1C RID: 14876
		private string textValue;

		// Token: 0x04003A1D RID: 14877
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A1E RID: 14878
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
