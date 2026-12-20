using System;
using UnityEngine;

// Token: 0x020002A7 RID: 679
public class AE_Water_Animation : MonoBehaviour
{
	// Token: 0x060014D7 RID: 5335 RVA: 0x0007DE70 File Offset: 0x0007C070
	private void Start()
	{
		this.rend = base.GetComponent<Renderer>();
		Material material = this.rend ? this.rend.sharedMaterial : null;
		if (!material)
		{
			base.enabled = false;
			return;
		}
		this.waveSpeed = material.GetVector("_WaveSpeed");
		this.waveScale = material.GetFloat("_WaveScale");
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x0007DED8 File Offset: 0x0007C0D8
	private void Update()
	{
		if (!this.rend.isVisible)
		{
			return;
		}
		float num = Time.time / 20f;
		Vector4 vector = this.waveSpeed * (num * this.waveScale);
		Vector4 value = new Vector4(Mathf.Repeat(vector.x, this.waveSpeed.x), Mathf.Repeat(vector.y, this.waveSpeed.y), Mathf.Repeat(vector.z, this.waveSpeed.z), Mathf.Repeat(vector.w, this.waveSpeed.w));
		RendererPropertyBlock.SetVector(this.rend, 0, AE_Water_Animation.WaveOffsetId, value);
	}

	// Token: 0x04000EFD RID: 3837
	private static readonly int WaveOffsetId = Shader.PropertyToID("_WaveOffset");

	// Token: 0x04000EFE RID: 3838
	private Renderer rend;

	// Token: 0x04000EFF RID: 3839
	private Vector4 waveSpeed;

	// Token: 0x04000F00 RID: 3840
	private float waveScale;
}
