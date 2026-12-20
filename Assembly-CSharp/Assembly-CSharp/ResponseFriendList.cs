using System;
using System.Collections.Generic;

// Token: 0x020004EC RID: 1260
public class ResponseFriendList : Response
{
	// Token: 0x06002198 RID: 8600 RVA: 0x000CB01D File Offset: 0x000C921D
	public ResponseFriendList()
	{
		this.type = 29;
		this.cmd = 4;
	}

	// Token: 0x06002199 RID: 8601 RVA: 0x000CB034 File Offset: 0x000C9234
	public ResponseFriendList(List<FriendData> list)
	{
		this.type = 29;
		this.cmd = 4;
		this.Friends = list;
	}

	// Token: 0x04001DFA RID: 7674
	public List<FriendData> Friends;
}
