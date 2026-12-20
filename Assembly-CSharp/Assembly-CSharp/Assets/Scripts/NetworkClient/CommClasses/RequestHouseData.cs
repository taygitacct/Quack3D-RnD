using System;
using System.Collections.Generic;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C7 RID: 1991
	public class RequestHouseData : Request
	{
		// Token: 0x0600385E RID: 14430 RVA: 0x001853D0 File Offset: 0x001835D0
		public RequestHouseData(int lowerBoundIndex, List<int> listIndices, HouseDataCategory sortType, int listVersion, bool isReversed = false, string queryString = null, bool resetScroll = true)
		{
			this.type = 50;
			this.cmd = 8;
			this.LowerBoundIndex = lowerBoundIndex;
			this.SortType = sortType;
			this.ListVersion = listVersion;
			this.ListIndices = listIndices;
			this.IsReversed = isReversed;
			this.QueryString = queryString;
			this.ResetScroll = resetScroll;
		}

		// Token: 0x040036B7 RID: 14007
		public int LowerBoundIndex;

		// Token: 0x040036B8 RID: 14008
		public int ListVersion;

		// Token: 0x040036B9 RID: 14009
		public List<int> ListIndices;

		// Token: 0x040036BA RID: 14010
		public HouseDataCategory SortType;

		// Token: 0x040036BB RID: 14011
		public bool IsReversed;

		// Token: 0x040036BC RID: 14012
		public string QueryString;

		// Token: 0x040036BD RID: 14013
		public bool ResetScroll;
	}
}
