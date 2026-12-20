using System;
using UnityEngine;

// Token: 0x02000668 RID: 1640
public class UIEmotesSection : MonoBehaviour
{
	// Token: 0x06002C10 RID: 11280 RVA: 0x00118153 File Offset: 0x00116353
	public void Init()
	{
		if (this.grid.transform.childCount > 0)
		{
			this.grid.Reposition();
			base.gameObject.SetActive(true);
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002C11 RID: 11281 RVA: 0x0011818C File Offset: 0x0011638C
	private void OnDisable()
	{
	}

	// Token: 0x040029EB RID: 10731
	public EmoteCategory sectionType;

	// Token: 0x040029EC RID: 10732
	public UILabel sectionLabel;

	// Token: 0x040029ED RID: 10733
	public UIGrid grid;
}
