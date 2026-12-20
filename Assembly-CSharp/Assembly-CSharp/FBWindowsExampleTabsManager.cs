using System;
using UnityEngine;

// Token: 0x02000047 RID: 71
public class FBWindowsExampleTabsManager : MonoBehaviour
{
	// Token: 0x060001E5 RID: 485 RVA: 0x0000D85C File Offset: 0x0000BA5C
	private void Start()
	{
		this.ShowTab(0);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000D868 File Offset: 0x0000BA68
	public void ShowTab(int id)
	{
		GameObject[] array = this.sections;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
		this.sections[id].SetActive(true);
	}

	// Token: 0x0400017E RID: 382
	public GameObject[] sections;
}
