using System;
using UnityEngine;

// Token: 0x02000189 RID: 393
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Rotate")]
public class MachineStateRotate : MachineStateNonStatic, ITimedListener
{
	// Token: 0x17000050 RID: 80
	// (get) Token: 0x0600062C RID: 1580 RVA: 0x0001C4D9 File Offset: 0x0001A6D9
	public float LastServerTimestamp
	{
		get
		{
			return this.lastServerTimeStamp;
		}
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x0001C4E1 File Offset: 0x0001A6E1
	private void Start()
	{
		if (this.InteractiveObject is ClientTrigger)
		{
			this.Init();
			this.SetTransformation();
			this.Interpolate(this.InteractiveObject.State == this.State);
		}
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x0001C515 File Offset: 0x0001A715
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x0600062F RID: 1583 RVA: 0x0001C52E File Offset: 0x0001A72E
	private void Update()
	{
		if (this.update)
		{
			this.ApplyAction();
		}
	}

	// Token: 0x06000630 RID: 1584 RVA: 0x0001C53E File Offset: 0x0001A73E
	public void Init()
	{
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
	}

	// Token: 0x06000631 RID: 1585 RVA: 0x0001C557 File Offset: 0x0001A757
	public void SyncToServer(bool last)
	{
		this.SetTransformation();
		this.Interpolate(this.InteractiveObject.State == this.State);
	}

	// Token: 0x06000632 RID: 1586 RVA: 0x0001C578 File Offset: 0x0001A778
	private void OnMachineStateUpdate(byte state)
	{
		this.SetTransformation();
		this.Interpolate(state == this.State);
	}

	// Token: 0x06000633 RID: 1587 RVA: 0x0001C58F File Offset: 0x0001A78F
	private void SetTransformation()
	{
		this.current = base.TargetTransform.localEulerAngles;
		this.NormalizeRotation();
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x0001C5A8 File Offset: 0x0001A7A8
	private void Interpolate(bool active)
	{
		if (active)
		{
			if (this.InteractiveObject is BaseMachine)
			{
				float d = GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
				this.current += this.Rotation * d;
				this.NormalizeRotation();
				this.ApplyRotation();
			}
			this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
			this.update = true;
			return;
		}
		this.update = false;
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x0001C618 File Offset: 0x0001A818
	private void NormalizeRotation()
	{
		this.current.x = this.current.x % 360f;
		this.current.y = this.current.y % 360f;
		this.current.z = this.current.z % 360f;
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x0001C67C File Offset: 0x0001A87C
	private void ApplyAction()
	{
		this.current += this.Rotation * (GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp);
		this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
		this.NormalizeRotation();
		this.ApplyRotation();
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x0001C6C8 File Offset: 0x0001A8C8
	private void ApplyRotation()
	{
		base.TargetTransform.localEulerAngles = this.current;
	}

	// Token: 0x04000514 RID: 1300
	public Vector3 Rotation;

	// Token: 0x04000515 RID: 1301
	private Vector3 current;
}
