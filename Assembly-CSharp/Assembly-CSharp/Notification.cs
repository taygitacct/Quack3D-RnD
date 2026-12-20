using System;
using UnityEngine;

// Token: 0x0200062A RID: 1578
public class Notification : MonoBehaviour
{
	// Token: 0x06002861 RID: 10337 RVA: 0x000ED0FE File Offset: 0x000EB2FE
	private void Awake()
	{
		Notification.Instance = this;
	}

	// Token: 0x06002862 RID: 10338 RVA: 0x000ED106 File Offset: 0x000EB306
	private void OnDestroy()
	{
		Notification.Instance = null;
	}

	// Token: 0x06002863 RID: 10339 RVA: 0x000ED110 File Offset: 0x000EB310
	private void Update()
	{
		if (Time.time < this.fadeStartTime && this.currentAlpha > 0f)
		{
			return;
		}
		this.currentAlpha = Mathf.Lerp(1f, 0f, (Time.time - this.fadeStartTime) / 0.65f);
		this.SetAlpha(this.currentAlpha * this.currentAlpha);
		if (this.currentAlpha < 0.1f)
		{
			this.currentAlpha = 0f;
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002864 RID: 10340 RVA: 0x000ED198 File Offset: 0x000EB398
	private void SetAlpha(float alpha)
	{
		Color color = this.text.color;
		color.a = alpha;
		this.text.color = color;
	}

	// Token: 0x06002865 RID: 10341 RVA: 0x000ED1C8 File Offset: 0x000EB3C8
	private void SetText(string notificationText, float duration)
	{
		if (string.IsNullOrEmpty(notificationText))
		{
			return;
		}
		this.fadeStartTime = Time.time + duration;
		this.currentAlpha = 1f;
		this.SetAlpha(this.currentAlpha);
		this.text.text = notificationText;
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002866 RID: 10342 RVA: 0x000ED21A File Offset: 0x000EB41A
	public static void ShowText(string notificationText, float duration = 3f)
	{
		if (Notification.Instance == null)
		{
			Notification.Instance = Notification.CreateInstance();
		}
		Notification.Instance.SetText(notificationText, duration);
	}

	// Token: 0x06002867 RID: 10343 RVA: 0x000ED23F File Offset: 0x000EB43F
	public static void ShowSpellWarning(string spellWarning, float duration = 1f)
	{
		if (SettingsManager.ShowSpellErrors)
		{
			Notification.ShowWarning(spellWarning, duration);
		}
	}

	// Token: 0x06002868 RID: 10344 RVA: 0x000ED254 File Offset: 0x000EB454
	public static void ShowWarning(string notificationText, float duration = 3f)
	{
		if (Notification.Instance == null)
		{
			Notification.Instance = Notification.CreateInstance();
		}
		Notification.Instance.SetText(notificationText, duration);
	}

	// Token: 0x06002869 RID: 10345 RVA: 0x000ED279 File Offset: 0x000EB479
	private static Notification CreateInstance()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Notification"), UIManager.Instance.transform);
		gameObject.name = "Notification";
		return gameObject.GetComponent<Notification>();
	}

	// Token: 0x0600286A RID: 10346 RVA: 0x000ED2A4 File Offset: 0x000EB4A4
	public static void Clear()
	{
		if (Notification.Instance != null)
		{
			Notification.Instance.gameObject.SetActive(false);
		}
	}

	// Token: 0x0400263A RID: 9786
	private const float Default_Duration = 3f;

	// Token: 0x0400263B RID: 9787
	private const float Fade_Duration = 0.65f;

	// Token: 0x0400263C RID: 9788
	private static Notification Instance;

	// Token: 0x0400263D RID: 9789
	public UILabel text;

	// Token: 0x0400263E RID: 9790
	private float currentAlpha;

	// Token: 0x0400263F RID: 9791
	private float fadeStartTime;
}
