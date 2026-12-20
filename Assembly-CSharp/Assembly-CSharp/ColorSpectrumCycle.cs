using System;
using UnityEngine;

// Token: 0x020002AB RID: 683
public class ColorSpectrumCycle : MonoBehaviour
{
	// Token: 0x060014E8 RID: 5352 RVA: 0x0007E4F1 File Offset: 0x0007C6F1
	private void Start()
	{
		this.targetRenderer = base.GetComponent<Renderer>();
		this.propertyBlock = new MaterialPropertyBlock();
		this.colorPropertyId = Shader.PropertyToID(this.materialColorName);
		this.ApplyColor(this.color);
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x0007E528 File Offset: 0x0007C728
	private void ApplyColor(Color value)
	{
		int num = this.targetRenderer.sharedMaterials.Length;
		for (int i = 0; i < num; i++)
		{
			this.propertyBlock.SetColor(this.colorPropertyId, value);
			this.targetRenderer.SetPropertyBlock(this.propertyBlock, i);
		}
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x0007E574 File Offset: 0x0007C774
	private void Update()
	{
		if (!this.targetRenderer.isVisible)
		{
			return;
		}
		switch (this.targetColor)
		{
		case ColorSpectrumCycle.TargetColor.Blue:
			this.color.g = this.color.g - Time.deltaTime * this.colorRate;
			if (this.color.g <= 0f)
			{
				this.color.g = 0f;
				this.targetColor = ColorSpectrumCycle.TargetColor.Magenta;
			}
			break;
		case ColorSpectrumCycle.TargetColor.Magenta:
			this.color.r = this.color.r + Time.deltaTime * this.colorRate;
			if (this.color.r >= 1f)
			{
				this.color.r = 1f;
				this.targetColor = ColorSpectrumCycle.TargetColor.Red;
			}
			break;
		case ColorSpectrumCycle.TargetColor.Red:
			this.color.b = this.color.b - Time.deltaTime * this.colorRate;
			if (this.color.b <= 0f)
			{
				this.color.b = 0f;
				this.targetColor = ColorSpectrumCycle.TargetColor.Yellow;
			}
			break;
		case ColorSpectrumCycle.TargetColor.Yellow:
			this.color.g = this.color.g + Time.deltaTime * this.colorRate;
			if (this.color.g >= 1f)
			{
				this.color.g = 1f;
				this.targetColor = ColorSpectrumCycle.TargetColor.Green;
			}
			break;
		case ColorSpectrumCycle.TargetColor.Green:
			this.color.r = this.color.r - Time.deltaTime * this.colorRate;
			if (this.color.r <= 0f)
			{
				this.color.r = 0f;
				this.targetColor = ColorSpectrumCycle.TargetColor.Cyan;
			}
			break;
		case ColorSpectrumCycle.TargetColor.Cyan:
			this.color.b = this.color.b + Time.deltaTime * this.colorRate;
			if (this.color.b >= 1f)
			{
				this.color.b = 1f;
				this.targetColor = ColorSpectrumCycle.TargetColor.Blue;
			}
			break;
		}
		this.ApplyColor(this.color + this.additive);
	}

	// Token: 0x04000F1D RID: 3869
	private Renderer targetRenderer;

	// Token: 0x04000F1E RID: 3870
	private MaterialPropertyBlock propertyBlock;

	// Token: 0x04000F1F RID: 3871
	private int colorPropertyId;

	// Token: 0x04000F20 RID: 3872
	private Color color = Color.blue;

	// Token: 0x04000F21 RID: 3873
	private ColorSpectrumCycle.TargetColor targetColor = ColorSpectrumCycle.TargetColor.Magenta;

	// Token: 0x04000F22 RID: 3874
	[SerializeField]
	private string materialColorName = "_Color";

	// Token: 0x04000F23 RID: 3875
	public float colorRate = 0.2f;

	// Token: 0x04000F24 RID: 3876
	public Color additive = new Color(0.5f, 0.5f, 0.5f);

	// Token: 0x02000A6F RID: 2671
	private enum TargetColor
	{
		// Token: 0x040041CB RID: 16843
		Blue,
		// Token: 0x040041CC RID: 16844
		Magenta,
		// Token: 0x040041CD RID: 16845
		Red,
		// Token: 0x040041CE RID: 16846
		Yellow,
		// Token: 0x040041CF RID: 16847
		Green,
		// Token: 0x040041D0 RID: 16848
		Cyan
	}
}
