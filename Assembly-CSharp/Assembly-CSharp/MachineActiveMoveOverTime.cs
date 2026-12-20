using System;
using StatCurves;
using UnityEngine;

// Token: 0x0200016A RID: 362
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Move Over Time")]
public class MachineActiveMoveOverTime : MachineActiveNonStatic, ITimedListener
{
	// Token: 0x17000044 RID: 68
	// (get) Token: 0x06000560 RID: 1376 RVA: 0x000181AD File Offset: 0x000163AD
	public float LastServerTimestamp
	{
		get
		{
			return this.lastServerTimeStamp;
		}
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x000181B5 File Offset: 0x000163B5
	private void Start()
	{
		if (this.InteractiveObject is ClientTrigger)
		{
			this.Init();
			this.SetTransformation();
		}
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x000181D0 File Offset: 0x000163D0
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x000181E9 File Offset: 0x000163E9
	private void Update()
	{
		if (this.update)
		{
			this.timeElapsed += GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
			this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
			this.ApplyAction();
		}
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x00018220 File Offset: 0x00016420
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
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
	}

	// Token: 0x06000565 RID: 1381 RVA: 0x000182D4 File Offset: 0x000164D4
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
			else if (num > this.TimeToMove)
			{
				num = this.TimeToMove;
			}
			float num2 = (this.TimeToMove > 0f) ? (num / this.TimeToMove) : 1f;
			this.timeElapsed += num;
			if (this.InteractiveObject.IsActive)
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

	// Token: 0x06000566 RID: 1382 RVA: 0x00018404 File Offset: 0x00016604
	private void SetTransformation()
	{
		if (this.TransformationType == Interpolator.TransformationType.Current)
		{
			if (this.InteractiveObject.IsActive)
			{
				base.TargetTransform.position += this.PositionTo;
				return;
			}
		}
		else
		{
			if (this.InteractiveObject.IsActive)
			{
				base.TargetTransform.position = this.end;
				return;
			}
			base.TargetTransform.position = this.start;
		}
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x00018474 File Offset: 0x00016674
	private void OnMachineActiveUpdate(bool active)
	{
		this.Interpolate(active);
		this.ApplyAction();
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x00018484 File Offset: 0x00016684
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

	// Token: 0x06000569 RID: 1385 RVA: 0x00018680 File Offset: 0x00016880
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

	// Token: 0x0600056A RID: 1386 RVA: 0x000186ED File Offset: 0x000168ED
	protected override void ApplyTransformation(Vector3 transformation)
	{
		base.TargetTransform.position = transformation;
	}

	// Token: 0x04000489 RID: 1161
	public Vector3 PositionTo;

	// Token: 0x0400048A RID: 1162
	public float TimeToMove;

	// Token: 0x0400048B RID: 1163
	public Interpolator.EaseType EaseType;

	// Token: 0x0400048C RID: 1164
	public Interpolator.SpaceType SpaceType;

	// Token: 0x0400048D RID: 1165
	public Interpolator.TransformationType TransformationType;

	// Token: 0x0400048E RID: 1166
	private Vector3 start;

	// Token: 0x0400048F RID: 1167
	private Vector3 end;

	// Token: 0x04000490 RID: 1168
	private Vector3 current;

	// Token: 0x04000491 RID: 1169
	private Vector3 target;

	// Token: 0x04000492 RID: 1170
	private float distance;

	// Token: 0x04000493 RID: 1171
	private float timeElapsed;
}
