using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200028A RID: 650
public class OmniMovementController : ClientMovementController
{
	// Token: 0x0600121B RID: 4635 RVA: 0x000694E3 File Offset: 0x000676E3
	private static void SetMovementAction(MovementState moveState, InputAction inputAction)
	{
		OmniMovementController.MovementKeyMap[(int)moveState] = inputAction;
	}

	// Token: 0x1400001C RID: 28
	// (add) Token: 0x0600121C RID: 4636 RVA: 0x000694F4 File Offset: 0x000676F4
	// (remove) Token: 0x0600121D RID: 4637 RVA: 0x0006952C File Offset: 0x0006772C
	public event Action CharacterMoved;

	// Token: 0x0600121E RID: 4638 RVA: 0x00069564 File Offset: 0x00067764
	static OmniMovementController()
	{
		OmniMovementController.SetMovementAction(MovementState.Forward, InputAction.Forward);
		OmniMovementController.SetMovementAction(MovementState.Backward, InputAction.Backward);
		OmniMovementController.SetMovementAction(MovementState.LeftRotate, InputAction.LeftRotate);
		OmniMovementController.SetMovementAction(MovementState.RightRotate, InputAction.RightRotate);
		OmniMovementController.SetMovementAction(MovementState.LeftStrafe, InputAction.LeftStrafe);
		OmniMovementController.SetMovementAction(MovementState.RightStrafe, InputAction.RightStrafe);
		OmniMovementController.SetMovementAction(MovementState.Walking, InputAction.Walk);
		OmniMovementController.SetMovementAction(MovementState.Jumping, InputAction.Jump);
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x000695BB File Offset: 0x000677BB
	public void Awake()
	{
		UIGame.JSDoubleClicked = (Action)Delegate.Combine(UIGame.JSDoubleClicked, new Action(this.OnJoystickDoubleClick));
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x000695E0 File Offset: 0x000677E0
	public void Update()
	{
		MovementState state = base.State;
		base.State = MovementState.None;
		if (UIGame.ControlScheme == ControlScheme.HANDHELD)
		{
			this.JoystickUpdate();
		}
		this.KeyUpdate();
		bool flag = false;
		if (InputManager.GetActionKeyDown(InputAction.Autorun) || InputManager.GetActionKeyDown(InputAction.MouseMiddle))
		{
			flag = true;
		}
		if ((base.State > MovementState.None || flag) && !Entities.Instance.me.TryMove())
		{
			base.State = MovementState.None;
			return;
		}
		if (flag)
		{
			this.ToggleAutoRun();
		}
		if ((base.State & MovementState.Jumping) == MovementState.Jumping)
		{
			base.Jump();
		}
		if (base.State.IsLeftRotate())
		{
			float num = 120f * SettingsManager.TurnSpeed * Time.deltaTime;
			base.transform.Rotate(0f, -num, 0f);
			if (!UICamera.isOverUI && InputManager.GetActionKey(InputAction.MouseRight))
			{
				this.camController.RotateHorizontal(num);
			}
			else
			{
				this.camController.panToTarget = false;
			}
		}
		if (base.State.IsRightRotate())
		{
			float num2 = 120f * SettingsManager.TurnSpeed * Time.deltaTime;
			base.transform.Rotate(0f, num2, 0f);
			if (!UICamera.isOverUI && InputManager.GetActionKey(InputAction.MouseRight))
			{
				this.camController.RotateHorizontal(-num2);
			}
			else
			{
				this.camController.panToTarget = false;
			}
		}
		base.TargetAutoRunUpdate();
		base.ApplyAutoRun();
		if ((state == MovementState.None && this.IsMoving()) || base.ShouldTurnWithCamera)
		{
			this.SnapToCameraOrientation();
		}
		if (base.State != MovementState.None)
		{
			Action characterMoved = this.CharacterMoved;
			if (characterMoved == null)
			{
				return;
			}
			characterMoved();
		}
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x00069777 File Offset: 0x00067977
	public void OnDestroy()
	{
		UIGame.JSDoubleClicked = (Action)Delegate.Remove(UIGame.JSDoubleClicked, new Action(this.OnJoystickDoubleClick));
	}

	// Token: 0x06001222 RID: 4642 RVA: 0x0006979C File Offset: 0x0006799C
	public void SnapToCameraOrientation()
	{
		float y = this.camController.transform.localEulerAngles.y;
		if (y > 0f)
		{
			this.camController.RotateHorizontal(-y);
			base.transform.Rotate(new Vector3(0f, y, 0f));
		}
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x000697EF File Offset: 0x000679EF
	private void OnJoystickDoubleClick()
	{
		if (SettingsManager.IsAutoRunOn)
		{
			this.ToggleAutoRun();
		}
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x00069804 File Offset: 0x00067A04
	private void JoystickUpdate()
	{
		Vector2 jsdelta = UIGame.JSDelta;
		Vector2 normalized = UIGame.JSDelta.normalized;
		if ((double)normalized.y <= -0.5)
		{
			base.State |= MovementState.Backward;
		}
		else if ((double)normalized.y >= 0.5)
		{
			base.State |= MovementState.Forward;
		}
		if ((double)normalized.x >= 0.5)
		{
			base.State |= MovementState.RightStrafe;
		}
		if ((double)normalized.x <= -0.5)
		{
			base.State |= MovementState.LeftStrafe;
		}
		if (!SettingsManager.JoystickWalkingDisabled && jsdelta.magnitude < 0.4f && jsdelta.magnitude > 0f && (Entities.Instance.me.entitycontroller == null || Entities.Instance.me.entitycontroller.IsGrounded()))
		{
			base.State |= MovementState.Walking;
		}
	}

	// Token: 0x06001225 RID: 4645 RVA: 0x0006990C File Offset: 0x00067B0C
	private void KeyUpdate()
	{
		if (InputManager.InputEnabled)
		{
			foreach (int num in OmniMovementController.MovementKeyMap.Keys)
			{
				if (InputManager.GetActionKey(OmniMovementController.MovementKeyMap[num]) && ((byte)num != 64 || !(Entities.Instance.me.entitycontroller != null) || Entities.Instance.me.entitycontroller.IsGrounded()))
				{
					base.State |= (MovementState)num;
				}
			}
		}
		if (InputManager.GetActionKey(InputAction.MouseRight))
		{
			if ((base.State & MovementState.LeftRotate) == MovementState.LeftRotate)
			{
				base.State &= ~MovementState.LeftRotate;
				base.State |= MovementState.LeftStrafe;
			}
			if ((base.State & MovementState.RightRotate) == MovementState.RightRotate)
			{
				base.State &= ~MovementState.RightRotate;
				base.State |= MovementState.RightStrafe;
			}
			if (Input.GetMouseButton(0) && UIGame.ControlScheme == ControlScheme.PC)
			{
				base.State |= MovementState.Forward;
			}
		}
	}

	// Token: 0x06001226 RID: 4646 RVA: 0x00069A3C File Offset: 0x00067C3C
	private void ToggleAutoRun()
	{
		base.IsAutoRunEnabled = !base.IsAutoRunEnabled;
		this.SnapToCameraOrientation();
	}

	// Token: 0x04000D67 RID: 3431
	private const float Rotation_Degrees_Per_Second = 120f;

	// Token: 0x04000D68 RID: 3432
	private static Dictionary<int, InputAction> MovementKeyMap = new Dictionary<int, InputAction>();
}
