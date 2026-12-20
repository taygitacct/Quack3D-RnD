using System;
using UnityEngine;

namespace PigeonCoopToolkit.Effects.Trails
{
	// Token: 0x02000838 RID: 2104
	[Serializable]
	public class PCTrailRendererData
	{
		// Token: 0x04003915 RID: 14613
		public Material TrailMaterial;

		// Token: 0x04003916 RID: 14614
		public float Lifetime = 1f;

		// Token: 0x04003917 RID: 14615
		public bool UsingSimpleSize;

		// Token: 0x04003918 RID: 14616
		public float SimpleSizeOverLifeStart;

		// Token: 0x04003919 RID: 14617
		public float SimpleSizeOverLifeEnd;

		// Token: 0x0400391A RID: 14618
		public AnimationCurve SizeOverLife = new AnimationCurve();

		// Token: 0x0400391B RID: 14619
		public bool UsingSimpleColor;

		// Token: 0x0400391C RID: 14620
		public Color SimpleColorOverLifeStart;

		// Token: 0x0400391D RID: 14621
		public Color SimpleColorOverLifeEnd;

		// Token: 0x0400391E RID: 14622
		public Gradient ColorOverLife;

		// Token: 0x0400391F RID: 14623
		public bool StretchSizeToFit;

		// Token: 0x04003920 RID: 14624
		public bool StretchColorToFit;

		// Token: 0x04003921 RID: 14625
		public float MaterialTileLength;

		// Token: 0x04003922 RID: 14626
		public bool UseForwardOverride;

		// Token: 0x04003923 RID: 14627
		public Vector3 ForwardOverride;

		// Token: 0x04003924 RID: 14628
		public bool ForwardOverrideRelative;
	}
}
