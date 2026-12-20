using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000267 RID: 615
public class BattleonRunePicker : MonoBehaviour
{
	// Token: 0x06001062 RID: 4194 RVA: 0x0005FCBC File Offset: 0x0005DEBC
	public void PickRune()
	{
		for (int i = 0; i < this.questID.Count; i++)
		{
			if (Quests.Get(this.questID[i]) != null && Session.MyPlayerData.IsQuestComplete(this.questID[i]))
			{
				base.transform.position = this.runePositions[i];
				this.ps.material = this.mats[i];
				return;
			}
		}
	}

	// Token: 0x04000C10 RID: 3088
	public Vector3[] runePositions;

	// Token: 0x04000C11 RID: 3089
	public ParticleSystemRenderer ps;

	// Token: 0x04000C12 RID: 3090
	public List<Material> mats = new List<Material>();

	// Token: 0x04000C13 RID: 3091
	public List<int> questID;
}
