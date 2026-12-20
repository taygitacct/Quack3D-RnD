using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000639 RID: 1593
public class StatsDropDown : MonoBehaviour
{
	// Token: 0x060028EC RID: 10476 RVA: 0x000EF8C8 File Offset: 0x000EDAC8
	private void Start()
	{
		this.Refresh();
	}

	// Token: 0x060028ED RID: 10477 RVA: 0x000EF8D0 File Offset: 0x000EDAD0
	private void Refresh()
	{
		this.PlusIcon.gameObject.SetActive(!this.isOpen);
		this.MinusIcon.gameObject.SetActive(this.isOpen);
	}

	// Token: 0x060028EE RID: 10478 RVA: 0x000EF904 File Offset: 0x000EDB04
	public void OnButtonClick()
	{
		this.isOpen = !this.isOpen;
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(this.isOpen);
		}
		if (this.type == Entity.Type.NPC)
		{
			GameObject[] hidden = this.Hidden;
			for (int i = 0; i < hidden.Length; i++)
			{
				hidden[i].SetActive(false);
			}
		}
		this.Refresh();
		this.Grid.Reposition();
	}

	// Token: 0x060028EF RID: 10479 RVA: 0x000EF9A4 File Offset: 0x000EDBA4
	public void Load(Entity entity)
	{
		this.type = entity.type;
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(this.isOpen);
		}
		if (this.type == Entity.Type.NPC)
		{
			GameObject[] hidden = this.Hidden;
			for (int i = 0; i < hidden.Length; i++)
			{
				hidden[i].SetActive(false);
			}
		}
	}

	// Token: 0x040026BD RID: 9917
	public UIGrid Grid;

	// Token: 0x040026BE RID: 9918
	public List<GameObject> Contents = new List<GameObject>();

	// Token: 0x040026BF RID: 9919
	public GameObject[] Hidden;

	// Token: 0x040026C0 RID: 9920
	public bool isOpen = true;

	// Token: 0x040026C1 RID: 9921
	public GameObject PlusIcon;

	// Token: 0x040026C2 RID: 9922
	public GameObject MinusIcon;

	// Token: 0x040026C3 RID: 9923
	private Entity.Type type;
}
