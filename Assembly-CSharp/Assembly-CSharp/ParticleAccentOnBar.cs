using System;
using UnityEngine;

// Token: 0x020005FC RID: 1532
public class ParticleAccentOnBar : MonoBehaviour
{
	// Token: 0x060026C8 RID: 9928 RVA: 0x000E4F88 File Offset: 0x000E3188
	public void ShowParticle()
	{
		ParticleSystem[] particleEmitter = this.ParticleEmitter;
		for (int i = 0; i < particleEmitter.Length; i++)
		{
			particleEmitter[i].Play();
		}
	}

	// Token: 0x060026C9 RID: 9929 RVA: 0x000E4FB4 File Offset: 0x000E31B4
	public void MoveParticle(float val, int barWidth, bool barGoesLeft)
	{
		this.particleXLocation = (float)(barWidth - 2) * val + 1f;
		if (barGoesLeft)
		{
			this.particleXLocation *= -1f;
		}
		base.transform.localPosition = new Vector3(this.particleXLocation, base.transform.localPosition.y, -100f);
	}

	// Token: 0x040024A9 RID: 9385
	public ParticleSystem[] ParticleEmitter;

	// Token: 0x040024AA RID: 9386
	private float particleXLocation;
}
