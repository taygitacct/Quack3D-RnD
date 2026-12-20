using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200062F RID: 1583
public class UIFade : MonoBehaviour
{
	// Token: 0x1700048B RID: 1163
	// (get) Token: 0x06002888 RID: 10376 RVA: 0x000ED948 File Offset: 0x000EBB48
	// (set) Token: 0x06002889 RID: 10377 RVA: 0x000ED95B File Offset: 0x000EBB5B
	public static UIFade Instance
	{
		get
		{
			UIFade.instance == null;
			return UIFade.instance;
		}
		private set
		{
			UIFade.instance = value;
		}
	}

	// Token: 0x0600288A RID: 10378 RVA: 0x000ED963 File Offset: 0x000EBB63
	public static void Init()
	{
		UIFade.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/FadePanel"), UIManager.Instance.transform).GetComponent<UIFade>();
		UIFade.instance.fadePanel = UIFade.instance.GetComponent<UIPanel>();
	}

	// Token: 0x0600288B RID: 10379 RVA: 0x000ED99C File Offset: 0x000EBB9C
	private void InitFade()
	{
		if (this.fadeCoroutine != null)
		{
			base.StopCoroutine(this.fadeCoroutine);
		}
		UIFade.instance.gameObject.SetActive(true);
	}

	// Token: 0x0600288C RID: 10380 RVA: 0x000ED9C4 File Offset: 0x000EBBC4
	public Coroutine FadeOut(float fadeTime = 2.5f, float holdTime = 0f)
	{
		this.InitFade();
		return this.fadeCoroutine = base.StartCoroutine(this.Fade(fadeTime, UIFade.Type.FadeOut, holdTime));
	}

	// Token: 0x0600288D RID: 10381 RVA: 0x000ED9F0 File Offset: 0x000EBBF0
	public Coroutine FadeIn(float fadeTime = 1.5f, float holdTime = 0f)
	{
		this.fadePanel.alpha = 1f;
		this.InitFade();
		return this.fadeCoroutine = base.StartCoroutine(this.Fade(fadeTime, UIFade.Type.FadeIn, holdTime));
	}

	// Token: 0x1700048C RID: 1164
	// (get) Token: 0x0600288E RID: 10382 RVA: 0x000EDA2B File Offset: 0x000EBC2B
	public bool IsFading
	{
		get
		{
			return this.fadePanel.alpha > 0.001f;
		}
	}

	// Token: 0x0600288F RID: 10383 RVA: 0x000EDA3F File Offset: 0x000EBC3F
	private IEnumerator Fade(float time, UIFade.Type fadeType, float holdTime)
	{
		float curtime = time;
		curtime += holdTime;
		float alphaOnStart = this.fadePanel.alpha;
		while (curtime > 0f)
		{
			curtime -= Time.deltaTime;
			float num = curtime / time;
			num = Mathf.Clamp(num, 0f, 1f);
			if (fadeType == UIFade.Type.FadeIn)
			{
				this.fadePanel.alpha = Mathf.Lerp(0f, alphaOnStart, num);
			}
			else if (fadeType == UIFade.Type.FadeOut)
			{
				this.fadePanel.alpha = Mathf.Lerp(1f, alphaOnStart, num);
			}
			yield return null;
		}
		if (fadeType == UIFade.Type.FadeIn)
		{
			base.gameObject.SetActive(false);
		}
		yield break;
	}

	// Token: 0x04002663 RID: 9827
	private static UIFade instance;

	// Token: 0x04002664 RID: 9828
	private UIPanel fadePanel;

	// Token: 0x04002665 RID: 9829
	private Coroutine fadeCoroutine;

	// Token: 0x02000C05 RID: 3077
	private enum Type
	{
		// Token: 0x040049EC RID: 18924
		FadeIn,
		// Token: 0x040049ED RID: 18925
		FadeOut
	}
}
