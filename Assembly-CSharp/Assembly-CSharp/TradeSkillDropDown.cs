using System;
using System.Collections.Generic;
using StatCurves;
using UnityEngine;

// Token: 0x02000640 RID: 1600
public class TradeSkillDropDown : MonoBehaviour
{
	// Token: 0x0600291D RID: 10525 RVA: 0x000F0D6C File Offset: 0x000EEF6C
	public void Init()
	{
		foreach (object obj in Enum.GetValues(typeof(TradeSkillType)))
		{
			TradeSkillType tradeSkillType = (TradeSkillType)obj;
			if (tradeSkillType != TradeSkillType.Mining)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.TradeSkillPrefab, base.gameObject.transform.parent);
				gameObject.transform.SetSiblingIndex((int)(base.transform.GetSiblingIndex() + 1 + tradeSkillType));
				gameObject.GetComponent<UITradeSkill>().Init(tradeSkillType);
				this.Contents.Add(gameObject);
			}
		}
	}

	// Token: 0x0600291E RID: 10526 RVA: 0x000F0E1C File Offset: 0x000EF01C
	public void Load(Player player)
	{
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.GetComponent<UITradeSkill>().Load(player);
		}
		this.Refresh();
	}

	// Token: 0x0600291F RID: 10527 RVA: 0x000F0E78 File Offset: 0x000EF078
	public void Clear()
	{
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(false);
			UnityEngine.Object.Destroy(gameObject.gameObject);
		}
		this.Contents.Clear();
		this.Grid.Reposition();
	}

	// Token: 0x06002920 RID: 10528 RVA: 0x000F0EEC File Offset: 0x000EF0EC
	public void Refresh()
	{
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(this.isOpen);
		}
		this.PlusIcon.gameObject.SetActive(!this.isOpen);
		this.MinusIcon.gameObject.SetActive(this.isOpen);
	}

	// Token: 0x06002921 RID: 10529 RVA: 0x000F0F74 File Offset: 0x000EF174
	public void OnButtonClick()
	{
		this.isOpen = !this.isOpen;
		this.Refresh();
		this.Grid.Reposition();
	}

	// Token: 0x040026F2 RID: 9970
	public UIGrid Grid;

	// Token: 0x040026F3 RID: 9971
	public List<GameObject> Contents = new List<GameObject>();

	// Token: 0x040026F4 RID: 9972
	public bool isOpen = true;

	// Token: 0x040026F5 RID: 9973
	public GameObject PlusIcon;

	// Token: 0x040026F6 RID: 9974
	public GameObject MinusIcon;

	// Token: 0x040026F7 RID: 9975
	public GameObject TradeSkillPrefab;
}
