using System;

// Token: 0x02000023 RID: 35
public struct ScreenSize
{
	// Token: 0x0600010D RID: 269 RVA: 0x000094D5 File Offset: 0x000076D5
	public ScreenSize(string name, int width)
	{
		this.name = name;
		this.width = width;
	}

	// Token: 0x040000F4 RID: 244
	public string name;

	// Token: 0x040000F5 RID: 245
	public int width;
}
