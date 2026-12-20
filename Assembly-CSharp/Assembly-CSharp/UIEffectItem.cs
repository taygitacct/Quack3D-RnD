using System;
using UnityEngine;

// Token: 0x02000666 RID: 1638
public class UIEffectItem : MonoBehaviour, IComparable<UIEffectItem>
{
	// Token: 0x140000D4 RID: 212
	// (add) Token: 0x06002BF3 RID: 11251 RVA: 0x001176FC File Offset: 0x001158FC
	// (remove) Token: 0x06002BF4 RID: 11252 RVA: 0x00117734 File Offset: 0x00115934
	public event Action<UIEffectItem> Destroyed;

	// Token: 0x06002BF5 RID: 11253 RVA: 0x0011776C File Offset: 0x0011596C
	public virtual void SetItem(Effect newEffect, bool forceLarge = false)
	{
		this.Clear();
		this.effect = newEffect;
		this.effect.Updated += this.OnEffectUpdated;
		this.effect.Destroyed += this.OnEffectDestroyed;
		this.caster = this.effect.caster;
		float num = (forceLarge || this.IsLarge()) ? 1f : 0.85f;
		base.gameObject.transform.localScale = new Vector3(num, num);
		if (this.effect.template.isHarmful)
		{
			this.BG.flip = (this.CD.flip = UIBasicSprite.Flip.Nothing);
			this.Icon.transform.localPosition = new Vector3(14.5f, -24f, 0f);
			this.BG.transform.localPosition = new Vector3(2.5f, -4f, 0f);
			this.BG.color = UIEffectItem.DebuffColor;
		}
		else
		{
			this.BG.flip = (this.CD.flip = UIBasicSprite.Flip.Vertically);
			this.Icon.transform.localPosition = new Vector3(14.5f, -21f, 0f);
			this.BG.transform.localPosition = new Vector3(2.5f, -3f, 0f);
			this.BG.color = UIEffectItem.BuffColor;
		}
		this.Icon.spriteName = this.effect.template.icon;
		this.UpdateCount();
		this.clientStartTime = this.effect.clientTimeApplied;
		this.dbDuration = this.effect.duration;
		this.viewDuration = this.dbDuration - (this.clientStartTime - this.effect.timestampApplied);
		this.UpdateDurationFill();
	}

	// Token: 0x06002BF6 RID: 11254 RVA: 0x00117960 File Offset: 0x00115B60
	private void OnEffectUpdated()
	{
		this.UpdateCount();
		this.clientStartTime = this.effect.clientTimeApplied;
		this.dbDuration = this.effect.duration;
		this.viewDuration = this.dbDuration - (this.clientStartTime - this.effect.timestampApplied);
	}

	// Token: 0x06002BF7 RID: 11255 RVA: 0x001179B4 File Offset: 0x00115BB4
	private void UpdateCount()
	{
		if (this.lblCount == null || this.effect == null)
		{
			Debug.LogException(new Exception("UIEffectItem error: lblCount null? " + (this.lblCount == null).ToString() + ", effect null? " + (this.effect == null).ToString()));
			return;
		}
		if (this.effect.template == null)
		{
			Debug.LogException(new Exception("UIEffectItem error: effect.template is null"));
			return;
		}
		this.lblCount.enabled = (this.effect.template.maxStack > 1);
		if (this.effect.template.maxStack > 1 && this.effect.stacks == this.effect.template.maxStack)
		{
			this.lblCount.fontStyle = FontStyle.Bold;
		}
		else
		{
			this.lblCount.fontStyle = FontStyle.Normal;
		}
		if (this.effect.template.maxStack > 1)
		{
			this.lblCount.text = this.effect.stacks.ToString();
		}
	}

	// Token: 0x06002BF8 RID: 11256 RVA: 0x00117AC9 File Offset: 0x00115CC9
	public void Clear()
	{
		if (this.effect != null)
		{
			this.effect.Updated -= this.OnEffectUpdated;
			this.effect.Destroyed -= this.OnEffectDestroyed;
			this.effect = null;
		}
	}

