using System;

// Token: 0x02000310 RID: 784
public class ItemActionChatCommand : ItemAction
{
	// Token: 0x060019ED RID: 6637 RVA: 0x000A4D41 File Offset: 0x000A2F41
	public ItemActionChatCommand(string command) : base(ItemActionType.ChatCommand)
	{
		this.Command = command;
	}

	// Token: 0x0400136E RID: 4974
	public string Command;
}
