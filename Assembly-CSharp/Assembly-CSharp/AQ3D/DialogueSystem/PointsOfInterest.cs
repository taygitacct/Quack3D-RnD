using System;
using System.Collections.Generic;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000827 RID: 2087
	[Serializable]
	public class PointsOfInterest
	{
		// Token: 0x06003944 RID: 14660 RVA: 0x001888D0 File Offset: 0x00186AD0
		public Transform Point(int index)
		{
			int index2 = index % this.pointsOfInterest.Count;
			return this.pointsOfInterest[index2];
		}

		// Token: 0x040038B0 RID: 14512
		public List<Transform> pointsOfInterest;
	}
}
