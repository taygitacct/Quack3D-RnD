using System;
using UnityEngine;

// Token: 0x02000714 RID: 1812
public class ScrollOffset : MonoBehaviour
{
	// Token: 0x06003471 RID: 13425 RVA: 0x001707C4 File Offset: 0x0016E9C4
	private void Awake()
	{
		this.targetRenderer = base.GetComponent<Renderer>();
		this.propertyBlock = new MaterialPropertyBlock();
		this.texSTId = Shader.PropertyToID(this.Tex + "_ST");
		Material sharedMaterial = this.targetRenderer.sharedMaterial;
		if (sharedMaterial != null && sharedMaterial.HasProperty(this.Tex))
		{
			this.uvScale = sharedMaterial.GetTextureScale(this.Tex);
		}
	}

	// Token: 0x06003472 RID: 13426 RVA: 0x00170838 File Offset: 0x0016EA38
	private void LateUpdate()
	{
		if (!this.targetRenderer.isVisible)
		{
			return;
		}
		this.uvOffset.x = (this.uvOffset.x + this.ScrollSpeed.x * Time.deltaTime) % 1f;
		this.uvOffset.y = (this.uvOffset.y + this.ScrollSpeed.y * Time.deltaTime) % 1f;
		this.targetRenderer.GetPropertyBlock(this.propertyBlock, 0);
		this.propertyBlock.SetVector(this.texSTId, new Vector4(this.uvScale.x, this.uvScale.y, this.uvOffset.x, this.uvOffset.y));
		this.targetRenderer.SetPropertyBlock(this.propertyBlock, 0);
	}

	// Token: 0x0400323D RID: 12861
	public Vector2 ScrollSpeed = new Vector2(0f, 0f);

	// Token: 0x0400323E RID: 12862
	public string Tex = "_BlendTex";

	// Token: 0x0400323F RID: 12863
	private Vector2 uvOffset = Vector2.zero;

	// Token: 0x04003240 RID: 12864
	private Vector2 uvScale = Vector2.one;

	// Token: 0x04003241 RID: 12865
	private Renderer targetRenderer;

	// Token: 0x04003242 RID: 12866
	private MaterialPropertyBlock propertyBlock;

	// Token: 0x04003243 RID: 12867
	private int texSTId;
}
