using System;
using UnityEngine;

// Token: 0x020002BA RID: 698
public class SM_UVScroller : MonoBehaviour
{
	// Token: 0x0600153E RID: 5438 RVA: 0x00080CF5 File Offset: 0x0007EEF5
	public void Start()
	{
		this.r = base.GetComponent<Renderer>();
		if (this.r != null)
		{
			this.uvScale = RendererPropertyBlock.GetTextureScale(this.r, this.targetMaterialSlot, "_MainTex");
		}
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x00080D30 File Offset: 0x0007EF30
	public void Update()
	{
		this.timeWentY += Time.deltaTime * this.speedY;
		this.timeWentX += Time.deltaTime * this.speedX;
		if (this.r != null && this.r.isVisible)
		{
			RendererPropertyBlock.SetVector(this.r, this.targetMaterialSlot, SM_UVScroller.MainTexSTId, new Vector4(this.uvScale.x, this.uvScale.y, this.timeWentX, this.timeWentY));
		}
	}

	// Token: 0x04000F98 RID: 3992
	public int targetMaterialSlot;

	// Token: 0x04000F99 RID: 3993
	public float speedY = 0.5f;

	// Token: 0x04000F9A RID: 3994
	public float speedX;

	// Token: 0x04000F9B RID: 3995
	private float timeWentX;

	// Token: 0x04000F9C RID: 3996
	private float timeWentY;

	// Token: 0x04000F9D RID: 3997
	private static readonly int MainTexSTId = RendererPropertyBlock.TextureSTId("_MainTex");

	// Token: 0x04000F9E RID: 3998
	private Renderer r;

	// Token: 0x04000F9F RID: 3999
	private Vector2 uvScale = Vector2.one;
}
