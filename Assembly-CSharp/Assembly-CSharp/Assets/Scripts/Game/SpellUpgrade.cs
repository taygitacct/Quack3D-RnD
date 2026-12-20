using System;
using Newtonsoft.Json.Linq;

namespace Assets.Scripts.Game
{
	// Token: 0x02000808 RID: 2056
	public class SpellUpgrade
	{
		// Token: 0x04003778 RID: 14200
		public int reqEffectID;

		// Token: 0x04003779 RID: 14201
		public bool isSpellOverride;

		// Token: 0x0400377A RID: 14202
		public int reqClass;

		// Token: 0x0400377B RID: 14203
		public int reqClassRank;

		// Token: 0x0400377C RID: 14204
		public JObject upgradeData;
	}
}
