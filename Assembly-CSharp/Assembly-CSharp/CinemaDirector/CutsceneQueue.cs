using System;
using System.Collections.Generic;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008AC RID: 2220
	public class CutsceneQueue : MonoBehaviour
	{
		// Token: 0x06003C4F RID: 15439 RVA: 0x001958EC File Offset: 0x00193AEC
		private void Start()
		{
			if (this.Cutscenes != null && this.Cutscenes.Count > 0)
			{
				this.Cutscenes[this.index].CutsceneFinished += this.CutsceneQueue_CutsceneFinished;
				this.Cutscenes[this.index].Play();
			}
		}

		// Token: 0x06003C50 RID: 15440 RVA: 0x00195948 File Offset: 0x00193B48
		private void CutsceneQueue_CutsceneFinished(object sender, CutsceneEventArgs e)
		{
			this.Cutscenes[this.index].CutsceneFinished -= this.CutsceneQueue_CutsceneFinished;
			if (this.Cutscenes != null && this.index + 1 < this.Cutscenes.Count)
			{
				this.index++;
				this.Cutscenes[this.index].Play();
				this.Cutscenes[this.index].CutsceneFinished += this.CutsceneQueue_CutsceneFinished;
			}
		}

		// Token: 0x04003AA2 RID: 15010
		public List<Cutscene> Cutscenes;

		// Token: 0x04003AA3 RID: 15011
		private int index;
	}
}
