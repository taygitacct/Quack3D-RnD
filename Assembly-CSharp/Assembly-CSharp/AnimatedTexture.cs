using System;
using UnityEngine;

// Token: 0x020006E7 RID: 1767
public class AnimatedTexture : MonoBehaviour
{
	// Token: 0x060033B0 RID: 13232 RVA: 0x0016B186 File Offset: 0x00169386
	private void Awake()
	{
		this.targetRenderer = base.GetComponent<Renderer>();
		this.propertyBlock = new MaterialPropertyBlock();
		this.textureSTId = Shader.PropertyToID(this.textureProperty + "_ST");
	}

	// Token: 0x060033B1 RID: 13233 RVA: 0x0016B1BA File Offset: 0x001693BA
	private void Update()
	{
		if (!this.targetRenderer.isVisible)
		{
			return;
		}
		this.SetSpriteAnimation(this.colCount, this.rowCount, this.rowNumber, this.colNumber, this.totalCells, this.fps);
	}

	// Token: 0x060033B2 RID: 13234 RVA: 0x0016B1F4 File Offset: 0x001693F4
	private void SetSpriteAnimation(int colCount, int rowCount, int rowNumber, int colNumber, int totalCells, int fps)
	{
		int num = (int)(Time.time * (float)fps) % totalCells;
		float num2 = 1f / (float)colCount;
		float num3 = 1f / (float)rowCount;
		int num4 = num % colCount;
		int num5 = num / colCount;
		float z = (float)(num4 + colNumber) * num2;
		float w = 1f - num3 - (float)(num5 + rowNumber) * num3;
		this.targetRenderer.GetPropertyBlock(this.propertyBlock, 0);
		this.propertyBlock.SetVector(this.textureSTId, new Vector4(num2, num3, z, w));
		this.targetRenderer.SetPropertyBlock(this.propertyBlock, 0);
	}

	// Token: 0x04003191 RID: 12689
	public string textureProperty = "_MainTex";

	// Token: 0x04003192 RID: 12690
	public int colCount = 4;

	// Token: 0x04003193 RID: 12691
	public int rowCount = 4;

	// Token: 0x04003194 RID: 12692
	public int rowNumber;

	// Token: 0x04003195 RID: 12693
	public int colNumber;

	// Token: 0x04003196 RID: 12694
	public int totalCells = 4;

	// Token: 0x04003197 RID: 12695
	public int fps = 10;

	// Token: 0x04003198 RID: 12696
	private Renderer targetRenderer;

	// Token: 0x04003199 RID: 12697
	private MaterialPropertyBlock propertyBlock;

	// Token: 0x0400319A RID: 12698
	private int textureSTId;
}
