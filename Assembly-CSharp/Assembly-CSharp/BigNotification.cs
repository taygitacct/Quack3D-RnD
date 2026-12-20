using System;
using UnityEngine;

// Token: 0x0200061B RID: 1563
public class BigNotification : MonoBehaviour
{
	// Token: 0x060027C5 RID: 10181 RVA: 0x000EA539 File Offset: 0x000E8739
	private void Awake()
	{
		BigNotification.instance = this;
	}

	// Token: 0x060027C6 RID: 10182 RVA: 0x000EA541 File Offset: 0x000E8741
	private void OnDestroy()
	{
		BigNotification.instance = null;
	}

	// Token: 0x060027C7 RID: 10183 RVA: 0x000EA54C File Offset: 0x000E874C
	private void Update()
	{
		if (!this.hiding && Time.time > this.startTime)
		{
			this.hiding = true;
			this.mTarget = 0f;
		}
		if (this.hiding)
		{
			this.mCurrent = Mathf.Lerp(this.mCurrent, this.mTarget, Time.deltaTime * this.fadeSpeed / this.mCurrent);
			if (Mathf.Abs(this.mCurrent - this.mTarget) < 0.1f)
			{
				this.mCurrent = this.mTarget;
			}
			this.SetAlpha(this.mCurrent * this.mCurrent);
			if (Mathf.Approximately(this.mCurrent, 0f))
			{
				base.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060027C8 RID: 10184 RVA: 0x000EA60C File Offset: 0x000E880C
	private void SetAlpha(float val)
	{
		Color color = this.text.color;
		color.a = val;
		this.text.color = color;
	}

	// Token: 0x060027C9 RID: 10185 RVA: 0x000EA639 File Offset: 0x000E8839
	private void SetColor(Color c)
	{
		this.text.color = c;
	}

	// Token: 0x060027CA RID: 10186 RVA: 0x000EA648 File Offset: 0x000E8848
	private void SetText(string notificationText, Color c)
	{
		if (!string.IsNullOrEmpty(notificationText))
		{
			this.hiding = false;
			this.startTime = Time.time + 3f;
			this.mCurrent = 1f;
			this.SetColor(c);
			this.SetAlpha(this.mCurrent);
			this.text.text = notificationText;
			base.gameObject.SetActive(true);
		}
	}

	// Token: 0x060027CB RID: 10187 RVA: 0x000EA6AB File Offset: 0x000E88AB
	public static void ShowText(string notificationText)
	{
		if (BigNotification.instance == null)
		{
			BigNotification.Instantiate();
		}
		BigNotification.instance.SetText(notificationText, Color.black);
	}

	// Token: 0x060027CC RID: 10188 RVA: 0x000EA6CF File Offset: 0x000E88CF
	public static void ShowWarning(string notificationText)
	{
		if (BigNotification.instance == null)
		{
			BigNotification.Instantiate();
		}
		BigNotification.instance.SetText(notificationText, Color.red);
	}

	// Token: 0x060027CD RID: 10189 RVA: 0x000EA6F3 File Offset: 0x000E88F3
	private static void Instantiate()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Notification"), UIManager.Instance.transform);
		gameObject.name = "Notification";
		BigNotification.instance = gameObject.GetComponent<BigNotification>();
	}

	// Token: 0x040025AE RID: 9646
	private static BigNotification instance;

	// Token: 0x040025AF RID: 9647
	public UILabel text;

	// Token: 0x040025B0 RID: 9648
	private float mTarget;

	// Token: 0x040025B1 RID: 9649
	private float mCurrent;

	// Token: 0x040025B2 RID: 9650
	private float fadeSpeed = 0.3f;

	// Token: 0x040025B3 RID: 9651
	private float startTime;

	// Token: 0x040025B4 RID: 9652
	private bool hiding;
}
