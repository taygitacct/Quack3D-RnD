using System;
using UnityEngine;

// Token: 0x02000625 RID: 1573
public class Loader : MonoBehaviour
{
	// Token: 0x17000488 RID: 1160
	// (get) Token: 0x06002839 RID: 10297 RVA: 0x000EC99B File Offset: 0x000EAB9B
	public static bool IsVisible
	{
		get
		{
			return Loader.mInstance != null && Loader.mInstance.gameObject.activeSelf;
		}
	}

	// Token: 0x0600283A RID: 10298 RVA: 0x000EC9BB File Offset: 0x000EABBB
	private void Awake()
	{
		Loader.mInstance = this;
	}

	// Token: 0x0600283B RID: 10299 RVA: 0x000EC9C3 File Offset: 0x000EABC3
	private void OnEnable()
	{
		base.Invoke("ShowLogOut", 5f);
	}

	// Token: 0x0600283C RID: 10300 RVA: 0x000EC9D5 File Offset: 0x000EABD5
	private void OnDisable()
	{
		this.logoutButton.SetActive(false);
		base.CancelInvoke("ShowLogOut");
	}

	// Token: 0x0600283D RID: 10301 RVA: 0x000EC9EE File Offset: 0x000EABEE
	private void OnDestroy()
	{
		Loader.mInstance = null;
	}

	// Token: 0x0600283E RID: 10302 RVA: 0x000EC9F8 File Offset: 0x000EABF8
	public static void show(string message, float progress)
	{
		if (Loader.mInstance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Loader"), UIManager.Instance.transform);
			gameObject.name = "Loader";
			Loader.mInstance = gameObject.GetComponent<Loader>();
			if (GameTips.RandomTip != null)
			{
				Loader.mInstance.LabelTip.text = GameTips.RandomTip;
			}
		}
		else
		{
			Loader.mInstance.gameObject.SetActive(true);
		}
		Loader.mInstance.LabelMessage.enabled = true;
		Loader.mInstance.LabelMessage.text = message;
		Loader.mInstance.LabelProgress.text = Mathf.CeilToInt(progress * 100f).ToString() + "%";
		Loader.mInstance.LoadProgressBarSlider.value = progress;
	}

	// Token: 0x0600283F RID: 10303 RVA: 0x000ECACC File Offset: 0x000EACCC
	public static void close()
	{
		try
		{
			Loader.mInstance.LabelMessage.text = "";
			Loader.mInstance.LabelMessage.enabled = false;
			Loader.mInstance.gameObject.SetActive(false);
		}
		catch
		{
			Debug.LogWarning("Loader Is Not Open!");
		}
	}

	// Token: 0x06002840 RID: 10304 RVA: 0x000ECB2C File Offset: 0x000EAD2C
	public void Logout()
	{
		StateManager.Instance.LoadState("scene.login");
		Loader.close();
	}

	// Token: 0x06002841 RID: 10305 RVA: 0x000ECB42 File Offset: 0x000EAD42
	private void ShowLogOut()
	{
		this.logoutButton.SetActive(true);
	}

	// Token: 0x04002619 RID: 9753
	public UISlider LoadProgressBarSlider;

	// Token: 0x0400261A RID: 9754
	public UILabel LabelProgress;

	// Token: 0x0400261B RID: 9755
	public UILabel LabelMessage;

	// Token: 0x0400261C RID: 9756
	public UILabel LabelTip;

	// Token: 0x0400261D RID: 9757
	public GameObject logoutButton;

	// Token: 0x0400261E RID: 9758
	private static Loader mInstance;
}
