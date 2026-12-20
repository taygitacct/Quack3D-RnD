using System;
using UnityEngine;

// Token: 0x02000713 RID: 1811
public class RotateOnTick : MonoBehaviour
{
	// Token: 0x0600346E RID: 13422 RVA: 0x00170783 File Offset: 0x0016E983
	private void Start()
	{
		base.InvokeRepeating("Rotate", this.TickDelay, this.TickDelay);
	}

	// Token: 0x0600346F RID: 13423 RVA: 0x0017079C File Offset: 0x0016E99C
	private void Rotate()
	{
		base.transform.Rotate(this.RotationX, this.RotationY, this.RotationZ);
	}

	// Token: 0x04003239 RID: 12857
	public float TickDelay;

	// Token: 0x0400323A RID: 12858
	public float RotationX;

	// Token: 0x0400323B RID: 12859
	public float RotationY;

	// Token: 0x0400323C RID: 12860
	public float RotationZ;
}
