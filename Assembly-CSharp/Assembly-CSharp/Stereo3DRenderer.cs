using System;
using UnityEngine;

// Token: 0x02000031 RID: 49
[ExecuteInEditMode]
public class Stereo3DRenderer : MonoBehaviour
{
	// Token: 0x0600015C RID: 348 RVA: 0x0000BAD6 File Offset: 0x00009CD6
	private void Start()
	{
		this._s3d = base.GetComponent<Stereo3D>();
	}

	// Token: 0x0600015D RID: 349 RVA: 0x0000BAE4 File Offset: 0x00009CE4
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		RenderTexture.active = destination;
		GL.PushMatrix();
		GL.LoadOrtho();
		StereoState state = this._s3d.State;
		if (state != StereoState.Interlace)
		{
			if (state != StereoState.ReversedInterlace)
			{
				if (state == StereoState.Anaglyph)
				{
					this._s3d.StereoMaterial.SetPass(1);
				}
			}
			else
			{
				this._s3d.StereoMaterial.SetPass(0);
			}
		}
		else
		{
			this._s3d.StereoMaterial.SetPass(0);
		}
		this.DrawQuad();
		GL.PopMatrix();
		RenderTexture.active = null;
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0000BB68 File Offset: 0x00009D68
	private void DrawQuad()
	{
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(0f, 0f, 0.1f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(1f, 0f, 0.1f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(1f, 1f, 0.1f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(0f, 1f, 0.1f);
		GL.End();
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0000BC0C File Offset: 0x00009E0C
	private Matrix4x4 PerspectiveOffCenter(float left, float right, float bottom, float top, float near, float far)
	{
		Matrix4x4 result = default(Matrix4x4);
		float value = 2f * near / (right - left);
		float value2 = 2f * near / (top - bottom);
		float value3 = (right + left) / (right - left);
		float value4 = (top + bottom) / (top - bottom);
		float value5 = -(far + near) / (far - near);
		float value6 = -(2f * far * near) / (far - near);
		float value7 = 1f;
		result[0, 0] = value;
		result[0, 1] = 0f;
		result[0, 2] = value3;
		result[0, 3] = 0f;
		result[1, 0] = 0f;
		result[1, 1] = value2;
		result[1, 2] = value4;
		result[1, 3] = 0f;
		result[2, 0] = 0f;
		result[2, 1] = 0f;
		result[2, 2] = value5;
		result[2, 3] = value6;
		result[3, 0] = 0f;
		result[3, 1] = 0f;
		result[3, 2] = value7;
		result[3, 3] = 0f;
		return result;
	}

	// Token: 0x06000160 RID: 352 RVA: 0x0000BD44 File Offset: 0x00009F44
	private Matrix4x4 ProjectionMatrix(bool isLeftCam)
	{
		float aspect = this._s3d.CB.NodalCamera.aspect;
		Camera nodalCamera = this._s3d.CB.NodalCamera;
		float num = nodalCamera.fieldOfView / 180f * 3.1415927f;
		float num2 = aspect;
		float num3 = nodalCamera.nearClipPlane * Mathf.Tan(num * 0.5f);
		float num4 = nodalCamera.nearClipPlane / (this._s3d.Convergence + nodalCamera.nearClipPlane);
		float left;
		float right;
		if (isLeftCam)
		{
			left = -num2 * num3 + this._s3d.Interaxial / 2f * num4;
			right = num2 * num3 + this._s3d.Interaxial / 2f * num4;
		}
		else
		{
			left = -num2 * num3 - this._s3d.Interaxial / 2f * num4;
			right = num2 * num3 - this._s3d.Interaxial / 2f * num4;
		}
		return this.PerspectiveOffCenter(left, right, -num3, num3, nodalCamera.nearClipPlane, nodalCamera.farClipPlane);
	}

	// Token: 0x0400012F RID: 303
	private Stereo3D _s3d;

	// Token: 0x04000130 RID: 304
	private Material _stereoMaterial;
}
