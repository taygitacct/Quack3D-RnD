using System;
using UnityEngine;

// Token: 0x02000778 RID: 1912
public class UIPvpMatchTime : MonoBehaviour
{
	// Token: 0x06003762 RID: 14178 RVA: 0x00182BE8 File Offset: 0x00180DE8
	public void Init(int matchSeconds)
	{
		this.label.text = TimeSpan.FromSeconds((double)matchSeconds).ToString("mm\\:ss");
		if (this.label.text[0] == '0')
		{
			this.label.text = this.label.text.Remove(0, 1);
		}
	}

	// Token: 0x0400355C RID: 13660
	[SerializeField]
	private UILabel label;
}
