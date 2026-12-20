using System;
using UnityEngine;

// Token: 0x02000374 RID: 884
public class ComFrame
{
	// Token: 0x170003E9 RID: 1001
	// (get) Token: 0x06001DAE RID: 7598 RVA: 0x000B9678 File Offset: 0x000B7878
	private static DateTime renderTime
	{
		get
		{
			return DateTime.UtcNow.AddSeconds((double)(-(double)ComFrame.UpdateInterval * 2f));
		}
	}

	// Token: 0x170003EA RID: 1002
	// (get) Token: 0x06001DAF RID: 7599 RVA: 0x000B969F File Offset: 0x000B789F
	public bool IsComplete
	{
		get
		{
			return this.IsExpired && this.PositionInFrame >= 1f;
		}
	}

	// Token: 0x06001DB0 RID: 7600 RVA: 0x000B96BC File Offset: 0x000B78BC
	public void AddNewCom(ComHouseItemMove comMove)
	{
		if (this.IsExpired)
		{
			this.frameEnd = comMove;
			return;
		}
		if (comMove.PlacerID <= 0)
		{
			this.IsExpired = true;
		}
		if (this.frameBegin != null)
		{
			if (this.frameEnd != null)
			{
				this.updatePosRot();
				this.frameEnd.Position = this.frameBegin.Position;
				this.frameEnd.Rotation = this.frameBegin.Rotation;
				this.frameBegin = this.frameEnd;
				this.frameBegin.Timestamp = ComFrame.renderTime;
			}
			this.frameEnd = comMove;
			this.frameEnd.Timestamp = DateTime.UtcNow;
			return;
		}
		this.frameBegin = comMove;
		this.frameBegin.Timestamp = ComFrame.renderTime;
	}

	// Token: 0x170003EB RID: 1003
	// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x000B9778 File Offset: 0x000B7978
	public float PositionInFrame
	{
		get
		{
			return (float)(ComFrame.renderTime.Ticks - this.frameBegin.Timestamp.Ticks) / (float)(this.frameEnd.Timestamp.Ticks - this.frameBegin.Timestamp.Ticks);
		}
	}

	// Token: 0x06001DB2 RID: 7602 RVA: 0x000B97C8 File Offset: 0x000B79C8
	private void updatePosRot()
	{
		float num = this.PositionInFrame;
		num = Mathf.Clamp(num, 0f, 3f);
		this.frameBegin.Position = Vector3.LerpUnclamped(this.frameBegin.Position, this.frameEnd.Position, num);
		this.frameBegin.Scale = Vector3.LerpUnclamped(this.frameBegin.Scale, this.frameEnd.Scale, num);
		this.frameBegin.Rotation = Quaternion.LerpUnclamped(Quaternion.Euler(this.frameBegin.Rotation), Quaternion.Euler(this.frameEnd.Rotation), num).eulerAngles;
		this.frameBegin.Timestamp = ComFrame.renderTime;
	}

	// Token: 0x06001DB3 RID: 7603 RVA: 0x000B98B1 File Offset: 0x000B7AB1
	public ComHouseItemMove GetLerpedCom()
	{
		if (this.IsComplete)
		{
			if (this.frameEnd != null)
			{
				return this.frameEnd;
			}
			return this.frameBegin;
		}
		else
		{
			if (this.frameEnd == null)
			{
				return this.frameBegin;
			}
			this.updatePosRot();
			return this.frameBegin;
		}
	}

	// Token: 0x04001715 RID: 5909
	public static readonly float UpdateInterval = 0.2f;

	// Token: 0x04001716 RID: 5910
	private ComHouseItemMove frameBegin;

	// Token: 0x04001717 RID: 5911
	private ComHouseItemMove frameEnd;

	// Token: 0x04001718 RID: 5912
	public bool IsExpired;

	// Token: 0x04001719 RID: 5913
	public bool IsLocked;
}
