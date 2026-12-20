using System;

namespace AQ3D.DialogueSystem
{
	// Token: 0x0200080E RID: 2062
	public class DialogueEffectData
	{
		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060038F0 RID: 14576 RVA: 0x00186BC7 File Offset: 0x00184DC7
		public float Lifetime
		{
			get
			{
				if (this.Duration <= 0f)
				{
					return 5f;
				}
				return this.Duration;
			}
		}

		// Token: 0x0400379C RID: 14236
		public string Name;

		// Token: 0x0400379D RID: 14237
		public int Slot = 1;

		// Token: 0x0400379E RID: 14238
		public int Spot;

		// Token: 0x0400379F RID: 14239
		public bool Follow;

		// Token: 0x040037A0 RID: 14240
		public float OffsetX;

		// Token: 0x040037A1 RID: 14241
		public float OffsetY;

		// Token: 0x040037A2 RID: 14242
		public float OffsetZ;

		// Token: 0x040037A3 RID: 14243
		public float Scale = 1f;

		// Token: 0x040037A4 RID: 14244
		public float Duration;
	}
}
