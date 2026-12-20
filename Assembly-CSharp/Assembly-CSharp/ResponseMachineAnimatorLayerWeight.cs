using System;

// Token: 0x0200050A RID: 1290
public class ResponseMachineAnimatorLayerWeight : Response
{
	// Token: 0x060021C0 RID: 8640 RVA: 0x000CB376 File Offset: 0x000C9576
	public ResponseMachineAnimatorLayerWeight(int npcID, int layerID, float crossfade, float weight)
	{
		this.type = 19;
		this.cmd = 8;
		this.npcID = npcID;
		this.layerID = layerID;
		this.crossfade = crossfade;
		this.weight = weight;
	}

	// Token: 0x04001E8D RID: 7821
	public int npcID;

	// Token: 0x04001E8E RID: 7822
	public int layerID;

	// Token: 0x04001E8F RID: 7823
	public float crossfade;

	// Token: 0x04001E90 RID: 7824
	public float weight;
}
