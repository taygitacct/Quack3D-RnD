using System;
using UnityEngine;

// Token: 0x02000284 RID: 644
public abstract class ClientMovementController : MovementController
{
	// Token: 0x14000019 RID: 25
	// (add) Token: 0x060011E3 RID: 4579 RVA: 0x000684E0 File Offset: 0x000666E0
	// (remove) Token: 0x060011E4 RID: 4580 RVA: 0x00068518 File Offset: 0x00066718
	public event Action<AutoRun> TargetInRange;

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0006854D File Offset: 0x0006674D
	// (set) Token: 0x060011E6 RID: 4582 RVA: 0x00068555 File Offset: 0x00066755
	public bool IsAutoRunEnabled
	{
		get
		{
			return this.isAutoRunEnabled;
		}
		set
		{
			this.isAutoRunEnabled = value;
			if (!this.isAutoRunEnabled)
			{
				this.autoRunTarget = null;
				return;
			}
			this.disableAutorunSteps = 0;
		}
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x00068575 File Offset: 0x00066775
	public virtual void Start()
	{
		this.lastMoveSynchTime = Time.time;
		this.lastSynchPos = base.transform.position;
		this.lastSynchRot = base.transform.localRotation;
		this.lastSyncState = MovementState.None;
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x000685AC File Offset: 0x000667AC
	public void FixedUpdate()
	{
		this.BroadcastMovement(false, false, false);
		this.lastRotFrameValue = base.transform.rotation.eulerAngles.y;
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x060011E9 RID: 4585 RVA: 0x000685E0 File Offset: 0x000667E0
	protected bool ShouldTurnWithCamera
	{
		get
		{
			bool flag = (UIGame.ControlScheme == ControlScheme.HANDHELD || Input.GetMouseButton(1)) && (this.IsMoving() || Entities.Instance.me.IsChargingAoe) && this.autoRunTarget == null;
			bool flag2 = (UIGame.ControlScheme == ControlScheme.HANDHELD || !Input.GetMouseButton(0)) && this.IsMoving() && Entities.Instance.me.TargetTransform != null && this.autoRunTarget == null;
			return flag || flag2;
		}
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x00068668 File Offset: 0x00066868
	public override void LookAt2D(Transform target)
	{
		float y = base.transform.rotation.eulerAngles.y;
		base.LookAt2D(target);
		this.camController.RotateHorizontal(y - base.transform.rotation.eulerAngles.y);
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x000686BA File Offset: 0x000668BA
	public override void Stop()
	{
		base.Stop();
		this.IsAutoRunEnabled = false;
		this.BroadcastMovement(true, false, false);
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x000686D4 File Offset: 0x000668D4
	protected void ApplyAutoRun()
	{
		if (!base.State.IsForward() && this.disableAutorunSteps == 0)
		{
			this.disableAutorunSteps = 1;
		}
		if (base.State.IsForward() && this.disableAutorunSteps == 1)
		{
			this.disableAutorunSteps = 2;
		}
		if (!base.State.IsForward() && this.disableAutorunSteps == 2)
		{
			this.IsAutoRunEnabled = false;
			return;
		}
		if (base.State.IsBackward())
		{
			if (this.IsAutoRunEnabled)
			{
				this.IsAutoRunEnabled = false;
				return;
			}
		}
		else if (this.IsAutoRunEnabled)
		{
			base.State |= MovementState.Forward;
		}
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x0006876C File Offset: 0x0006696C
	protected void TargetAutoRunUpdate()
	{
		if (!this.IsAutoRunEnabled || this.autoRunTarget == null)
		{
			return;
		}
		if (this.IsMoving())
		{
			this.IsAutoRunEnabled = false;
			return;
		}
		this.LookAt2D(this.autoRunTarget);
		if ((base.transform.position - this.autoRunTarget.position).magnitude <= this.range)
		{
			this.IsAutoRunEnabled = false;
			this.BroadcastMovement(true, false, false);
			Action<AutoRun> targetInRange = this.TargetInRange;
			if (targetInRange == null)
			{
				return;
			}
			targetInRange(this.autoRun);
		}
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x00068800 File Offset: 0x00066A00
	public void BroadcastMovement(bool forcesync = false, bool jump = false, bool forceFullPacket = false)
	{
		float time = Time.time;
		Vector3 position = base.transform.position;
		Quaternion localRotation = base.transform.localRotation;
		float y = base.transform.localRotation.eulerAngles.y;
		bool flag = time - this.lastMoveSynchTime > 0.5f;
		bool flag2 = false;
		bool flag3 = Quaternion.Angle(localRotation, this.lastSynchRot) > 15f && time - this.lastRotSynchTime > 0.2f;
		bool flag4 = Mathf.Abs(y - this.lastRotFrameValue) >= 30f;
		if (flag3 || flag4)
		{
			flag2 = true;
		}
		if (forcesync || jump || this.lastSyncState != base.State || flag2 || (flag && this.IsMoving()))
		{
			if (jump)
			{
				this.moveRequest.cmd = 4;
			}
			else if (this.lastSyncState != base.State || forceFullPacket)
			{
				this.moveRequest.cmd = 1;
			}
			else
			{
				this.moveRequest.cmd = 2;
				if (Quaternion.Angle(this.lastSynchRot, localRotation) < 0.01f && Vector3.Distance(this.lastSynchPos, position) < 0.01f)
				{
					return;
				}
			}
			this.lastRotSynchTime = time;
			this.lastMoveSynchTime = time;
			this.lastSynchRot = localRotation;
			this.lastSynchPos = position;
			this.lastSyncState = base.State;
			this.moveRequest.state = base.State;
			this.moveRequest.posX = position.x;
			this.moveRequest.posY = position.y;
			this.moveRequest.posZ = position.z;
			this.moveRequest.rotY = y;
			this.moveRequest.timeStamp = GameTime.realtimeSinceServerStartup;
			AEC.getInstance().sendRequest(this.moveRequest);
		}
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x000689D0 File Offset: 0x00066BD0
	public void SendCollisionSync()
	{
		this.moveRequest.cmd = 3;
		this.lastRotSynchTime = Time.time;
		this.lastMoveSynchTime = Time.time;
		this.lastSynchRot = base.transform.localRotation;
		this.lastSynchPos = base.transform.position;
		this.lastSyncState = base.State;
		this.moveRequest.state = base.State;
		this.moveRequest.posX = base.transform.position.x;
		this.moveRequest.posY = base.transform.position.y;
		this.moveRequest.posZ = base.transform.position.z;
		this.moveRequest.rotY = base.transform.localRotation.eulerAngles.y;
		this.moveRequest.timeStamp = GameTime.realtimeSinceServerStartup;
		AEC.getInstance().sendRequest(this.moveRequest);
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x00068AD2 File Offset: 0x00066CD2
	public void SetCamController(CameraController camController)
	{
		this.camController = camController;
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x00068ADB File Offset: 0x00066CDB
	public void TargetAutoRun(Transform target, float range, AutoRun autoRun)
	{
		this.autoRunTarget = target;
		this.range = range;
		this.IsAutoRunEnabled = true;
		this.autoRun = autoRun;
		this.LookAt2D(target);
	}

	// Token: 0x04000D3C RID: 3388
	private float lastMoveSynchTime;

	// Token: 0x04000D3D RID: 3389
	private float lastRotSynchTime;

	// Token: 0x04000D3E RID: 3390
	private Vector3 lastSynchPos;

	// Token: 0x04000D3F RID: 3391
	private Quaternion lastSynchRot;

	// Token: 0x04000D40 RID: 3392
	private MovementState lastSyncState;

	// Token: 0x04000D41 RID: 3393
	private AutoRun autoRun;

	// Token: 0x04000D42 RID: 3394
	private RequestMovement moveRequest = new RequestMovement();

	// Token: 0x04000D43 RID: 3395
	private const float moveSynchDelta = 0.5f;

	// Token: 0x04000D44 RID: 3396
	private const float rotSynchDelta = 0.2f;

	// Token: 0x04000D45 RID: 3397
	private float lastRotFrameValue;

	// Token: 0x04000D46 RID: 3398
	private int disableAutorunSteps;

	// Token: 0x04000D47 RID: 3399
	protected CameraController camController;

	// Token: 0x04000D48 RID: 3400
	protected Transform autoRunTarget;

	// Token: 0x04000D49 RID: 3401
	private float range;

	// Token: 0x04000D4B RID: 3403
	public bool isAutoRunEnabled;
}
