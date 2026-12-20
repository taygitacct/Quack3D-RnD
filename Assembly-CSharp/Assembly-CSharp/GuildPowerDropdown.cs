using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005D8 RID: 1496
public class GuildPowerDropdown : MonoBehaviour
{
	// Token: 0x0600256A RID: 9578 RVA: 0x000DAFC2 File Offset: 0x000D91C2
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.folderButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnButtonClick));
	}

	// Token: 0x0600256B RID: 9579 RVA: 0x000DAFF5 File Offset: 0x000D91F5
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.folderButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnButtonClick));
	}

	// Token: 0x0600256C RID: 9580 RVA: 0x000DB028 File Offset: 0x000D9228
	public void OnButtonClick(GameObject go)
	{
		this.isOpen = !this.isOpen;
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(this.isOpen);
		}
		this.UpdateIcons();
		foreach (GameObject gameObject2 in this.Contents)
		{
			gameObject2.SetActive(this.isOpen);
		}
		this.table.Reposition();
	}

	// Token: 0x0600256D RID: 9581 RVA: 0x000DB0E4 File Offset: 0x000D92E4
	private void UpdateIcons()
	{
		this.PlusIcon.gameObject.SetActive(!this.isOpen);
		this.MinusIcon.gameObject.SetActive(this.isOpen);
	}

	// Token: 0x04002365 RID: 9061
	public List<GameObject> Contents = new List<GameObject>();

	// Token: 0x04002366 RID: 9062
	public bool isOpen = true;

	// Token: 0x04002367 RID: 9063
	public GameObject PlusIcon;

	// Token: 0x04002368 RID: 9064
	public GameObject MinusIcon;

	// Token: 0x04002369 RID: 9065
	public UITable table;

	// Token: 0x0400236A RID: 9066
	public UILabel lblTitle;

	// Token: 0x0400236B RID: 9067
	public UIButton folderButton;
}
