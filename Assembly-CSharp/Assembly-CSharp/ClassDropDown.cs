using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005C5 RID: 1477
public class ClassDropDown : MonoBehaviour
{
	// Token: 0x060024FB RID: 9467 RVA: 0x000D8E70 File Offset: 0x000D7070
	private void Start()
	{
		this.Refresh();
	}

	// Token: 0x060024FC RID: 9468 RVA: 0x000D8E78 File Offset: 0x000D7078
	private void Refresh()
	{
		this.PlusIcon.gameObject.SetActive(!this.isOpen);
		this.MinusIcon.gameObject.SetActive(this.isOpen);
	}

	// Token: 0x060024FD RID: 9469 RVA: 0x000D8EAC File Offset: 0x000D70AC
	public void OnButtonClick()
	{
		this.isOpen = !this.isOpen;
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(this.isOpen);
		}
		this.Refresh();
		this.Grid.Reposition();
	}

	// Token: 0x040022FF RID: 8959
	public UIGrid Grid;

	// Token: 0x04002300 RID: 8960
	public int Tier;

	// Token: 0x04002301 RID: 8961
	public UILabel Label;

	// Token: 0x04002302 RID: 8962
	public List<GameObject> Contents = new List<GameObject>();

	// Token: 0x04002303 RID: 8963
	public bool isOpen = true;

	// Token: 0x04002304 RID: 8964
	public GameObject PlusIcon;

	// Token: 0x04002305 RID: 8965
	public GameObject MinusIcon;
}
