using System;
using UnityEngine;

// Token: 0x020002A8 RID: 680
public class AnimatedUVs : MonoBehaviour
{
	// Token: 0x060014DB RID: 5339 RVA: 0x0007DF9D File Offset: 0x0007C19D
	private void Awake()
	{
		this.rend = base.GetComponent<Renderer>();
		this.textureSTId = RendererPropertyBlock.TextureSTId(this.textureName1);
		this.uvScale = RendererPropertyBlock.GetTextureScale(this.rend, this.materialIndex, this.textureName1);
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x0007DFDC File Offset: 0x0007C1DC
	private void LateUpdate()
	{
		this.uvOffset += this.uvAnimationRate * Time.deltaTime;
		if (this.rend.isVisible)
		{
			RendererPropertyBlock.SetVector(this.rend, this.materialIndex, this.textureSTId, new Vector4(this.uvScale.x, this.uvScale.y, this.uvOffset.x, this.uvOffset.y));
		}
	}

	// Token: 0x04000F01 RID: 3841
	public int materialIndex;

	// Token: 0x04000F02 RID: 3842
	public Vector2 uvAnimationRate = new Vector2(1f, 0f);

	// Token: 0x04000F03 RID: 3843
	public string textureName1 = "_DetailMap";

	// Token: 0x04000F04 RID: 3844
	private Vector2 uvOffset = Vector2.zero;

	// Token: 0x04000F05 RID: 3845
	private Vector2 uvScale = Vector2.one;

	// Token: 0x04000F06 RID: 3846
	private int textureSTId;

	// Token: 0x04000F07 RID: 3847
	private Renderer rend;
}
