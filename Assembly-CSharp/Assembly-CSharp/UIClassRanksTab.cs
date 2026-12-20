using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000658 RID: 1624
public class UIClassRanksTab : MonoBehaviour, IRefreshable
{
	// Token: 0x06002A4A RID: 10826 RVA: 0x000F7FD0 File Offset: 0x000F61D0
	public void Refresh(CharClass charClass)
	{
		this.ClassRankItemTemplate.SetActive(false);
		int i = 1;
		int childCount = this.RankTable.transform.childCount;
		while (i < childCount)
		{
			this.RankTable.transform.GetChild(i).gameObject.SetActive(false);
			UnityEngine.Object.Destroy(this.RankTable.transform.GetChild(i).gameObject);
			i++;
		}
		foreach (ClassRankDetails rankDetails in (from x in charClass.ToCombatClass().ClassRankDetails
		orderby x.Key
		select x.Value).ToArray<ClassRankDetails>())
		{
			UIClassRankItem component = UnityEngine.Object.Instantiate<GameObject>(this.ClassRankItemTemplate, this.RankTable.transform).GetComponent<UIClassRankItem>();
			component.Init(rankDetails);
			component.gameObject.SetActive(true);
		}
		this.RankTable.Reposition();
		this.ScrollView.ResetPosition();
	}

	// Token: 0x06002A4B RID: 10827 RVA: 0x000F80ED File Offset: 0x000F62ED
	public void Refresh()
	{
		this.RankTable.Reposition();
		this.ScrollView.ResetPosition();
	}

	// Token: 0x04002814 RID: 10260
	public UIScrollView ScrollView;

	// Token: 0x04002815 RID: 10261
	public UIGrid RankTable;

	// Token: 0x04002816 RID: 10262
	public GameObject ClassRankItemTemplate;
}
