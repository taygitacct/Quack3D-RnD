using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005D7 RID: 1495
public class GuildDropDown : MonoBehaviour
{
	// Token: 0x06002565 RID: 9573 RVA: 0x000DAE4E File Offset: 0x000D904E
	private void Start()
	{
		this.Refresh();
	}

	// Token: 0x06002566 RID: 9574 RVA: 0x000DAE58 File Offset: 0x000D9058
	private void Refresh()
	{
		this.PlusIcon.gameObject.SetActive(!this.isOpen);
		this.MinusIcon.gameObject.SetActive(this.isOpen);
		if (this.entity.IsInGuild)
		{
			this.guildName.text = this.entity.guildName;
			this.guildTag.text = this.entity.guildTag;
		}
	}

	// Token: 0x06002567 RID: 9575 RVA: 0x000DAED0 File Offset: 0x000D90D0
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

	// Token: 0x06002568 RID: 9576 RVA: 0x000DAF48 File Offset: 0x000D9148
	public void Load(Player entity)
	{
		this.entity = entity;
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(this.isOpen);
		}
	}

	// Token: 0x0400235C RID: 9052
	public UIGrid Grid;

	// Token: 0x0400235D RID: 9053
	public List<GameObject> Contents = new List<GameObject>();

	// Token: 0x0400235E RID: 9054
	public GameObject[] Hidden;

	// Token: 0x0400235F RID: 9055
	public bool isOpen = true;

	// Token: 0x04002360 RID: 9056
	public GameObject PlusIcon;

	// Token: 0x04002361 RID: 9057
	public GameObject MinusIcon;

	// Token: 0x04002362 RID: 9058
	public UILabel guildName;

	// Token: 0x04002363 RID: 9059
	public UILabel guildTag;

	// Token: 0x04002364 RID: 9060
	private Player entity;
}
