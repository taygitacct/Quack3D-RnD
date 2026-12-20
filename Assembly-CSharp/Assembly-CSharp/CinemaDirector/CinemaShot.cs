using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200088E RID: 2190
	[CutsceneItem("Shots", "Shot", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.CameraShot
	})]
	public class CinemaShot : CinemaGlobalAction, IRevertable
	{
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06003B8A RID: 15242 RVA: 0x001931BB File Offset: 0x001913BB
		// (set) Token: 0x06003B8B RID: 15243 RVA: 0x001931C3 File Offset: 0x001913C3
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

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06003B8C RID: 15244 RVA: 0x001931CC File Offset: 0x001913CC
		// (set) Token: 0x06003B8D RID: 15245 RVA: 0x001931D4 File Offset: 0x001913D4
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

		// Token: 0x06003B8E RID: 15246 RVA: 0x001931DD File Offset: 0x001913DD
		public override void Initialize()
		{
			this.shotCamera != null;
		}

		// Token: 0x06003B8F RID: 15247 RVA: 0x001931EC File Offset: 0x001913EC
		public override void Trigger()
		{
			if (this.shotCamera != null)
			{
				this.shotCamera.gameObject.SetActive(true);
			}
		}

		// Token: 0x06003B90 RID: 15248 RVA: 0x0019320D File Offset: 0x0019140D
		public override void End()
		{
			if (this.shotCamera != null)
			{
				this.shotCamera.gameObject.SetActive(false);
			}
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x00193230 File Offset: 0x00191430
		public RevertInfo[] CacheState()
		{
			List<RevertInfo> list = new List<RevertInfo>();
			if (this.shotCamera != null)
			{
				GameObject gameObject = this.shotCamera.gameObject;
				list.Add(new RevertInfo(this, gameObject.gameObject, "SetActive", this.shotCamera.gameObject.activeSelf));
			}
			return list.ToArray();
		}

		// Token: 0x04003A24 RID: 14884
		public Camera shotCamera;

		// Token: 0x04003A25 RID: 14885
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A26 RID: 14886
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
