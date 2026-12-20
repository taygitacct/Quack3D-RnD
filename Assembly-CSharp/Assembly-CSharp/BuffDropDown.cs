using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005BF RID: 1471
public class BuffDropDown : MonoBehaviour
{
	// Token: 0x060024B5 RID: 9397 RVA: 0x000D7447 File Offset: 0x000D5647
	public void Add(GameObject content)
	{
		this.Contents.Add(content);
		content.transform.SetSiblingIndex(base.transform.GetSiblingIndex() + 1);
	}

	// Token: 0x060024B6 RID: 9398 RVA: 0x000D7470 File Offset: 0x000D5670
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

	// Token: 0x060024B7 RID: 9399 RVA: 0x000D74E4 File Offset: 0x000D56E4
	public void Refresh()
	{
		this.PlusIcon.gameObject.SetActive(!this.isOpen);
		this.MinusIcon.gameObject.SetActive(this.isOpen);
	}

	// Token: 0x060024B8 RID: 9400 RVA: 0x000D7518 File Offset: 0x000D5718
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

	// Token: 0x040022D4 RID: 8916
	public UIGrid Grid;

	// Token: 0x040022D5 RID: 8917
	public List<GameObject> Contents = new List<GameObject>();

	// Token: 0x040022D6 RID: 8918
	public bool isOpen = true;

	// Token: 0x040022D7 RID: 8919
	public GameObject PlusIcon;

	// Token: 0x040022D8 RID: 8920
	public GameObject MinusIcon;
}
