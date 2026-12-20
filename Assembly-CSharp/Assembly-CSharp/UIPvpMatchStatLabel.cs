using System;
using UnityEngine;

// Token: 0x02000775 RID: 1909
public class UIPvpMatchStatLabel : MonoBehaviour
{
	// Token: 0x1700051F RID: 1311
	// (get) Token: 0x06003751 RID: 14161 RVA: 0x00182835 File Offset: 0x00180A35
	// (set) Token: 0x06003752 RID: 14162 RVA: 0x0018283D File Offset: 0x00180A3D
	public int Stat
	{
		get
		{
			return this.stat;
		}
		set
		{
			this.stat = value;
			this.label.text = ArtixString.AddCommas(this.stat);
		}
	}

	// Token: 0x06003753 RID: 14163 RVA: 0x0018285C File Offset: 0x00180A5C
	public void MarkAsHighestStat()
	{
		this.label.gradientBottom = this.highScoreColor;
	}

	// Token: 0x06003754 RID: 14164 RVA: 0x0018286F File Offset: 0x00180A6F
	public void MarkAsNormal()
	{
		this.label.gradientBottom = Color.white;
	}

	// Token: 0x0400354A RID: 13642
	private readonly Color highScoreColor = Color.yellow;

	// Token: 0x0400354B RID: 13643
	[SerializeField]
	private UILabel label;

	// Token: 0x0400354C RID: 13644
	private int stat;
}
