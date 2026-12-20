using System;

// Token: 0x0200024E RID: 590
internal class RequestEditApopText : Request
{
	// Token: 0x06000FF8 RID: 4088 RVA: 0x0005DB31 File Offset: 0x0005BD31
	public RequestEditApopText()
	{
		this.type = 34;
		this.cmd = 9;
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x0005DB49 File Offset: 0x0005BD49
	public RequestEditApopText(int _apopID, string _updatedText)
	{
		this.type = 34;
		this.cmd = 9;
		this.updatedText = _updatedText;
		this.apopID = _apopID;
	}

	// Token: 0x04000BC8 RID: 3016
	public int apopID;

	// Token: 0x04000BC9 RID: 3017
	public string updatedText;
}
