using System;
using StatCurves;
using UnityEngine;

// Token: 0x0200018C RID: 396
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Scale Over Time")]
public class MachineStateScaleOverTime : MachineStateNonStatic, ITimedListener
{
	// Token: 0x17000052 RID: 82
	// (get) Token: 0x0600064C RID: 1612 RVA: 0x0001CDFD File Offset: 0x0001AFFD
	public float LastServerTimestamp
	{
		get
		{
			return this.lastServerTimeStamp;
		}
	}

	// Token: 0x0600064D RID: 1613 RVA: 0x0001CE05 File Offset: 0x0001B005
	private void Start()
	{
		if (this.InteractiveObject is ClientTrigger)
		{
			this.Init();
			this.SetTransformation();
		}
	}

	// Token: 0x0600064E RID: 1614 RVA: 0x0001CE20 File Offset: 0x0001B020
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x0001CE39 File Offset: 0x0001B039
	private void Update()
	{
		if (this.update)
		{
			this.timeElapsed += GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
			this.ApplyAction();
		}
	}

	// Token: 0x06000650 RID: 1616 RVA: 0x0001CE70 File Offset: 0x0001B070
	public void Init()
	{
		this.start = this.FromSize;
		this.end = this.ToSize;
		this.to = this.end - this.start;
		this.distance = 0f;
		if ((this.distance = Mathf.Abs(this.to.x)) > 0f)
		{
			this.AxisType = Interpolator.AxisType.X;
		}
		else if ((this.distance = Mathf.Abs(this.to.y)) > 0f)
		{
			this.AxisType = Interpolator.AxisType.Y;
		}
		else if ((this.distance = Mathf.Abs(this.to.z)) > 0f)
		{
			this.AxisType = Interpolator.AxisType.Z;
		}
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
	}

	// Token: 0x06000651 RID: 1617 RVA: 0x0001CF48 File Offset: 0x0001B148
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
			else if (num > this.TimeToScale)
			{
				num = this.TimeToScale;
			}
			float num2 = (this.TimeToScale > 0f) ? (num / this.TimeToScale) : 1f;
			this.timeElapsed += num;
			if (this.InteractiveObject.State == this.State)
			{
				this.current = base.TargetTransform.localScale;
				this.target = base.TargetTransform.localScale + this.to;
			}
			else
			{
				this.current = base.TargetTransform.localScale + this.to;
				this.target = base.TargetTransform.localScale;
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

	// Token: 0x06000652 RID: 1618 RVA: 0x0001D084 File Offset: 0x0001B284
	private void SetTransformation()
	{
		if (this.TransformationType == Interpolator.TransformationType.Current)
		{
			if (this.InteractiveObject.State == this.State)
			{
				base.TargetTransform.localScale += this.to;
				return;
			}
		}
		else
		{
			if (this.InteractiveObject.State == this.State)
			{
				base.TargetTransform.localScale = this.end;
				return;
			}
			base.TargetTransform.localScale = this.start;
		}
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x0001D100 File Offset: 0x0001B300
	private void OnMachineStateUpdate(byte state)
	{
		this.Interpolate(state == this.State);
		this.ApplyAction();
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x0001D118 File Offset: 0x0001B318
	private void Interpolate(bool active)
	{
		float num = (float)((this.TimeToScale > 0f) ? 0 : 1);
		this.timeElapsed = 0f;
		if (this.InteractiveObject is BaseMachine)
		{
			float num2 = GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			else if (num2 > this.TimeToScale)
			{
				num2 = this.TimeToScale;
			}
			num = ((this.TimeToScale > 0f) ? (num2 / this.TimeToScale) : num);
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
			this.current = base.TargetTransform.localScale;
			if (active)
			{
				this.target = this.current + this.to;
			}
			else
			{
				this.target = this.current - this.to;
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
				float num3;
				switch (this.AxisType)
				{
				case Interpolator.AxisType.X:
					num3 = Mathf.Abs(base.TargetTransform.localScale.x - this.current.x);
					break;
				case Interpolator.AxisType.Y:
					num3 = Mathf.Abs(base.TargetTransform.localScale.y - this.current.y);
					break;
				case Interpolator.AxisType.Z:
					num3 = Mathf.Abs(base.TargetTransform.localScale.z - this.current.z);
					break;
				default:
					num3 = 0f;
					break;
				}
				float num4 = num3 / this.distance;
				this.timeElapsed = num4 * this.TimeToScale;
			}
			break;
		}
		base.StartTransformation();
	}

	// Token: 0x06000655 RID: 1621 RVA: 0x0001D388 File Offset: 0x0001B588
	private void ApplyAction()
	{
		float num;
		if (this.TimeToScale > 0f)
		{
			num = this.timeElapsed / this.TimeToScale;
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
		if (this.timeElapsed >= this.TimeToScale)
		{
			this.update = false;
		}
	}

	// Token: 0x06000656 RID: 1622 RVA: 0x0001D3F5 File Offset: 0x0001B5F5
	protected override void ApplyTransformation(Vector3 transformation)
	{
		base.TargetTransform.localScale = transformation;
	}

	// Token: 0x04000523 RID: 1315
	public Vector3 FromSize;

	// Token: 0x04000524 RID: 1316
	public Vector3 ToSize;

	// Token: 0x04000525 RID: 1317
	public float TimeToScale;

	// Token: 0x04000526 RID: 1318
	public Interpolator.EaseType EaseType;

	// Token: 0x04000527 RID: 1319
	public Interpolator.TransformationType TransformationType;

	// Token: 0x04000528 RID: 1320
	private Interpolator.AxisType AxisType;

	// Token: 0x04000529 RID: 1321
	private Vector3 start;

	// Token: 0x0400052A RID: 1322
	private Vector3 end;

	// Token: 0x0400052B RID: 1323
	private Vector3 current;

	// Token: 0x0400052C RID: 1324
	private Vector3 target;

	// Token: 0x0400052D RID: 1325
	private Vector3 to;

	// Token: 0x0400052E RID: 1326
	private float distance;

	// Token: 0x0400052F RID: 1327
	private float timeElapsed;
}
