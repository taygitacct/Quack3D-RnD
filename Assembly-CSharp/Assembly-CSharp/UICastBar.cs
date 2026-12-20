using System;
using UnityEngine;

// Token: 0x0200064B RID: 1611
public class UICastBar : MonoBehaviour
{
	// Token: 0x060029B5 RID: 10677 RVA: 0x000F35E0 File Offset: 0x000F17E0
	public void Hide()
	{
		NGUITools.SetActive(base.gameObject, false);
		this.Clear();
	}

	// Token: 0x060029B6 RID: 10678 RVA: 0x000F35F4 File Offset: 0x000F17F4
	public void OnDestroy()
	{
		this.Clear();
	}

	// Token: 0x060029B7 RID: 10679 RVA: 0x000F35FC File Offset: 0x000F17FC
	public void Update()
	{
		if (this.isCharging)
		{
			this.UpdateSlider();
			if (this.entity == null || this.entity.spellCastData == null)
			{
				this.Complete();
			}
		}
	}

	// Token: 0x060029B8 RID: 10680 RVA: 0x000F3628 File Offset: 0x000F1828
	private void UpdateSlider()
	{
		float num = (GameTime.realtimeSinceServerStartup - this.ts) / this.chargeTime;
		this.Slider.value = (this.isChannel ? (1f - num) : num);
	}

	// Token: 0x060029B9 RID: 10681 RVA: 0x000F3668 File Offset: 0x000F1868
	private void Clear()
	{
		if (this.entity != null)
		{
			this.entity.ChargeStarted -= this.OnChargeStart;
			this.entity.ChannelStarted -= this.OnChannelStart;
			this.entity.CastCanceled -= this.OnCastCancel;
			this.entity.ChargeEnded -= this.OnChargeEnd;
			this.entity.ChannelEnded -= this.OnChannelEnd;
			this.entity = null;
		}
	}

	// Token: 0x060029BA RID: 10682 RVA: 0x000F36F8 File Offset: 0x000F18F8
	public void Init(Entity entity)
	{
		this.Clear();
		this.entity = entity;
		entity.ChargeStarted += this.OnChargeStart;
		entity.ChannelStarted += this.OnChannelStart;
		entity.CastCanceled += this.OnCastCancel;
		entity.ChargeEnded += this.OnChargeEnd;
		entity.ChannelEnded += this.OnChannelEnd;
		if (entity.spellCastData != null)
		{
			SpellTemplate spellT = entity.spellCastData.spellT;
			float num = Mathf.Max(entity.spellCastData.chargeTime, entity.spellCastData.channelTime);
			if (spellT != null && !spellT.hideCastBar && num > 0f)
			{
				string spellName = UICastBar.GetSpellName(entity, spellT);
				this.Show(spellName + "...", num, GameTime.realtimeSinceServerStartup - entity.spellCastData.ts, false);
				return;
			}
		}
		else
		{
			NGUITools.SetActive(base.gameObject, false);
		}
	}

	// Token: 0x060029BB RID: 10683 RVA: 0x000F37E8 File Offset: 0x000F19E8
	private static string GetSpellName(Entity caster, SpellTemplate spellT)
	{
		string name = spellT.name;
		NPC npc = caster as NPC;
		if (npc != null)
		{
			NpcSpell currentNpcSpell = npc.GetCurrentNpcSpell();
			string value;
			if (currentNpcSpell == null)
			{
				value = null;
			}
			else
			{
				NpcSpellOptions spellOptions = currentNpcSpell.SpellOptions;
				value = ((spellOptions != null) ? spellOptions.name : null);
			}
			if (!string.IsNullOrEmpty(value))
			{
				name = currentNpcSpell.SpellOptions.name;
			}
		}
		return name;
	}

	// Token: 0x060029BC RID: 10684 RVA: 0x000F383C File Offset: 0x000F1A3C
	private void OnChargeStart(SpellTemplate spellT, float chargeTime)
	{
		if (chargeTime > 0f && !spellT.hideCastBar)
		{
			string spellName = UICastBar.GetSpellName(this.entity, spellT);
			this.Show(spellName + "...", chargeTime, 0f, false);
		}
	}

	// Token: 0x060029BD RID: 10685 RVA: 0x000F3880 File Offset: 0x000F1A80
	private void OnChannelStart(SpellTemplate spellT, int channelTicks, float channelTime)
	{
		if (channelTime > 0f && !spellT.hideCastBar)
		{
			string spellName = UICastBar.GetSpellName(this.entity, spellT);
			this.Show(spellName + "...", channelTime, 0f, true);
		}
	}

	// Token: 0x060029BE RID: 10686 RVA: 0x000F38C2 File Offset: 0x000F1AC2
	private void OnChargeEnd()
	{
		this.Complete();
	}

	// Token: 0x060029BF RID: 10687 RVA: 0x000F38CA File Offset: 0x000F1ACA
	private void OnChannelEnd()
	{
		this.Complete();
	}

	// Token: 0x060029C0 RID: 10688 RVA: 0x000F38D2 File Offset: 0x000F1AD2
	private void OnCastCancel()
	{
		this.Interrupt();
	}

	// Token: 0x060029C1 RID: 10689 RVA: 0x000F38DC File Offset: 0x000F1ADC
	public void Show(string text, float duration, float timeElapsed = 0f, bool isChannel = false)
	{
		if (duration <= 0f)
		{
			return;
		}
		this.Text.text = text;
		this.bg.color = (isChannel ? InterfaceColors.CastBar.Channel : InterfaceColors.CastBar.Charge);
		this.tweencolor.enabled = false;
		this.ts = GameTime.realtimeSinceServerStartup - timeElapsed;
		this.chargeTime = duration;
		this.isChannel = isChannel;
		this.UpdateSlider();
		NGUITools.SetActive(base.gameObject, true);
		this.isCharging = true;
	}

	// Token: 0x060029C2 RID: 10690 RVA: 0x000F3960 File Offset: 0x000F1B60
	public void Interrupt()
	{
		this.Text.text = "CANCELLED";
		this.isCharging = false;
		this.tweencolor.ResetToBeginning();
		this.tweencolor.duration = 0.5f;
		this.tweencolor.from = this.bg.color;
		this.tweencolor.to = InterfaceColors.CastBar.Interrupt;
		this.tweencolor.PlayForward();
	}

	// Token: 0x060029C3 RID: 10691 RVA: 0x000F39D5 File Offset: 0x000F1BD5
	public void Complete()
	{
		this.isCharging = false;
		NGUITools.SetActive(base.gameObject, false);
	}

	// Token: 0x060029C4 RID: 10692 RVA: 0x000F39EA File Offset: 0x000F1BEA
	public void OnCastBarTweenColorComplete()
	{
		NGUITools.SetActive(base.gameObject, false);
	}

	// Token: 0x0400275C RID: 10076
	public UILabel Text;

	// Token: 0x0400275D RID: 10077
	public UIProgressBar Slider;

	// Token: 0x0400275E RID: 10078
	public UISprite bg;

	// Token: 0x0400275F RID: 10079
	public TweenColor tweencolor;

	// Token: 0x04002760 RID: 10080
	private float ts;

	// Token: 0x04002761 RID: 10081
	private float chargeTime;

	// Token: 0x04002762 RID: 10082
	private bool isCharging;

	// Token: 0x04002763 RID: 10083
	private bool isChannel;

	// Token: 0x04002764 RID: 10084
	private Entity entity;
}
