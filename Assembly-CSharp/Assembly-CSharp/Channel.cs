using System;

// Token: 0x020002E0 RID: 736
public class Channel
{
	// Token: 0x060015F9 RID: 5625 RVA: 0x000878ED File Offset: 0x00085AED
	public Channel(int id, int type)
	{
		this.id = id;
		this.type = type;
	}

	// Token: 0x040010D6 RID: 4310
	public int id;

	// Token: 0x040010D7 RID: 4311
	public string name;

	// Token: 0x040010D8 RID: 4312
	public string desc;

	// Token: 0x040010D9 RID: 4313
	public int type;

	// Token: 0x040010DA RID: 4314
	public const int Type_Instance = 0;

	// Token: 0x040010DB RID: 4315
	public const int Type_Stack = 1;

	// Token: 0x040010DC RID: 4316
	public const int Type_Trade = 2;
}
