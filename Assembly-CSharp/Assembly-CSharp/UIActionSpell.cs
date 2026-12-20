using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000646 RID: 1606
public class UIActionSpell : UIActionButton
{
	// Token: 0x0600299E RID: 10654 RVA: 0x000F30EA File Offset: 0x000F12EA
	protected override bool IsLocked()
	{
		return base.spellT == null || base.spellT.reqClassRank > Session.MyPlayerData.ScaledClassRank;
	}

	// Token: 0x0600299F RID: 10655 RVA: 0x000F3110 File Offset: 0x000F1310
	public void Init(int spellID)
	{
		base.UpdateSpell(spellID, true);
		if (base.spellT == null)
		{
			return;
		}
		this.UpdateLock();
		if (base.spellT.isUlt)
		{
			this.UpdateUltCharge(0f);
		}
		Session.MyPlayerData.ClassRankUpdated += this.RankUpdated;
		Session.MyPlayerData.ClassEquipped += this.ClassEquipped;
	}

	// Token: 0x060029A0 RID: 10656 RVA: 0x000F3178 File Offset: 0x000F1378
	protected override void UpdateLock()
	{
		base.UpdateLock();
		if (base.spellT.isUlt)
		{
			this.UpdateUltCharge(0f);
		}
	}

	// Token: 0x060029A1 RID: 10657 RVA: 0x000F3198 File Offset: 0x000F1398
	public override void StatUpdate(int resourceCost, float playerResource, float playerHealth, float ultCharge)
	{
		base.StatUpdate(resourceCost, playerResource, playerHealth, ultCharge);
		this.UpdateUltCharge(ultCharge);
	}

	// Token: 0x060029A2 RID: 10658 RVA: 0x000F31AD File Offset: 0x000F13AD
	private void RankUpdated(int classID, int newRank)
	{
		base.UpdateSpell(base.spellT.ID, true);
		this.CheckForUnlock();
	}

	// Token: 0x060029A3 RID: 10659 RVA: 0x000F31C7 File Offset: 0x000F13C7
	private void ClassEquipped(int classID)
	{
		this.CheckForUnlock();
	}

	// Token: 0x060029A4 RID: 10660 RVA: 0x000F31D0 File Offset: 0x000F13D0
	public void UpdateUltCharge(float newUltCharge)
	{
		if (!base.spellT.isUlt)
		{
			return;
		}
		if (this.IsLocked())
		{
			this.UltDisable.gameObject.SetActive(true);
			this.UltMeter.fillAmount = 1f;
			this.UltPulse.enabled = false;
			this.Icon.color = InterfaceColors.ActionButton.Default_Color;
			return;
		}
		newUltCharge = Mathf.Clamp(newUltCharge, 0f, 1000f);
		float num = newUltCharge - this.ultCharge;
		this.ultCharge = newUltCharge;
		if (this.isCastable)
		{
			this.UltDisable.gameObject.SetActive(this.ultCharge < 1000f);
			this.UltPulse.enabled = (this.ultCharge >= 1000f);
			if (!this.UltPulse.isActiveAndEnabled)
			{
				this.Icon.color = InterfaceColors.ActionButton.Default_Color;
			}
		}
		else
		{
			this.UltDisable.gameObject.SetActive(false);
			this.UltPulse.enabled = false;
			this.Icon.color = InterfaceColors.ActionButton.Unable_To_Cast;
		}
		if (num != 0f)
		{
			float num2 = Mathf.Clamp(num / 1000f, 0.1f, 1f);
			this.UltTween.duration = num2;
			this.UltTween.tweenFactor = 0f;
			this.UltTween.from = this.UltMeter.fillAmount;
			this.UltTween.to = (1000f - newUltCharge) / 1000f;
			this.UltTween.PlayForward();
			if (newUltCharge >= 1000f)
			{
				base.StartCoroutine(this.UltReadyRoutine(num2));
			}
		}
	}

	// Token: 0x060029A5 RID: 10661 RVA: 0x000F336C File Offset: 0x000F156C
	private IEnumerator UltReadyRoutine(float delay)
	{
		yield return new WaitForSeconds(delay);
		this.UltParticle.Play();
		AudioManager.PlaySfx("UltimateReady");
		yield break;
	}

	// Token: 0x060029A6 RID: 10662 RVA: 0x000F3382 File Offset: 0x000F1582
	public void MakeSpellFlash(bool shouldFlash)
	{
		if (shouldFlash)
		{
			this.FlashTween.style = UITweener.Style.Loop;
			this.FlashTween.enabled = true;
			return;
		}
		this.FlashTween.style = UITweener.Style.Once;
	}

	// Token: 0x0400274B RID: 10059
	public UISprite UltMeter;

	// Token: 0x0400274C RID: 10060
	public UISprite UltDisable;

	// Token: 0x0400274D RID: 10061
	public TweenFill UltTween;

	// Token: 0x0400274E RID: 10062
	public PulseColor UltPulse;

	// Token: 0x0400274F RID: 10063
	public ParticleSystem UltParticle;

	// Token: 0x04002750 RID: 10064
	public UITweener FlashingIndicator;

	// Token: 0x04002751 RID: 10065
	private float ultCharge;
}
