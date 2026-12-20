using System;
using UnityEngine;

// Token: 0x02000286 RID: 646
public abstract class MovementController : MonoBehaviour
{
	// Token: 0x1700025C RID: 604
	// (get) Token: 0x060011F7 RID: 4599 RVA: 0x00068CC4 File Offset: 0x00066EC4
	// (set) Token: 0x060011F8 RID: 4600 RVA: 0x00068CCC File Offset: 0x00066ECC
	public MovementState State
	{
		get
		{
			return this.state;
		}
		set
		{
			this.previousState = this.state;
			this.state = value;
			if (this.previousState == MovementState.None && this.state != MovementState.None)
			{
				Action moved = this.Moved;
				if (moved == null)
				{
					return;
				}
				moved();
			}
		}
	}

	// Token: 0x1400001A RID: 26
	// (add) Token: 0x060011F9 RID: 4601 RVA: 0x00068D04 File Offset: 0x00066F04
	// (remove) Token: 0x060011FA RID: 4602 RVA: 0x00068D3C File Offset: 0x00066F3C
	public event Action Jumped;

	// Token: 0x1400001B RID: 27
	// (add) Token: 0x060011FB RID: 4603 RVA: 0x00068D74 File Offset: 0x00066F74
	// (remove) Token: 0x060011FC RID: 4604 RVA: 0x00068DAC File Offset: 0x00066FAC
	public event Action Moved;

	// Token: 0x060011FD RID: 4605 RVA: 0x00068DE1 File Offset: 0x00066FE1
	public void Jump()
	{
		if (!Entities.Instance.me.TryMove())
		{
			return;
		}
		this.OnJump();
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x00068DFB File Offset: 0x00066FFB
	protected void OnJump()
	{
		if (base.enabled && this.Jumped != null)
		{
			this.Jumped();
		}
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x00068E18 File Offset: 0x00067018
	public virtual void LookAt2D(Transform target)
	{
		if (target == null)
		{
			return;
		}
		float num = Util.SignedAngleBetween(Vector3.forward, target.position - base.transform.position, Vector3.up);
		if (Mathf.Abs(base.transform.rotation.eulerAngles.y - num) > 1f)
		{
			base.transform.rotation = Quaternion.Euler(0f, num, 0f);
		}
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x00068E96 File Offset: 0x00067096
	public virtual void Stop()
	{
		this.State = MovementState.None;
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x06001201 RID: 4609 RVA: 0x00068E9F File Offset: 0x0006709F
	// (set) Token: 0x06001202 RID: 4610 RVA: 0x00068EA7 File Offset: 0x000670A7
	public bool IsEnabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			if (base.enabled != value)
			{
				base.enabled = value;
				if (!base.enabled)
				{
					this.Stop();
				}
			}
		}
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x00068EC7 File Offset: 0x000670C7
	public virtual bool IsMoving()
	{
		return this.State.IsMoving();
	}

	// Token: 0x04000D4F RID: 3407
	private MovementState previousState;

	// Token: 0x04000D50 RID: 3408
	private MovementState state;
}
