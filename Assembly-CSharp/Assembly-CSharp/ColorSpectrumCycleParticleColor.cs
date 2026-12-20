using System;
using UnityEngine;

// Token: 0x020002AC RID: 684
public class ColorSpectrumCycleParticleColor : MonoBehaviour
{
	// Token: 0x060014EC RID: 5356 RVA: 0x0007E7E1 File Offset: 0x0007C9E1
	private void Start()
	{
		this.targetRenderer = base.GetComponent<ParticleSystemRenderer>();
		this.propertyBlock = new MaterialPropertyBlock();
		this.colorPropertyId = Shader.PropertyToID(this.materialColorName);
		this.ApplyColor(this.color);
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x0007E818 File Offset: 0x0007CA18
	private void ApplyColor(Color value)
	{
		int num = this.targetRenderer.sharedMaterials.Length;
		for (int i = 0; i < num; i++)
		{
			this.propertyBlock.SetColor(this.colorPropertyId, value);
			this.targetRenderer.SetPropertyBlock(this.propertyBlock, i);
		}
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x0007E864 File Offset: 0x0007CA64
	private void Update()
	{
		if (!this.targetRenderer.isVisible)
		{
			return;
		}
		switch (this.targetColor)
		{
		case ColorSpectrumCycleParticleColor.TargetColor.Blue:
			this.color.g = this.color.g - Time.deltaTime * this.colorRate;
			if (this.color.g <= 0f)
			{
				this.color.g = 0f;
				this.targetColor = ColorSpectrumCycleParticleColor.TargetColor.Magenta;
			}
			break;
		case ColorSpectrumCycleParticleColor.TargetColor.Magenta:
			this.color.r = this.color.r + Time.deltaTime * this.colorRate;
			if (this.color.r >= 1f)
			{
				this.color.r = 1f;
				this.targetColor = ColorSpectrumCycleParticleColor.TargetColor.Red;
			}
			break;
		case ColorSpectrumCycleParticleColor.TargetColor.Red:
			this.color.b = this.color.b - Time.deltaTime * this.colorRate;
			if (this.color.b <= 0f)
			{
				this.color.b = 0f;
				this.targetColor = ColorSpectrumCycleParticleColor.TargetColor.Yellow;
			}
			break;
		case ColorSpectrumCycleParticleColor.TargetColor.Yellow:
			this.color.g = this.color.g + Time.deltaTime * this.colorRate;
			if (this.color.g >= 1f)
			{
				this.color.g = 1f;
				this.targetColor = ColorSpectrumCycleParticleColor.TargetColor.Green;
			}
			break;
		case ColorSpectrumCycleParticleColor.TargetColor.Green:
			this.color.r = this.color.r - Time.deltaTime * this.colorRate;
			if (this.color.r <= 0f)
			{
				this.color.r = 0f;
				this.targetColor = ColorSpectrumCycleParticleColor.TargetColor.Cyan;
			}
			break;
		case ColorSpectrumCycleParticleColor.TargetColor.Cyan:
			this.color.b = this.color.b + Time.deltaTime * this.colorRate;
			if (this.color.b >= 1f)
			{
				this.color.b = 1f;
				this.targetColor = ColorSpectrumCycleParticleColor.TargetColor.Blue;
			}
			break;
		}
		this.ApplyColor(this.color + this.additive);
	}

	// Token: 0x04000F25 RID: 3877
	private ParticleSystemRenderer targetRenderer;

	// Token: 0x04000F26 RID: 3878
	private MaterialPropertyBlock propertyBlock;

	// Token: 0x04000F27 RID: 3879
	private int colorPropertyId;

	// Token: 0x04000F28 RID: 3880
	private Color color = Color.blue;

	// Token: 0x04000F29 RID: 3881
	private ColorSpectrumCycleParticleColor.TargetColor targetColor = ColorSpectrumCycleParticleColor.TargetColor.Magenta;

	// Token: 0x04000F2A RID: 3882
	[SerializeField]
	private string materialColorName = "_Color";

	// Token: 0x04000F2B RID: 3883
	public float colorRate = 0.2f;

	// Token: 0x04000F2C RID: 3884
	public Color additive = Color.black;

	// Token: 0x02000A70 RID: 2672
	private enum TargetColor
	{
		// Token: 0x040041D2 RID: 16850
		Blue,
		// Token: 0x040041D3 RID: 16851
		Magenta,
		// Token: 0x040041D4 RID: 16852
		Red,
		// Token: 0x040041D5 RID: 16853
		Yellow,
		// Token: 0x040041D6 RID: 16854
		Green,
		// Token: 0x040041D7 RID: 16855
		Cyan
	}
}
