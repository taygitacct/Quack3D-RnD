using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007D8 RID: 2008
	public class ResponseCommandHelp : Response
	{
		// Token: 0x06003871 RID: 14449 RVA: 0x0018566C File Offset: 0x0018386C
		public ResponseCommandHelp()
		{
			this.type = 9;
			this.cmd = 4;
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x00185683 File Offset: 0x00183883
		public ResponseCommandHelp(ChatCommand chatCmd)
		{
			this.type = 9;
			this.cmd = 4;
			this.chatCmd = chatCmd;
		}

		// Token: 0x040036D8 RID: 14040
		public ChatCommand chatCmd;
	}
}
