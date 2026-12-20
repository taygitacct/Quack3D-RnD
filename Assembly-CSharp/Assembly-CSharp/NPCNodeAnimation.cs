using System;

// Token: 0x02000323 RID: 803
public class NPCNodeAnimation
{
	// Token: 0x06001BB1 RID: 7089 RVA: 0x000AE18B File Offset: 0x000AC38B
	public NPCNodeAnimation(string anim, float nextAnimDelay)
	{
		this.anim = anim;
		this.nextAnimDelay = nextAnimDelay;
	}

	// Token: 0x04001498 RID: 5272
	public readonly string anim;

	// Token: 0x04001499 RID: 5273
	public readonly float nextAnimDelay;
}
