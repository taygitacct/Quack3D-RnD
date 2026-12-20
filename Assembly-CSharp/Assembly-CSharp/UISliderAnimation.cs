using System;
using UnityEngine;

// Token: 0x020006D3 RID: 1747
public class UISliderAnimation : MonoBehaviour
{
	// Token: 0x060032E9 RID: 13033 RVA: 0x001673B5 File Offset: 0x001655B5
	private void Awake()
	{
		base.enabled = false;
	}

	// Token: 0x060032EA RID: 13034 RVA: 0x001673C0 File Offset: 0x001655C0
	public void Animate(UIProgressBar Slider, float FillEndAmount, float percentChangePerSecond, int BarWidth = 0, bool BarGoesLeft = false, ParticleAccentOnBar ParticleAccentOnBar = null)
	{
		this.slider = Slider;
		this.fillEndAmount = FillEndAmount;
		this.percentChangePerSecond = percentChangePerSecond;
		this.barWidth = BarWidth;
		this.barGoesLeft = BarGoesLeft;
		if (ParticleAccentOnBar != null)
		{
			this.particleAccentOnBar = ParticleAccentOnBar;
			ParticleAccentOnBar.ShowParticle();
		}
		base.enabled = true;
	}

	// Token: 0x060032EB RID: 13035 RVA: 0x00167414 File Offset: 0x00165614
	private void LateUpdate()
	{
		this.UpdateSlider();
		if (this.particleAccentOnBar != null)
		{
			this.particleAccentOnBar.MoveParticle(this.slider.value, this.barWidth, this.barGoesLeft);
		}
		if (this.slider.value == this.fillEndAmount)
		{
			base.enabled = false;
		}
	}

	// Token: 0x060032EC RID: 13036 RVA: 0x00167474 File Offset: 0x00165674
	private void UpdateSlider()
	{
		if (this.fillEndAmount >= this.slider.value)
		{
			this.slider.value += this.GetSliderDelta(this.percentChangePerSecond, this.fillEndAmount, this.slider.value);
			return;
		}
		if (this.slider.value < 1f)
		{
			this.slider.value += this.GetSliderDelta(this.percentChangePerSecond, 1f, this.slider.value);
			return;
		}
		this.slider.value = 0f;
	}

	// Token: 0x060032ED RID: 13037 RVA: 0x00167518 File Offset: 0x00165718
	private float GetSliderDelta(float rate, float newValue, float oldValue)
	{
		if (rate == -1f)
		{
			return Mathf.Abs(newValue - oldValue);
		}
		float num = Time.deltaTime * rate;
		num = Mathf.Clamp(num, 0f, Mathf.Abs(newValue - oldValue));
		return (newValue - oldValue > 0f) ? num : (-num);
	}

	// Token: 0x040030E5 RID: 12517
	private ParticleAccentOnBar particleAccentOnBar;

	// Token: 0x040030E6 RID: 12518
	private float percentChangePerSecond = 0.5f;

	// Token: 0x040030E7 RID: 12519
	private float fillEndAmount;

	// Token: 0x040030E8 RID: 12520
	private UIProgressBar slider;

	// Token: 0x040030E9 RID: 12521
	private int barWidth;

	// Token: 0x040030EA RID: 12522
	private bool barGoesLeft;
}
