using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000774 RID: 1908
public class UIPvpMatchStatGrid : MonoBehaviour
{
	// Token: 0x0600374D RID: 14157 RVA: 0x00182678 File Offset: 0x00180878
	public void AddStats(PvpMatchStatType statData, List<int> stats)
	{
		this.Clear();
		bool flag = this.CanHighlight(statData);
		foreach (int num in stats)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/PvP/Stats/UIPvPMatchStatLabel") as GameObject, base.transform);
			this.labelPrefabs.Add(gameObject);
			UIPvpMatchStatLabel component = gameObject.GetComponent<UIPvpMatchStatLabel>();
			component.Stat = num;
			if (flag)
			{
				if (num == this.currentHighestStat)
				{
					this.highestStatLabels.Add(component);
					component.MarkAsHighestStat();
				}
				else if (num > this.currentHighestStat)
				{
					this.highestStatLabels.ForEach(delegate(UIPvpMatchStatLabel x)
					{
						x.MarkAsNormal();
					});
					this.highestStatLabels.Clear();
					this.highestStatLabels.Add(component);
					this.currentHighestStat = num;
					component.MarkAsHighestStat();
				}
			}
		}
		this.grid.Reposition();
	}

	// Token: 0x0600374E RID: 14158 RVA: 0x00182790 File Offset: 0x00180990
	private bool CanHighlight(PvpMatchStatType statData)
	{
		return statData == PvpMatchStatType.CombatDamage || statData == PvpMatchStatType.HealingDone || statData == PvpMatchStatType.PointsCaptured;
	}

	// Token: 0x0600374F RID: 14159 RVA: 0x001827A0 File Offset: 0x001809A0
	private void Clear()
	{
		foreach (GameObject gameObject in this.labelPrefabs)
		{
			gameObject.SetActive(false);
			UnityEngine.Object.Destroy(gameObject);
		}
		this.labelPrefabs.Clear();
		this.highestStatLabels.Clear();
	}

	// Token: 0x04003545 RID: 13637
	[SerializeField]
	private UIGrid grid;

	// Token: 0x04003546 RID: 13638
	[SerializeField]
	private GameObject labelPrefab;

	// Token: 0x04003547 RID: 13639
	private List<GameObject> labelPrefabs = new List<GameObject>();

	// Token: 0x04003548 RID: 13640
	private List<UIPvpMatchStatLabel> highestStatLabels = new List<UIPvpMatchStatLabel>();

	// Token: 0x04003549 RID: 13641
	private int currentHighestStat = 1;
}
