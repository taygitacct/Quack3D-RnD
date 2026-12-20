using System;

// Token: 0x02000422 RID: 1058
public class RequestCustomize : Request
{
	// Token: 0x06002096 RID: 8342 RVA: 0x000C90D6 File Offset: 0x000C72D6
	public RequestCustomize()
	{
		this.type = 17;
		this.cmd = 11;
	}

	// Token: 0x04001B0D RID: 6925
	public string HairColor;

	// Token: 0x04001B0E RID: 6926
	public string SkinColorA;

	// Token: 0x04001B0F RID: 6927
	public string SkinColorB;

	// Token: 0x04001B10 RID: 6928
	public string EyeColor;

	// Token: 0x04001B11 RID: 6929
	public string LipColor;

	// Token: 0x04001B12 RID: 6930
	public string BrowColor;

	// Token: 0x04001B13 RID: 6931
	public int hair;

	// Token: 0x04001B14 RID: 6932
	public int braid;

	// Token: 0x04001B15 RID: 6933
	public int stache;

	// Token: 0x04001B16 RID: 6934
	public int beard;
}
