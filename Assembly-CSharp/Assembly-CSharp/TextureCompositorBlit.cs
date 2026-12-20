using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200071E RID: 1822
public class TextureCompositorBlit : TextureCompositor
{
	// Token: 0x060034AC RID: 13484 RVA: 0x00171AD6 File Offset: 0x0016FCD6
	public void Start()
	{
	}

	// Token: 0x060034AD RID: 13485 RVA: 0x00171AD8 File Offset: 0x0016FCD8
	public override IEnumerator FinalizeJob(CompositorRequest cr)
	{
		Debug.Log("FinalizeJob");
		yield return new WaitForEndOfFrame();
		RenderTexture renderTexture6;
		RenderTexture renderTexture5;
		RenderTexture renderTexture4;
		RenderTexture renderTexture3;
		RenderTexture renderTexture2;
		RenderTexture renderTexture = renderTexture2 = (renderTexture3 = (renderTexture4 = (renderTexture5 = (renderTexture6 = null))));
		if (cr.hairTex != null)
		{
			renderTexture3 = RenderTexture.GetTemporary(cr.tex.width, cr.tex.height, 0, RenderTextureFormat.ARGB32);
		}
		if (cr.skinTex != null)
		{
			renderTexture6 = RenderTexture.GetTemporary(cr.tex.width, cr.tex.height, 0, RenderTextureFormat.ARGB32);
		}
		for (int i = 0; i < cr.tasks.Count; i++)
		{
			if (!(cr.tex == null))
			{
				renderTexture = RenderTexture.GetTemporary(cr.tex.width, cr.tex.height, 0, RenderTextureFormat.ARGB32);
				Material material = null;
				if (cr.armorMaskTex != null)
				{
					renderTexture5 = RenderTexture.GetTemporary(cr.tex.width, cr.tex.height, 0, RenderTextureFormat.ARGB32);
					material = UnityEngine.Object.Instantiate<Material>(this.rMatArmorMask);
				}
				CompositorTask compositorTask = cr.tasks[i];
				if (compositorTask is CompositorTaskSkin)
				{
					CompositorTaskSkin compositorTaskSkin = (CompositorTaskSkin)compositorTask;
					if (cr.hairTex == null)
					{
						Material material2 = UnityEngine.Object.Instantiate<Material>(this.rMatSkin);
						material2.SetColor("_AColor", compositorTaskSkin.ColorA);
						material2.SetColor("_BColor", compositorTaskSkin.ColorB);
						Graphics.Blit(compositorTaskSkin.TextureBase, renderTexture, material2);
						UnityEngine.Object.Destroy(material2);
					}
					else
					{
						Graphics.Blit(compositorTaskSkin.TextureBase, renderTexture6);
						this.applyToTexture(renderTexture6, cr.skinTex);
						Material material3 = UnityEngine.Object.Instantiate<Material>(this.rMatInitialize);
						Graphics.Blit(renderTexture4, renderTexture5, material3);
						UnityEngine.Object.Destroy(material3);
					}
				}
				else if (compositorTask is CompositorTaskColorMask)
				{
					CompositorTaskColorMask compositorTaskColorMask = (CompositorTaskColorMask)compositorTask;
					Material material4 = UnityEngine.Object.Instantiate<Material>(this.rMatArmor);
					if (compositorTask.IsRawGrayscale)
					{
						material4.SetFloat("_SetGrayscale", 1f);
					}
					material4.SetTexture("_ArmorTex", compositorTaskColorMask.TextureBase);
					material4.SetTexture("_CMTex", compositorTaskColorMask.TextureCM);
					material4.SetColor("_RColor", compositorTaskColorMask.ColorR);
					material4.SetColor("_GColor", compositorTaskColorMask.ColorG);
					material4.SetColor("_BColor", compositorTaskColorMask.ColorB);
					material4.SetFloat("_BlendModeR", (float)compositorTaskColorMask.BlendModeR);
					material4.SetFloat("_BlendModeG", (float)compositorTaskColorMask.BlendModeG);
					material4.SetFloat("_BlendModeB", (float)compositorTaskColorMask.BlendModeB);
					material4.SetVector("_Rect", new Vector4((float)compositorTask.Rect.x / 1024f, (float)compositorTask.Rect.y / 1024f, 1024f / (float)compositorTask.Rect.width, 1024f / (float)compositorTask.Rect.height));
					Graphics.Blit(renderTexture2, renderTexture, material4);
					UnityEngine.Object.Destroy(material4);
					if (cr.armorMaskTex != null)
					{
						material.SetTexture("_BlendTex", compositorTaskColorMask.TextureBase);
						material.SetVector("_Rect", new Vector4((float)compositorTask.Rect.x / 1024f, (float)compositorTask.Rect.y / 1024f, 1024f / (float)compositorTask.Rect.width, 1024f / (float)compositorTask.Rect.height));
						Graphics.Blit(renderTexture4, renderTexture5, material);
					}
				}
				else if (compositorTask is CompositorTaskPartialColorMask)
				{
					CompositorTaskPartialColorMask compositorTaskPartialColorMask = (CompositorTaskPartialColorMask)compositorTask;
					Material material5 = UnityEngine.Object.Instantiate<Material>(this.rMatCMPartial);
					if (compositorTask.IsRawGrayscale)
					{
						material5.SetInt("_SetGrayscale", 1);
					}
					if (compositorTaskPartialColorMask.BlackUntinted)
					{
						material5.SetFloat("_BlackUntinted", 1f);
					}
					material5.SetTexture("_DTex", compositorTaskPartialColorMask.TextureBase);
					material5.SetTexture("_CTex", compositorTaskPartialColorMask.TextureDiffuse);
					material5.SetTexture("_CMTex", compositorTaskPartialColorMask.TextureCM);
					material5.SetColor("_RColor", compositorTaskPartialColorMask.ColorR);
					material5.SetColor("_GColor", compositorTaskPartialColorMask.ColorG);
					material5.SetColor("_BColor", compositorTaskPartialColorMask.ColorB);
					material5.SetFloat("_BlendModeR", (float)compositorTaskPartialColorMask.BlendModeR);
					material5.SetFloat("_BlendModeG", (float)compositorTaskPartialColorMask.BlendModeG);
					material5.SetFloat("_BlendModeB", (float)compositorTaskPartialColorMask.BlendModeB);
					material5.SetVector("_Rect", new Vector4((float)compositorTask.Rect.x / 1024f, (float)compositorTask.Rect.y / 1024f, 1024f / (float)compositorTask.Rect.width, 1024f / (float)compositorTask.Rect.height));
					Graphics.Blit(renderTexture2, renderTexture, material5);
					UnityEngine.Object.Destroy(material5);
					if (cr.armorMaskTex != null)
					{
						material.SetTexture("_BlendTex", compositorTaskPartialColorMask.TextureBase);
						material.SetVector("_Rect", new Vector4((float)compositorTask.Rect.x / 1024f, (float)compositorTask.Rect.y / 1024f, 1024f / (float)compositorTask.Rect.width, 1024f / (float)compositorTask.Rect.height));
						Graphics.Blit(renderTexture4, renderTexture5, material);
					}
				}
				else if (compositorTask is CompositorTaskDiffuse)
				{
					CompositorTaskDiffuse compositorTaskDiffuse = (CompositorTaskDiffuse)compositorTask;
					Material material6 = UnityEngine.Object.Instantiate<Material>(this.rMatDiffuse);
					if (compositorTask.IsRawGrayscale)
					{
						material6.SetInt("_SetGrayscale", 1);
					}
					material6.SetTexture("_CMTex", compositorTaskDiffuse.TextureCM);
					material6.SetTexture("_DTex", compositorTaskDiffuse.TextureBase);
					material6.SetVector("_Rect", new Vector4((float)compositorTask.Rect.x / 1024f, (float)compositorTask.Rect.y / 1024f, 1024f / (float)compositorTask.Rect.width, 1024f / (float)compositorTask.Rect.height));
					Graphics.Blit(renderTexture2, renderTexture, material6);
					UnityEngine.Object.Destroy(material6);
					if (cr.armorMaskTex != null)
					{
						material.SetTexture("_BlendTex", compositorTaskDiffuse.TextureBase);
						material.SetVector("_Rect", new Vector4((float)compositorTask.Rect.x / 1024f, (float)compositorTask.Rect.y / 1024f, 1024f / (float)compositorTask.Rect.width, 1024f / (float)compositorTask.Rect.height));
						Graphics.Blit(renderTexture4, renderTexture5, material);
					}
				}
				else if (compositorTask is CompositorTaskColorTint)
				{
					CompositorTaskColorTint compositorTaskColorTint = (CompositorTaskColorTint)compositorTask;
					Material material7 = UnityEngine.Object.Instantiate<Material>(this.rMatAlpha);
					for (int j = 0; j < compositorTaskColorTint.Textures.Count; j++)
					{
						if (cr.hairTex == null)
						{
							material7.SetColor("_Color" + j.ToString(), compositorTaskColorTint.Colors[j]);
						}
						else
						{
							material7.SetColor("_Color" + j.ToString(), Color.white);
							material7.SetFloat("_AlphaMix", 1f);
						}
						material7.SetTexture("_BlendTex" + j.ToString(), compositorTaskColorTint.Textures[j]);
						Rectangle rectangle = compositorTaskColorTint.Rectangles[j];
						material7.SetVector("_Rect" + j.ToString(), new Vector4((float)rectangle.x / 1024f, (float)rectangle.y / 1024f, 1024f / (float)rectangle.width, 1024f / (float)rectangle.height));
					}
					if (cr.hairTex != null)
					{
						Graphics.Blit(null, renderTexture3, material7);
						Graphics.Blit(renderTexture2, renderTexture);
					}
					else
					{
						Graphics.Blit(renderTexture2, renderTexture, material7);
					}
					UnityEngine.Object.Destroy(material7);
					if (cr.armorMaskTex != null)
					{
						Graphics.Blit(renderTexture4, renderTexture5);
					}
				}
				else
				{
					Material material8 = UnityEngine.Object.Instantiate<Material>(this.rMatAlpha);
					if (compositorTask.IsRawGrayscale)
					{
						material8.SetInt("_SetGrayscale", 1);
					}
					material8.SetTexture("_BlendTex0", compositorTask.TextureBase);
					material8.SetVector("_Rect0", new Vector4((float)compositorTask.Rect.x / 1024f, (float)compositorTask.Rect.y / 1024f, 1024f / (float)compositorTask.Rect.width, 1024f / (float)compositorTask.Rect.height));
					Graphics.Blit(renderTexture2, renderTexture, material8);
					UnityEngine.Object.Destroy(material8);
					if (cr.armorMaskTex != null)
					{
						material.SetTexture("_BlendTex", compositorTask.TextureBase);
						material.SetVector("_Rect", new Vector4((float)compositorTask.Rect.x / 1024f, (float)compositorTask.Rect.y / 1024f, 1024f / (float)compositorTask.Rect.width, 1024f / (float)compositorTask.Rect.height));
						Graphics.Blit(renderTexture4, renderTexture5);
					}
				}
				if (material != null)
				{
					UnityEngine.Object.Destroy(material);
				}
				if (renderTexture2 != null)
				{
					RenderTexture.ReleaseTemporary(renderTexture2);
				}
				if (renderTexture4 != null)
				{
					RenderTexture.ReleaseTemporary(renderTexture4);
				}
				renderTexture2 = renderTexture;
				renderTexture4 = renderTexture5;
			}
		}
		if (cr.hairTex != null)
		{
			this.applyToTexture(renderTexture3, cr.hairTex);
			RenderTexture.ReleaseTemporary(renderTexture3);
		}
		if (cr.armorMaskTex != null)
		{
			this.applyToTexture(renderTexture5, cr.armorMaskTex);
			RenderTexture.ReleaseTemporary(renderTexture5);
		}
		if (cr.tex != null)
		{
			this.applyToTexture(renderTexture, cr.tex);
			RenderTexture.ReleaseTemporary(renderTexture);
			cr.OnComplete();
			cr.tasks.Clear();
		}
		yield break;
	}

	// Token: 0x060034AE RID: 13486 RVA: 0x00171AF0 File Offset: 0x0016FCF0
	private void applyToTexture(RenderTexture src, Texture dest)
	{
		RenderTexture renderTexture = dest as RenderTexture;
		if (renderTexture != null)
		{
			Graphics.Blit(src, renderTexture);
			return;
		}
		Texture2D texture2D = dest as Texture2D;
		if (texture2D != null)
		{
			RenderTexture.active = src;
			texture2D.ReadPixels(new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), 0, 0, false);
			texture2D.Apply();
		}
	}

	// Token: 0x04003275 RID: 12917
	public Material rMatSkin;

	// Token: 0x04003276 RID: 12918
	public Material rMatArmor;

	// Token: 0x04003277 RID: 12919
	public Material rMatAlpha;

	// Token: 0x04003278 RID: 12920
	public Material rMatDiffuse;

	// Token: 0x04003279 RID: 12921
	public Material rMatCMPartial;

	// Token: 0x0400327A RID: 12922
	public Material rMatArmorMask;

	// Token: 0x0400327B RID: 12923
	public Material rMatInitialize;
}
