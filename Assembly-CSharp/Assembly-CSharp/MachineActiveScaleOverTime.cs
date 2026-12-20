using System;
using StatCurves;
using UnityEngine;

// Token: 0x02000174 RID: 372
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Scale Over Time")]
public class MachineActiveScaleOverTime : MachineActiveNonStatic, ITimedListener
{
	// Token: 0x1700004A RID: 74
	// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00019581 File Offset: 0x00017781
	public float LastServerTimestamp
	{
		get
		{
			return this.lastServerTimeStamp;
		}
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x00019589 File Offset: 0x00017789
	private void Start()
	{
		if (this.InteractiveObject is ClientTrigger)
		{
			this.Init();
			this.SetTransformation();
		}
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x000195A4 File Offset: 0x000177A4
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x000195BD File Offset: 0x000177BD
	private void Update()
	{
		if (this.update)
		{
			this.timeElapsed += GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
			this.ApplyAction();
		}
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x000195F4 File Offset: 0x000177F4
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
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x000196CC File Offset: 0x000178CC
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
			else if (num > this.TimeToScale)
			{
				num = this.TimeToScale;
			}
			float num2 = (this.TimeToScale > 0f) ? (num / this.TimeToScale) : 1f;
			this.timeElapsed += num;
			if (this.InteractiveObject.IsActive)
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

	// Token: 0x060005AE RID: 1454 RVA: 0x000197FC File Offset: 0x000179FC
	private void SetTransformation()
	{
		if (this.TransformationType == Interpolator.TransformationType.Current)
		{
			if (this.InteractiveObject.IsActive)
			{
				base.TargetTransform.localScale += this.to;
				return;
			}
		}
		else
		{
			if (this.InteractiveObject.IsActive)
			{
				base.TargetTransform.localScale = this.end;
				return;
			}
			base.TargetTransform.localScale = this.start;
		}
	}

	// Token: 0x060005AF RID: 1455 RVA: 0x0001986C File Offset: 0x00017A6C
	private void OnMachineActiveUpdate(bool active)
	{
		this.Interpolate(active);
		this.ApplyAction();
	}

	// Token: 0x060005B0 RID: 1456 RVA: 0x0001987C File Offset: 0x00017A7C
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

	// Token: 0x060005B1 RID: 1457 RVA: 0x00019AEC File Offset: 0x00017CEC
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

	// Token: 0x060005B2 RID: 1458 RVA: 0x00019B59 File Offset: 0x00017D59
	protected override void ApplyTransformation(Vector3 transformation)
	{
		base.TargetTransform.localScale = transformation;
	}

	// Token: 0x040004B2 RID: 1202
	public Vector3 FromSize;

	// Token: 0x040004B3 RID: 1203
	public Vector3 ToSize;

	// Token: 0x040004B4 RID: 1204
	public float TimeToScale;

	// Token: 0x040004B5 RID: 1205
	public Interpolator.EaseType EaseType;

	// Token: 0x040004B6 RID: 1206
	public Interpolator.TransformationType TransformationType;

	// Token: 0x040004B7 RID: 1207
	private Interpolator.AxisType AxisType;

	// Token: 0x040004B8 RID: 1208
	private Vector3 start;

	// Token: 0x040004B9 RID: 1209
	private Vector3 end;

	// Token: 0x040004BA RID: 1210
	private Vector3 current;

	// Token: 0x040004BB RID: 1211
	private Vector3 target;

	// Token: 0x040004BC RID: 1212
	private Vector3 to;

	// Token: 0x040004BD RID: 1213
	private float distance;

	// Token: 0x040004BE RID: 1214
	private float timeElapsed;
}
