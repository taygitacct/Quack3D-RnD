using System;
using UnityEngine;

// Token: 0x020002C0 RID: 704
public class SM_materialAlphaFader : MonoBehaviour
{
	// Token: 0x0600154E RID: 5454 RVA: 0x000811E4 File Offset: 0x0007F3E4
	public void Start()
	{
		this.r = base.GetComponent<Renderer>();
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x000811F4 File Offset: 0x0007F3F4
	public void Update()
	{
		this.beginTintAlpha -= Time.deltaTime * this.fadeSpeed;
		if (this.r != null && this.r.isVisible)
		{
			RendererPropertyBlock.SetColor(this.r, 0, SM_materialAlphaFader.TintColorId, new Color(1f, 1f, 1f, this.beginTintAlpha));
		}
	}

	// Token: 0x04000FB2 RID: 4018
	public float fadeSpeed = 1f;

	// Token: 0x04000FB3 RID: 4019
	public float beginTintAlpha = 0.5f;

	// Token: 0x04000FB4 RID: 4020
	private static readonly int TintColorId = Shader.PropertyToID("_TintColor");

	// Token: 0x04000FB5 RID: 4021
	private Renderer r;
}
