using System;
using System.Linq;
using UnityEngine;

// Token: 0x02000653 RID: 1619
public class UIChatCommandItem : MonoBehaviour
{
	// Token: 0x06002A2A RID: 10794 RVA: 0x000F7494 File Offset: 0x000F5694
	public void Load(ChatCommand chatCommand)
	{
		this.chatCommand = chatCommand;
		this.title.text = "/" + chatCommand.command;
		foreach (string str in chatCommand.aliases)
		{
			UILabel uilabel = this.title;
			uilabel.text = uilabel.text + ", /" + str;
		}
		this.description.text = chatCommand.description;
	}

	// Token: 0x06002A2B RID: 10795 RVA: 0x000F7530 File Offset: 0x000F5730
	private void OnClick()
	{
		Chat.Instance.chatInput.mInput.value = "/" + this.chatCommand.command;
		if (this.chatCommand.args.Any((ChatParam arg) => !arg.isOptional))
		{
			UIInput mInput = Chat.Instance.chatInput.mInput;
			mInput.value += " ";
		}
		Chat.Instance.Focus();
	}

	// Token: 0x06002A2C RID: 10796 RVA: 0x000F75C5 File Offset: 0x000F57C5
	public void OnTooltip(bool show)
	{
		if (this.chatCommand == null)
		{
			return;
		}
		if (show)
		{
			Tooltip.ShowAtPosition("[000000]" + this.chatCommand.HelpMessage, UIGame.Instance.MouseToolTipPosition, UIWidget.Pivot.TopRight);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x040027EE RID: 10222
	public UILabel title;

	// Token: 0x040027EF RID: 10223
	public UILabel description;

	// Token: 0x040027F0 RID: 10224
	private ChatCommand chatCommand;
}
