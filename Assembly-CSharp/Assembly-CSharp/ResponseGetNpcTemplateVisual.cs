using System;

// Token: 0x02000401 RID: 1025
public class ResponseGetNpcTemplateVisual : Response
{
	// Token: 0x0600206B RID: 8299 RVA: 0x000C8C08 File Offset: 0x000C6E08
	public ResponseGetNpcTemplateVisual()
	{
		this.type = 46;
		this.cmd = 72;
	}

	// Token: 0x04001AA7 RID: 6823
	public int NpcID;

	// Token: 0x04001AA8 RID: 6824
	public string Name;

	// Token: 0x04001AA9 RID: 6825
	public EntityAsset Asset;

	// Token: 0x04001AAA RID: 6826
	public float SizeScaleMin;

	// Token: 0x04001AAB RID: 6827
	public float SizeScaleMax;

	// Token: 0x04001AAC RID: 6828
	public string Message;
}
