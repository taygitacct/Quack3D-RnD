using System;

// Token: 0x02000516 RID: 1302
public class ResponseMachinePlayAnimation : Response
{
	// Token: 0x060021CF RID: 8655 RVA: 0x000CB588 File Offset: 0x000C9788
	public ResponseMachinePlayAnimation(string animationName, int target, int id, int entityType, float crossfadeDuration, int layer, float normalizedTime)
	{
		this.type = 19;
		this.cmd = 7;
		this.animationName = animationName;
		this.target = target;
		this.id = id;
		this.entityType = entityType;
		this.crossfadeDuration = crossfadeDuration;
		this.layer = layer;
		this.normalizedTime = normalizedTime;
	}

	// Token: 0x04001EAC RID: 7852
	public string animationName;

	// Token: 0x04001EAD RID: 7853
	public int target;

	// Token: 0x04001EAE RID: 7854
	public int id;

	// Token: 0x04001EAF RID: 7855
	public int entityType;

	// Token: 0x04001EB0 RID: 7856
	public float crossfadeDuration;

	// Token: 0x04001EB1 RID: 7857
	public int layer;

	// Token: 0x04001EB2 RID: 7858
	public float normalizedTime;
}
