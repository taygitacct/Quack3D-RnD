using System;
using System.IO;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000050 RID: 80
public class FBWindowsShareManager : MonoBehaviour
{
	// Token: 0x06000218 RID: 536 RVA: 0x0000EBC8 File Offset: 0x0000CDC8
	public void Button_UploadImage()
	{
		string fullPath = Path.GetFullPath(Application.streamingAssetsPath + "/" + this.ImageFile.text);
		this.ImageUploadButton.interactable = false;
		this.Logger.DebugLog("Uploading image file [" + fullPath + "] to media library");
		FB.UploadImageToMediaLibrary(this.Caption.text, new Uri(fullPath), this.ShouldShowDialog.isOn, this.TravelID.text, new FacebookDelegate<IMediaUploadResult>(this.CallbackUploadImage));
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000EC54 File Offset: 0x0000CE54
	public void Button_UploadVideo()
	{
		string fullPath = Path.GetFullPath(Application.streamingAssetsPath + "/" + this.VideoFile.text);
		this.VideoUploadButton.interactable = false;
		this.Logger.DebugLog("Uploading video file [" + fullPath + "] to media library");
		FB.UploadVideoToMediaLibrary(this.Caption.text, new Uri(fullPath), this.ShouldShowDialog.isOn, this.TravelID.text, new FacebookDelegate<IMediaUploadResult>(this.CallbackUploadVideo));
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000ECE0 File Offset: 0x0000CEE0
	private void CallbackUploadImage(IMediaUploadResult result)
	{
		this.ImageUploadButton.interactable = true;
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog("Image upload error: " + result.RawResult);
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog("Image uploaded. ID: " + result.MediaId);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0000ED4C File Offset: 0x0000CF4C
	private void CallbackUploadVideo(IMediaUploadResult result)
	{
		this.VideoUploadButton.interactable = true;
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog("Video upload error: " + result.RawResult);
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog("Video uploaded. ID: " + result.MediaId);
	}

	// Token: 0x04000199 RID: 409
	public FBWindowsLogsManager Logger;

	// Token: 0x0400019A RID: 410
	public InputField Caption;

	// Token: 0x0400019B RID: 411
	public InputField ImageFile;

	// Token: 0x0400019C RID: 412
	public InputField VideoFile;

	// Token: 0x0400019D RID: 413
	public InputField TravelID;

	// Token: 0x0400019E RID: 414
	public Toggle ShouldShowDialog;

	// Token: 0x0400019F RID: 415
	public Button ImageUploadButton;

	// Token: 0x040001A0 RID: 416
	public Button VideoUploadButton;
}
