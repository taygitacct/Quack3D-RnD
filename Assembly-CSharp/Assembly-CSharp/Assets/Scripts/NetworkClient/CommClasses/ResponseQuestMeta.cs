using System;
using System.Collections.Generic;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007F3 RID: 2035
	public class ResponseQuestMeta : Response
	{
		// Token: 0x04003713 RID: 14099
		public Dictionary<int, int> QuestObjectives;

		// Token: 0x04003714 RID: 14100
		public Dictionary<int, QuestString> QuestStrings;

		// Token: 0x04003715 RID: 14101
		public Dictionary<int, int> QuestChains;
	}
}
