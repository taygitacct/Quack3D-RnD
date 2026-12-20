using System;
using UnityEngine;

// Token: 0x0200000A RID: 10
[RequireComponent(typeof(Camera))]
public class ApplyMaterialPostFx : MonoBehaviour
{
	// Token: 0x06000031 RID: 49 RVA: 0x0000451D File Offset: 0x0000271D
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.mat.SetTexture("_SecondTex", this.secondTex);
		Graphics.Blit(source, destination, this.mat, 0);
	}

	// Token: 0x04000022 RID: 34
	public Material mat;

	// Token: 0x04000023 RID: 35
	public Texture secondTex;
}
