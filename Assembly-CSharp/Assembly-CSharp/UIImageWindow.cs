using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x0200067E RID: 1662
public class UIImageWindow : UIFullscreenWindow
{
	// Token: 0x06002D28 RID: 11560 RVA: 0x0011EAE0 File Offset: 0x0011CCE0
	public static void LoadImageWindow(string url, List<ClientTriggerAction> actions = null, List<string> labels = null)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/ImageWindow"), UIManager.Instance.transform);
		gameObject.name = "ImageWindow";
		UIImageWindow.cs = gameObject.GetComponent<UIImageWindow>();
		UIImageWindow.cs.URL = url;
		UIImageWindow.cs.ButtonActions = ((actions != null) ? actions : new List<ClientTriggerAction>());
		UIImageWindow.cs.Labels = ((labels != null) ? labels : new List<string>());
		UIImageWindow.cs.Init();
		UIImageWindow.cs.Activate();
	}

	// Token: 0x06002D29 RID: 11561 RVA: 0x0011EB64 File Offset: 0x0011CD64
	public void OnDestroy()
	{
		base.StopAllCoroutines();
		Loader.close();
		UIImageWindow.cs = null;
	}

	// Token: 0x06002D2A RID: 11562 RVA: 0x0011EB77 File Offset: 0x0011CD77
	public static void CloseWindow()
	{
		if (UIImageWindow.cs != null)
		{
			UIImageWindow.cs.Close();
		}
	}

	// Token: 0x06002D2B RID: 11563 RVA: 0x0011EB90 File Offset: 0x0011CD90
	public virtual void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06002D2C RID: 11564 RVA: 0x0011EB98 File Offset: 0x0011CD98
	private void Activate()
	{
		for (int i = 0; i < this.Buttons.Count; i++)
		{
			this.Buttons[i].gameObject.SetActive(false);
		}
		Loader.show("Loading image window", 0f);
		base.StartCoroutine("LoadFromURL");
	}

	// Token: 0x06002D2D RID: 11565 RVA: 0x0011EBED File Offset: 0x0011CDED
	public IEnumerator LoadFromURL()
	{
		using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(Main.APPLICATION_PATH + "/" + this.URL))
		{
			string errorTitle = "Failed to load image: " + this.URL;
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "URL: " + this.URL;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				Texture content = DownloadHandlerTexture.GetContent(www);
				if (content != null)
				{
					this.TargetTexture.width = Mathf.CeilToInt((float)this.TargetTexture.height * (float)content.width / (float)content.height);
					this.TargetTexture.mainTexture = content;
				}
			}
			UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
			this.ActivateButtons();
			this.grid.Reposition();
			Loader.close();
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002D2E RID: 11566 RVA: 0x0011EBFC File Offset: 0x0011CDFC
	public void ActivateButtons()
	{
		for (int i = 0; i < this.Buttons.Count; i++)
		{
			if (this.ButtonActions.ElementAtOrDefault(i) == null)
			{
				this.Buttons[i].gameObject.SetActive(false);
			}
			else
			{
				this.Buttons[i].gameObject.SetActive(true);
				string label = (this.Labels.ElementAtOrDefault(i) != null) ? this.Labels[i] : "";
				this.Buttons[i].Init(this.ButtonActions[i], label);
				this.Buttons[i].Clicked += this.OnButtonClicked;
			}
		}
	}

	// Token: 0x06002D2F RID: 11567 RVA: 0x0011ECC6 File Offset: 0x0011CEC6
	private void OnButtonClicked()
	{
		this.Close();
	}

	// Token: 0x06002D30 RID: 11568 RVA: 0x0011ECCE File Offset: 0x0011CECE
	public override void Close()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		base.Close();
	}

	// Token: 0x04002B0F RID: 11023
	public string URL;

	// Token: 0x04002B10 RID: 11024
	public UITexture TargetTexture;

	// Token: 0x04002B11 RID: 11025
	public UIButton btnClose;

	// Token: 0x04002B12 RID: 11026
	public UIGrid grid;

	// Token: 0x04002B13 RID: 11027
	public List<ClientTriggerAction> ButtonActions;

	// Token: 0x04002B14 RID: 11028
	public List<UIImageWindowButton> Buttons;

	// Token: 0x04002B15 RID: 11029
	public List<string> Labels;

	// Token: 0x04002B16 RID: 11030
	public static UIImageWindow cs;
}