	// Token: 0x06002BF9 RID: 11257 RVA: 0x00117B08 File Offset: 0x00115D08
	private void OnEffectDestroyed()
	{
		this.Clear();
		if (this.Destroyed != null)
		{
			this.Destroyed(this);
		}
	}

	// Token: 0x06002BFA RID: 11258 RVA: 0x00117B24 File Offset: 0x00115D24
	public void Update()
	{
		this.CheckForDestroyFallback();
		this.UpdateDurationFill();
	}

	// Token: 0x06002BFB RID: 11259 RVA: 0x00117B32 File Offset: 0x00115D32
	private void CheckForDestroyFallback()
	{
		if (this.effect.duration > 0f && GameTime.realtimeSinceServerStartup - this.clientStartTime > this.effect.duration * 2f)
		{
			this.OnEffectDestroyed();
		}
	}

	// Token: 0x06002BFC RID: 11260 RVA: 0x00117B6C File Offset: 0x00115D6C
	private void UpdateDurationFill()
	{
		if (this.viewDuration > 0f)
		{
			this.CD.fillAmount = 1f - (GameTime.realtimeSinceServerStartup - this.clientStartTime) / this.viewDuration;
			return;
		}
		this.CD.fillAmount = 1f;
	}

	// Token: 0x06002BFD RID: 11261 RVA: 0x00117BBB File Offset: 0x00115DBB
	public void OnTooltip(bool show)
	{
		if (show)
		{
			Tooltip.ShowAtPosition(this.effect.template.ToolTipText, UIGame.Instance.FixedToolTipPosition, UIWidget.Pivot.BottomRight);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x06002BFE RID: 11262 RVA: 0x00117BEC File Offset: 0x00115DEC
	private bool IsLarge()
	{
		bool flag = this.effect.template.isHarmful && Entities.Instance.me.effects.Contains(this.effect);
		return this.caster != null && (flag || this.caster.isMe);
	}

	// Token: 0x06002BFF RID: 11263 RVA: 0x00117C44 File Offset: 0x00115E44
	public int CompareTo(UIEffectItem other)
	{
		if (this.effect.template.isHarmful != other.effect.template.isHarmful)
		{
			if (!this.effect.template.isHarmful)
			{
				return -1;
			}
			return 1;
		}
		else
		{
			if (this.IsLarge() == other.IsLarge())
			{
				return this.effect.timestampApplied.CompareTo(other.effect.timestampApplied);
			}
			if (!this.IsLarge())
			{
				return 1;
			}
			return -1;
		}
	}

	// Token: 0x040029CD RID: 10701
	public static Color32 BuffColor = new Color32(0, 191, 67, byte.MaxValue);

	// Token: 0x040029CE RID: 10702
	public static Color32 DebuffColor = new Color32(234, 57, 0, byte.MaxValue);

	// Token: 0x040029CF RID: 10703
	public static Color32 ColorOutlineGlow = new Color32(byte.MaxValue, 228, 122, byte.MaxValue);

	// Token: 0x040029D0 RID: 10704
	public static Color32 ColorOutlineWhite = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	// Token: 0x040029D1 RID: 10705
	public UISprite BG;

	// Token: 0x040029D2 RID: 10706
	public UISprite CD;

	// Token: 0x040029D3 RID: 10707
	public UISprite Icon;

	// Token: 0x040029D4 RID: 10708
	public UILabel lblCount;

	// Token: 0x040029D5 RID: 10709
	private float dbDuration;

	// Token: 0x040029D6 RID: 10710
	private float clientStartTime;

	// Token: 0x040029D7 RID: 10711
	private float viewDuration;

	// Token: 0x040029D8 RID: 10712
	public Effect effect;

	// Token: 0x040029D9 RID: 10713
	private Entity caster;
}
