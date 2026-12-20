using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020002E1 RID: 737
public class ChannelManager
{
	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x060015FA RID: 5626 RVA: 0x00087903 File Offset: 0x00085B03
	public static ChannelManager Instance
	{
		get
		{
			if (ChannelManager.mInstance == null)
			{
				ChannelManager.mInstance = new ChannelManager();
			}
			return ChannelManager.mInstance;
		}
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x0008791B File Offset: 0x00085B1B
	private ChannelManager()
	{
		this.channellist = new Dictionary<int, Channel>();
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x0008792E File Offset: 0x00085B2E
	public void CreateChannel(int id, int type)
	{
		this.channellist[type] = new Channel(id, type);
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x00087944 File Offset: 0x00085B44
	public void DestroyChannel(int id)
	{
		Channel channel = (from p in this.channellist.Values
		where p.id == id
		select p).FirstOrDefault<Channel>();
		if (channel != null)
		{
			this.channellist.Remove(channel.type);
		}
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x00087995 File Offset: 0x00085B95
	public Channel GetChannelByType(int type)
	{
		if (this.channellist.ContainsKey(type))
		{
			return this.channellist[type];
		}
		return null;
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x000879B3 File Offset: 0x00085BB3
	public void Clear()
	{
		this.channellist.Clear();
	}

	// Token: 0x040010DD RID: 4317
	private Dictionary<int, Channel> channellist;

	// Token: 0x040010DE RID: 4318
	private static ChannelManager mInstance;
}
