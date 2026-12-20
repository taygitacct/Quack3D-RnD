using System;
using UnityEngine;

// Token: 0x0200072A RID: 1834
public static class WebView
{
	// Token: 0x17000514 RID: 1300
	// (get) Token: 0x060034F1 RID: 13553 RVA: 0x00172B85 File Offset: 0x00170D85
	public static bool IsWebViewSupported
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060034F2 RID: 13554 RVA: 0x00172B88 File Offset: 0x00170D88
	public static void OpenURL(string url)
	{
		if (WebView.IsWebViewSupported)
		{
			WebView.Init();
			WebView.webView.Load(url, false, null);
			WebView.webView.Show(true, UniWebViewTransitionEdge.Bottom, 0.4f, null);
			return;
		}
		Confirmation.OpenUrl(url);
	}

	// Token: 0x060034F3 RID: 13555 RVA: 0x00172BC0 File Offset: 0x00170DC0
	private static void Init()
	{
		if (WebView.go == null)
		{
			WebView.go = new GameObject("UniWebView");
		}
		if (WebView.webView == null)
		{
			WebView.webView = WebView.go.AddComponent<UniWebView>();
			WebView.webView.Frame = new Rect(0f, 0f, (float)Screen.width, (float)Screen.height);
			WebView.webView.SetShowToolbar(true, false, true, false);
			WebView.webView.SetShowSpinnerWhileLoading(true);
		}
	}

	// Token: 0x04003295 RID: 12949
	private static GameObject go;

	// Token: 0x04003296 RID: 12950
	private static UniWebView webView;
}
