using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000781 RID: 1921
public class UIRerollGraphDetail : MonoBehaviour
{
	// Token: 0x0600378F RID: 14223 RVA: 0x0018369C File Offset: 0x0018189C
	public void DisplayStatBar(float modDiffValue, int stat, float numericalStatValue)
	{
		string str = InterfaceColors.Stats.Red.ToBBCode() + "-";
		bool flag = modDiffValue < 0f;
		int num = 1;
		if (flag)
		{
			str = InterfaceColors.Stats.Green.ToBBCode() + "+";
			num = -1;
		}
		modDiffValue *= (float)num;
		modDiffValue = modDiffValue / 1.2f * 79f;
		numericalStatValue = Mathf.Abs(numericalStatValue);
		switch (stat)
		{
		case 1:
			this.HealthNumber.text = str + numericalStatValue.ToString();
			base.StartCoroutine(this.moveBar((float)(-(float)num) * modDiffValue, this.HealthBar));
			base.StartCoroutine(this.moveBar((float)num * modDiffValue, this.HealthNegBar));
			return;
		case 2:
			this.AttackNumber.text = str + numericalStatValue.ToString();
			base.StartCoroutine(this.moveBar((float)(-(float)num) * modDiffValue, this.AttackBar));
			base.StartCoroutine(this.moveBar((float)num * modDiffValue, this.AttackNegBar));
			return;
		case 3:
			this.ArmorNumber.text = str + numericalStatValue.ToString();
			base.StartCoroutine(this.moveBar((float)(-(float)num) * modDiffValue, this.ArmorBar));
			base.StartCoroutine(this.moveBar((float)num * modDiffValue, this.ArmorNegBar));
			return;
		case 4:
			this.EvadeNumber.text = str + numericalStatValue.ToString();
			base.StartCoroutine(this.moveBar((float)(-(float)num) * modDiffValue, this.EvadeBar));
			base.StartCoroutine(this.moveBar((float)num * modDiffValue, this.EvadeNegBar));
			return;
		case 5:
			this.CritNumber.text = str + numericalStatValue.ToString();
			base.StartCoroutine(this.moveBar((float)(-(float)num) * modDiffValue, this.CritBar));
			base.StartCoroutine(this.moveBar((float)num * modDiffValue, this.CritNegBar));
			return;
		case 6:
			this.HasteNumber.text = str + numericalStatValue.ToString();
			base.StartCoroutine(this.moveBar((float)(-(float)num) * modDiffValue, this.HasteBar));
			base.StartCoroutine(this.moveBar((float)num * modDiffValue, this.HasteNegBar));
			return;
		default:
			return;
		}
	}

	// Token: 0x06003790 RID: 14224 RVA: 0x001838CE File Offset: 0x00181ACE
	private IEnumerator moveBar(float value, UISprite bar)
	{
		int width = bar.width;
		if ((float)bar.width > value)
		{
			while ((float)bar.width > value)
			{
				bar.width = (int)Math.Floor((double)Mathf.Lerp(value, (float)bar.width, Time.deltaTime * 4f));
				if (bar.width < 5)
				{
					bar.gameObject.SetActive(false);
					break;
				}
				yield return new WaitForSeconds(0.01f);
			}
		}
		else
		{
			bar.gameObject.SetActive(true);
			while ((float)bar.width < value)
			{
				bar.width = (int)Math.Ceiling((double)Mathf.Lerp((float)bar.width, value, Time.deltaTime * 4f));
				yield return new WaitForSeconds(0.01f);
			}
		}
		yield break;
	}

	// Token: 0x040035A1 RID: 13729
	public UISprite HealthBar;

	// Token: 0x040035A2 RID: 13730
	public UISprite HealthNegBar;

	// Token: 0x040035A3 RID: 13731
	public UISprite AttackBar;

	// Token: 0x040035A4 RID: 13732
	public UISprite AttackNegBar;

	// Token: 0x040035A5 RID: 13733
	public UISprite ArmorBar;

	// Token: 0x040035A6 RID: 13734
	public UISprite ArmorNegBar;

	// Token: 0x040035A7 RID: 13735
	public UISprite EvadeBar;

	// Token: 0x040035A8 RID: 13736
	public UISprite EvadeNegBar;

	// Token: 0x040035A9 RID: 13737
	public UISprite CritBar;

	// Token: 0x040035AA RID: 13738
	public UISprite CritNegBar;

	// Token: 0x040035AB RID: 13739
	public UISprite HasteBar;

	// Token: 0x040035AC RID: 13740
	public UISprite HasteNegBar;

	// Token: 0x040035AD RID: 13741
	private const int FullBar = 79;

	// Token: 0x040035AE RID: 13742
	private const float FullMod = 1.2f;

	// Token: 0x040035AF RID: 13743
	private const float speed = 4f;

	// Token: 0x040035B0 RID: 13744
	public UILabel HealthNumber;

	// Token: 0x040035B1 RID: 13745
	public UILabel AttackNumber;

	// Token: 0x040035B2 RID: 13746
	public UILabel ArmorNumber;

	// Token: 0x040035B3 RID: 13747
	public UILabel EvadeNumber;

	// Token: 0x040035B4 RID: 13748
	public UILabel CritNumber;

	// Token: 0x040035B5 RID: 13749
	public UILabel HasteNumber;
}
