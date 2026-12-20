using System;
using UnityEngine;

// Token: 0x02000609 RID: 1545
public class RankLevel : MonoBehaviour
{
	// Token: 0x06002710 RID: 10000 RVA: 0x000E66E8 File Offset: 0x000E48E8
	private void Start()
	{
		this.RankNumber.text = Session.MyPlayerData.EquippedClassRank.ToString();
	}

	// Token: 0x040024EA RID: 9450
	public UILabel RankNumber;
}
