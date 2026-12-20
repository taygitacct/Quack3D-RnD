using System;

namespace CinemaDirector.Helpers
{
	// Token: 0x020008DE RID: 2270
	internal interface IRevertable
	{
		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06003D61 RID: 15713
		// (set) Token: 0x06003D62 RID: 15714
		RevertMode EditorRevertMode { get; set; }

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06003D63 RID: 15715
		// (set) Token: 0x06003D64 RID: 15716
		RevertMode RuntimeRevertMode { get; set; }

		// Token: 0x06003D65 RID: 15717
		RevertInfo[] CacheState();
	}
}
