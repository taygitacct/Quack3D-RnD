using System;
using System.Collections.Generic;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007F4 RID: 2036
	public class ResponseResetCD : Response
	{
		// Token: 0x0600389A RID: 14490 RVA: 0x0018589E File Offset: 0x00183A9E
		public ResponseResetCD()
		{
			this.type = 12;
			this.cmd = 10;
		}

		// Token: 0x04003716 RID: 14102
		public List<int> spellTemplateIDs;

		// Token: 0x04003717 RID: 14103
		public float cooldown;

		// Token: 0x04003718 RID: 14104
		public float timeStamp;
	}
}
