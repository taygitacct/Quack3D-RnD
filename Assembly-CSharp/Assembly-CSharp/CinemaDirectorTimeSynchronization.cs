using System;
using CinemaDirector;

// Token: 0x020001AC RID: 428
public class CinemaDirectorTimeSynchronization : TimeSynchronization
{
	// Token: 0x06000725 RID: 1829 RVA: 0x000230FB File Offset: 0x000212FB
	protected override void SetState(float time)
	{
		this.cutScene.RunningTime = time;
		this.cutScene.Play();
	}

	// Token: 0x040005EE RID: 1518
	public Cutscene cutScene;
}
