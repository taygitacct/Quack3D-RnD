using System;
using System.Collections.Generic;
using Assets.Scripts.Game;

namespace AQ3DServer.GameServer.CommClasses
{
	// Token: 0x020007AB RID: 1963
	public class ComAura
	{
		// Token: 0x0400364D RID: 13901
		public int auraId;

		// Token: 0x0400364E RID: 13902
		public int spellTemplateId;

		// Token: 0x0400364F RID: 13903
		public int spellActionId;

		// Token: 0x04003650 RID: 13904
		public int casterId;

		// Token: 0x04003651 RID: 13905
		public Entity.Type casterType;

		// Token: 0x04003652 RID: 13906
		public List<AoeLocation> aoeLocations;
	}
}
