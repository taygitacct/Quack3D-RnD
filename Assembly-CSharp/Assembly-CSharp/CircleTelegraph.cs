using System;
using UnityEngine;

// Token: 0x020005A2 RID: 1442
[Serializable]
public class CircleTelegraph : BaseTelegraph
{
	// Token: 0x1700044A RID: 1098
	// (get) Token: 0x06002414 RID: 9236 RVA: 0x000D5171 File Offset: 0x000D3371
	private static Material CircleMaterial
	{
		get
		{
			return ResourceCache.Load<Material>("Materials/Spell_CircleTelegraph_Material");
		}
	}

	// Token: 0x06002415 RID: 9237 RVA: 0x000D517D File Offset: 0x000D337D
	public CircleTelegraph(Vector3 offsetPosition, float offsetRotation, float minRadius, float maxRadius, string mainTextureName) : base(offsetPosition, offsetRotation, mainTextureName)
	{
		this.MinRadius = minRadius;
		this.MaxRadius = maxRadius;
	}

	// Token: 0x06002416 RID: 9238 RVA: 0x000D5198 File Offset: 0x000D3398
	public override void Draw(Projector projector, Color color)
	{
		base.Draw(projector, color);
		BaseTelegraph.UseMaterial(projector, CircleTelegraph.CircleMaterial);
		projector.orthographicSize = this.MaxRadius;
		projector.material.SetColor("_Color", color);
		projector.material.SetColor("_OutlineColor", color);
		projector.material.SetFloat("_Hardness", 4.5f);
		projector.material.SetFloat("_InnerRadius", this.MinRadius / this.MaxRadius);
		projector.material.SetFloat("_ConeAngle", 360f);
		projector.material.SetFloat("_Transparency", 1f);
		if (this.MainTextureName != null)
		{
			projector.material.SetTexture("_MainTex", base.MainTexture);
		}
	}

	// Token: 0x06002417 RID: 9239 RVA: 0x000D5261 File Offset: 0x000D3461
	public override string ToString()
	{
		return string.Format("Min radius: {0}\nMax radius: {1}", this.MinRadius, this.MaxRadius);
	}

	// Token: 0x0400224B RID: 8779
	private const string circleMaterialName = "Materials/Spell_CircleTelegraph_Material";

	// Token: 0x0400224C RID: 8780
	public float MinRadius;

	// Token: 0x0400224D RID: 8781
	public float MaxRadius;
}
