using System;

// Token: 0x02000026 RID: 38
public class FStop
{
	// Token: 0x17000024 RID: 36
	// (get) Token: 0x06000111 RID: 273 RVA: 0x0000956C File Offset: 0x0000776C
	public static FStop[] list
	{
		get
		{
			return FStop.l;
		}
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00009573 File Offset: 0x00007773
	static FStop()
	{
		if (FStop.list == null || FStop.list.Length == 0)
		{
			FStop.InitList();
		}
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00009589 File Offset: 0x00007789
	public FStop(string name, float fstop)
	{
		this.name = name;
		this.fstop = fstop;
	}

	// Token: 0x06000114 RID: 276 RVA: 0x000095A0 File Offset: 0x000077A0
	private static void InitList()
	{
		FStop.l = new FStop[]
		{
			new FStop("f1.4", 1.4f),
			new FStop("f2", 2f),
			new FStop("f2.8", 2.8f),
			new FStop("f4", 4f),
			new FStop("f5.6", 5.6f),
			new FStop("f8", 8f),
			new FStop("f11", 11f),
			new FStop("f16", 16f),
			new FStop("f22", 22f)
		};
	}

	// Token: 0x040000FF RID: 255
	private static FStop[] l;

	// Token: 0x04000100 RID: 256
	public float fstop;

	// Token: 0x04000101 RID: 257
	public string name;
}
