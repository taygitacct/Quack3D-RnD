using System;
using System.Collections;
using System.IO;
using UnityEngine;

// Token: 0x02000737 RID: 1847
public class TakeScreenshot : MonoBehaviour
{
	// Token: 0x0600352F RID: 13615 RVA: 0x001752C7 File Offset: 0x001734C7
	private void Awake()
	{
		if (!this.multipleScreenshots)
		{
			this.includeUI = false;
			this.screenSizes = new Vector2Int[]
			{
				new Vector2Int(4096, 2160)
			};
		}
	}

	// Token: 0x06003530 RID: 13616 RVA: 0x001752FC File Offset: 0x001734FC
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F11))
		{
			if (!Directory.Exists("C:/Screenshots"))
			{
				Directory.CreateDirectory("C:/Screenshots");
			}
			base.StartCoroutine(this.TakeScreenshots(this.screenSizes));
		}
		if (Input.GetKeyDown(KeyCode.Mouse4))
		{
			Camera.main.allowDynamicResolution = true;
			Camera.main.allowMSAA = true;
			Camera.main.allowHDR = true;
			if (!Directory.Exists("C:/Screenshots"))
			{
				Directory.CreateDirectory("C:/Screenshots");
			}
			RenderTexture renderTexture = new RenderTexture(4096, 2160, 24);
			Camera.main.targetTexture = renderTexture;
			Texture2D texture2D = new Texture2D(4096, 2160, TextureFormat.RGBA32, false);
			Camera.main.Render();
			RenderTexture.active = renderTexture;
			texture2D.ReadPixels(new Rect(0f, 0f, 4096f, 2160f), 0, 0);
			Camera.main.targetTexture = null;
			RenderTexture.active = null;
			UnityEngine.Object.Destroy(renderTexture);
			byte[] bytes = texture2D.EncodeToPNG();
			string text = string.Format("C:/Screenshots/Screenshot_{0}.png", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
			File.WriteAllBytes(text, bytes);
			Debug.Log(string.Format("Took screenshot: {0}", text));
		}
	}

	// Token: 0x06003531 RID: 13617 RVA: 0x00175436 File Offset: 0x00173636
	private IEnumerator TakeScreenshots(params Vector2Int[] screenSizes)
	{
		Time.timeScale = 0f;
		Game.IngoreResponses = true;
		int num;
		for (int i = 0; i < screenSizes.Length; i = num + 1)
		{
			Vector2Int screenSize = screenSizes[i];
			yield return new WaitForSecondsRealtime(0.2f);
			yield return new WaitForEndOfFrame();
			int x = screenSize.x;
			int y = screenSize.y;
			string.Format("Screenshot size {0}, {1}", x, y);
			Screen.SetResolution(x, y, SettingsManager.IsFullScreen);
			if (this.uiScale == null)
			{
				this.uiScale = UnityEngine.Object.FindObjectOfType<UIScaleAdjustDPI>();
			}
			if (this.uiScale != null && i < this.uiScaleFactors.Length)
			{
				this.uiScale.ScaleFactor = this.uiScaleFactors[i];
			}
			yield return new WaitForSecondsRealtime(0.2f);
			yield return new WaitForEndOfFrame();
			RenderTexture renderTexture = new RenderTexture(x, y, 24);
			Camera.main.targetTexture = renderTexture;
			Texture2D texture2D = new Texture2D(x, y, TextureFormat.RGBA32, false);
			Camera.main.Render();
			RenderTexture.active = renderTexture;
			texture2D.ReadPixels(new Rect(0f, 0f, (float)x, (float)y), 0, 0);
			texture2D.Apply();
			RenderTexture renderTexture2 = null;
			Texture2D texture2D2 = null;
			string text;
			if (this.includeUI)
			{
				if (this.uiCamera == null)
				{
					this.uiCamera = GameObject.Find("UICamera").GetComponent<Camera>();
				}
				if (this.uiGamePanel == null)
				{
					this.uiGamePanel = UnityEngine.Object.FindObjectOfType<UIGame>().GetComponent<UIPanel>();
				}
				this.uiGamePanel.UpdateAnchors();
				renderTexture2 = new RenderTexture(x, y, 24);
				this.uiCamera.targetTexture = renderTexture2;
				texture2D2 = new Texture2D(x, y, TextureFormat.RGBA32, false);
				this.uiCamera.Render();
				RenderTexture.active = renderTexture2;
				texture2D2.ReadPixels(new Rect(0f, 0f, (float)x, (float)y), 0, 0);
				texture2D2.Apply();
				byte[] bytes = texture2D.AlphaBlend(texture2D2).EncodeToPNG();
				text = string.Format("C:/Screenshots/{0}-({1}x{2}).png", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"), x, y);
				File.WriteAllBytes(text, bytes);
			}
			else
			{
				byte[] bytes2 = texture2D.EncodeToPNG();
				text = string.Format("C:/Screenshots/Screenshot_{0}_{1}x{2}.png", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"), x, y);
				File.WriteAllBytes(text, bytes2);
			}
			Camera.main.targetTexture = null;
			RenderTexture.active = null;
			UnityEngine.Object.Destroy(renderTexture);
			UnityEngine.Object.Destroy(texture2D);
			if (this.includeUI)
			{
				this.uiCamera.targetTexture = null;
				UnityEngine.Object.Destroy(renderTexture2);
				UnityEngine.Object.Destroy(texture2D2);
			}
			Debug.Log(string.Format("Took screenshot: {0}", text));
			screenSize = default(Vector2Int);
			num = i;
		}
		Time.timeScale = 1f;
		Game.IngoreResponses = false;
		yield break;
	}

	// Token: 0x040032F6 RID: 13046
	private bool multipleScreenshots;

	// Token: 0x040032F7 RID: 13047
	private Vector2Int[] screenSizes = new Vector2Int[]
	{
		new Vector2Int(2732, 2048),
		new Vector2Int(2208, 1242),
		new Vector2Int(2688, 1242),
		new Vector2Int(1920, 1080)
	};

	// Token: 0x040032F8 RID: 13048
	private float[] uiScaleFactors = new float[]
	{
		1.5f,
		2f,
		2f,
		2f
	};

	// Token: 0x040032F9 RID: 13049
	private bool includeUI = true;

	// Token: 0x040032FA RID: 13050
	private Camera uiCamera;

	// Token: 0x040032FB RID: 13051
	private UIPanel uiGamePanel;

	// Token: 0x040032FC RID: 13052
	private UIScaleAdjustDPI uiScale;

	// Token: 0x040032FD RID: 13053
	public string ScreenCapDirectory = "C:\\Screenshots";
}
