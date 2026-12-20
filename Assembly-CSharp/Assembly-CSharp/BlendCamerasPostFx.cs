using System;
using System.Linq;
using UnityEngine;

// Token: 0x02000014 RID: 20
[RequireComponent(typeof(Camera))]
public class BlendCamerasPostFx : MonoBehaviour
{
	// Token: 0x06000092 RID: 146 RVA: 0x00006854 File Offset: 0x00004A54
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!SelectionManager.Instance.GetSelection().Any<Transform>())
		{
			Graphics.Blit(source, destination);
			return;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0);
		this.cam.targetTexture = temporary;
		ApplyMaterialPostFx component = this.cam.GetComponent<ApplyMaterialPostFx>();
		component.secondTex = source;
		component.secondTex = Shader.GetGlobalTexture("_CameraDepthTexture");
		this.cam.Render();
		this.mat.SetTexture("_SecondTex", temporary);
		Graphics.Blit(source, destination, this.mat, 0);
		this.cam.targetTexture = null;
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x04000081 RID: 129
	public Material mat;

	// Token: 0x04000082 RID: 130
	public Camera cam;
}
