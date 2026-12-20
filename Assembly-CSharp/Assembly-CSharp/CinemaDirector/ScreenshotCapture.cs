using System;
using System.IO;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008B1 RID: 2225
	public class ScreenshotCapture : MonoBehaviour
	{
		// Token: 0x06003C67 RID: 15463 RVA: 0x00195FE2 File Offset: 0x001941E2
		private void Start()
		{
			Time.captureFramerate = this.FrameRate;
			Directory.CreateDirectory(this.Folder);
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x00195FFB File Offset: 0x001941FB
		private void Update()
		{
			ScreenCapture.CaptureScreenshot(string.Format("{0}/shot {1:D04}.png", this.Folder, Time.frameCount));
		}

		// Token: 0x04003AB4 RID: 15028
		public string Folder = "CaptureOutput";

		// Token: 0x04003AB5 RID: 15029
		public int FrameRate = 24;
	}
}
