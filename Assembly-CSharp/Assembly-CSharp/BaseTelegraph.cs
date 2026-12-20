using System;
using UnityEngine;

// Token: 0x020005A1 RID: 1441
public abstract class BaseTelegraph
{
	// Token: 0x17000448 RID: 1096
	// (get) Token: 0x0600240F RID: 9231 RVA: 0x000D50DE File Offset: 0x000D32DE
	private static AssetBundle getAssetBundle
	{
		get
		{
			if (BaseTelegraph.assetBundle == null)
			{
				BaseTelegraph.assetBundle = AssetBundleManager.GetBundle(AssetBundleLoader.GetFullUrl(Session.Account.Characters_Bundle));
			}
			return BaseTelegraph.assetBundle;
		}
	}

	// Token: 0x17000449 RID: 1097
	// (get) Token: 0x06002410 RID: 9232 RVA: 0x000D510B File Offset: 0x000D330B
	protected Texture MainTexture
	{
		get
		{
			return BaseTelegraph.getAssetBundle.LoadAsset<Texture>(this.MainTextureName);
		}
	}

	// Token: 0x06002411 RID: 9233 RVA: 0x000D511D File Offset: 0x000D331D
	protected BaseTelegraph(Vector3 offsetPosition, float offsetRotation, string mainTextureName)
	{
		this.OffsetPosition = offsetPosition;
		this.OffsetRotation = offsetRotation;
		this.MainTextureName = mainTextureName;
	}

	// Token: 0x06002412 RID: 9234 RVA: 0x000D513A File Offset: 0x000D333A
	public virtual void Draw(Projector projector, Color color)
	{
	}

	// Token: 0x06002413 RID: 9235 RVA: 0x000D513C File Offset: 0x000D333C
	protected static Material UseMaterial(Projector projector, Material template)
	{
		ProjectionController componentInParent = projector.GetComponentInParent<ProjectionController>();
		Material material = (componentInParent != null) ? componentInParent.GetOwnedMaterial(template) : new Material(template);
		projector.material = material;
		return material;
	}

	// Token: 0x04002247 RID: 8775
	private static AssetBundle assetBundle;

	// Token: 0x04002248 RID: 8776
	public Vector3 OffsetPosition;

	// Token: 0x04002249 RID: 8777
	public float OffsetRotation;

	// Token: 0x0400224A RID: 8778
	protected string MainTextureName;
}
