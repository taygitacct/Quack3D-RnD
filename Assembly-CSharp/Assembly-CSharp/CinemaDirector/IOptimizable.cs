using System;

namespace CinemaDirector
{
	// Token: 0x020008B0 RID: 2224
	internal interface IOptimizable
	{
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06003C64 RID: 15460
		// (set) Token: 0x06003C65 RID: 15461
		bool CanOptimize { get; set; }

		// Token: 0x06003C66 RID: 15462
		void Optimize();
	}
}
