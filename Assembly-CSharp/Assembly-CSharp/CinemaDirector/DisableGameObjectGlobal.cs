using System;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000896 RID: 2198
	[CutsceneItem("Game Object", "Disable Game Object", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class DisableGameObjectGlobal : CinemaGlobalEvent, IRevertable
	{
		// Token: 0x06003BA4 RID: 15268 RVA: 0x001933D1 File Offset: 0x001915D1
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

		// Token: 0x06003BA5 RID: 15269 RVA: 0x0019340D File Offset: 0x0019160D
		public override void Trigger()
		{
			if (this.target != null)
			{
				this.previousState = this.target.activeInHierarchy;
				this.target.SetActive(false);
			}
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x0019343A File Offset: 0x0019163A
		public override void Reverse()
		{
			if (this.target != null)
			{
				this.target.SetActive(this.previousState);
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06003BA7 RID: 15271 RVA: 0x0019345B File Offset: 0x0019165B
		// (set) Token: 0x06003BA8 RID: 15272 RVA: 0x00193463 File Offset: 0x00191663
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

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06003BA9 RID: 15273 RVA: 0x0019346C File Offset: 0x0019166C
		// (set) Token: 0x06003BAA RID: 15274 RVA: 0x00193474 File Offset: 0x00191674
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

		// Token: 0x04003A30 RID: 14896
		public GameObject target;

		// Token: 0x04003A31 RID: 14897
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A32 RID: 14898
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x04003A33 RID: 14899
		private bool previousState;
	}
}
