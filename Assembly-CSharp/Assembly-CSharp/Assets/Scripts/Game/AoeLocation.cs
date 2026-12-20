using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scripts.Game
{
	// Token: 0x020007FA RID: 2042
	public class AoeLocation
	{
		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060038A0 RID: 14496 RVA: 0x00185926 File Offset: 0x00183B26
		[JsonIgnore]
		public Quaternion rotation
		{
			get
			{
				return Quaternion.Euler(new Vector3(0f, this.yRotation, 0f));
			}
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x00185942 File Offset: 0x00183B42
		public AoeLocation()
		{
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x0018594C File Offset: 0x00183B4C
		public AoeLocation(int actionId, int aoeId, bool isAura, ComVector3 position, ComVector3 randomOffset, float yRotation, Entity aoeSource)
		{
			this.ID = -1;
			this.actionId = actionId;
			this.aoeId = aoeId;
			this.isAura = isAura;
			this.position = position;
			this.randomOffset = randomOffset;
			this.yRotation = yRotation;
			this.aoeSourceType = aoeSource.type;
			this.aoeSourceId = aoeSource.ID;
		}

		// Token: 0x04003728 RID: 14120
		public int ID;

		// Token: 0x04003729 RID: 14121
		public int actionId;

		// Token: 0x0400372A RID: 14122
		public int aoeId;

		// Token: 0x0400372B RID: 14123
		public bool isAura;

		// Token: 0x0400372C RID: 14124
		public ComVector3 position;

		// Token: 0x0400372D RID: 14125
		public ComVector3 randomOffset;

		// Token: 0x0400372E RID: 14126
		public float yRotation;

		// Token: 0x0400372F RID: 14127
		public Entity.Type aoeSourceType;

		// Token: 0x04003730 RID: 14128
		public int aoeSourceId;
	}
}
