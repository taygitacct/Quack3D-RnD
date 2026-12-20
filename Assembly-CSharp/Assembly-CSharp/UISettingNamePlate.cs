using System;
using UnityEngine;

// Token: 0x02000613 RID: 1555
public class UISettingNamePlate : MonoBehaviour
{
	// Token: 0x0600278D RID: 10125 RVA: 0x000E8D0C File Offset: 0x000E6F0C
	private void Start()
	{
		if (!Session.MyPlayerData.CheckBitFlag("iu0", 2))
		{
			this.NamePlates[3].gameObject.SetActive(false);
		}
		if (!Session.MyPlayerData.CheckBitFlag("iu0", 8))
		{
			this.NamePlates[4].gameObject.SetActive(false);
		}
		this.savedPlate = (this.currentPlate = Entities.Instance.me.Portrait);
		this.NamePlates[this.currentPlate - 1].value = true;
	}

	// Token: 0x0600278E RID: 10126 RVA: 0x000E8D98 File Offset: 0x000E6F98
	public void OnButtonClick(int plateNumber)
	{
		switch (plateNumber)
		{
		case 1:
			this.currentPlate = plateNumber;
			break;
		case 2:
			if (Session.MyPlayerData.CheckBitFlag("ic9", 63))
			{
				this.currentPlate = plateNumber;
			}
			else
			{
				Confirmation.Show("Guardian Only", "You need to be a Guardian to use this Portrait, would you like to become a Guardian?", delegate(bool b)
				{
					if (b)
					{
						UIIAPStore.Show(false);
					}
				}, false, true, false);
			}
			break;
		case 3:
			if (Session.MyPlayerData.CheckBitFlag("iu0", 16))
			{
				this.currentPlate = plateNumber;
			}
			else
			{
				Confirmation.Show("Dragon Guardian Only", "You need to be a Dragon Guardian to use this portrait, would you like to become a Dragon Guardian?", delegate(bool b)
				{
					if (b)
					{
						UIIAPStore.Show(false);
					}
				}, false, true, false);
			}
			break;
		case 4:
			if (Session.MyPlayerData.CheckBitFlag("iu0", 2))
			{
				this.currentPlate = plateNumber;
			}
			break;
		case 5:
			if (Session.MyPlayerData.CheckBitFlag("iu0", 8))
			{
				this.currentPlate = plateNumber;
			}
			break;
		}
		this.NamePlates[this.currentPlate - 1].value = true;
	}

	// Token: 0x0600278F RID: 10127 RVA: 0x000E8EBF File Offset: 0x000E70BF
	public void OnSaveClick()
	{
		if (this.savedPlate != this.currentPlate)
		{
			this.savedPlate = this.currentPlate;
			Game.Instance.SendEntityPortraitUpdateRequest(this.currentPlate);
		}
	}

	// Token: 0x0400255E RID: 9566
	public UIToggle[] NamePlates;

	// Token: 0x0400255F RID: 9567
	private int savedPlate;

	// Token: 0x04002560 RID: 9568
	private int currentPlate;
}
