using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000779 RID: 1913
public class UIPvpMatchTitle : MonoBehaviour
{
	// Token: 0x06003764 RID: 14180 RVA: 0x00182C4E File Offset: 0x00180E4E
	public void Show(bool isWinner)
	{
		this.root.SetActive(true);
		if (isWinner)
		{
			this.ShowVictory();
		}
		else
		{
			this.ShowDefeat();
		}
		base.StopAllCoroutines();
		base.StartCoroutine(this.DisplayTitle());
		base.StartCoroutine(this.DisplayBackground());
	}

	// Token: 0x06003765 RID: 14181 RVA: 0x00182C8D File Offset: 0x00180E8D
	public void Hide()
	{
		base.StopAllCoroutines();
		this.root.SetActive(false);
	}

	// Token: 0x06003766 RID: 14182 RVA: 0x00182CA1 File Offset: 0x00180EA1
	private void ShowDefeat()
	{
		this.text.text = "Defeat";
		this.shadow.text = "Defeat";
	}

	// Token: 0x06003767 RID: 14183 RVA: 0x00182CC3 File Offset: 0x00180EC3
	private void ShowVictory()
	{
		this.text.text = "Victory";
		this.shadow.text = "Victory";
	}

	// Token: 0x06003768 RID: 14184 RVA: 0x00182CE5 File Offset: 0x00180EE5
	private IEnumerator DisplayBackground()
	{
		this.background.alpha = 0f;
		for (;;)
		{
			float num = Time.deltaTime / 2f;
			this.background.alpha += num;
			if (this.background.alpha >= 0.35f)
			{
				break;
			}
			yield return null;
		}
		this.background.alpha = 0.35f;
		this.backgroundRoutine = base.StartCoroutine(this.FadeOutBackground());
		yield break;
	}

	// Token: 0x06003769 RID: 14185 RVA: 0x00182CF4 File Offset: 0x00180EF4
	private IEnumerator DisplayTitle()
	{
		this.root.transform.localScale = Vector3.zero;
		this.glows.ForEach(delegate(UISprite x)
		{
			x.alpha = 0f;
		});
		this.text.alpha = 0f;
		this.shadow.alpha = 0f;
		for (;;)
		{
			float delta = Time.deltaTime / 0.35f;
			this.root.transform.localScale += new Vector3(delta, delta, delta);
			this.glows.ForEach(delegate(UISprite x)
			{
				x.alpha += delta;
			});
			this.text.alpha += delta;
			this.shadow.alpha += delta;
			if (this.root.transform.localScale.x >= 1f)
			{
				break;
			}
			yield return null;
		}
		this.root.transform.localScale = new Vector3(1f, 1f, 1f);
		this.glows.ForEach(delegate(UISprite x)
		{
			x.alpha = 1f;
		});
		this.text.alpha = 1f;
		this.shadow.alpha = 1f;
		base.StartCoroutine(this.GrowTitle());
		yield break;
	}

	// Token: 0x0600376A RID: 14186 RVA: 0x00182D03 File Offset: 0x00180F03
	private IEnumerator FadeInBackground()
	{
		for (;;)
		{
			float num = Time.deltaTime / 10f;
			this.background.alpha += num;
			if (this.background.alpha >= 0.35f)
			{
				break;
			}
			yield return null;
		}
		this.background.alpha = 0.35f;
		this.backgroundRoutine = base.StartCoroutine(this.FadeOutBackground());
		yield break;
	}

	// Token: 0x0600376B RID: 14187 RVA: 0x00182D12 File Offset: 0x00180F12
	private IEnumerator FadeOutBackground()
	{
		for (;;)
		{
			float num = Time.deltaTime / 10f;
			this.background.alpha -= num;
			if (this.background.alpha <= 0.15f)
			{
				break;
			}
			yield return null;
		}
		this.background.alpha = 0.15f;
		this.backgroundRoutine = base.StartCoroutine(this.FadeInBackground());
		yield break;
	}

	// Token: 0x0600376C RID: 14188 RVA: 0x00182D21 File Offset: 0x00180F21
	private IEnumerator GrowTitle()
	{
		for (;;)
		{
			float num = Time.deltaTime * Time.deltaTime * 1.35f;
			this.root.transform.localScale += new Vector3(num, num, num);
			if (this.root.transform.localScale.x >= 1.05f)
			{
				break;
			}
			yield return null;
		}
		this.root.transform.localScale = new Vector3(1.05f, 1.05f, 1.05f);
		if (this.backgroundRoutine != null)
		{
			base.StopCoroutine(this.backgroundRoutine);
		}
		this.root.SetActive(false);
		Action displayed = this.Displayed;
		if (displayed != null)
		{
			displayed();
		}
		yield break;
	}

	// Token: 0x0400355D RID: 13661
	private const float TweenTimeGrowth = 0.35f;

	// Token: 0x0400355E RID: 13662
	private const string TextVictory = "Victory";

	// Token: 0x0400355F RID: 13663
	private const string TextDefeat = "Defeat";

	// Token: 0x04003560 RID: 13664
	[SerializeField]
	private GameObject root;

	// Token: 0x04003561 RID: 13665
	[SerializeField]
	private List<UISprite> glows;

	// Token: 0x04003562 RID: 13666
	[SerializeField]
	private UILabel text;

	// Token: 0x04003563 RID: 13667
	[SerializeField]
	private UILabel shadow;

	// Token: 0x04003564 RID: 13668
	[SerializeField]
	private UISprite background;

	// Token: 0x04003565 RID: 13669
	public Action Displayed;

	// Token: 0x04003566 RID: 13670
	private Coroutine backgroundRoutine;
}
