using System;
using UnityEngine;

// Token: 0x0200024D RID: 589
public class QuestCompass : MonoBehaviour
{
	// Token: 0x06000FF0 RID: 4080 RVA: 0x0005D847 File Offset: 0x0005BA47
	public void Setup(Transform player, Transform camera)
	{
		this.player = player;
		this.playerCam = camera;
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x0005D857 File Offset: 0x0005BA57
	private void Update()
	{
		if (this.target != null)
		{
			this.LookAt(this.target);
		}
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x0005D874 File Offset: 0x0005BA74
	private void LookAt(Transform target)
	{
		if ((target.position - this.player.position).magnitude < 5f)
		{
			this.IsBouncing = true;
			return;
		}
		this.IsBouncing = false;
		float num = (target.position - this.player.position).Angle2D();
		float y = this.playerCam.rotation.eulerAngles.y;
		Quaternion quaternion = Quaternion.LookRotation(target.position - this.player.position);
		float num2 = quaternion.eulerAngles.x;
		if (num2 > 180f)
		{
			num2 -= 360f;
		}
		if (num2 > -15f && num2 < 10f)
		{
			this.compass3d.transform.localRotation = Quaternion.Euler(-25f, 0f, 0f) * Quaternion.Euler(0f, num - y, 0f);
			return;
		}
		this.compass3d.transform.localRotation = Quaternion.Euler(quaternion.eulerAngles.x, quaternion.eulerAngles.y - y, quaternion.eulerAngles.z);
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x0005D9AC File Offset: 0x0005BBAC
	// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x0005D9B4 File Offset: 0x0005BBB4
	private bool IsBouncing
	{
		get
		{
			return this.isBouncing;
		}
		set
		{
			if (this.isBouncing == value)
			{
				return;
			}
			this.isBouncing = value;
			if (this.isBouncing)
			{
				this.compass3d.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
				this.compass3d.transform.localScale = new Vector3(1f, 1f, 0.8f);
				this.compass3d.transform.localPosition = Vector3.zero;
				this.tweenPosition.tweenFactor = 0f;
				this.tweenPosition.PlayForward();
				return;
			}
			this.tweenPosition.enabled = false;
			this.compass3d.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			this.compass3d.transform.localScale = Vector3.one;
			this.compass3d.transform.localPosition = Vector3.zero;
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0005DAAD File Offset: 0x0005BCAD
	// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x0005DAB8 File Offset: 0x0005BCB8
	public bool IsFlashing
	{
		get
		{
			return this.isFlashing;
		}
		set
		{
			if (this.isFlashing != value)
			{
				this.isFlashing = value;
				if (this.isFlashing)
				{
					this.tweenScale.tweenFactor = 0f;
					this.tweenScale.PlayForward();
					return;
				}
				this.tweenScale.enabled = false;
				this.compass3d.transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
	}

	// Token: 0x04000BC0 RID: 3008
	public Transform target;

	// Token: 0x04000BC1 RID: 3009
	public Transform player;

	// Token: 0x04000BC2 RID: 3010
	public Transform playerCam;

	// Token: 0x04000BC3 RID: 3011
	public Transform compass3d;

	// Token: 0x04000BC4 RID: 3012
	public TweenPosition tweenPosition;

	// Token: 0x04000BC5 RID: 3013
	public TweenScale tweenScale;

	// Token: 0x04000BC6 RID: 3014
	private bool isBouncing;

	// Token: 0x04000BC7 RID: 3015
	private bool isFlashing;
}
