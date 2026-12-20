using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000176 RID: 374
public class HarpoonMachineController : MonoBehaviour
{
	// Token: 0x060005B8 RID: 1464 RVA: 0x00019C00 File Offset: 0x00017E00
	public void Update()
	{
		this.UpdateCamera();
		this.elapsedSync += Time.deltaTime;
		if (this.elapsedFire < this.fireCooldown)
		{
			this.elapsedFire += Time.deltaTime;
			ProgressBar.Show(this.elapsedFire / this.fireCooldown, "Reloading...");
			if (this.elapsedFire >= this.fireCooldown)
			{
				ProgressBar.Hide();
			}
		}
		if (this.elapsedSync >= 0.5f)
		{
			this.Sync();
		}
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x00019C82 File Offset: 0x00017E82
	public void OnDestroy()
	{
		this.Disable();
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x00019C8A File Offset: 0x00017E8A
	public void OnDisable()
	{
		this.Disable();
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x00019C94 File Offset: 0x00017E94
	public void Init()
	{
		this.client = AEC.getInstance();
		Camera camera = this.cam.gameObject.AddComponent<Camera>();
		int num = 0;
		num |= 1 << Layers.DEFAULT;
		num |= 1 << Layers.WATER;
		num |= 1 << Layers.TERRAIN;
		num |= 1 << Layers.FAR;
		num |= 1 << Layers.MIDDLE;
		num |= 1 << Layers.MIDDLEFAR;
		num |= 1 << Layers.CLOSE;
		num |= 1 << Layers.BG;
		num |= 1 << Layers.SNOW;
		num |= 1 << Layers.OTHER_PLAYERS;
		num |= 1 << Layers.NPCS;
		camera.cullingMask = num;
		camera.farClipPlane = Game.Instance.CurrentCell.CameraFarPlane;
		this.cam.gameObject.SetActive(false);
		this.me = Entities.Instance.me;
		base.enabled = false;
	}

	// Token: 0x060005BC RID: 1468 RVA: 0x00019D90 File Offset: 0x00017F90
	public void Enable()
	{
		this.elapsedFire = this.fireCooldown;
		this.elapsedSync = 0f;
		base.enabled = true;
		this.cam.gameObject.SetActive(true);
		InputManager.ActionEvent += this.OnActionKeyDown;
		if (UICamera.currentScheme == UICamera.ControlScheme.Mouse)
		{
			this.previousLock = Cursor.lockState;
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
			return;
		}
		UIGame.Instance.ActionBar.DisableJump();
		UIJumpButton jumpButton = UIGame.Instance.ActionBar.JumpButton;
		jumpButton.Pressed = (Action)Delegate.Combine(jumpButton.Pressed, new Action(this.Disown));
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x00019E3C File Offset: 0x0001803C
	public void Disable()
	{
		if (this.me == null)
		{
			Debug.LogError("WARNING: me was null when trying to disable HarpoonMachineController");
			return;
		}
		this.me.Target = null;
		this.me.TargetNode = null;
		ProgressBar.Hide();
		base.enabled = false;
		this.cam.gameObject.SetActive(false);
		InputManager.ActionEvent -= this.OnActionKeyDown;
		if (UICamera.currentScheme == UICamera.ControlScheme.Mouse)
		{
			Cursor.visible = true;
			Cursor.lockState = this.previousLock;
			return;
		}
		UIJumpButton jumpButton = UIGame.Instance.ActionBar.JumpButton;
		jumpButton.Pressed = (Action)Delegate.Remove(jumpButton.Pressed, new Action(this.Disown));
		UIGame.Instance.ActionBar.EnableJump();
	}

	// Token: 0x060005BE RID: 1470 RVA: 0x00019EFC File Offset: 0x000180FC
	private void OnActionKeyDown(InputAction action)
	{
		if (action <= InputAction.OpenLoot)
		{
			switch (action)
			{
			case InputAction.Jump:
			case InputAction.Cancel:
				break;
			case InputAction.Spell_1:
			case InputAction.Spell_2:
			case InputAction.Spell_3:
			case InputAction.Spell_4:
			case InputAction.Spell_5:
			case InputAction.ActionSlot1:
				this.Fire();
				return;
			case InputAction.ActionSlot2:
			case InputAction.ActionSlot3:
			case InputAction.ActionSlot4:
			case InputAction.ActionSlot5:
			case InputAction.Target_Next:
			case InputAction.ZoomIn:
			case InputAction.ZoomOut:
				return;
			default:
				if (action != InputAction.OpenLoot)
				{
					return;
				}
				break;
			}
		}
		else if (action != InputAction.MouseLeft)
		{
			if (action != InputAction.LootAll)
			{
				return;
			}
		}
		else
		{
			if (UICamera.currentScheme == UICamera.ControlScheme.Mouse)
			{
				this.Fire();
				return;
			}
			return;
		}
		this.Disown();
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x00019F80 File Offset: 0x00018180
	private void UpdateCamera()
	{
		Vector3 localEulerAngles = this.horizontalPivot.localEulerAngles;
		Vector3 localEulerAngles2 = this.verticalPivot.localEulerAngles;
		if (localEulerAngles.y > 180f)
		{
			localEulerAngles.y -= 360f;
		}
		if (localEulerAngles2.x > 180f)
		{
			localEulerAngles2.x -= 360f;
		}
		switch (UICamera.currentScheme)
		{
		case UICamera.ControlScheme.Mouse:
			this.GetPCCameraMovement(ref localEulerAngles, ref localEulerAngles2);
			break;
		case UICamera.ControlScheme.Touch:
			this.GetMobileCameraMovement(ref localEulerAngles, ref localEulerAngles2);
			break;
		}
		localEulerAngles.y = Mathf.Clamp(localEulerAngles.y, -this.horizontalAngleClamp, this.horizontalAngleClamp);
		localEulerAngles2.x = Mathf.Clamp(localEulerAngles2.x, this.verticalUpAngleClamp, this.verticalDownAngleClamp);
		this.horizontalPivot.localEulerAngles = localEulerAngles;
		this.verticalPivot.localEulerAngles = localEulerAngles2;
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x0001A064 File Offset: 0x00018264
	private void GetPCCameraMovement(ref Vector3 horizontalEuler, ref Vector3 verticalEuler)
	{
		float axisRaw = Input.GetAxisRaw("Mouse X");
		float axisRaw2 = Input.GetAxisRaw("Mouse Y");
		if (axisRaw != 0f)
		{
			horizontalEuler.y += axisRaw * 60f * Time.deltaTime;
		}
		if (axisRaw2 != 0f)
		{
			verticalEuler.x -= axisRaw2 * 60f * Time.deltaTime;
		}
		if (InputManager.GetActionKey(InputAction.Forward))
		{
			verticalEuler.x -= 60f * Time.deltaTime;
		}
		if (InputManager.GetActionKey(InputAction.Backward))
		{
			verticalEuler.x += 60f * Time.deltaTime;
		}
		if (InputManager.GetActionKey(InputAction.LeftRotate))
		{
			horizontalEuler.y -= 60f * Time.deltaTime;
		}
		if (InputManager.GetActionKey(InputAction.RightRotate))
		{
			horizontalEuler.y += 60f * Time.deltaTime;
		}
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x0001A13C File Offset: 0x0001833C
	private void GetMobileCameraMovement(ref Vector3 horizontalEuler, ref Vector3 verticalEuler)
	{
		Vector2 normalized = UIGame.JSDelta.normalized;
		if (normalized.y >= 0.5f)
		{
			verticalEuler.x -= 60f * Time.deltaTime;
		}
		if (normalized.y <= -0.5f)
		{
			verticalEuler.x += 60f * Time.deltaTime;
		}
		if (normalized.x >= 0.5f)
		{
			horizontalEuler.y += 60f * Time.deltaTime;
		}
		if (normalized.x <= -0.5f)
		{
			horizontalEuler.y -= 60f * Time.deltaTime;
		}
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x0001A1E0 File Offset: 0x000183E0
	private void Sync()
	{
		this.elapsedSync = 0f;
		this.client.sendRequest(new RequestMachineHarpoonSync(this.machine.ID, this.verticalPivot.localEulerAngles.x, this.horizontalPivot.localEulerAngles.y));
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x0001A234 File Offset: 0x00018434
	private void Fire()
	{
		if (this.firePoint == null)
		{
			if (AccessLevels.CanReceiveErrorMessages(Entities.Instance.me))
			{
				Chat.SendAdminMessage("Machine Error ID " + this.machine.ID.ToString() + " - Harpoon Machine fire point is null", "[FF0000]", Chat.FilterType.Notification);
			}
			return;
		}
		if (!Session.MyPlayerData.HasItemInInventory(this.itemID))
		{
			Notification.ShowText("You do not have enough " + Items.Get(this.itemID).Name + "s.", 3f);
			return;
		}
		if (this.elapsedFire >= this.fireCooldown)
		{
			bool flag = true;
			RaycastHit raycastHit;
			if (Physics.Raycast(this.firePoint.position, this.firePoint.forward, out raycastHit, Game.Max_Click_Distance, Layers.LAYER_MASK_MOUSECLICK))
			{
				IClickable[] components = raycastHit.collider.GetComponents<IClickable>();
				IClickable[] array = components;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].OnClick(raycastHit.point);
				}
				flag = (components.Length == 0);
			}
			if (flag)
			{
				this.me.Target = null;
				this.me.TargetNode = null;
			}
			base.StartCoroutine(this.ResetElapsedFire());
			this.Sync();
			this.client.sendRequest(new RequestMachineHarpoonFire(this.machine.ID));
		}
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x0001A384 File Offset: 0x00018584
	private IEnumerator ResetElapsedFire()
	{
		yield return new WaitForSeconds(0.25f);
		this.elapsedFire = 0f;
		yield break;
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x0001A393 File Offset: 0x00018593
	private void Disown()
	{
		this.client.sendRequest(new RequestMachineClick(this.machine.ID));
	}

	// Token: 0x040004C3 RID: 1219
	private const float SyncTime = 0.5f;

	// Token: 0x040004C4 RID: 1220
	public HarpoonMachine machine;

	// Token: 0x040004C5 RID: 1221
	public Transform cam;

	// Token: 0x040004C6 RID: 1222
	public Transform horizontalPivot;

	// Token: 0x040004C7 RID: 1223
	public float horizontalAngleClamp;

	// Token: 0x040004C8 RID: 1224
	public Transform verticalPivot;

	// Token: 0x040004C9 RID: 1225
	public float verticalDownAngleClamp;

	// Token: 0x040004CA RID: 1226
	public float verticalUpAngleClamp;

	// Token: 0x040004CB RID: 1227
	public Transform firePoint;

	// Token: 0x040004CC RID: 1228
	public float fireCooldown;

	// Token: 0x040004CD RID: 1229
	public int itemID;

	// Token: 0x040004CE RID: 1230
	private AEC client;

	// Token: 0x040004CF RID: 1231
	private float elapsedSync;

	// Token: 0x040004D0 RID: 1232
	private CursorLockMode previousLock;

	// Token: 0x040004D1 RID: 1233
	private float elapsedFire;

	// Token: 0x040004D2 RID: 1234
	private Entity me;
}
