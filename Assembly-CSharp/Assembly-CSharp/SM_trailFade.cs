using System;
using UnityEngine;

// Token: 0x020002C9 RID: 713
public class SM_trailFade : MonoBehaviour
{
	// Token: 0x0600156A RID: 5482 RVA: 0x00081F80 File Offset: 0x00080180
	public void Start()
	{
		RendererPropertyBlock.SetColor(this.thisTrail, 0, SM_trailFade.TintColorId, new Color(0.5f, 0.5f, 0.5f, 1f));
		if ((double)this.fadeInTime < 0.01)
		{
			this.fadeInTime = 0.01f;
		}
		this.percent = this.timeElapsed / this.fadeInTime;
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x00081FE8 File Offset: 0x000801E8
	public void Update()
	{
		this.timeElapsed += Time.deltaTime;
		bool isVisible = this.thisTrail.isVisible;
		if (this.timeElapsed <= this.fadeInTime)
		{
			this.percent = this.timeElapsed / this.fadeInTime;
			if (isVisible)
			{
				RendererPropertyBlock.SetColor(this.thisTrail, 0, SM_trailFade.TintColorId, new Color(0.5f, 0.5f, 0.5f, this.percent));
			}
		}
		if (this.timeElapsed > this.fadeInTime && this.timeElapsed < this.fadeInTime + this.stayTime && isVisible)
		{
			RendererPropertyBlock.SetColor(this.thisTrail, 0, SM_trailFade.TintColorId, new Color(0.5f, 0.5f, 0.5f, 1f));
		}
		if (this.timeElapsed >= this.fadeInTime + this.stayTime && this.timeElapsed < this.fadeInTime + this.stayTime + this.fadeOutTime)
		{
			this.timeElapsedLast += Time.deltaTime;
			this.percent = 1f - this.timeElapsedLast / this.fadeOutTime;
			if (isVisible)
			{
				RendererPropertyBlock.SetColor(this.thisTrail, 0, SM_trailFade.TintColorId, new Color(0.5f, 0.5f, 0.5f, this.percent));
			}
		}
	}

	// Token: 0x04000FFF RID: 4095
	public float fadeInTime = 0.1f;

	// Token: 0x04001000 RID: 4096
	public float stayTime = 1f;

	// Token: 0x04001001 RID: 4097
	public float fadeOutTime = 0.7f;

	// Token: 0x04001002 RID: 4098
	public TrailRenderer thisTrail;

	// Token: 0x04001003 RID: 4099
	private float timeElapsed;

	// Token: 0x04001004 RID: 4100
	private float timeElapsedLast;

	// Token: 0x04001005 RID: 4101
	private float percent;

	// Token: 0x04001006 RID: 4102
	private static readonly int TintColorId = Shader.PropertyToID("_TintColor");
}
