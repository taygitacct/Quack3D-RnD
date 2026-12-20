using System;
using StatCurves;
using UnityEngine;

// Token: 0x0200062C RID: 1580
public class TradeSkillCastBar : MonoBehaviour
{
	// Token: 0x06002873 RID: 10355 RVA: 0x000ED3CF File Offset: 0x000EB5CF
	private void Awake()
	{
		TradeSkillCastBar.Instance = this;
		TradeSkillCastBar.Instance.UIProgressBar.fillDirection = UIProgressBar.FillDirection.LeftToRight;
		this.Hide();
	}

	// Token: 0x06002874 RID: 10356 RVA: 0x000ED3F0 File Offset: 0x000EB5F0
	private void Update()
	{
		if (this.isActive)
		{
			this.countdown -= Time.deltaTime;
			this.UIProgressBar.Set(this.countdown / this.start, true);
			if (this.countdown <= 0f)
			{
				this.Hide();
			}
		}
	}

	// Token: 0x06002875 RID: 10357 RVA: 0x000ED444 File Offset: 0x000EB644
	public void Show(TradeSkillType tradeSkill, float time)
	{
		if (tradeSkill != TradeSkillType.Fishing)
		{
			if (tradeSkill == TradeSkillType.Mining)
			{
				TradeSkillCastBar.Instance.Label.text = "Mining Ore!";
			}
		}
		else
		{
			TradeSkillCastBar.Instance.Label.text = "Gone Fishin'!";
		}
		this.start = time;
		this.countdown = time;
		this.UIProgressBar.gameObject.SetActive(true);
		this.UIProgressBar.Set(1f, true);
		this.isActive = true;
	}

	// Token: 0x06002876 RID: 10358 RVA: 0x000ED4BC File Offset: 0x000EB6BC
	public void Hide()
	{
		this.isActive = false;
		this.UIProgressBar.Set(0f, true);
		this.UIProgressBar.gameObject.SetActive(false);
		this.countdown = 0f;
		this.start = 0f;
		this.Label.text = "";
	}

	// Token: 0x04002645 RID: 9797
	public static TradeSkillCastBar Instance;

	// Token: 0x04002646 RID: 9798
	public UILabel Label;

	// Token: 0x04002647 RID: 9799
	public UIProgressBar UIProgressBar;

	// Token: 0x04002648 RID: 9800
	public UISprite Fill;

	// Token: 0x04002649 RID: 9801
	private float countdown;

	// Token: 0x0400264A RID: 9802
	private float start;

	// Token: 0x0400264B RID: 9803
	private bool isActive;
}
