using System;
using System.Collections;
using StatCurves;
using UnityEngine;

// Token: 0x0200062D RID: 1581
public class TradeSkillXPBar : MonoBehaviour
{
	// Token: 0x06002878 RID: 10360 RVA: 0x000ED520 File Offset: 0x000EB720
	private void Awake()
	{
		TradeSkillXPBar.Instance = this;
		TradeSkillXPBar.Instance.UIProgressBar.fillDirection = UIProgressBar.FillDirection.LeftToRight;
		this.Hide();
	}

	// Token: 0x06002879 RID: 10361 RVA: 0x000ED540 File Offset: 0x000EB740
	private void Update()
	{
		if (this.isActive && !this.isHiding && !this.isShowingLevelUp)
		{
			this.elapsed += Time.deltaTime;
			this.current = Mathf.Lerp((float)this.start, (float)this.end, this.elapsed);
			this.UIProgressBar.Set(this.current / (float)this.levelEnd, true);
			this.Label.text = string.Concat(new string[]
			{
				this.tradeSkillName,
				" XP: ",
				((int)this.current).ToString(),
				" / ",
				this.levelEnd.ToString()
			});
			if ((int)this.current == this.end)
			{
				if (this.isLevelUp)
				{
					base.StartCoroutine(this.ShowLevelUp());
					this.elapsed = 0f;
					this.start = 0;
					this.current = 0f;
					this.end = Session.MyPlayerData.tradeSkillXP[this.tradeSkillType];
					this.levelEnd = Session.MyPlayerData.tradeSkillXPToLevel[this.tradeSkillType];
					this.isLevelUp = false;
					return;
				}
				base.StartCoroutine(this.HideUI());
			}
		}
	}

	// Token: 0x0600287A RID: 10362 RVA: 0x000ED694 File Offset: 0x000EB894
	public void Show(TradeSkillType tradeSkillType, int xpGained, int xpFinal)
	{
		this.elapsed = 0f;
		this.tradeSkillType = tradeSkillType;
		this.start = Session.MyPlayerData.tradeSkillXP[tradeSkillType];
		this.current = (float)this.start;
		this.levelEnd = Session.MyPlayerData.tradeSkillXPToLevel[tradeSkillType];
		this.tradeSkillName = Enum.GetName(typeof(TradeSkillType), tradeSkillType);
		if (xpGained > xpFinal)
		{
			this.end = this.levelEnd;
			this.isLevelUp = true;
		}
		else
		{
			this.end = this.start + xpGained;
			this.isLevelUp = false;
		}
		this.UIProgressBar.Set((float)this.start / (float)this.levelEnd, true);
		this.UIProgressBar.gameObject.SetActive(true);
		this.isActive = true;
	}

	// Token: 0x0600287B RID: 10363 RVA: 0x000ED768 File Offset: 0x000EB968
	private IEnumerator ShowLevelUp()
	{
		this.isShowingLevelUp = true;
		this.Label.text = "Level up!";
		yield return new WaitForSeconds(1f);
		this.isShowingLevelUp = false;
		yield break;
	}

	// Token: 0x0600287C RID: 10364 RVA: 0x000ED777 File Offset: 0x000EB977
	private IEnumerator HideUI()
	{
		this.isHiding = true;
		yield return new WaitForSeconds(1f);
		this.isHiding = false;
		this.Hide();
		yield break;
	}

	// Token: 0x0600287D RID: 10365 RVA: 0x000ED788 File Offset: 0x000EB988
	private void Hide()
	{
		this.isActive = false;
		this.elapsed = 0f;
		this.current = 0f;
		this.UIProgressBar.gameObject.SetActive(false);
		this.UIProgressBar.Set(0f, true);
		this.Label.text = "";
	}

	// Token: 0x0400264C RID: 9804
	public static TradeSkillXPBar Instance;

	// Token: 0x0400264D RID: 9805
	public UILabel Label;

	// Token: 0x0400264E RID: 9806
	public UIProgressBar UIProgressBar;

	// Token: 0x0400264F RID: 9807
	public UISprite Fill;

	// Token: 0x04002650 RID: 9808
	private bool isActive;

	// Token: 0x04002651 RID: 9809
	private bool isHiding;

	// Token: 0x04002652 RID: 9810
	private bool isLevelUp;

	// Token: 0x04002653 RID: 9811
	private bool isShowingLevelUp;

	// Token: 0x04002654 RID: 9812
	private float elapsed;

	// Token: 0x04002655 RID: 9813
	private float current;

	// Token: 0x04002656 RID: 9814
	private int end;

	// Token: 0x04002657 RID: 9815
	private int start;

	// Token: 0x04002658 RID: 9816
	private int levelEnd;

	// Token: 0x04002659 RID: 9817
	private TradeSkillType tradeSkillType;

	// Token: 0x0400265A RID: 9818
	private string tradeSkillName;
}
