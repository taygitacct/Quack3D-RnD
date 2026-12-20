using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006DF RID: 1759
public class UIXPBar : MonoBehaviour
{
	// Token: 0x06003349 RID: 13129 RVA: 0x00168F74 File Offset: 0x00167174
	private void Awake()
	{
		for (int i = 0; i < this.numberOfIndexes - 1; i++)
		{
			UISprite item = UnityEngine.Object.Instantiate<UISprite>(this.DividerSpritesPrefab, new Vector2(0f, 0f), Quaternion.identity, base.transform);
			this.DividerUISprites.Add(item);
		}
		this.UpdateBar(Session.MyPlayerData.XP, Session.MyPlayerData.XPToLevel, false);
	}

	// Token: 0x0600334A RID: 13130 RVA: 0x00168FE6 File Offset: 0x001671E6
	private void OnEnable()
	{
		Session.MyPlayerData.XPUpdated += this.OnXPUpdated;
		UIWidget container = this.Container;
		container.onChange = (UIWidget.OnDimensionsChanged)Delegate.Combine(container.onChange, new UIWidget.OnDimensionsChanged(this.ResizeXPBar));
	}

	// Token: 0x0600334B RID: 13131 RVA: 0x00169025 File Offset: 0x00167225
	private void OnDisable()
	{
		Session.MyPlayerData.XPUpdated -= this.OnXPUpdated;
		UIWidget container = this.Container;
		container.onChange = (UIWidget.OnDimensionsChanged)Delegate.Remove(container.onChange, new UIWidget.OnDimensionsChanged(this.ResizeXPBar));
	}

	// Token: 0x0600334C RID: 13132 RVA: 0x00169064 File Offset: 0x00167264
	private void OnXPUpdated(int xp, int xptolevel)
	{
		this.UpdateBar(xp, xptolevel, true);
	}

	// Token: 0x0600334D RID: 13133 RVA: 0x00169070 File Offset: 0x00167270
	private void ResizeXPBar()
	{
		this.viewSize = this.Container.localSize;
		int num = (int)this.viewSize.x;
		this.Slider.backgroundWidget.width = num;
		this.Slider.foregroundWidget.width = num - 2;
		this.GreyInnerBar.width = num;
		float num2 = this.viewSize.x / (float)this.numberOfIndexes;
		for (int i = 0; i < this.DividerUISprites.Count; i++)
		{
			this.DividerUISprites[i].transform.localPosition = new Vector2((float)(-(float)(i + 1)) * num2, 7f);
		}
	}

	// Token: 0x0600334E RID: 13134 RVA: 0x00169124 File Offset: 0x00167324
	private void UpdateBar(int xp, int xptolevel, bool animate = true)
	{
		float num = 0f;
		if (xptolevel > 0)
		{
			num = (float)xp / (float)xptolevel;
		}
		if (Entities.Instance.me.Level == Session.MyPlayerData.LevelCap)
		{
			this.Text.text = (num * 100f).ToString("0.0") + "%";
			this.BarName.text = "Level " + Entities.Instance.me.Level.ToString() + " (MAX)";
			this.xpBarColor.color = Color.Lerp(Color.yellow, Color.yellow, 0.4f);
			this.xpBarColor.gradientTop = Color.Lerp(Color.white, Color.white, 0.4f);
			this.xpBarColor.gradientBottom = Color.Lerp(Color.yellow, Color.black, 0.6f);
		}
		else
		{
			this.Text.text = (num * 100f).ToString("0.0") + "%";
			this.BarName.text = "Level " + Entities.Instance.me.Level.ToString();
		}
		if (animate)
		{
			this.UISliderAnimation.Animate(this.Slider, num, 0.5f, (int)this.viewSize.x, true, this.ParticleAccentOnBar);
			return;
		}
		this.Slider.value = num;
	}

	// Token: 0x04003127 RID: 12583
	public UILabel Text;

	// Token: 0x04003128 RID: 12584
	public UILabel BarName;

	// Token: 0x04003129 RID: 12585
	public UIProgressBar Slider;

	// Token: 0x0400312A RID: 12586
	public UISliderAnimation UISliderAnimation;

	// Token: 0x0400312B RID: 12587
	public UISprite GreyInnerBar;

	// Token: 0x0400312C RID: 12588
	public UISprite DividerSpritesPrefab;

	// Token: 0x0400312D RID: 12589
	public ParticleAccentOnBar ParticleAccentOnBar;

	// Token: 0x0400312E RID: 12590
	public UISprite xpBarColor;

	// Token: 0x0400312F RID: 12591
	public UIWidget Container;

	// Token: 0x04003130 RID: 12592
	private List<UISprite> DividerUISprites = new List<UISprite>();

	// Token: 0x04003131 RID: 12593
	private Vector2 viewSize;

	// Token: 0x04003132 RID: 12594
	private int numberOfIndexes = 10;
}
