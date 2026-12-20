using System;
using UnityEngine;

// Token: 0x020005A5 RID: 1445
[Serializable]
public class RectTelegraph : BaseTelegraph
{
	// Token: 0x1700044C RID: 1100
	// (get) Token: 0x06002436 RID: 9270 RVA: 0x000D5CE3 File Offset: 0x000D3EE3
	private static Material RectMaterial
	{
		get
		{
			return ResourceCache.Load<Material>("Materials/Spell_RectTelegraph_Material");
		}
	}

	// Token: 0x06002437 RID: 9271 RVA: 0x000D5CEF File Offset: 0x000D3EEF
	public RectTelegraph(Vector3 offsetPosition, float offsetRotation, Vector2 size) : base(offsetPosition, offsetRotation, null)
	{
		this.Size = size;
	}

	// Token: 0x06002438 RID: 9272 RVA: 0x000D5D04 File Offset: 0x000D3F04
	public override void Draw(Projector projector, Color color)
	{
		base.Draw(projector, color);
		projector.transform.localPosition = new Vector3(0f, 0f, this.Size.y / 2f);
		BaseTelegraph.UseMaterial(projector, RectTelegraph.RectMaterial);
		projector.material.SetColor("_Color", color);
		projector.material.SetColor("_OutlineColor", color);
		projector.material.SetFloat("_Hardness", 15f);
		projector.material.SetFloat("_OutlineWidth", 0.2f);
		projector.aspectRatio = this.Size.x / this.Size.y;
		projector.orthographicSize = this.Size.y * 0.5f;
	}

	// Token: 0x06002439 RID: 9273 RVA: 0x000D5DD0 File Offset: 0x000D3FD0
	public override string ToString()
	{
		return string.Format("Length: {0}\nWidth: {1}", this.Size.y, this.Size.x);
	}

	// Token: 0x04002263 RID: 8803
	private const string rectMaterialName = "Materials/Spell_RectTelegraph_Material";

	// Token: 0x04002264 RID: 8804
	public Vector2 Size;
}
