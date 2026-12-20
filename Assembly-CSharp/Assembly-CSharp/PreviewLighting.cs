using System;
using UnityEngine;

// Token: 0x020005FF RID: 1535
public sealed class PreviewLighting
{
	// Token: 0x060026D1 RID: 9937 RVA: 0x000E51A4 File Offset: 0x000E33A4
	public void Tick(GameObject root)
	{
		if (this.applied != null && (this.applied != root || !this.Unlit))
		{
			PreviewLighting.Set(this.applied, false);
			this.applied = null;
		}
		if (this.Unlit && root != null)
		{
			PreviewLighting.Set(root, true);
			this.applied = root;
		}
	}

	// Token: 0x060026D2 RID: 9938 RVA: 0x000E5207 File Offset: 0x000E3407
	public void Release()
	{
		if (this.applied != null)
		{
			PreviewLighting.Set(this.applied, false);
			this.applied = null;
		}
	}

	// Token: 0x060026D3 RID: 9939 RVA: 0x000E522C File Offset: 0x000E342C
	public static void Set(GameObject root, bool unlit)
	{
		if (root == null)
		{
			return;
		}
		if (PreviewLighting.readBlock == null)
		{
			PreviewLighting.readBlock = new MaterialPropertyBlock();
		}
		foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
		{
			Material[] sharedMaterials = renderer.sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (!(sharedMaterials[j] == null) && sharedMaterials[j].HasProperty(PreviewLighting.ProbeId))
				{
					float num = unlit ? 0f : sharedMaterials[j].GetFloat(PreviewLighting.ProbeId);
					renderer.GetPropertyBlock(PreviewLighting.readBlock, j);
					if ((!PreviewLighting.readBlock.HasFloat(PreviewLighting.ProbeId) || !Mathf.Approximately(PreviewLighting.readBlock.GetFloat(PreviewLighting.ProbeId), num)) && (unlit || PreviewLighting.readBlock.HasFloat(PreviewLighting.ProbeId)))
					{
						RendererPropertyBlock.SetFloat(renderer, j, PreviewLighting.ProbeId, num);
					}
				}
			}
		}
	}

	// Token: 0x040024B0 RID: 9392
	private static readonly int ProbeId = Shader.PropertyToID("_Probe");

	// Token: 0x040024B1 RID: 9393
	private static MaterialPropertyBlock readBlock;

	// Token: 0x040024B2 RID: 9394
	private GameObject applied;

	// Token: 0x040024B3 RID: 9395
	public bool Unlit;
}
