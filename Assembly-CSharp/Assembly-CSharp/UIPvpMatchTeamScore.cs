using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000777 RID: 1911
public class UIPvpMatchTeamScore : MonoBehaviour
{
	// Token: 0x0600375B RID: 14171 RVA: 0x00182B48 File Offset: 0x00180D48
	private void OnDisable()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x0600375C RID: 14172 RVA: 0x00182B50 File Offset: 0x00180D50
	public void Init(int score, bool isWinner)
	{
		this.isWinner = isWinner;
		this.sprite.transform.localScale = Vector3.one;
		this.label.text = score.ToString();
	}

	// Token: 0x0600375D RID: 14173 RVA: 0x00182B80 File Offset: 0x00180D80
	public void Show()
	{
		if (this.isWinner)
		{
			this.sprite.alpha = 1f;
			base.StartCoroutine(this.ScaleUp());
			return;
		}
		this.sprite.alpha = 0f;
	}

	// Token: 0x0600375E RID: 14174 RVA: 0x00182BB8 File Offset: 0x00180DB8
	public void Hide()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x0600375F RID: 14175 RVA: 0x00182BC0 File Offset: 0x00180DC0
	private IEnumerator ScaleUp()
	{
		yield return new WaitForEndOfFrame();
		for (;;)
		{
			float num = Time.deltaTime * 0.075f;
			this.sprite.transform.localScale += new Vector3(num, num, num);
			if (this.sprite.transform.localScale.x >= 1.025f)
			{
				break;
			}
			yield return null;
		}
		this.sprite.transform.localScale = new Vector3(1.025f, 1.025f, 1.025f);
		base.StartCoroutine(this.ScaleDown());
		yield break;
	}

	// Token: 0x06003760 RID: 14176 RVA: 0x00182BCF File Offset: 0x00180DCF
	private IEnumerator ScaleDown()
	{
		yield return new WaitForEndOfFrame();
		for (;;)
		{
			float num = Time.deltaTime * 0.075f;
			this.sprite.transform.localScale -= new Vector3(num, num, num);
			if (this.sprite.transform.localScale.x <= 0.975f)
			{
				break;
			}
			yield return null;
		}
		this.sprite.transform.localScale = new Vector3(0.975f, 0.975f, 0.975f);
		base.StartCoroutine(this.ScaleUp());
		yield break;
	}

	// Token: 0x04003556 RID: 13654
	private const float MaxScale = 1.025f;

	// Token: 0x04003557 RID: 13655
	private const float MinScale = 0.975f;

	// Token: 0x04003558 RID: 13656
	private const float ScaleSpeed = 0.075f;

	// Token: 0x04003559 RID: 13657
	[SerializeField]
	private UISprite sprite;

	// Token: 0x0400355A RID: 13658
	[SerializeField]
	private UILabel label;

	// Token: 0x0400355B RID: 13659
	private bool isWinner;
}
