using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000887 RID: 2183
	[CutsceneItem("uGUI", "Switch Canvas Camera", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class CanvasCameraSwitchEvent : CinemaActorEvent
	{
		// Token: 0x06003B4C RID: 15180 RVA: 0x001926A4 File Offset: 0x001908A4
		public override void Trigger(GameObject actor)
		{
			Canvas component = actor.GetComponent<Canvas>();
			if (actor != null && this.Camera != null && component != null)
			{
				if (component.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					Debug.LogWarning("Current canvas render mode does not target a camera");
					this.initialCamera = Camera.main;
					return;
				}
				this.initialCamera = component.worldCamera;
				component.worldCamera = this.Camera;
			}
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x00192710 File Offset: 0x00190910
		public override void Reverse(GameObject actor)
		{
			Canvas component = actor.GetComponent<Canvas>();
			if (actor != null && this.Camera != null && component != null)
			{
				if (component.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					Debug.LogWarning("Current canvas render mode does not target a camera");
					return;
				}
				component.worldCamera = this.initialCamera;
			}
		}

		// Token: 0x06003B4E RID: 15182 RVA: 0x00192764 File Offset: 0x00190964
		public override void Stop(GameObject actor)
		{
			Canvas component = actor.GetComponent<Canvas>();
			if (actor != null && component != null)
			{
				component.worldCamera = this.initialCamera;
			}
		}

		// Token: 0x04003A0F RID: 14863
		public Camera Camera;

		// Token: 0x04003A10 RID: 14864
		private Camera initialCamera;
	}
}
