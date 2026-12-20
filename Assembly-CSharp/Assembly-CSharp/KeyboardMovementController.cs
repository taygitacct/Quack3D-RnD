using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000285 RID: 645
public class KeyboardMovementController : ClientMovementController
{
	// Token: 0x060011F3 RID: 4595 RVA: 0x00068B14 File Offset: 0x00066D14
	static KeyboardMovementController()
	{
		KeyboardMovementController.MovementKeyMap[MovementState.Forward] = InputAction.Forward;
		KeyboardMovementController.MovementKeyMap[MovementState.Backward] = InputAction.Backward;
		KeyboardMovementController.MovementKeyMap[MovementState.LeftRotate] = InputAction.LeftRotate;
		KeyboardMovementController.MovementKeyMap[MovementState.RightRotate] = InputAction.RightRotate;
		KeyboardMovementController.MovementKeyMap[MovementState.LeftStrafe] = InputAction.LeftStrafe;
		KeyboardMovementController.MovementKeyMap[MovementState.RightStrafe] = InputAction.RightStrafe;
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x00068B75 File Offset: 0x00066D75
	public void Awake()
	{
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x00068B78 File Offset: 0x00066D78
	public void Update()
	{
		this.isLMBHeld = Input.GetMouseButton(0);
		this.isRMBHeld = Input.GetMouseButton(1);
		base.State = MovementState.None;
		if (!UICamera.inputHasFocus)
		{
			foreach (MovementState movementState in KeyboardMovementController.MovementKeyMap.Keys)
			{
				if (InputManager.GetActionKey(KeyboardMovementController.MovementKeyMap[movementState]))
				{
					base.State |= movementState;
				}
			}
			if (InputManager.GetActionKeyDown(InputAction.Jump))
			{
				base.OnJump();
			}
		}
		if (this.isRMBHeld)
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
			if (this.isLMBHeld)
			{
				base.State |= MovementState.Forward;
			}
		}
		if (InputManager.GetActionKeyDown(InputAction.Autorun) || InputManager.GetActionKeyDown(InputAction.MouseMiddle))
		{
			base.IsAutoRunEnabled = !base.IsAutoRunEnabled;
		}
		base.ApplyAutoRun();
	}

	// Token: 0x04000D4C RID: 3404
	private static Dictionary<MovementState, InputAction> MovementKeyMap = new Dictionary<MovementState, InputAction>();

	// Token: 0x04000D4D RID: 3405
	private bool isLMBHeld;

	// Token: 0x04000D4E RID: 3406
	private bool isRMBHeld;
}
