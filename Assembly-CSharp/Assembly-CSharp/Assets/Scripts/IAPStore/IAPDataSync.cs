using System;
using System.Collections.Generic;

namespace Assets.Scripts.IAPStore
{
	// Token: 0x020007B5 RID: 1973
	public class IAPDataSync
	{
		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06003832 RID: 14386 RVA: 0x00185095 File Offset: 0x00183295
		// (set) Token: 0x06003833 RID: 14387 RVA: 0x0018509D File Offset: 0x0018329D
		public long iu0 { get; set; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06003834 RID: 14388 RVA: 0x001850A6 File Offset: 0x001832A6
		// (set) Token: 0x06003835 RID: 14389 RVA: 0x001850AE File Offset: 0x001832AE
		public long iu1 { get; set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06003836 RID: 14390 RVA: 0x001850B7 File Offset: 0x001832B7
		// (set) Token: 0x06003837 RID: 14391 RVA: 0x001850BF File Offset: 0x001832BF
		public int DCs { get; set; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06003838 RID: 14392 RVA: 0x001850C8 File Offset: 0x001832C8
		// (set) Token: 0x06003839 RID: 14393 RVA: 0x001850D0 File Offset: 0x001832D0
		public List<int> GuardianCharIDs { get; set; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x0600383A RID: 14394 RVA: 0x001850D9 File Offset: 0x001832D9
		// (set) Token: 0x0600383B RID: 14395 RVA: 0x001850E1 File Offset: 0x001832E1
		public int GuardianListCount { get; set; }
	}
}
