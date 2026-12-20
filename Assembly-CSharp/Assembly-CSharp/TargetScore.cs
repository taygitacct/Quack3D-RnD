using System;
using UnityEngine;

// Token: 0x02000738 RID: 1848
public class TargetScore : MonoBehaviour
{
	// Token: 0x06003533 RID: 13619 RVA: 0x001754EC File Offset: 0x001736EC
	private void OnEnable()
	{
		this.Init();
	}

	// Token: 0x06003534 RID: 13620 RVA: 0x001754F4 File Offset: 0x001736F4
	public void Init()
	{
		for (int i = this.grid.transform.childCount - 1; i >= 0; i--)
		{
			this.grid.transform.GetChild(i).gameObject.SetActive(false);
		}
		if (this.maxScore > 0)
		{
			if ((this.maxScore - 1) * 2 + 1 > this.grid.transform.childCount)
			{
				for (int j = 0; j < this.grid.transform.childCount; j++)
				{
					this.grid.transform.GetChild(j).gameObject.SetActive(true);
				}
				int num = (this.maxScore - 1) * 2 - this.grid.transform.childCount + 1;
				for (int k = 0; k < num; k++)
				{
					UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/Divider") as GameObject, this.grid.transform);
				}
			}
			else
			{
				for (int l = 0; l < (this.maxScore - 1) * 2 + 1; l++)
				{
					this.grid.transform.GetChild(l).gameObject.SetActive(true);
				}
			}
		}
		this.grid.cellWidth = 80f / (float)this.maxScore;
		this.grid.Reposition();
	}

	// Token: 0x06003535 RID: 13621 RVA: 0x00175645 File Offset: 0x00173845
	private void Update()
	{
		this.leftFill.fillAmount = (float)this.leftTeamScore / (float)this.maxScore;
		this.rightFill.fillAmount = (float)this.leftTeamScore / (float)this.maxScore;
	}

	// Token: 0x040032FE RID: 13054
	public int maxScore;

	// Token: 0x040032FF RID: 13055
	public UIGrid grid;

	// Token: 0x04003300 RID: 13056
	public UISprite leftFill;

	// Token: 0x04003301 RID: 13057
	public UISprite rightFill;

	// Token: 0x04003302 RID: 13058
	public int leftTeamScore;

	// Token: 0x04003303 RID: 13059
	public int rightTeamScore;
}
