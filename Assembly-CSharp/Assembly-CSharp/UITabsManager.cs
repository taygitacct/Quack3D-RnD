using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000786 RID: 1926
public class UITabsManager : MonoBehaviour
{
	// Token: 0x060037B0 RID: 14256 RVA: 0x00184050 File Offset: 0x00182250
	private void Start()
	{
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			this.tabButtons.Add(transform.GetComponent<UIButton>());
		}
		GameObject[] tabPages = this.TabPages;
		for (int i = 0; i < tabPages.Length; i++)
		{
			tabPages[i].SetActive(false);
		}
		this.TabPages[this.DefaultTab].SetActive(true);
	}

	// Token: 0x060037B1 RID: 14257 RVA: 0x001840EC File Offset: 0x001822EC
	public void ChangeTab(int tab)
	{
		GameObject[] tabPages = this.TabPages;
		for (int i = 0; i < tabPages.Length; i++)
		{
			tabPages[i].SetActive(false);
		}
		this.TabPages[tab].SetActive(true);
		IRefreshable component = this.TabPages[tab].GetComponent<IRefreshable>();
		if (component != null)
		{
			component.Refresh();
		}
		foreach (UIButton uibutton in this.tabButtons)
		{
		}
	}

	// Token: 0x040035CE RID: 13774
	[Header("Set to 0 for 1st tab")]
	public int DefaultTab;

	// Token: 0x040035CF RID: 13775
	[Header("Need to set pages in same order as tabs")]
	public GameObject[] TabPages;

	// Token: 0x040035D0 RID: 13776
	private List<UIButton> tabButtons = new List<UIButton>();
}
