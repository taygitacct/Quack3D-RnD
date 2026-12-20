using System;
using UnityEngine;

namespace PigeonCoopToolkit.Effects.Trails
{
	// Token: 0x02000832 RID: 2098
	public class SmokeTrailPoint : PCTrailPoint
	{
		// Token: 0x060039B4 RID: 14772 RVA: 0x0018B9BE File Offset: 0x00189BBE
		public override void Update(float deltaTime)
		{
			base.Update(deltaTime);
			this.Position += this.RandomVec * deltaTime;
		}

		// Token: 0x040038F1 RID: 14577
		public Vector3 RandomVec;
	}
}
