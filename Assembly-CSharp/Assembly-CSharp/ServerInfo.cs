using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200058F RID: 1423
public class ServerInfo
{
	// Token: 0x17000437 RID: 1079
	// (get) Token: 0x0600231F RID: 8991 RVA: 0x000D0750 File Offset: 0x000CE950
	public bool IsLocalhost
	{
		get
		{
			return this.Name == "Localhost";
		}
	}

	// Token: 0x17000438 RID: 1080
	// (get) Token: 0x06002320 RID: 8992 RVA: 0x000D0762 File Offset: 0x000CE962
	public string DisplayName
	{
		get
		{
			if (!this.IsLocalhost)
			{
				return this.Name;
			}
			return this.Name + " - " + Main.Environment.ToString();
		}
	}

	// Token: 0x06002321 RID: 8993 RVA: 0x000D0793 File Offset: 0x000CE993
	public void Save()
	{
		PlayerPrefs.SetString("CurrentServer", this.Name);
		PlayerPrefs.SetInt("CurrentServerID", this.ID);
		PlayerPrefs.Save();
	}

	// Token: 0x04002060 RID: 8288
	public int ID;

	// Token: 0x04002061 RID: 8289
	public int SortIndex;

	// Token: 0x04002062 RID: 8290
	public string Name;

	// Token: 0x04002063 RID: 8291
	public string HostName;

	// Token: 0x04002064 RID: 8292
	public int Port;

	// Token: 0x04002065 RID: 8293
	public string WsUrl;

	// Token: 0x04002066 RID: 8294
	public int WsPort;

	// Token: 0x04002067 RID: 8295
	public int UserCount;

	// Token: 0x04002068 RID: 8296
	public int MaxUsers;

	// Token: 0x04002069 RID: 8297
	public bool State;

	// Token: 0x0400206A RID: 8298
	public bool Chat;

	// Token: 0x0400206B RID: 8299
	public string Language;

	// Token: 0x0400206C RID: 8300
	public int AccessLevel;

	// Token: 0x0400206D RID: 8301
	public string Region;

	// Token: 0x0400206E RID: 8302
	public static List<ServerInfo> Servers = new List<ServerInfo>();
}
