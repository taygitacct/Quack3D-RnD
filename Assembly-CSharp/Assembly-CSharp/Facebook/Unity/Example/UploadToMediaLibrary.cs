using System;
using System.IO;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x0200084A RID: 2122
	internal class UploadToMediaLibrary : MenuBase
	{
		// Token: 0x06003A3C RID: 14908 RVA: 0x0018F168 File Offset: 0x0018D368
		protected override void GetGui()
		{
			GUI.enabled = (GUI.enabled && FB.IsLoggedIn);
			GUILayout.Space(24f);
			base.LabelAndTextField("Image caption:", ref this.imageCaption);
			if (base.Button("Image Dialog: " + this.imageShouldLaunchMediaDialog.ToString()))
			{
				this.imageShouldLaunchMediaDialog = !this.imageShouldLaunchMediaDialog;
			}
			GUILayout.Space(24f);
			string path = this.GetPath(this.imageFile);
			if (File.Exists(path))
			{
				if (base.Button("Upload Image to media library"))
				{
					FBGamingServices.UploadImageToMediaLibrary(this.imageCaption, new Uri(path), this.imageShouldLaunchMediaDialog, new FacebookDelegate<IMediaUploadResult>(base.HandleResult));
				}
			}
			else
			{
				GUILayout.Label("Image does not exist: " + path, Array.Empty<GUILayoutOption>());
			}
			GUILayout.Space(24f);
			base.LabelAndTextField("Video caption:", ref this.videoCaption);
			if (base.Button("Video Dialog: " + this.videoShouldLaunchMediaDialog.ToString()))
			{
				this.videoShouldLaunchMediaDialog = !this.videoShouldLaunchMediaDialog;
			}
			GUILayout.Space(24f);
			string path2 = this.GetPath(this.videoFile);
			if (File.Exists(path2))
			{
				if (base.Button("Upload Video to media library"))
				{
					FBGamingServices.UploadVideoToMediaLibrary(this.videoCaption, new Uri(path2), this.videoShouldLaunchMediaDialog, new FacebookDelegate<IMediaUploadResult>(base.HandleResult));
					return;
				}
			}
			else
			{
				GUILayout.Label("Video does not exist: " + path2, Array.Empty<GUILayoutOption>());
			}
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x0018F2E2 File Offset: 0x0018D4E2
		private string GetPath(string filename)
		{
			return Path.Combine(Application.streamingAssetsPath, filename);
		}

		// Token: 0x0400396B RID: 14699
		private bool imageShouldLaunchMediaDialog = true;

		// Token: 0x0400396C RID: 14700
		private string imageCaption = "Image Caption";

		// Token: 0x0400396D RID: 14701
		private string imageFile = "meta-logo.png";

		// Token: 0x0400396E RID: 14702
		private bool videoShouldLaunchMediaDialog = true;

		// Token: 0x0400396F RID: 14703
		private string videoCaption = "Video Caption";

		// Token: 0x04003970 RID: 14704
		private string videoFile = "meta.mp4";
	}
}
