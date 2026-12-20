using System;
using System.Collections.Generic;
using StatCurves;
using UnityEngine;

// Token: 0x0200027E RID: 638
public class EquipHelper : MonoBehaviour
{
	// Token: 0x060011D2 RID: 4562 RVA: 0x00067E78 File Offset: 0x00066078
	private void Start()
	{
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x00067E7A File Offset: 0x0006607A
	private void Update()
	{
	}

	// Token: 0x04000D26 RID: 3366
	public List<EquipHelper.EquipTag> equipTags = new List<EquipHelper.EquipTag>();

	// Token: 0x020009DE RID: 2526
	[Serializable]
	public class EquipTag
	{
		// Token: 0x04003EC4 RID: 16068
		public EquipItemSlot EquipItemSlot;

		// Token: 0x04003EC5 RID: 16069
		public string equipTag;

		// Token: 0x04003EC6 RID: 16070
		public List<GameObject> gameObjects;
	}
}
