using System;

// Token: 0x020003D4 RID: 980
public class ChatParam
{
	// Token: 0x0600201B RID: 8219 RVA: 0x000C7F3C File Offset: 0x000C613C
	public ChatParam(string name, string example, bool isOptional = false, string defaultValue = "")
	{
		this.name = name;
		this.example = example;
		this.isOptional = isOptional;
		this.defaultValue = defaultValue;
	}

	// Token: 0x040018F6 RID: 6390
	public readonly string name;

	// Token: 0x040018F7 RID: 6391
	public readonly string example;

	// Token: 0x040018F8 RID: 6392
	public readonly bool isOptional;

	// Token: 0x040018F9 RID: 6393
	public readonly string defaultValue;
}
