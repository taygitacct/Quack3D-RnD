using System;
using UnityEngine;

// Token: 0x020005E6 RID: 1510
[RequireComponent(typeof(UITexture))]
public class LoadingScreenTexture : MonoBehaviour
{
	// Token: 0x060025BB RID: 9659 RVA: 0x000DCD11 File Offset: 0x000DAF11
	private void Awake()
	{
		this.uiTexture = base.GetComponent<UITexture>();
		if (Main.LoadingScreen == null)
		{
			Debug.LogWarning("Loading screen is not set: assign 'Loading Screen' on the root object of the Main scene.");
			return;
		}
		this.uiTexture.mainTexture = Main.LoadingScreen;
	}

	// Token: 0x060025BC RID: 9660 RVA: 0x000DCD48 File Offset: 0x000DAF48
	private void OnEnable()
	{
		if (!this.playVideo || LoadingScreenVideo.Instance == null)
		{
			return;
		}
		this.video = LoadingScreenVideo.Instance;
		this.video.PictureChanged += this.ShowPicture;
		this.video.AddViewer();
		this.ShowPicture();
	}

	// Token: 0x060025BD RID: 9661 RVA: 0x000DCDA0 File Offset: 0x000DAFA0
	private void OnDisable()
	{
		if (this.video == null)
		{
			return;
		}
		this.video.PictureChanged -= this.ShowPicture;
		this.video.RemoveViewer();
		this.video = null;
		this.uiTexture.mainTexture = Main.LoadingScreen;
	}

	// Token: 0x060025BE RID: 9662 RVA: 0x000DCDF8 File Offset: 0x000DAFF8
	private void ShowPicture()
	{
		Texture picture = this.video.Picture;
		this.uiTexture.mainTexture = ((picture != null) ? picture : Main.LoadingScreen);
	}

	// Token: 0x0400239D RID: 9117
	[Tooltip("Show the loading screen video here when the root object has one. Off = always the still image.")]
	public bool playVideo = true;

	// Token: 0x0400239E RID: 9118
	private UITexture uiTexture;

	// Token: 0x0400239F RID: 9119
	private LoadingScreenVideo video;
}
