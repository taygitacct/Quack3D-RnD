using System;
using UnityEngine;

// Token: 0x02000624 RID: 1572
public class FancyNotification : MonoBehaviour
{
	// Token: 0x06002832 RID: 10290 RVA: 0x000EC88F File Offset: 0x000EAA8F
	private void Awake()
	{
		FancyNotification.mInstance = this;
	}

	// Token: 0x06002833 RID: 10291 RVA: 0x000EC897 File Offset: 0x000EAA97
	private void OnDestroy()
	{
		FancyNotification.mInstance = null;
	}

	// Token: 0x06002834 RID: 10292 RVA: 0x000EC89F File Offset: 0x000EAA9F
	public void OnTweenComplete()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002835 RID: 10293 RVA: 0x000EC8B0 File Offset: 0x000EAAB0
	private void SetText(string title, string message)
	{
		if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(message))
		{
			this.Title.text = title;
			this.Message.text = message;
			this.tweenScale.ResetToBeginning();
			this.tweenAlpha.ResetToBeginning();
			this.tweenScale.PlayForward();
			this.tweenAlpha.PlayForward();
			base.gameObject.SetActive(true);
		}
	}

	// Token: 0x06002836 RID: 10294 RVA: 0x000EC920 File Offset: 0x000EAB20
	public static void ShowText(string title, string message)
	{
		if (FancyNotification.mInstance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("FancyNotification"), UIManager.Instance.transform);
			gameObject.name = "FancyNotification";
			FancyNotification.mInstance = gameObject.GetComponent<FancyNotification>();
		}
		FancyNotification.mInstance.SetText(title, message);
	}

	// Token: 0x06002837 RID: 10295 RVA: 0x000EC974 File Offset: 0x000EAB74
	public static void Clear()
	{
		if (FancyNotification.mInstance != null)
		{
			FancyNotification.mInstance.gameObject.SetActive(false);
		}
	}

	// Token: 0x04002614 RID: 9748
	private static FancyNotification mInstance;

	// Token: 0x04002615 RID: 9749
	public UILabel Title;

	// Token: 0x04002616 RID: 9750
	public UILabel Message;

	// Token: 0x04002617 RID: 9751
	public TweenScale tweenScale;

	// Token: 0x04002618 RID: 9752
	public TweenAlpha tweenAlpha;
}
