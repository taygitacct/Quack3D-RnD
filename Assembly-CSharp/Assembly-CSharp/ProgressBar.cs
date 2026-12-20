using System;
using UnityEngine;

// Token: 0x0200062B RID: 1579
public class ProgressBar : MonoBehaviour
{
	// Token: 0x0600286C RID: 10348 RVA: 0x000ED2CB File Offset: 0x000EB4CB
	private void Awake()
	{
		ProgressBar.Instance = this;
		this.defaultColor = this.Fill.color;
		ProgressBar.Hide();
	}

	// Token: 0x0600286D RID: 10349 RVA: 0x000ED2E9 File Offset: 0x000EB4E9
	public static void Show(float perc)
	{
		ProgressBar.Show(perc, "", ProgressBar.Instance.defaultColor);
	}

	// Token: 0x0600286E RID: 10350 RVA: 0x000ED300 File Offset: 0x000EB500
	public static void Show(float perc, string label)
	{
		ProgressBar.Show(perc, label, ProgressBar.Instance.defaultColor);
	}

	// Token: 0x0600286F RID: 10351 RVA: 0x000ED313 File Offset: 0x000EB513
	public static void Show(float perc, Color color)
	{
		ProgressBar.Show(perc, "", color);
	}

	// Token: 0x06002870 RID: 10352 RVA: 0x000ED324 File Offset: 0x000EB524
	public static void Show(float perc, string label, Color color)
	{
		ProgressBar.Instance.Label.text = label;
		ProgressBar.Instance.Fill.color = color;
		ProgressBar.Instance.UIProgressBar.Set(perc, true);
		ProgressBar.Instance.UIProgressBar.gameObject.SetActive(true);
	}

	// Token: 0x06002871 RID: 10353 RVA: 0x000ED378 File Offset: 0x000EB578
	public static void Hide()
	{
		ProgressBar.Instance.UIProgressBar.gameObject.SetActive(false);
		ProgressBar.Instance.Fill.color = ProgressBar.Instance.defaultColor;
		ProgressBar.Instance.Label.text = "";
	}

	// Token: 0x04002640 RID: 9792
	public static ProgressBar Instance;

	// Token: 0x04002641 RID: 9793
	public UILabel Label;

	// Token: 0x04002642 RID: 9794
	public UIProgressBar UIProgressBar;

	// Token: 0x04002643 RID: 9795
	public UISprite Fill;

	// Token: 0x04002644 RID: 9796
	private Color defaultColor;
}
