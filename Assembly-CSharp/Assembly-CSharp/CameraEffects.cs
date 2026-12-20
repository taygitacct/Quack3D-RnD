using System;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

// Token: 0x02000272 RID: 626
public class CameraEffects : MonoBehaviour
{
	// Token: 0x060010FF RID: 4351 RVA: 0x000636E4 File Offset: 0x000618E4
	public void Start()
	{
		this.SetDoF(SettingsManager.UseDepthOfField && this.focusTransform != null);
		this.SetBloom(SettingsManager.UseBloom);
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x00063718 File Offset: 0x00061918
	public void SetDoF(bool value)
	{
		if (value)
		{
			if (this.dof == null)
			{
				this.dof = base.gameObject.AddComponent<DepthOfField>();
				this.dof.focalSize = 0.2f;
				this.dof.aperture = 0.3f;
				this.dof.highResolution = true;
				this.dof.dofHdrShader = Shader.Find("Hidden/Dof/DepthOfFieldHdr");
			}
			this.dof.focalTransform = this.focusTransform;
			return;
		}
		if (this.dof != null)
		{
			UnityEngine.Object.Destroy(this.dof);
		}
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x000637B4 File Offset: 0x000619B4
	public void SetBloom(bool value)
	{
		if (value)
		{
			if (this.bloom == null)
			{
				this.bloom = base.gameObject.AddComponent<BloomOptimized>();
				this.bloom.intensity = 0.4f;
				this.bloom.fastBloomShader = Shader.Find("Hidden/FastBloom");
				return;
			}
		}
		else if (this.bloom != null)
		{
			UnityEngine.Object.Destroy(this.bloom);
		}
	}

	// Token: 0x04000C9C RID: 3228
	private DepthOfField dof;

	// Token: 0x04000C9D RID: 3229
	private BloomOptimized bloom;

	// Token: 0x04000C9E RID: 3230
	public Transform focusTransform;
}
