using System;
using System.Collections.Generic;

// Token: 0x0200043D RID: 1085
public class RequestFriendSyncIgnore : Request
{
	// Token: 0x060020B9 RID: 8377 RVA: 0x000C9587 File Offset: 0x000C7787
	public RequestFriendSyncIgnore()
	{
		this.type = 24;
	}

	// Token: 0x04001B66 RID: 7014
	public int CharID;

	// Token: 0x04001B67 RID: 7015
	public List<string> ignoreList;

	// Token: 0x04001B68 RID: 7016
	public bool isWhisperEnabled;

	// Token: 0x04001B69 RID: 7017
	public bool isFriendRequestEnabled;

	// Token: 0x04001B6A RID: 7018
	public bool isPartyInviteEnabled;

	// Token: 0x04001B6B RID: 7019
	public bool isGuildInviteEnabled;

	// Token: 0x04001B6C RID: 7020
	public bool isGotoEnabled;
}
