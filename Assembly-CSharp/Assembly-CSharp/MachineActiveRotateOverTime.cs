using System;
using StatCurves;
using UnityEngine;

// Token: 0x02000172 RID: 370
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Rotate Over Time")]
public class MachineActiveRotateOverTime : MachineActiveNonStatic, ITimedListener
{
	// Token: 0x17000049 RID: 73
	// (get) Token: 0x06000595 RID: 1429 RVA: 0x00018E8F File Offset: 0x0001708F
	public float LastServerTimestamp
	{
		get
		{
			return this.lastServerTimeStamp;
		}
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x00018E97 File Offset: 0x00017097
	public void Start()
	{
		if (this.InteractiveObject is ClientTrigger)
		{
			this.Init();
			this.SetTransformation();
		}
	}

	// Token: 0x06000597 RID: 1431 RVA: 0x00018EB2 File Offset: 0x000170B2
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x00018ECB File Offset: 0x000170CB
	private void Update()
	{
		if (this.update)
		{
			this.timeElapsed += GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
			this.ApplyAction();
		}
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x00018F00 File Offset: 0x00017100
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
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x00018FFC File Offset: 0x000171FC
	public void SyncToServer(bool last)
	{
		if (last)
		{
			if (this.TransformationType != Interpolator.TransformationType.Current)
			{
				this.Interpolate(this.InteractiveObject.IsActive);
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
			if (this.InteractiveObject.IsActive)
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

	// Token: 0x0600059B RID: 1435 RVA: 0x0001912C File Offset: 0x0001732C
	private void SetTransformation()
	{
		if (this.TransformationType == Interpolator.TransformationType.Current)
		{
			if (this.InteractiveObject.IsActive)
			{
				base.TargetTransform.localEulerAngles += this.RotateAddAngle;
				return;
			}
		}
		else
		{
			if (this.InteractiveObject.IsActive)
			{
				base.TargetTransform.localEulerAngles = this.end;
				return;
			}
			base.TargetTransform.localEulerAngles = this.start;
		}
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x0001919C File Offset: 0x0001739C
	private void OnMachineActiveUpdate(bool active)
	{
		this.Interpolate(active);
		this.ApplyAction();
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x000191AC File Offset: 0x000173AC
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

	// Token: 0x0600059E RID: 1438 RVA: 0x00019410 File Offset: 0x00017610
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

	// Token: 0x0600059F RID: 1439 RVA: 0x0001947D File Offset: 0x0001767D
	protected override void ApplyTransformation(Vector3 transformation)
	{
		base.TargetTransform.localEulerAngles = transformation;
	}

	// Token: 0x040004A5 RID: 1189
	public Vector3 RotateAddAngle;

	// Token: 0x040004A6 RID: 1190
	public float TimeToRotate;

	// Token: 0x040004A7 RID: 1191
	public Interpolator.EaseType EaseType;

	// Token: 0x040004A8 RID: 1192
	public Interpolator.TransformationType TransformationType;

	// Token: 0x040004A9 RID: 1193
	private Interpolator.AxisType AxisType;

	// Token: 0x040004AA RID: 1194
	private Vector3 start;

	// Token: 0x040004AB RID: 1195
	private Vector3 end;

	// Token: 0x040004AC RID: 1196
	private Vector3 current;

	// Token: 0x040004AD RID: 1197
	private Vector3 target;

	// Token: 0x040004AE RID: 1198
	private float distance;

	// Token: 0x040004AF RID: 1199
	private float timeElapsed;
}
