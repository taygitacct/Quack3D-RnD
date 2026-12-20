using System;

namespace Assets.Scripts.Game
{
	// Token: 0x02000805 RID: 2053
	public class SpellChannel
	{
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060038D2 RID: 14546 RVA: 0x0018670C File Offset: 0x0018490C
		public int tickCount
		{
			get
			{
				return this.tickActionIDs.GetLength(0);
			}
		}

		// Token: 0x0400376B RID: 14187
		public float duration;

		// Token: 0x0400376C RID: 14188
		public int[][] tickActionIDs = new int[0][];
	}
}
