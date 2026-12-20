using System;
using UnityEngine;

// Token: 0x02000712 RID: 1810
public static class RendererPropertyBlock
{
	// Token: 0x1700050A RID: 1290
	// (get) Token: 0x06003467 RID: 13415 RVA: 0x00170641 File Offset: 0x0016E841
	private static MaterialPropertyBlock block
	{
		get
		{
			MaterialPropertyBlock result;
			if ((result = RendererPropertyBlock.blockInstance) == null)
			{
				result = (RendererPropertyBlock.blockInstance = new MaterialPropertyBlock());
			}
			return result;
		}
	}

	// Token: 0x06003468 RID: 13416 RVA: 0x00170657 File Offset: 0x0016E857
	public static void SetFloat(Renderer renderer, int slot, int propertyId, float value)
	{
		renderer.GetPropertyBlock(RendererPropertyBlock.block, slot);
		RendererPropertyBlock.block.SetFloat(propertyId, value);
		renderer.SetPropertyBlock(RendererPropertyBlock.block, slot);
	}

	// Token: 0x06003469 RID: 13417 RVA: 0x0017067D File Offset: 0x0016E87D
	public static void SetColor(Renderer renderer, int slot, int propertyId, Color value)
	{
		renderer.GetPropertyBlock(RendererPropertyBlock.block, slot);
		RendererPropertyBlock.block.SetColor(propertyId, value);
		renderer.SetPropertyBlock(RendererPropertyBlock.block, slot);
	}

	// Token: 0x0600346A RID: 13418 RVA: 0x001706A3 File Offset: 0x0016E8A3
	public static void SetVector(Renderer renderer, int slot, int propertyId, Vector4 value)
	{
		renderer.GetPropertyBlock(RendererPropertyBlock.block, slot);
		RendererPropertyBlock.block.SetVector(propertyId, value);
		renderer.SetPropertyBlock(RendererPropertyBlock.block, slot);
	}

	// Token: 0x0600346B RID: 13419 RVA: 0x001706CC File Offset: 0x0016E8CC
	public static Color GetColor(Renderer renderer, int slot, int propertyId)
	{
		renderer.GetPropertyBlock(RendererPropertyBlock.block, slot);
		if (RendererPropertyBlock.block.HasColor(propertyId))
		{
			return RendererPropertyBlock.block.GetColor(propertyId);
		}
		Material[] sharedMaterials = renderer.sharedMaterials;
		if (slot < sharedMaterials.Length && sharedMaterials[slot] != null && sharedMaterials[slot].HasProperty(propertyId))
		{
			return sharedMaterials[slot].GetColor(propertyId);
		}
		return Color.white;
	}

	// Token: 0x0600346C RID: 13420 RVA: 0x00170730 File Offset: 0x0016E930
	public static int TextureSTId(string textureName)
	{
		return Shader.PropertyToID(textureName + "_ST");
	}

	// Token: 0x0600346D RID: 13421 RVA: 0x00170744 File Offset: 0x0016E944
	public static Vector2 GetTextureScale(Renderer renderer, int slot, string textureName)
	{
		Material[] sharedMaterials = renderer.sharedMaterials;
		if (slot < sharedMaterials.Length && sharedMaterials[slot] != null && sharedMaterials[slot].HasProperty(textureName))
		{
			return sharedMaterials[slot].GetTextureScale(textureName);
		}
		return Vector2.one;
	}

	// Token: 0x04003238 RID: 12856
	private static MaterialPropertyBlock blockInstance;
}
