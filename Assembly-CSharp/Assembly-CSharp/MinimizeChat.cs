using System;
using UnityEngine;

// Token: 0x020005F1 RID: 1521
public class MinimizeChat : MonoBehaviour
{
	// Token: 0x0600263C RID: 9788 RVA: 0x000E12EA File Offset: 0x000DF4EA
	private void Awake()
	{
		SettingsManager.ChatWindowUpdated += this.ToggleChat;
		this.ToggleChat(SettingsManager.ChatWindowSize);
	}

	// Token: 0x0600263D RID: 9789 RVA: 0x000E130D File Offset: 0x000DF50D
	public void OnDestroy()
	{
		SettingsManager.ChatWindowUpdated -= this.ToggleChat;
	}

	// Token: 0x0600263E RID: 9790 RVA: 0x000E1320 File Offset: 0x000DF520
	public void ToggleChatSizeBtn()
	{
		SettingsManager.ChatWindowSize.Set((SettingsManager.ChatWindowSize + 1) % 3, true, true, true);
		this.ToggleChat(SettingsManager.ChatWindowSize);
	}

	// Token: 0x0600263F RID: 9791 RVA: 0x000E1350 File Offset: 0x000DF550
	public void ToggleChat(int size)
	{
		Quaternion localRotation = Quaternion.Euler(0f, 0f, 180f);
		switch (size)
		{
		case 0:
			this.BG.height = 22;
			if (UIGame.ControlScheme == ControlScheme.HANDHELD)
			{
				this.OptionBarArrowButton.localRotation = Quaternion.identity;
			}
			else
			{
				this.OptionBarArrowButton.localRotation = localRotation;
			}
			break;
		case 1:
			this.BG.height = 182;
			if (UIGame.ControlScheme == ControlScheme.HANDHELD)
			{
				this.OptionBarArrowButton.localRotation = Quaternion.identity;
			}
			else
			{
				this.OptionBarArrowButton.localRotation = localRotation;
			}
			break;
		case 2:
			this.BG.height = 382;
			if (UIGame.ControlScheme == ControlScheme.HANDHELD)
			{
				this.OptionBarArrowButton.localRotation = localRotation;
			}
			else
			{
				this.OptionBarArrowButton.localRotation = Quaternion.identity;
			}
			break;
		default:
			this.BG.height = 182;
			break;
		}
		base.BroadcastMessage("UpdateAnchors", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x04002422 RID: 9250
	public UIWidget BG;

	// Token: 0x04002423 RID: 9251
	public Transform OptionBarArrowButton;
}
