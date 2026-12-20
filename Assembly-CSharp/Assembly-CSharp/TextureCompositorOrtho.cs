using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200071F RID: 1823
public class TextureCompositorOrtho : TextureCompositor
{
	// Token: 0x060034B0 RID: 13488 RVA: 0x00171B53 File Offset: 0x0016FD53
	public void Start()
	{
		TextureCompositorOrtho.quadPool = new ObjectPool<GameObject>(this.rQuad, 0);
	}

	// Token: 0x060034B1 RID: 13489 RVA: 0x00171B66 File Offset: 0x0016FD66
	public override IEnumerator FinalizeJob(CompositorRequest cr)
	{
		Texture tex = cr.tex;
		if (tex != null)
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < cr.tasks.Count; i++)
			{
				CompositorTask compositorTask = cr.tasks[i];
				GameObject gameObject = TextureCompositorOrtho.quadPool.Get();
				gameObject.SetActive(true);
				gameObject.transform.parent = base.transform;
				gameObject.transform.localPosition = new Vector3((float)compositorTask.Rect.x, (float)compositorTask.Rect.y, (float)(-(float)i) * 0.1f);
				gameObject.transform.localScale = new Vector3((float)compositorTask.Rect.width, (float)compositorTask.Rect.height, 0f);
				gameObject.layer = base.gameObject.layer;
				list.Add(gameObject);
				if (compositorTask is CompositorTaskSkin)
				{
					CompositorTaskSkin compositorTaskSkin = (CompositorTaskSkin)compositorTask;
					Material material = UnityEngine.Object.Instantiate<Material>(this.rMatSkin);
					material.SetTexture("_MainTex", compositorTaskSkin.TextureBase);
					material.SetColor("_AColor", compositorTaskSkin.ColorA);
					material.SetColor("_BColor", compositorTaskSkin.ColorB);
					gameObject.GetComponent<Renderer>().sharedMaterial = material;
				}
				else if (compositorTask is CompositorTaskColorMask)
				{
					CompositorTaskColorMask compositorTaskColorMask = (CompositorTaskColorMask)compositorTask;
					Material material2 = UnityEngine.Object.Instantiate<Material>(this.rMatArmor);
					material2.SetTexture("_MainTex", compositorTaskColorMask.TextureBase);
					material2.SetTexture("_CMTex", compositorTaskColorMask.TextureCM);
					material2.SetColor("_RColor", compositorTaskColorMask.ColorR);
					material2.SetColor("_GColor", compositorTaskColorMask.ColorG);
					material2.SetColor("_BColor", compositorTaskColorMask.ColorB);
					material2.SetFloat("_BlendModeR", (float)compositorTaskColorMask.BlendModeR);
					material2.SetFloat("_BlendModeG", (float)compositorTaskColorMask.BlendModeG);
					material2.SetFloat("_BlendModeB", (float)compositorTaskColorMask.BlendModeB);
					if (compositorTask.IsRawGrayscale)
					{
						material2.SetInt("_SetGrayscale", 1);
					}
					gameObject.GetComponent<Renderer>().sharedMaterial = material2;
				}
				else if (compositorTask is CompositorTaskPartialColorMask)
				{
					CompositorTaskPartialColorMask compositorTaskPartialColorMask = (CompositorTaskPartialColorMask)compositorTask;
					Material material3 = UnityEngine.Object.Instantiate<Material>(this.rMatCMPartial);
					material3.SetTexture("_MainTex", compositorTaskPartialColorMask.TextureBase);
					material3.SetTexture("_CMTex", compositorTaskPartialColorMask.TextureCM);
					material3.SetTexture("_CTex", compositorTaskPartialColorMask.TextureDiffuse);
					material3.SetColor("_RColor", compositorTaskPartialColorMask.ColorR);
					material3.SetColor("_GColor", compositorTaskPartialColorMask.ColorG);
					material3.SetColor("_BColor", compositorTaskPartialColorMask.ColorB);
					material3.SetFloat("_BlendModeR", (float)compositorTaskPartialColorMask.BlendModeR);
					material3.SetFloat("_BlendModeG", (float)compositorTaskPartialColorMask.BlendModeG);
					material3.SetFloat("_BlendModeB", (float)compositorTaskPartialColorMask.BlendModeB);
					if (compositorTask.IsRawGrayscale)
					{
						material3.SetInt("_SetGrayscale", 1);
					}
					if (compositorTaskPartialColorMask.BlackUntinted)
					{
						material3.SetFloat("_BlackUntinted", 1f);
					}
					gameObject.GetComponent<Renderer>().sharedMaterial = material3;
				}
				else if (compositorTask is CompositorTaskDiffuse)
				{
					CompositorTaskDiffuse compositorTaskDiffuse = (CompositorTaskDiffuse)compositorTask;
					Material material4 = UnityEngine.Object.Instantiate<Material>(this.rMatDiffuse);
					material4.SetTexture("_CMTex", compositorTaskDiffuse.TextureCM);
					material4.SetTexture("_DTex", compositorTaskDiffuse.TextureBase);
					if (compositorTask.IsRawGrayscale)
					{
						material4.SetInt("_SetGrayscale", 1);
					}
					gameObject.GetComponent<Renderer>().sharedMaterial = material4;
				}
				else if (compositorTask is CompositorTaskColorTint)
				{
					CompositorTaskColorTint compositorTaskColorTint = (CompositorTaskColorTint)compositorTask;
					Material material5 = UnityEngine.Object.Instantiate<Material>(this.rMatAlpha);
					material5.SetTexture("_MainTex", compositorTaskColorTint.Textures[0]);
					material5.SetColor("_Color", compositorTaskColorTint.Colors[0]);
					if (compositorTask.IsRawGrayscale)
					{
						material5.SetInt("_SetGrayscale", 1);
					}
					gameObject.GetComponent<Renderer>().sharedMaterial = material5;
					for (int j = 1; j < compositorTaskColorTint.Textures.Count; j++)
					{
						material5 = UnityEngine.Object.Instantiate<Material>(this.rMatAlpha);
						Rectangle rectangle = compositorTaskColorTint.Rectangles[j];
						GameObject gameObject2 = TextureCompositorOrtho.quadPool.Get();
						gameObject2.SetActive(true);
						gameObject2.transform.parent = base.transform;
						gameObject2.transform.localPosition = new Vector3((float)rectangle.x, (float)rectangle.y, (float)(-(float)i) - (float)j * 0.1f);
						gameObject2.transform.localScale = new Vector3((float)rectangle.width, (float)rectangle.height, 0f);
						gameObject2.layer = base.gameObject.layer;
						list.Add(gameObject2);
						material5.SetTexture("_MainTex", compositorTaskColorTint.Textures[j]);
						material5.SetColor("_Color", compositorTaskColorTint.Colors[j]);
						gameObject2.GetComponent<Renderer>().sharedMaterial = material5;
					}
				}
				else
				{
					Material material6 = UnityEngine.Object.Instantiate<Material>(this.rMatAlpha);
					material6.SetTexture("_MainTex", compositorTask.TextureBase);
					if (compositorTask.IsRawGrayscale)
					{
						material6.SetInt("_SetGrayscale", 1);
					}
					gameObject.GetComponent<Renderer>().sharedMaterial = material6;
				}
			}
			base.transform.localScale = Vector3.one * ((float)tex.height / 1024f);
			this.cam.orthographicSize = (float)(tex.height / 2);
			if (tex is RenderTexture)
			{
				this.cam.targetTexture = (RenderTexture)tex;
				this.cam.Render();
			}
			else if (tex is Texture2D)
			{
				RenderTexture temporary = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32);
				this.cam.targetTexture = temporary;
				this.cam.Render();
				RenderTexture.active = temporary;
				((Texture2D)tex).ReadPixels(new Rect(0f, 0f, (float)tex.width, (float)tex.height), 0, 0, false);
				((Texture2D)tex).Apply();
				RenderTexture.ReleaseTemporary(temporary);
			}
			this.cam.targetTexture = null;
			foreach (GameObject gameObject3 in list)
			{
				UnityEngine.Object.Destroy(gameObject3.GetComponent<Renderer>().sharedMaterial);
				TextureCompositorOrtho.quadPool.Release(gameObject3);
			}
		}
		cr.OnComplete();
		cr.tasks.Clear();
		yield return null;
		yield break;
	}

	// Token: 0x0400327C RID: 12924
	public Material rMatSkin;

	// Token: 0x0400327D RID: 12925
	public Material rMatArmor;

	// Token: 0x0400327E RID: 12926
	public Material rMatAlpha;

	// Token: 0x0400327F RID: 12927
	public Material rMatDiffuse;

	// Token: 0x04003280 RID: 12928
	public Material rMatCMPartial;

	// Token: 0x04003281 RID: 12929
	public Camera cam;

	// Token: 0x04003282 RID: 12930
	public GameObject rQuad;

	// Token: 0x04003283 RID: 12931
	private static ObjectPool<GameObject> quadPool;
}
