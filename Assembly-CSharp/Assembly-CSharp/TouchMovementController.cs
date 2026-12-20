using System;

// Token: 0x0200028C RID: 652
public class TouchMovementController : ClientMovementController
{
	// Token: 0x0600122C RID: 4652 RVA: 0x00069CD1 File Offset: 0x00067ED1
	public void Awake()
	{
		this.jsLeft = UIGame.Instance.joystick;
		this.jsLeft.DoubleClicked += this.OnJSDoubleClick;
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x00069CFA File Offset: 0x00067EFA
	public void OnDestroy()
	{
		this.jsLeft.DoubleClicked -= this.OnJSDoubleClick;
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x00069D13 File Offset: 0x00067F13
	private void OnJSDoubleClick()
	{
		base.IsAutoRunEnabled = !base.IsAutoRunEnabled;
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x00069D24 File Offset: 0x00067F24
	public void Update()
	{
		this.GetJSState();
		base.ApplyAutoRun();
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x00069D34 File Offset: 0x00067F34
	private void GetJSState()
	{
		base.State = MovementState.None;
		if (this.jsLeft.position.sqrMagnitude >= 0.5f)
		{
			if (this.jsLeft.position.y <= -0.5f)
			{
				base.State |= MovementState.Backward;
			}
			else if (this.jsLeft.position.y >= 0.5f)
			{
				base.State |= MovementState.Forward;
			}
			if (this.jsLeft.position.x >= 0.5f)
			{
				base.State |= MovementState.RightStrafe;
			}
			if (this.jsLeft.position.x <= -0.5f)
			{
				base.State |= MovementState.LeftStrafe;
			}
		}
	}

	// Token: 0x04000D72 RID: 3442
	private UIJoystick jsLeft;
}
