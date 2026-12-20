using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000626 RID: 1574
public class LoaderScreenie : MonoBehaviour
{
	// Token: 0x17000489 RID: 1161
	// (get) Token: 0x06002843 RID: 10307 RVA: 0x000ECB58 File Offset: 0x000EAD58
	public static bool IsVisible
	{
		get
		{
			return LoaderScreenie.mInstance != null && LoaderScreenie.mInstance.gameObject.activeSelf;
		}
	}

	// Token: 0x06002844 RID: 10308 RVA: 0x000ECB78 File Offset: 0x000EAD78
	private void Awake()
	{
		LoaderScreenie.mInstance = this;
	}

	// Token: 0x06002845 RID: 10309 RVA: 0x000ECB80 File Offset: 0x000EAD80
	private void OnDestroy()
	{
		LoaderScreenie.mInstance = null;
		UnityEngine.Object.Destroy(this.ScreenShotTexture);
	}

	// Token: 0x06002846 RID: 10310 RVA: 0x000ECB94 File Offset: 0x000EAD94
	public static void Show(string message)
	{
		if (LoaderScreenie.mInstance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("LoaderScreenie"), UIManager.Instance.transform);
			gameObject.name = "LoaderScreenie";
			LoaderScreenie.mInstance = gameObject.GetComponent<LoaderScreenie>();
		}
		LoaderScreenie.mInstance.Init(message);
	}

	// Token: 0x06002847 RID: 10311 RVA: 0x000ECBE7 File Offset: 0x000EADE7
	private void Init(string message)
	{
		base.gameObject.SetActive(true);
		this.LabelMessage.text = message;
		base.StartCoroutine(this.Screenie());
	}

	// Token: 0x06002848 RID: 10312 RVA: 0x000ECC0E File Offset: 0x000EAE0E
	private IEnumerator Screenie()
	{
		if (this.ScreenShotTexture != null)
		{
			yield break;
		}
		this.Panel.enabled = false;
		yield return new WaitForEndOfFrame();
		int width = Screen.width;
		int height = Screen.height;
		this.ScreenShotTexture = new Texture2D(width, height, TextureFormat.RGB24, false);
		this.ScreenShotTexture.ReadPixels(new Rect(0f, 0f, (float)width, (float)height), 0, 0);
		this.ScreenShotTexture.Apply();
		this.BG.mainTexture = this.ScreenShotTexture;
		this.Panel.enabled = true;
		yield break;
	}

	// Token: 0x06002849 RID: 10313 RVA: 0x000ECC1D File Offset: 0x000EAE1D
	private void close()
	{
		base.StopAllCoroutines();
		UnityEngine.Object.Destroy(this.ScreenShotTexture);
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600284A RID: 10314 RVA: 0x000ECC3C File Offset: 0x000EAE3C
	public static void Close()
	{
		if (LoaderScreenie.mInstance != null)
		{
			LoaderScreenie.mInstance.close();
		}
	}

	// Token: 0x0400261F RID: 9759
	public UILabel LabelMessage;

	// Token: 0x04002620 RID: 9760
	public UITexture BG;

	// Token: 0x04002621 RID: 9761
	public UIPanel Panel;

	// Token: 0x04002622 RID: 9762
	public Texture2D ScreenShotTexture;

	// Token: 0x04002623 RID: 9763
	private static LoaderScreenie mInstance;
}
