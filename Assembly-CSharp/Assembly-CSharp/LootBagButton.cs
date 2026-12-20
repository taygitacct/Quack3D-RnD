using System;
using UnityEngine;

// Token: 0x020005E8 RID: 1512
public class LootBagButton : MonoBehaviour
{
	// Token: 0x060025D0 RID: 9680 RVA: 0x000DD266 File Offset: 0x000DB466
	protected void Awake()
	{
		SettingsManager.KeyMappingUpdated += this.UpdateHotkeyDisplay;
		this.UpdateHotkeyDisplay();
	}

	// Token: 0x060025D1 RID: 9681 RVA: 0x000DD27F File Offset: 0x000DB47F
	protected void OnDestroy()
	{
		SettingsManager.KeyMappingUpdated -= this.UpdateHotkeyDisplay;
	}

	// Token: 0x060025D2 RID: 9682 RVA: 0x000DD292 File Offset: 0x000DB492
	private void UpdateHotkeyDisplay()
	{
		if (this.HotKey == null)
		{
			return;
		}
		if (SettingsManager.GetKeyCodeByAction(InputAction.OpenLoot) != KeyCode.None)
		{
			this.HotKey.text = SettingsManager.GetHotkeyByAction(InputAction.OpenLoot);
			return;
		}
		this.HotKey.text = "";
	}

	// Token: 0x040023AC RID: 9132
	public UILabel HotKey;
}
