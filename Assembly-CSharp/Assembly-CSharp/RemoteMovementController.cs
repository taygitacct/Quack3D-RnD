using System;
using UnityEngine;

// Token: 0x0200028B RID: 651
public class RemoteMovementController : MovementController
{
	// Token: 0x06001228 RID: 4648 RVA: 0x00069A5C File Offset: 0x00067C5C
	public void Update()
	{
		if (this.syncRot)
		{
			this.syncRotTime += Time.deltaTime * 5f;
			base.transform.rotation = Quaternion.Euler(0f, Mathf.Lerp(this.currY, this.targetY, this.syncRotTime), 0f);
			if (Mathf.Abs(this.targetY - base.transform.eulerAngles.y) < 1f)
			{
				this.syncRot = false;
			}
		}
		if (this.syncPos)
		{
			Vector3 b = this.currpos;
			this.syncPosTime = Mathf.Clamp01(this.syncPosTime + Time.deltaTime * 4f);
			this.currpos = this.diffpos * this.syncPosTime;
			base.transform.position += this.currpos - b;
			if ((this.diffpos - this.currpos).sqrMagnitude < 0.001f)
			{
				this.syncPos = false;
			}
		}
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x00069B74 File Offset: 0x00067D74
	public void UpdateRemote(ResponseMovement r, Player player)
	{
		if (player.OwnedMachine != null)
		{
			return;
		}
		base.State = r.state;
		Vector3 vector = new Vector3(r.posX, r.posY, r.posZ);
		if ((base.transform.position - vector).sqrMagnitude > 16f)
		{
			base.transform.position = vector;
			return;
		}
		this.syncPos = true;
		this.syncRot = true;
		this.syncPosTime = 0f;
		this.currpos = Vector3.zero;
		this.diffpos = vector - base.transform.position;
		this.syncRotTime = 0f;
		this.currY = base.transform.eulerAngles.y;
		this.targetY = r.rotY;
		float num = this.targetY - this.currY;
		if (num > 180f)
		{
			this.targetY -= 360f;
		}
		else if (num < -180f)
		{
			this.targetY += 360f;
		}
		if (r.cmd == 4)
		{
			base.OnJump();
		}
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x00069C9D File Offset: 0x00067E9D
	public override void Stop()
	{
		base.Stop();
		this.syncPos = false;
		this.syncRot = false;
	}

	// Token: 0x04000D6A RID: 3434
	private bool syncRot;

	// Token: 0x04000D6B RID: 3435
	private bool syncPos;

	// Token: 0x04000D6C RID: 3436
	private Vector3 diffpos = Vector3.zero;

	// Token: 0x04000D6D RID: 3437
	private Vector3 currpos = Vector3.zero;

	// Token: 0x04000D6E RID: 3438
	private float currY;

	// Token: 0x04000D6F RID: 3439
	private float targetY;

	// Token: 0x04000D70 RID: 3440
	private float syncPosTime;

	// Token: 0x04000D71 RID: 3441
	private float syncRotTime;
}
