using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000289 RID: 649
public class NPCMovementController : MovementController
{
	// Token: 0x0600120F RID: 4623 RVA: 0x00068FC1 File Offset: 0x000671C1
	private void Start()
	{
		this.PathPosition = base.transform.position;
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x00068FD4 File Offset: 0x000671D4
	private void Update()
	{
		this.UpdatePathPosition();
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06001211 RID: 4625 RVA: 0x00068FDC File Offset: 0x000671DC
	public Vector3 Movement
	{
		get
		{
			if (!this.isPathing)
			{
				return Vector3.zero;
			}
			return this.PathPosition - base.transform.position;
		}
	}

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x06001212 RID: 4626 RVA: 0x00069004 File Offset: 0x00067204
	public float Speed
	{
		get
		{
			if (this.Movement.magnitude <= 0f)
			{
				return 0f;
			}
			return this.speed;
		}
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x00069032 File Offset: 0x00067232
	public override bool IsMoving()
	{
		return this.isPathing;
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x0006903A File Offset: 0x0006723A
	public override void Stop()
	{
		this.isPathing = false;
		this.path = null;
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x0006904C File Offset: 0x0006724C
	private float PathDistance(List<Vector3> path)
	{
		float num = 0f;
		for (int i = path.Count - 1; i >= 1; i--)
		{
			num += (path[i] - path[i - 1]).magnitude;
		}
		return num;
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x00069094 File Offset: 0x00067294
	public void SyncPosition(Vector3 position, float finalRotation)
	{
		if ((position.xz() - base.transform.position.xz()).magnitude < 0.1f)
		{
			position = base.transform.position;
		}
		this.Move(new List<Vector3>
		{
			base.transform.position,
			position
		}, ResponseMovePath.PathType.Sync, 10f, GameTime.realtimeSinceServerStartup, true, finalRotation);
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x00069108 File Offset: 0x00067308
	public void Move(List<Vector3> path, ResponseMovePath.PathType pathType, float speed, float startTS, bool useRotation, float finalRotation)
	{
		if (useRotation)
		{
			this.finalPathRotation = finalRotation;
		}
		this.PathPosition = base.transform.position;
		if (this.isPathing)
		{
			Vector3 vector = new Vector3(this.PathPosition.x, this.PathPosition.y, this.PathPosition.z);
			float num = this.PathDistance(path) / speed;
			startTS += ((path[0] - path[1]).magnitude - (vector - path[1]).magnitude) / speed;
			path[0] = vector;
			speed = this.PathDistance(path) / num;
		}
		this.isPathing = true;
		this.path = path;
		this.speed = speed;
		this.distanceTraveled = 0f;
		this.tsMove = startTS;
		this.pathType = pathType;
		this.pathSegmentDistance.Clear();
		for (int i = 0; i < path.Count - 1; i++)
		{
			this.pathSegmentDistance.Add((path[i] - path[i + 1]).magnitude);
		}
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x0006922C File Offset: 0x0006742C
	public void SetMoveSpeed(float speed)
	{
		this.UpdatePathPosition();
		this.speed = speed;
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x0006923C File Offset: 0x0006743C
	private void UpdatePathPosition()
	{
		if (!this.isPathing)
		{
			return;
		}
		this.distanceTraveled = this.speed * (GameTime.realtimeSinceServerStartup - this.tsMove);
		float num = this.distanceTraveled;
		for (int i = 0; i < this.pathSegmentDistance.Count; i++)
		{
			if (num < this.pathSegmentDistance[i])
			{
				float t = num / this.pathSegmentDistance[i];
				this.PathPosition = Vector3.Lerp(this.path[i], this.path[i + 1], t);
				if (this.pathType == ResponseMovePath.PathType.Move)
				{
					float y = Util.SignedAngleBetween(Vector3.forward, this.path[i + 1] - this.path[i], Vector3.up);
					base.transform.rotation = Quaternion.Lerp(base.transform.rotation, Quaternion.Euler(0f, y, 0f), 0.2f);
				}
				if ((this.PathPosition.xz() - base.transform.position.xz()).magnitude > 2f || (this.PathPosition - base.transform.position).magnitude > 10f)
				{
					base.transform.position = this.PathPosition;
				}
				return;
			}
			num -= this.pathSegmentDistance[i];
		}
		if (this.finalPathRotation != 3.4028235E+38f)
		{
			float num2 = Mathf.Clamp01(this.finalTurnTime / 0.2f);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, Quaternion.Euler(0f, this.finalPathRotation, 0f), num2);
			this.finalTurnTime += Time.deltaTime;
			if (num2 < 1f)
			{
				return;
			}
		}
		else
		{
			float y2 = Util.SignedAngleBetween(Vector3.forward, this.path[this.path.Count - 1] - this.path[this.path.Count - 2], Vector3.up);
			base.transform.rotation = Quaternion.Euler(0f, y2, 0f);
		}
		this.PathPosition = this.path[this.path.Count - 1];
		this.finalPathRotation = float.MaxValue;
		this.finalTurnTime = 0f;
		this.isPathing = false;
		this.path = null;
	}

	// Token: 0x04000D5D RID: 3421
	private bool isPathing;

	// Token: 0x04000D5E RID: 3422
	private List<Vector3> path;

	// Token: 0x04000D5F RID: 3423
	private float speed;

	// Token: 0x04000D60 RID: 3424
	private List<float> pathSegmentDistance = new List<float>();

	// Token: 0x04000D61 RID: 3425
	private float distanceTraveled;

	// Token: 0x04000D62 RID: 3426
	private float tsMove;

	// Token: 0x04000D63 RID: 3427
	private Vector3 PathPosition;

	// Token: 0x04000D64 RID: 3428
	private ResponseMovePath.PathType pathType;

	// Token: 0x04000D65 RID: 3429
	private float finalPathRotation = float.MaxValue;

	// Token: 0x04000D66 RID: 3430
	private float finalTurnTime;
}
