using System;
using StatCurves;
using UnityEngine;

// Token: 0x0200018A RID: 394
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Rotate Over Time")]
public class MachineStateRotateOverTime : MachineStateNonStatic, ITimedListener
{
	// Token: 0x17000051 RID: 81
	// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001C6E3 File Offset: 0x0001A8E3
	public float LastServerTimestamp
	{
		get
		{
			return this.lastServerTimeStamp;
		}
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x0001C6EB File Offset: 0x0001A8EB
	private void Start()
	{
		if (this.InteractiveObject is ClientTrigger)
		{
			this.Init();
			this.SetTransformation();
		}
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x0001C706 File Offset: 0x0001A906
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x0001C71F File Offset: 0x0001A91F
	private void Update()
	{
		if (this.update)
		{
			this.timeElapsed += GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
			this.ApplyAction();
		}
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x0001C754 File Offset: 0x0001A954
	public void Init()
	{
		this.start = base.TargetTransform.localEulerAngles;
		this.end = base.TargetTransform.localEulerAngles + this.RotateAddAngle;
		this.distance = 0f;
		if ((this.distance = Mathf.Abs(this.start.x - this.end.x)) > 0f)
		{
			this.AxisType = Interpolator.AxisType.X;
		}
		else if ((this.distance = Mathf.Abs(this.start.y - this.end.y)) > 0f)
		{
			this.AxisType = Interpolator.AxisType.Y;
		}
		else if ((this.distance = Mathf.Abs(this.start.z - this.end.z)) > 0f)
		{
			this.AxisType = Interpolator.AxisType.Z;
		}
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x0001C850 File Offset: 0x0001AA50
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
			else if (num > this.TimeToRotate)
			{
				num = this.TimeToRotate;
			}
			float num2 = (this.TimeToRotate > 0f) ? (num / this.TimeToRotate) : 1f;
			this.timeElapsed += num;
			if (this.InteractiveObject.State == this.State)
			{
				this.current = base.TargetTransform.localEulerAngles;
				this.target = base.TargetTransform.localEulerAngles + this.RotateAddAngle;
			}
			else
			{
				this.current = base.TargetTransform.localEulerAngles + this.RotateAddAngle;
				this.target = base.TargetTransform.localEulerAngles;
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

	// Token: 0x0600063F RID: 1599 RVA: 0x0001C98C File Offset: 0x0001AB8C
	private void SetTransformation()
	{
		if (this.TransformationType == Interpolator.TransformationType.Current)
		{
			if (this.InteractiveObject.State == this.State)
			{
				base.TargetTransform.localEulerAngles += this.RotateAddAngle;
				return;
			}
		}
		else
		{
			if (this.InteractiveObject.State == this.State)
			{
				base.TargetTransform.localEulerAngles = this.end;
				return;
			}
			base.TargetTransform.localEulerAngles = this.start;
		}
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x0001CA08 File Offset: 0x0001AC08
	private void OnMachineStateUpdate(byte state)
	{
		this.Interpolate(state == this.State);
		this.ApplyAction();
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x0001CA20 File Offset: 0x0001AC20
	private void Interpolate(bool active)
	{
		float num = (float)((this.TimeToRotate > 0f) ? 0 : 1);
		this.timeElapsed = 0f;
		if (this.InteractiveObject is BaseMachine)
		{
			float num2 = GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			else if (num2 > this.TimeToRotate)
			{
				num2 = this.TimeToRotate;
			}
			num = ((this.TimeToRotate > 0f) ? (num2 / this.TimeToRotate) : num);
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
			this.current = base.TargetTransform.localEulerAngles;
			if (active)
			{
				this.target = this.current + this.RotateAddAngle;
			}
			else
			{
				this.target = this.current - this.RotateAddAngle;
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
				Vector3 vector = base.InterpolateTransformation(this.EaseType, this.current, this.target, num);
				float num3;
				switch (this.AxisType)
				{
				case Interpolator.AxisType.X:
					num3 = Mathf.Abs(vector.x - this.current.x);
					break;
				case Interpolator.AxisType.Y:
					num3 = Mathf.Abs(vector.y - this.current.y);
					break;
				case Interpolator.AxisType.Z:
					num3 = Mathf.Abs(vector.z - this.current.z);
					break;
				default:
					num3 = 0f;
					break;
				}
				float num4 = num3 / this.distance;
				this.timeElapsed = num4 * this.TimeToRotate;
				base.TargetTransform.localEulerAngles = vector;
			}
			break;
		}
		base.StartTransformation();
	}

	// Token: 0x06000642 RID: 1602 RVA: 0x0001CC84 File Offset: 0x0001AE84
	private void ApplyAction()
	{
		float num;
		if (this.TimeToRotate > 0f)
		{
			num = this.timeElapsed / this.TimeToRotate;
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
		if (this.timeElapsed >= this.TimeToRotate)
		{
			this.update = false;
		}
	}

	// Token: 0x06000643 RID: 1603 RVA: 0x0001CCF1 File Offset: 0x0001AEF1
	protected override void ApplyTransformation(Vector3 transformation)
	{
		base.TargetTransform.localEulerAngles = transformation;
	}

	// Token: 0x04000516 RID: 1302
	public Vector3 RotateAddAngle;

	// Token: 0x04000517 RID: 1303
	public float TimeToRotate;

	// Token: 0x04000518 RID: 1304
	public Interpolator.EaseType EaseType;

	// Token: 0x04000519 RID: 1305
	public Interpolator.TransformationType TransformationType;

	// Token: 0x0400051A RID: 1306
	private Interpolator.AxisType AxisType;

	// Token: 0x0400051B RID: 1307
	private Vector3 start;

	// Token: 0x0400051C RID: 1308
	private Vector3 end;

	// Token: 0x0400051D RID: 1309
	private Vector3 current;

	// Token: 0x0400051E RID: 1310
	private Vector3 target;

	// Token: 0x0400051F RID: 1311
	private float distance;

	// Token: 0x04000520 RID: 1312
	private float timeElapsed;
}
