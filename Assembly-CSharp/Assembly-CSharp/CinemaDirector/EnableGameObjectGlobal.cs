using System;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000897 RID: 2199
	[CutsceneItem("Game Object", "Enable Game Object", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class EnableGameObjectGlobal : CinemaGlobalEvent, IRevertable
	{
		// Token: 0x06003BAC RID: 15276 RVA: 0x00193485 File Offset: 0x00191685
		public RevertInfo[] CacheState()
		{
			if (this.target != null)
			{
				return new RevertInfo[]
				{
					new RevertInfo(this, this.target, "SetActive", this.target.activeInHierarchy)
				};
			}
			return null;
		}

		// Token: 0x06003BAD RID: 15277 RVA: 0x001934C1 File Offset: 0x001916C1
		public override void Trigger()
		{
			if (this.target != null)
			{
				this.previousState = this.target.activeInHierarchy;
				this.target.SetActive(true);
			}
		}

		// Token: 0x06003BAE RID: 15278 RVA: 0x001934EE File Offset: 0x001916EE
		public override void Reverse()
		{
			if (this.target != null)
			{
				this.target.SetActive(this.previousState);
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x0019350F File Offset: 0x0019170F
		// (set) Token: 0x06003BB0 RID: 15280 RVA: 0x00193517 File Offset: 0x00191717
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

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06003BB1 RID: 15281 RVA: 0x00193520 File Offset: 0x00191720
		// (set) Token: 0x06003BB2 RID: 15282 RVA: 0x00193528 File Offset: 0x00191728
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

		// Token: 0x04003A34 RID: 14900
		public GameObject target;

		// Token: 0x04003A35 RID: 14901
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A36 RID: 14902
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x04003A37 RID: 14903
		private bool previousState;
	}
}
