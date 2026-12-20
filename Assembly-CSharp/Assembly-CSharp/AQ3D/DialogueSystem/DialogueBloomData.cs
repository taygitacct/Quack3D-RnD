using System;
using Newtonsoft.Json;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000810 RID: 2064
	public class DialogueBloomData
	{
		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060038F3 RID: 14579 RVA: 0x00186C2C File Offset: 0x00184E2C
		[JsonIgnore]
		public bool MapBloom
		{
			get
			{
				return this.Intensity < 0f;
			}
		}

		// Token: 0x040037A9 RID: 14249
		public float Intensity = 1f;

		// Token: 0x040037AA RID: 14250
		public float Threshold = 0.5f;

		// Token: 0x040037AB RID: 14251
		public float Spread = 2.5f;

		// Token: 0x040037AC RID: 14252
		public int Iterations = 2;

		// Token: 0x040037AD RID: 14253
		public float Blend = 0.5f;
	}
}
