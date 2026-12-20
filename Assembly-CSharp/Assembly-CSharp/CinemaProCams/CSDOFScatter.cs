using System;
using UnityEngine;

namespace CinemaProCams
{
	// Token: 0x0200084C RID: 2124
	public class CSDOFScatter : CSPostEffectsBase
	{
		// Token: 0x06003A41 RID: 14913 RVA: 0x0018F35C File Offset: 0x0018D55C
		protected override bool CheckResources()
		{
			base.CheckSupport(true);
			this.dofHdrMaterial = base.CheckShaderAndCreateMaterial(this.dofHdrShader, this.dofHdrMaterial);
			if (this.supportDX11 && this.blurType == CSDOFScatter.CSBlurType.DX11)
			{
				this.dx11bokehMaterial = base.CheckShaderAndCreateMaterial(this.dx11BokehShader, this.dx11bokehMaterial);
				this.CreateComputeResources();
			}
			if (!this.isSupported)
			{
				base.ReportAutoDisable();
			}
			return this.isSupported;
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x0018F3CC File Offset: 0x0018D5CC
		private void OnEnable()
		{
			Camera component = base.GetComponent<Camera>();
			if (component != null)
			{
				component.depthTextureMode |= DepthTextureMode.Depth;
			}
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x0018F3F8 File Offset: 0x0018D5F8
		private void OnDisable()
		{
			this.ReleaseComputeResources();
			if (this.dofHdrMaterial)
			{
				UnityEngine.Object.DestroyImmediate(this.dofHdrMaterial);
			}
			this.dofHdrMaterial = null;
			if (this.dx11bokehMaterial)
			{
				UnityEngine.Object.DestroyImmediate(this.dx11bokehMaterial);
			}
			this.dx11bokehMaterial = null;
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x0018F449 File Offset: 0x0018D649
		private void ReleaseComputeResources()
		{
			if (this.cbDrawArgs != null)
			{
				this.cbDrawArgs.Release();
			}
			this.cbDrawArgs = null;
			if (this.cbPoints != null)
			{
				this.cbPoints.Release();
			}
			this.cbPoints = null;
		}

		// Token: 0x06003A45 RID: 14917 RVA: 0x0018F480 File Offset: 0x0018D680
		private void CreateComputeResources()
		{
			if (this.cbDrawArgs == null)
			{
				this.cbDrawArgs = new ComputeBuffer(1, 16, ComputeBufferType.DrawIndirect);
				int[] data = new int[]
				{
					0,
					1,
					0,
					0
				};
				this.cbDrawArgs.SetData(data);
			}
			if (this.cbPoints == null)
			{
				this.cbPoints = new ComputeBuffer(90000, 28, ComputeBufferType.Append);
			}
		}

		// Token: 0x06003A46 RID: 14918 RVA: 0x0018F4E8 File Offset: 0x0018D6E8
		private float FocalDistance01(float worldDist)
		{
			Camera component = base.GetComponent<Camera>();
			return component.WorldToViewportPoint((worldDist - component.nearClipPlane) * component.transform.forward + component.transform.position).z / (component.farClipPlane - component.nearClipPlane);
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x0018F540 File Offset: 0x0018D740
		private void WriteCoc(RenderTexture fromTo, RenderTexture temp1, RenderTexture temp2, bool fgDilate)
		{
			this.dofHdrMaterial.SetTexture("_FgOverlap", null);
			if (this.nearBlur && fgDilate)
			{
				Graphics.Blit(fromTo, temp2, this.dofHdrMaterial, 4);
				float num = this.internalBlurWidth * this.foregroundOverlap;
				this.dofHdrMaterial.SetVector("_Offsets", new Vector4(0f, num, 0f, num));
				Graphics.Blit(temp2, temp1, this.dofHdrMaterial, 2);
				this.dofHdrMaterial.SetVector("_Offsets", new Vector4(num, 0f, 0f, num));
				Graphics.Blit(temp1, temp2, this.dofHdrMaterial, 2);
				this.dofHdrMaterial.SetTexture("_FgOverlap", temp2);
				Graphics.Blit(fromTo, fromTo, this.dofHdrMaterial, 13);
				return;
			}
			Graphics.Blit(fromTo, fromTo, this.dofHdrMaterial, 0);
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x0018F618 File Offset: 0x0018D818
		private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
			if (!this.CheckResources())
			{
				Graphics.Blit(source, destination);
				return;
			}
			if (this.aperture < 0f)
			{
				this.aperture = 0f;
			}
			if (this.maxBlurSize < 0.1f)
			{
				this.maxBlurSize = 0.1f;
			}
			this.focalSize = Mathf.Clamp(this.focalSize, 0f, 2f);
			this.internalBlurWidth = Mathf.Max(this.maxBlurSize, 0f);
			Camera component = base.GetComponent<Camera>();
			this.focalDistance01 = (this.focalTransform ? (component.WorldToViewportPoint(this.focalTransform.position).z / component.farClipPlane) : this.FocalDistance01(this.focalLength));
			this.dofHdrMaterial.SetVector("_CurveParams", new Vector4(1f, this.focalSize, this.aperture / 10f, this.focalDistance01));
			RenderTexture renderTexture = null;
			float num = this.internalBlurWidth * this.foregroundOverlap;
			RenderTexture temporary;
			if (this.visualizeFocus)
			{
				temporary = RenderTexture.GetTemporary(source.width >> 1, source.height >> 1, 0, source.format);
				renderTexture = RenderTexture.GetTemporary(source.width >> 1, source.height >> 1, 0, source.format);
				this.WriteCoc(source, temporary, renderTexture, true);
				Graphics.Blit(source, destination, this.dofHdrMaterial, 16);
			}
			else if (this.blurType == CSDOFScatter.CSBlurType.DX11 && this.dx11bokehMaterial)
			{
				if (this.highResolution)
				{
					this.internalBlurWidth = ((this.internalBlurWidth < 0.1f) ? 0.1f : this.internalBlurWidth);
					num = this.internalBlurWidth * this.foregroundOverlap;
					temporary = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
					RenderTexture temporary2 = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
					this.WriteCoc(source, null, null, false);
					RenderTexture temporary3 = RenderTexture.GetTemporary(source.width >> 1, source.height >> 1, 0, source.format);
					RenderTexture temporary4 = RenderTexture.GetTemporary(source.width >> 1, source.height >> 1, 0, source.format);
					Graphics.Blit(source, temporary3, this.dofHdrMaterial, 15);
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(0f, 1.5f, 0f, 1.5f));
					Graphics.Blit(temporary3, temporary4, this.dofHdrMaterial, 19);
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(1.5f, 0f, 0f, 1.5f));
					Graphics.Blit(temporary4, temporary3, this.dofHdrMaterial, 19);
					if (this.nearBlur)
					{
						Graphics.Blit(source, temporary4, this.dofHdrMaterial, 4);
					}
					this.dx11bokehMaterial.SetTexture("_BlurredColor", temporary3);
					this.dx11bokehMaterial.SetFloat("_SpawnHeuristic", this.dx11SpawnHeuristic);
					this.dx11bokehMaterial.SetVector("_BokehParams", new Vector4(this.dx11BokehScale, this.dx11BokehIntensity, Mathf.Clamp(this.dx11BokehThreshhold, 0.005f, 4f), this.internalBlurWidth));
					this.dx11bokehMaterial.SetTexture("_FgCocMask", this.nearBlur ? temporary4 : null);
					Graphics.SetRandomWriteTarget(1, this.cbPoints);
					Graphics.Blit(source, temporary, this.dx11bokehMaterial, 0);
					Graphics.ClearRandomWriteTargets();
					if (this.nearBlur)
					{
						this.dofHdrMaterial.SetVector("_Offsets", new Vector4(0f, num, 0f, num));
						Graphics.Blit(temporary4, temporary3, this.dofHdrMaterial, 2);
						this.dofHdrMaterial.SetVector("_Offsets", new Vector4(num, 0f, 0f, num));
						Graphics.Blit(temporary3, temporary4, this.dofHdrMaterial, 2);
						Graphics.Blit(temporary4, temporary, this.dofHdrMaterial, 3);
					}
					Graphics.Blit(temporary, temporary2, this.dofHdrMaterial, 20);
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(this.internalBlurWidth, 0f, 0f, this.internalBlurWidth));
					Graphics.Blit(temporary, source, this.dofHdrMaterial, 5);
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(0f, this.internalBlurWidth, 0f, this.internalBlurWidth));
					Graphics.Blit(source, temporary2, this.dofHdrMaterial, 21);
					Graphics.SetRenderTarget(temporary2);
					ComputeBuffer.CopyCount(this.cbPoints, this.cbDrawArgs, 0);
					this.dx11bokehMaterial.SetBuffer("pointBuffer", this.cbPoints);
					this.dx11bokehMaterial.SetTexture("_MainTex", this.dx11BokehTexture);
					this.dx11bokehMaterial.SetVector("_Screen", new Vector3(1f / (1f * (float)source.width), 1f / (1f * (float)source.height), this.internalBlurWidth));
					this.dx11bokehMaterial.SetPass(2);
					Graphics.DrawProceduralIndirectNow(MeshTopology.Points, this.cbDrawArgs, 0);
					Graphics.Blit(temporary2, destination);
					RenderTexture.ReleaseTemporary(temporary2);
					RenderTexture.ReleaseTemporary(temporary3);
					RenderTexture.ReleaseTemporary(temporary4);
				}
				else
				{
					temporary = RenderTexture.GetTemporary(source.width >> 1, source.height >> 1, 0, source.format);
					renderTexture = RenderTexture.GetTemporary(source.width >> 1, source.height >> 1, 0, source.format);
					num = this.internalBlurWidth * this.foregroundOverlap;
					this.WriteCoc(source, null, null, false);
					source.filterMode = FilterMode.Bilinear;
					Graphics.Blit(source, temporary, this.dofHdrMaterial, 6);
					RenderTexture temporary3 = RenderTexture.GetTemporary(temporary.width >> 1, temporary.height >> 1, 0, temporary.format);
					RenderTexture temporary4 = RenderTexture.GetTemporary(temporary.width >> 1, temporary.height >> 1, 0, temporary.format);
					Graphics.Blit(temporary, temporary3, this.dofHdrMaterial, 15);
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(0f, 1.5f, 0f, 1.5f));
					Graphics.Blit(temporary3, temporary4, this.dofHdrMaterial, 19);
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(1.5f, 0f, 0f, 1.5f));
					Graphics.Blit(temporary4, temporary3, this.dofHdrMaterial, 19);
					RenderTexture renderTexture2 = null;
					if (this.nearBlur)
					{
						renderTexture2 = RenderTexture.GetTemporary(source.width >> 1, source.height >> 1, 0, source.format);
						Graphics.Blit(source, renderTexture2, this.dofHdrMaterial, 4);
					}
					this.dx11bokehMaterial.SetTexture("_BlurredColor", temporary3);
					this.dx11bokehMaterial.SetFloat("_SpawnHeuristic", this.dx11SpawnHeuristic);
					this.dx11bokehMaterial.SetVector("_BokehParams", new Vector4(this.dx11BokehScale, this.dx11BokehIntensity, Mathf.Clamp(this.dx11BokehThreshhold, 0.005f, 4f), this.internalBlurWidth));
					this.dx11bokehMaterial.SetTexture("_FgCocMask", renderTexture2);
					Graphics.SetRandomWriteTarget(1, this.cbPoints);
					Graphics.Blit(temporary, renderTexture, this.dx11bokehMaterial, 0);
					Graphics.ClearRandomWriteTargets();
					RenderTexture.ReleaseTemporary(temporary3);
					RenderTexture.ReleaseTemporary(temporary4);
					if (this.nearBlur)
					{
						this.dofHdrMaterial.SetVector("_Offsets", new Vector4(0f, num, 0f, num));
						Graphics.Blit(renderTexture2, temporary, this.dofHdrMaterial, 2);
						this.dofHdrMaterial.SetVector("_Offsets", new Vector4(num, 0f, 0f, num));
						Graphics.Blit(temporary, renderTexture2, this.dofHdrMaterial, 2);
						Graphics.Blit(renderTexture2, renderTexture, this.dofHdrMaterial, 3);
					}
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(this.internalBlurWidth, 0f, 0f, this.internalBlurWidth));
					Graphics.Blit(renderTexture, temporary, this.dofHdrMaterial, 5);
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(0f, this.internalBlurWidth, 0f, this.internalBlurWidth));
					Graphics.Blit(temporary, renderTexture, this.dofHdrMaterial, 5);
					Graphics.SetRenderTarget(renderTexture);
					ComputeBuffer.CopyCount(this.cbPoints, this.cbDrawArgs, 0);
					this.dx11bokehMaterial.SetBuffer("pointBuffer", this.cbPoints);
					this.dx11bokehMaterial.SetTexture("_MainTex", this.dx11BokehTexture);
					this.dx11bokehMaterial.SetVector("_Screen", new Vector3(1f / (1f * (float)renderTexture.width), 1f / (1f * (float)renderTexture.height), this.internalBlurWidth));
					this.dx11bokehMaterial.SetPass(1);
					Graphics.DrawProceduralIndirectNow(MeshTopology.Points, this.cbDrawArgs, 0);
					this.dofHdrMaterial.SetTexture("_LowRez", renderTexture);
					this.dofHdrMaterial.SetTexture("_FgOverlap", renderTexture2);
					this.dofHdrMaterial.SetVector("_Offsets", 1f * (float)source.width / (1f * (float)renderTexture.width) * this.internalBlurWidth * Vector4.one);
					Graphics.Blit(source, destination, this.dofHdrMaterial, 9);
					if (renderTexture2)
					{
						RenderTexture.ReleaseTemporary(renderTexture2);
					}
				}
			}
			else
			{
				temporary = RenderTexture.GetTemporary(source.width >> 1, source.height >> 1, 0, source.format);
				renderTexture = RenderTexture.GetTemporary(source.width >> 1, source.height >> 1, 0, source.format);
				source.filterMode = FilterMode.Bilinear;
				if (this.highResolution)
				{
					this.internalBlurWidth *= 2f;
				}
				this.WriteCoc(source, temporary, renderTexture, true);
				int pass = (this.blurSampleCount == CSDOFScatter.CSBlurSampleCount.High || this.blurSampleCount == CSDOFScatter.CSBlurSampleCount.Medium) ? 17 : 11;
				if (this.highResolution)
				{
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(0f, this.internalBlurWidth, 0.025f, this.internalBlurWidth));
					Graphics.Blit(source, destination, this.dofHdrMaterial, pass);
				}
				else
				{
					this.dofHdrMaterial.SetVector("_Offsets", new Vector4(0f, this.internalBlurWidth, 0.1f, this.internalBlurWidth));
					Graphics.Blit(source, temporary, this.dofHdrMaterial, 6);
					Graphics.Blit(temporary, renderTexture, this.dofHdrMaterial, pass);
					this.dofHdrMaterial.SetTexture("_LowRez", renderTexture);
					this.dofHdrMaterial.SetTexture("_FgOverlap", null);
					this.dofHdrMaterial.SetVector("_Offsets", Vector4.one * (1f * (float)source.width / (1f * (float)renderTexture.width)) * this.internalBlurWidth);
					Graphics.Blit(source, destination, this.dofHdrMaterial, (this.blurSampleCount == CSDOFScatter.CSBlurSampleCount.High) ? 18 : 12);
				}
			}
			if (temporary)
			{
				RenderTexture.ReleaseTemporary(temporary);
			}
			if (renderTexture)
			{
				RenderTexture.ReleaseTemporary(renderTexture);
			}
		}

		// Token: 0x04003973 RID: 14707
		private bool visualizeFocus;

		// Token: 0x04003974 RID: 14708
		public float focalLength = 10f;

		// Token: 0x04003975 RID: 14709
		private float focalSize = 0.05f;

		// Token: 0x04003976 RID: 14710
		public float aperture = 11.5f;

		// Token: 0x04003977 RID: 14711
		private Transform focalTransform;

		// Token: 0x04003978 RID: 14712
		private float maxBlurSize = 2f;

		// Token: 0x04003979 RID: 14713
		private bool highResolution;

		// Token: 0x0400397A RID: 14714
		public CSDOFScatter.CSBlurType blurType;

		// Token: 0x0400397B RID: 14715
		public CSDOFScatter.CSBlurSampleCount blurSampleCount = CSDOFScatter.CSBlurSampleCount.High;

		// Token: 0x0400397C RID: 14716
		public bool nearBlur;

		// Token: 0x0400397D RID: 14717
		public float foregroundOverlap = 1f;

		// Token: 0x0400397E RID: 14718
		public Shader dofHdrShader;

		// Token: 0x0400397F RID: 14719
		private Material dofHdrMaterial;

		// Token: 0x04003980 RID: 14720
		public Shader dx11BokehShader;

		// Token: 0x04003981 RID: 14721
		private Material dx11bokehMaterial;

		// Token: 0x04003982 RID: 14722
		public float dx11BokehThreshhold = 0.5f;

		// Token: 0x04003983 RID: 14723
		public float dx11SpawnHeuristic = 0.0875f;

		// Token: 0x04003984 RID: 14724
		public Texture2D dx11BokehTexture;

		// Token: 0x04003985 RID: 14725
		public float dx11BokehScale = 1.2f;

		// Token: 0x04003986 RID: 14726
		public float dx11BokehIntensity = 2.5f;

		// Token: 0x04003987 RID: 14727
		private float focalDistance01 = 10f;

		// Token: 0x04003988 RID: 14728
		private ComputeBuffer cbDrawArgs;

		// Token: 0x04003989 RID: 14729
		private ComputeBuffer cbPoints;

		// Token: 0x0400398A RID: 14730
		private float internalBlurWidth = 1f;

		// Token: 0x02000E54 RID: 3668
		public enum CSBlurType
		{
			// Token: 0x04005479 RID: 21625
			DiscBlur,
			// Token: 0x0400547A RID: 21626
			DX11
		}

		// Token: 0x02000E55 RID: 3669
		public enum CSBlurSampleCount
		{
			// Token: 0x0400547C RID: 21628
			Low,
			// Token: 0x0400547D RID: 21629
			Medium,
			// Token: 0x0400547E RID: 21630
			High
		}
	}
}
