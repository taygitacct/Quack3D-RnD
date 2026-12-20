using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x0200088C RID: 2188
	[CutsceneItem("uGUI", "Text Generator", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class TextGenerationEvent : CinemaActorAction, IRevertable
	{
		// Token: 0x06003B76 RID: 15222 RVA: 0x00192E3C File Offset: 0x0019103C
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

		// Token: 0x06003B77 RID: 15223 RVA: 0x00192EAF File Offset: 0x001910AF
		public override void Trigger(GameObject actor)
		{
			this.initialTextValue = actor.GetComponentInChildren<Text>().text;
			actor.GetComponentInChildren<Text>().text = "";
		}

		// Token: 0x06003B78 RID: 15224 RVA: 0x00192ED2 File Offset: 0x001910D2
		public override void ReverseTrigger(GameObject actor)
		{
			actor.GetComponentInChildren<Text>().text = this.initialTextValue;
		}

		// Token: 0x06003B79 RID: 15225 RVA: 0x00192EE5 File Offset: 0x001910E5
		public override void SetTime(GameObject actor, float time, float deltaTime)
		{
			if (actor != null && time > 0f && time <= base.Duration)
			{
				this.UpdateTime(actor, time, deltaTime);
			}
		}

		// Token: 0x06003B7A RID: 15226 RVA: 0x00192F0C File Offset: 0x0019110C
		public override void UpdateTime(GameObject actor, float runningTime, float deltaTime)
		{
			float t = runningTime / base.Duration;
			if (this.textValue != null)
			{
				int length = (int)Mathf.Round(Mathf.Lerp(0f, (float)this.textValue.Length, t));
				actor.GetComponentInChildren<Text>().text = this.textValue.Substring(0, length);
			}
		}

		// Token: 0x06003B7B RID: 15227 RVA: 0x00192F60 File Offset: 0x00191160
		public override void End(GameObject actor)
		{
			actor.GetComponentInChildren<Text>().text = this.textValue;
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06003B7C RID: 15228 RVA: 0x00192F73 File Offset: 0x00191173
		// (set) Token: 0x06003B7D RID: 15229 RVA: 0x00192F7B File Offset: 0x0019117B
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

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06003B7E RID: 15230 RVA: 0x00192F84 File Offset: 0x00191184
		// (set) Token: 0x06003B7F RID: 15231 RVA: 0x00192F8C File Offset: 0x0019118C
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

		// Token: 0x04003A1F RID: 14879
		[TextArea(3, 10)]
		public string textValue;

		// Token: 0x04003A20 RID: 14880
		private string initialTextValue;

		// Token: 0x04003A21 RID: 14881
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A22 RID: 14882
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
