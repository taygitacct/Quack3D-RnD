using System;

namespace CinemaDirector
{
	// Token: 0x020008CC RID: 2252
	public class ShotEventArgs : EventArgs
	{
		// Token: 0x06003D17 RID: 15639 RVA: 0x00198807 File Offset: 0x00196A07
		public ShotEventArgs(CinemaGlobalAction shot)
		{
			this.shot = shot;
		}

		// Token: 0x04003ADB RID: 15067
		public CinemaGlobalAction shot;
	}
}
