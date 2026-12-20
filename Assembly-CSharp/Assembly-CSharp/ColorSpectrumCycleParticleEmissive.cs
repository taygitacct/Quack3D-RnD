using System;
using UnityEngine;

// Token: 0x020002AD RID: 685
public class ColorSpectrumCycleParticleEmissive : MonoBehaviour
{
	// Token: 0x060014F0 RID: 5360 RVA: 0x0007EAB5 File Offset: 0x0007CCB5
	private void Start()
	{
		this.targetRenderer = base.GetComponent<ParticleSystemRenderer>();
		this.propertyBlock = new MaterialPropertyBlock();
		this.colorPropertyId = Shader.PropertyToID(this.materialColorName);
		this.ApplyColor(this.color);
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x0007EAEC File Offset: 0x0007CCEC
	private void ApplyColor(Color value)
	{
		int num = this.targetRenderer.sharedMaterials.Length;
		for (int i = 0; i < num; i++)
		{
			this.propertyBlock.SetColor(this.colorPropertyId, value);
			this.targetRenderer.SetPropertyBlock(this.propertyBlock, i);
		}
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x0007EB38 File Offset: 0x0007CD38
	private void Update()
	{
		if (!this.targetRenderer.isVisible)
		{
			return;
		}
		switch (this.targetColor)
		{
		case ColorSpectrumCycleParticleEmissive.TargetColor.Blue:
			this.color.g = this.color.g - Time.deltaTime * this.colorRate;
			if (this.color.g <= 0f)
			{
				this.color.g = 0f;
				this.targetColor = ColorSpectrumCycleParticleEmissive.TargetColor.Magenta;
			}
			break;
		case ColorSpectrumCycleParticleEmissive.TargetColor.Magenta:
			this.color.r = this.color.r + Time.deltaTime * this.colorRate;
			if (this.color.r >= 1f)
			{
				this.color.r = 1f;
				this.targetColor = ColorSpectrumCycleParticleEmissive.TargetColor.Red;
			}
			break;
		case ColorSpectrumCycleParticleEmissive.TargetColor.Red:
			this.color.b = this.color.b - Time.deltaTime * this.colorRate;
			if (this.color.b <= 0f)
			{
				this.color.b = 0f;
				this.targetColor = ColorSpectrumCycleParticleEmissive.TargetColor.Yellow;
			}
			break;
		case ColorSpectrumCycleParticleEmissive.TargetColor.Yellow:
			this.color.g = this.color.g + Time.deltaTime * this.colorRate;
			if (this.color.g >= 1f)
			{
				this.color.g = 1f;
				this.targetColor = ColorSpectrumCycleParticleEmissive.TargetColor.Green;
			}
			break;
		case ColorSpectrumCycleParticleEmissive.TargetColor.Green:
			this.color.r = this.color.r - Time.deltaTime * this.colorRate;
			if (this.color.r <= 0f)
			{
				this.color.r = 0f;
				this.targetColor = ColorSpectrumCycleParticleEmissive.TargetColor.Cyan;
			}
			break;
		case ColorSpectrumCycleParticleEmissive.TargetColor.Cyan:
			this.color.b = this.color.b + Time.deltaTime * this.colorRate;
			if (this.color.b >= 1f)
			{
				this.color.b = 1f;
				this.targetColor = ColorSpectrumCycleParticleEmissive.TargetColor.Blue;
			}
			break;
		}
		this.ApplyColor(this.color + this.additive);
	}

	// Token: 0x04000F2D RID: 3885
	private ParticleSystemRenderer targetRenderer;

	// Token: 0x04000F2E RID: 3886
	private MaterialPropertyBlock propertyBlock;

	// Token: 0x04000F2F RID: 3887
	private int colorPropertyId;

	// Token: 0x04000F30 RID: 3888
	private Color color = Color.blue;

	// Token: 0x04000F31 RID: 3889
	private ColorSpectrumCycleParticleEmissive.TargetColor targetColor = ColorSpectrumCycleParticleEmissive.TargetColor.Magenta;

	// Token: 0x04000F32 RID: 3890
	[SerializeField]
	private string materialColorName = "_EmissionColor";

	// Token: 0x04000F33 RID: 3891
	public float colorRate = 0.2f;

	// Token: 0x04000F34 RID: 3892
	public Color additive = Color.black;

	// Token: 0x02000A71 RID: 2673
	private enum TargetColor
	{
		// Token: 0x040041D9 RID: 16857
		Blue,
		// Token: 0x040041DA RID: 16858
		Magenta,
		// Token: 0x040041DB RID: 16859
		Red,
		// Token: 0x040041DC RID: 16860
		Yellow,
		// Token: 0x040041DD RID: 16861
		Green,
		// Token: 0x040041DE RID: 16862
		Cyan
	}
}
