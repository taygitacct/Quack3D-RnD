using System;
using UnityEngine;

// Token: 0x020005A3 RID: 1443
[Serializable]
public class ConeTelegraph : CircleTelegraph
{
	// Token: 0x06002418 RID: 9240 RVA: 0x000D5283 File Offset: 0x000D3483
	public ConeTelegraph(Vector3 offsetPosition, float offsetRotation, float angle, float minRadius, float maxRadius, string mainTextureName) : base(offsetPosition, offsetRotation + 180f, minRadius, maxRadius, mainTextureName)
	{
		this.Angle = angle;
	}

	// Token: 0x06002419 RID: 9241 RVA: 0x000D52A0 File Offset: 0x000D34A0
	public override void Draw(Projector projector, Color color)
	{
		base.Draw(projector, color);
		projector.material.SetFloat("_ConeAngle", this.Angle);
	}

	// Token: 0x0600241A RID: 9242 RVA: 0x000D52C0 File Offset: 0x000D34C0
	public override string ToString()
	{
		return base.ToString() + "\nAngle: " + this.Angle.ToString();
	}

	// Token: 0x0400224E RID: 8782
	public float Angle;
}
