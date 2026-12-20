using System;
using UnityEngine;

namespace FlyingWormConsole3
{
	// Token: 0x0200084B RID: 2123
	public class ConsoleProRemoteServer : MonoBehaviour
	{
		// Token: 0x06003A3F RID: 14911 RVA: 0x0018F33D File Offset: 0x0018D53D
		public void Awake()
		{
			Debug.Log("Console Pro Remote Server is disabled in release mode, please use a Development build or define DEBUG to use it");
		}

		// Token: 0x04003971 RID: 14705
		public bool useNATPunch;

		// Token: 0x04003972 RID: 14706
		public int port = 51000;
	}
}
