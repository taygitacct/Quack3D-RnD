using System;
using UnityEngine;

// Token: 0x02000770 RID: 1904
public class UIPvpMatchScoreboardTitle : MonoBehaviour
{
	// Token: 0x0600373E RID: 14142 RVA: 0x00182423 File Offset: 0x00180623
	public void Init(bool isWinner)
	{
		if (isWinner)
		{
			this.MarkAsVictory();
			return;
		}
		this.MarkAsDefeat();
	}

	// Token: 0x0600373F RID: 14143 RVA: 0x00182435 File Offset: 0x00180635
	private void MarkAsVictory()
	{
		this.title.text = "Victory";
		this.shadow.text = "Victory";
	}

	// Token: 0x06003740 RID: 14144 RVA: 0x00182457 File Offset: 0x00180657
	private void MarkAsDefeat()
	{
		this.title.text = "Defeat";
		this.shadow.text = "Defeat";
	}

	// Token: 0x0400352E RID: 13614
	private const string Victory = "Victory";

	// Token: 0x0400352F RID: 13615
	private const string Defeat = "Defeat";

	// Token: 0x04003530 RID: 13616
	[SerializeField]
	private UILabel title;

	// Token: 0x04003531 RID: 13617
	[SerializeField]
	private UILabel shadow;
}
