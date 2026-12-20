using System;
using UnityEngine;

// Token: 0x020002B8 RID: 696
public class SM_TransRimShaderInOut : MonoBehaviour
{
	// Token: 0x06001535 RID: 5429 RVA: 0x00080A3D File Offset: 0x0007EC3D
	public void Start()
	{
		this.r = base.GetComponent<Renderer>();
		if (this.r != null)
		{
			RendererPropertyBlock.SetFloat(this.r, 0, SM_TransRimShaderInOut.AllPowerId, this.currStr);
		}
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x00080A70 File Offset: 0x0007EC70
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
			RendererPropertyBlock.SetFloat(this.r, 0, SM_TransRimShaderInOut.AllPowerId, this.currStr);
		}
	}

	// Token: 0x04000F87 RID: 3975
	public float str = 1f;

	// Token: 0x04000F88 RID: 3976
	public float fadeIn = 1f;

	// Token: 0x04000F89 RID: 3977
	public float stay = 1f;

	// Token: 0x04000F8A RID: 3978
	public float fadeOut = 1f;

	// Token: 0x04000F8B RID: 3979
	private float timeGoes;

	// Token: 0x04000F8C RID: 3980
	private float currStr;

	// Token: 0x04000F8D RID: 3981
	private static readonly int AllPowerId = Shader.PropertyToID("_AllPower");

	// Token: 0x04000F8E RID: 3982
	private Renderer r;
}
