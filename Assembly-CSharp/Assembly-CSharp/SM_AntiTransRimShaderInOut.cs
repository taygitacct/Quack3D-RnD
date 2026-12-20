using System;
using UnityEngine;

// Token: 0x020002B6 RID: 694
public class SM_AntiTransRimShaderInOut : MonoBehaviour
{
	// Token: 0x0600152D RID: 5421 RVA: 0x00080822 File Offset: 0x0007EA22
	public void Start()
	{
		this.r = base.GetComponent<Renderer>();
		if (this.r != null)
		{
			RendererPropertyBlock.SetFloat(this.r, 0, SM_AntiTransRimShaderInOut.RimPowerId, this.currStr);
		}
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x00080858 File Offset: 0x0007EA58
	public void Update()
	{
		this.timeGoes += Time.deltaTime;
		if (this.timeGoes < this.fadeIn)
		{
			this.currStr = this.timeGoes * this.str * (1f / this.fadeIn);
		}
		if (this.timeGoes > this.fadeIn && this.timeGoes < this.fadeIn + this.stay)
		{
			this.currStr = this.str;
		}
		if (this.timeGoes > this.fadeIn + this.stay)
		{
			this.currStr = this.str - (this.timeGoes - (this.fadeIn + this.stay)) * (1f / this.fadeOut);
		}
		if (this.r != null && this.r.isVisible)
		{
			RendererPropertyBlock.SetFloat(this.r, 0, SM_AntiTransRimShaderInOut.RimPowerId, this.currStr);
		}
	}

	// Token: 0x04000F79 RID: 3961
	public float str = 1f;

	// Token: 0x04000F7A RID: 3962
	public float fadeIn = 1f;

	// Token: 0x04000F7B RID: 3963
	public float stay = 1f;

	// Token: 0x04000F7C RID: 3964
	public float fadeOut = 1f;

	// Token: 0x04000F7D RID: 3965
	private float timeGoes;

	// Token: 0x04000F7E RID: 3966
	private float currStr;

	// Token: 0x04000F7F RID: 3967
	private static readonly int RimPowerId = Shader.PropertyToID("_RimPower");

	// Token: 0x04000F80 RID: 3968
	private Renderer r;
}
