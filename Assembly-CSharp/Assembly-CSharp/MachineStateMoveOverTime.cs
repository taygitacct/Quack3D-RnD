using System;
using StatCurves;
using UnityEngine;

// Token: 0x02000182 RID: 386
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Move Over Time")]
public class MachineStateMoveOverTime : MachineStateNonStatic, ITimedListener
{
	// Token: 0x1700004C RID: 76
	// (get) Token: 0x06000601 RID: 1537 RVA: 0x0001B9A9 File Offset: 0x00019BA9
	public float LastServerTimestamp
	{
		get
		{
			return this.lastServerTimeStamp;
		}
	}

	// Token: 0x06000602 RID: 1538 RVA: 0x0001B9B1 File Offset: 0x00019BB1
	private void Start()
	{
		if (this.InteractiveObject is ClientTrigger)
		{
			this.Init();
			this.SetTransformation();
		}
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x0001B9CC File Offset: 0x00019BCC
	private void OnDestroy()
	{
		if (this.InteractiveObject != null)
		{
			this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
		}
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x0001B9F3 File Offset: 0x00019BF3
	private void Update()
	{
		if (this.update)
		{
			this.timeElapsed += GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
			this.ApplyAction();
		}
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x0001BA28 File Offset: 0x00019C28
	public void Init()
	{
		this.start = base.TargetTransform.position;
		switch (this.SpaceType)
		{
		case Interpolator.SpaceType.Local:
			this.end = base.TargetTransform.position + this.PositionTo;
			break;
		case Interpolator.SpaceType.Global:
			this.end = this.PositionTo;
			break;
		case Interpolator.SpaceType.Parent:
			this.end = base.TargetTransform.parent.TransformPoint(this.PositionTo);
			break;
		}
		this.distance = Mathf.Abs(Vector3.Distance(this.start, this.end));
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x0001BADC File Offset: 0x00019CDC
	public void SyncToServer(bool last)
	{
		if (last)
		{
			if (this.TransformationType != Interpolator.TransformationType.Current)
			{
				this.Interpolate(this.InteractiveObject.State == this.State);
				this.ApplyAction();
				return;
			}
			float num = GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			if (num < 0f)
			{
				num = 0f;
			}
			else if (num > this.TimeToMove)
			{
				num = this.TimeToMove;
			}
			float num2 = (this.TimeToMove > 0f) ? (num / this.TimeToMove) : 1f;
			this.timeElapsed += num;
			if (this.InteractiveObject.State == this.State)
			{
				this.current = base.TargetTransform.position;
				this.target = base.TargetTransform.position + this.PositionTo;
			}
			else
			{
				this.current = base.TargetTransform.position + this.PositionTo;
				this.target = base.TargetTransform.position;
			}
			base.InterpolateTransformation(this.EaseType, this.current, this.target, num2);
			this.ApplyAction();
			if (num2 < 1f)
			{
				base.StartTransformation();
				return;
			}
		}
		else
		{
			this.SetTransformation();
		}
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x0001BC18 File Offset: 0x00019E18
	private void SetTransformation()
	{
		if (this.TransformationType == Interpolator.TransformationType.Current)
		{
			if (this.InteractiveObject.State == this.State)
			{
				base.TargetTransform.position += this.PositionTo;
				return;
			}
		}
		else
		{
			if (this.InteractiveObject.State == this.State)
			{
				base.TargetTransform.position = this.end;
				return;
			}
			base.TargetTransform.position = this.start;
		}
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x0001BC94 File Offset: 0x00019E94
	private void OnMachineStateUpdate(byte state)
	{
		this.Interpolate(state == this.State);
		this.ApplyAction();
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x0001BCAC File Offset: 0x00019EAC
	private void Interpolate(bool active)
	{
		float num = (float)((this.TimeToMove > 0f) ? 0 : 1);
		this.timeElapsed = 0f;
		if (this.InteractiveObject is BaseMachine)
		{
			float num2 = GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			else if (num2 > this.TimeToMove)
			{
				num2 = this.TimeToMove;
			}
			num = ((this.TimeToMove > 0f) ? (num2 / this.TimeToMove) : num);
			this.timeElapsed += num2;
		}
		switch (this.TransformationType)
		{
		case Interpolator.TransformationType.Snap:
			if (active)
			{
				this.current = this.start;
				this.target = this.end;
			}
			else
			{
				this.current = this.end;
				this.target = this.start;
			}
			base.InterpolateTransformation(this.EaseType, this.current, this.target, num);
			break;
		case Interpolator.TransformationType.Current:
			this.current = base.TargetTransform.position;
			if (active)
			{
				this.target = this.current + this.PositionTo;
			}
			else
			{
				this.target = this.current - this.PositionTo;
			}
			base.InterpolateTransformation(this.EaseType, this.current, this.target, num);
			break;
		case Interpolator.TransformationType.Interpolate:
			if (active)
			{
				this.current = this.start;
				this.target = this.end;
			}
			else
			{
				this.current = this.end;
				this.target = this.start;
			}
			if (this.distance > 0f)
			{
				base.InterpolateTransformation(this.EaseType, this.current, this.target, num);
				float num3 = Mathf.Abs(Vector3.Distance(base.TargetTransform.position, this.current)) / this.distance;
				this.timeElapsed += num3 * this.TimeToMove;
			}
			break;
		}
		base.StartTransformation();
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x0001BEA8 File Offset: 0x0001A0A8
	private void ApplyAction()
	{
		float num;
		if (this.TimeToMove > 0f)
		{
			num = this.timeElapsed / this.TimeToMove;
			if (num > 1f)
			{
				num = 1f;
			}
		}
		else
		{
			num = 1f;
		}
		base.InterpolateTransformation(this.EaseType, this.current, this.target, num);
		if (this.timeElapsed >= this.TimeToMove)
		{
			this.update = false;
		}
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x0001BF15 File Offset: 0x0001A115
	protected override void ApplyTransformation(Vector3 transformation)
	{
		base.TargetTransform.position = transformation;
	}

	// Token: 0x040004F7 RID: 1271
	public Vector3 PositionTo;

	// Token: 0x040004F8 RID: 1272
	public float TimeToMove;

	// Token: 0x040004F9 RID: 1273
	public Interpolator.EaseType EaseType;

	// Token: 0x040004FA RID: 1274
	public Interpolator.SpaceType SpaceType;

	// Token: 0x040004FB RID: 1275
	public Interpolator.TransformationType TransformationType;

	// Token: 0x040004FC RID: 1276
	private Vector3 start;

	// Token: 0x040004FD RID: 1277
	private Vector3 end;

	// Token: 0x040004FE RID: 1278
	private Vector3 current;

	// Token: 0x040004FF RID: 1279
	private Vector3 target;

	// Token: 0x04000500 RID: 1280
	private float distance;

	// Token: 0x04000501 RID: 1281
	private float timeElapsed;
}
