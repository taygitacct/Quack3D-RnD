using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008A1 RID: 2209
	[CutsceneItem("Utility", "Mass Disabler", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class MassDisabler : CinemaGlobalAction, IRevertable
	{
		// Token: 0x06003C05 RID: 15365 RVA: 0x001949C4 File Offset: 0x00192BC4
		public RevertInfo[] CacheState()
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < this.Tags.Count; i++)
			{
				foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tags[i]))
				{
					if (gameObject != null)
					{
						list.Add(gameObject);
					}
				}
			}
			list.AddRange(this.GameObjects);
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int k = 0; k < list.Count; k++)
			{
				GameObject gameObject2 = list[k];
				if (gameObject2 != null)
				{
					list2.Add(new RevertInfo(this, gameObject2, "SetActive", gameObject2.activeInHierarchy));
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x00194A8C File Offset: 0x00192C8C
		public override void Trigger()
		{
			this.tagsCache.Clear();
			for (int i = 0; i < this.Tags.Count; i++)
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.Tags[i]);
				for (int j = 0; j < array.Length; j++)
				{
					this.tagsCache.Add(array[j]);
				}
			}
			this.setActive(false);
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x00194AEF File Offset: 0x00192CEF
		public override void End()
		{
			this.setActive(true);
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x00194AF8 File Offset: 0x00192CF8
		public override void ReverseTrigger()
		{
			this.End();
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x00194B00 File Offset: 0x00192D00
		public override void ReverseEnd()
		{
			this.Trigger();
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x00194B08 File Offset: 0x00192D08
		private void setActive(bool enabled)
		{
			for (int i = 0; i < this.GameObjects.Count; i++)
			{
				this.GameObjects[i].SetActive(enabled);
			}
			for (int j = 0; j < this.tagsCache.Count; j++)
			{
				this.tagsCache[j].SetActive(enabled);
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06003C0B RID: 15371 RVA: 0x00194B65 File Offset: 0x00192D65
		// (set) Token: 0x06003C0C RID: 15372 RVA: 0x00194B6D File Offset: 0x00192D6D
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

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06003C0D RID: 15373 RVA: 0x00194B76 File Offset: 0x00192D76
		// (set) Token: 0x06003C0E RID: 15374 RVA: 0x00194B7E File Offset: 0x00192D7E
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

		// Token: 0x04003A67 RID: 14951
		public List<GameObject> GameObjects = new List<GameObject>();

		// Token: 0x04003A68 RID: 14952
		public List<string> Tags = new List<string>();

		// Token: 0x04003A69 RID: 14953
		private List<GameObject> tagsCache = new List<GameObject>();

		// Token: 0x04003A6A RID: 14954
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A6B RID: 14955
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
