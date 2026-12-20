using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000874 RID: 2164
	[CutsceneItem("Camera Controller Move", "Play", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class PlayCameraControllerMove : CinemaActorEvent
	{
		// Token: 0x06003AE7 RID: 15079 RVA: 0x00191A34 File Offset: 0x0018FC34
		public void Awake()
		{
			this.cameraController = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CameraController>();
		}

		// Token: 0x06003AE8 RID: 15080 RVA: 0x00191A4B File Offset: 0x0018FC4B
		public override void Trigger(GameObject actor)
		{
			if (this.cameraController != null)
			{
				this.cameraController.MoveInFrontOfObjects();
			}
		}

		// Token: 0x040039E9 RID: 14825
		private CameraController cameraController;
	}
}
