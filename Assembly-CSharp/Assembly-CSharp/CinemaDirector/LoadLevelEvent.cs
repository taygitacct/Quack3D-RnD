using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CinemaDirector
{
	// Token: 0x020008A0 RID: 2208
	[CutsceneItem("Utility", "Load Level", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class LoadLevelEvent : CinemaGlobalEvent
	{
		// Token: 0x06003C03 RID: 15363 RVA: 0x001948E8 File Offset: 0x00192AE8
		public override void Trigger()
		{
			if (Application.isPlaying)
			{
				if (this.Argument == LoadLevelEvent.LoadLevelArgument.ByIndex)
				{
					if (this.Type == LoadLevelEvent.LoadLevelType.Standard)
					{
						SceneManager.LoadScene(this.Level);
						return;
					}
					if (this.Type == LoadLevelEvent.LoadLevelType.Additive)
					{
						SceneManager.LoadScene(this.Level);
						return;
					}
					if (this.Type == LoadLevelEvent.LoadLevelType.Async)
					{
						SceneManager.LoadSceneAsync(this.Level);
						return;
					}
					if (this.Type == LoadLevelEvent.LoadLevelType.AdditiveAsync)
					{
						SceneManager.LoadSceneAsync(this.Level);
						return;
					}
				}
				else if (this.Argument == LoadLevelEvent.LoadLevelArgument.ByName)
				{
					if (this.Type == LoadLevelEvent.LoadLevelType.Standard)
					{
						SceneManager.LoadScene(this.LevelName);
						return;
					}
					if (this.Type == LoadLevelEvent.LoadLevelType.Additive)
					{
						SceneManager.LoadScene(this.LevelName);
						return;
					}
					if (this.Type == LoadLevelEvent.LoadLevelType.Async)
					{
						SceneManager.LoadSceneAsync(this.LevelName);
						return;
					}
					if (this.Type == LoadLevelEvent.LoadLevelType.AdditiveAsync)
					{
						SceneManager.LoadSceneAsync(this.LevelName);
					}
				}
			}
		}

		// Token: 0x04003A63 RID: 14947
		public LoadLevelEvent.LoadLevelArgument Argument;

		// Token: 0x04003A64 RID: 14948
		public LoadLevelEvent.LoadLevelType Type;

		// Token: 0x04003A65 RID: 14949
		public int Level;

		// Token: 0x04003A66 RID: 14950
		public string LevelName;

		// Token: 0x02000E58 RID: 3672
		public enum LoadLevelArgument
		{
			// Token: 0x0400548C RID: 21644
			ByIndex,
			// Token: 0x0400548D RID: 21645
			ByName
		}

		// Token: 0x02000E59 RID: 3673
		public enum LoadLevelType
		{
			// Token: 0x0400548F RID: 21647
			Standard,
			// Token: 0x04005490 RID: 21648
			Additive,
			// Token: 0x04005491 RID: 21649
			Async,
			// Token: 0x04005492 RID: 21650
			AdditiveAsync
		}
	}
}
