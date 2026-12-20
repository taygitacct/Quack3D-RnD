using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000195 RID: 405
[AddComponentMenu("Interaction/Machines/Harpoon Machine")]
public class HarpoonMachine : SpellMachine
{
	// Token: 0x0600068D RID: 1677 RVA: 0x0001DE6C File Offset: 0x0001C06C
	public override void Start()
	{
		base.Start();
		this.spellFXTransform = SpellFXContainer.mInstance.transform;
		this.InitializeController();
		this.OwnLocally = (Action)Delegate.Combine(this.OwnLocally, new Action(this.OnOwnLocally));
		this.DisownLocally = (Action)Delegate.Combine(this.DisownLocally, new Action(this.OnDisownLocally));
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x0001DEDC File Offset: 0x0001C0DC
	public override void OnDestroy()
	{
		base.OnDestroy();
		this.OwnLocally = (Action)Delegate.Remove(this.OwnLocally, new Action(this.OnOwnLocally));
		this.DisownLocally = (Action)Delegate.Remove(this.DisownLocally, new Action(this.OnDisownLocally));
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x0001DF33 File Offset: 0x0001C133
	public override void Init(ComMachine comMachine)
	{
		base.Init(comMachine);
		this.Sync(comMachine.VerticalRotation, comMachine.HorizontalRotation, true);
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x0001DF50 File Offset: 0x0001C150
	public void Update()
	{
		if (this.syncHorizontalRot)
		{
			this.syncHorizontalTime += Time.deltaTime * 60f;
			this.horizontalPivot.localEulerAngles = new Vector3(this.currentHorizontalEuler.x, Mathf.Lerp(this.currentHorizontalEuler.y, this.targetHorizontalEulerY, this.syncHorizontalTime), this.currentHorizontalEuler.z);
			if (Mathf.Abs(this.targetHorizontalEulerY - this.horizontalPivot.localEulerAngles.y) < 1f)
			{
				this.syncHorizontalRot = false;
			}
		}
		if (this.syncVerticalRot)
		{
			this.syncVerticalTime += Time.deltaTime * 60f;
			this.verticalPivot.localEulerAngles = new Vector3(Mathf.Lerp(this.currentVerticalEuler.x, this.targetVerticalEulerX, this.syncVerticalTime), this.currentVerticalEuler.y, this.currentVerticalEuler.z);
			if (Mathf.Abs(this.targetVerticalEulerX - this.verticalPivot.localEulerAngles.x) < 1f)
			{
				this.syncVerticalRot = false;
			}
		}
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x0001E07C File Offset: 0x0001C27C
	public void Sync(float verticalRotation, float horizontalRotation, bool snap = false)
	{
		if (verticalRotation > 180f)
		{
			verticalRotation -= 360f;
		}
		if (horizontalRotation > 180f)
		{
			horizontalRotation -= 360f;
		}
		if (snap)
		{
			Vector3 localEulerAngles = this.verticalPivot.localEulerAngles;
			Vector3 localEulerAngles2 = this.horizontalPivot.localEulerAngles;
			localEulerAngles.x = verticalRotation;
			localEulerAngles2.y = horizontalRotation;
			this.verticalPivot.localEulerAngles = localEulerAngles;
			this.horizontalPivot.localEulerAngles = localEulerAngles2;
			return;
		}
		this.currentVerticalEuler = this.verticalPivot.localEulerAngles;
		this.currentHorizontalEuler = this.horizontalPivot.localEulerAngles;
		this.targetVerticalEulerX = verticalRotation;
		this.targetHorizontalEulerY = horizontalRotation;
		this.syncHorizontalRot = true;
		this.syncVerticalRot = true;
		this.syncHorizontalTime = 0f;
		this.syncVerticalTime = 0f;
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0001E144 File Offset: 0x0001C344
	public void Fire()
	{
		if (this.fireFX != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.fireFX, this.firePoint.position, this.firePoint.rotation, this.spellFXTransform);
			ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Play();
			}
			UnityEngine.Object.Destroy(gameObject, 3f);
		}
		if (this.fireSFX != null)
		{
			this.fireSFX.Play();
		}
		base.StartCoroutine(this.InstantiateHarpoon());
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x0001E1D8 File Offset: 0x0001C3D8
	public override bool HasQuestObjective(int qoid)
	{
		foreach (MachineAction machineAction in this.fireActions)
		{
			MAQuestObjective maquestObjective = machineAction as MAQuestObjective;
			if (maquestObjective != null)
			{
				if (maquestObjective.QOID == qoid)
				{
					return true;
				}
			}
			else
			{
				MARandomAction marandomAction = machineAction as MARandomAction;
				if (marandomAction != null)
				{
					using (List<MachineAction>.Enumerator enumerator2 = marandomAction.Actions.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							MachineAction machineAction2 = enumerator2.Current;
							MAQuestObjective maquestObjective2 = machineAction2 as MAQuestObjective;
							if (maquestObjective2 != null && maquestObjective2.QOID == qoid)
							{
								return true;
							}
						}
						continue;
					}
				}
				CompletionAction completionAction = machineAction as CompletionAction;
				if (completionAction != null)
				{
					foreach (MachineAction machineAction3 in completionAction.completionActions)
					{
						MAQuestObjective maquestObjective3 = machineAction3 as MAQuestObjective;
						if (maquestObjective3 != null && maquestObjective3.QOID == qoid)
						{
							return true;
						}
					}
				}
			}
		}
		return base.HasQuestObjective(qoid);
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x0001E318 File Offset: 0x0001C518
	private void OnOwnLocally()
	{
		Game.Instance.camController.enabled = false;
		Game.Instance.DisableMovementController();
		Game.Instance.isInputEnabled = false;
		base.Owner.moveController.Stop();
		base.Owner.entitycontroller.CancelAction();
		this.controller.Enable();
	}

	// Token: 0x06000695 RID: 1685 RVA: 0x0001E375 File Offset: 0x0001C575
	private void OnDisownLocally()
	{
		this.controller.Disable();
		Game.Instance.camController.enabled = true;
		Game.Instance.EnablePlayerController();
		Game.Instance.isInputEnabled = true;
	}

	// Token: 0x06000696 RID: 1686 RVA: 0x0001E3A8 File Offset: 0x0001C5A8
	private void InitializeController()
	{
		this.controller = base.gameObject.AddComponent<HarpoonMachineController>();
		this.controller.machine = this;
		this.controller.cam = this.cam;
		this.controller.horizontalPivot = this.horizontalPivot;
		this.controller.horizontalAngleClamp = this.horizontalAngleClamp;
		this.controller.verticalPivot = this.verticalPivot;
		this.controller.verticalDownAngleClamp = this.verticalDownAngleClamp;
		this.controller.verticalUpAngleClamp = this.verticalUpAngleClamp;
		this.controller.firePoint = this.firePoint;
		this.controller.fireCooldown = 60f / (float)this.fireRate;
		this.controller.itemID = this.itemID;
		this.controller.Init();
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x0001E47D File Offset: 0x0001C67D
	private IEnumerator InstantiateHarpoon()
	{
		yield return new WaitForSeconds(0.25f);
		Projectile projectile = UnityEngine.Object.Instantiate<GameObject>(this.harpoonPrefab, this.firePoint.position, this.firePoint.rotation, this.spellFXTransform).AddComponent<Projectile>();
		projectile.velocity = this.harpoonVelocity;
		projectile.duration = this.harpoonDuration;
		yield break;
	}

	// Token: 0x0400054F RID: 1359
	public const float DegreesPerSecond = 60f;

	// Token: 0x04000550 RID: 1360
	public List<MachineAction> fireActions = new List<MachineAction>();

	// Token: 0x04000551 RID: 1361
	public Transform cam;

	// Token: 0x04000552 RID: 1362
	public Transform firePoint;

	// Token: 0x04000553 RID: 1363
	public GameObject fireFX;

	// Token: 0x04000554 RID: 1364
	public AudioSource fireSFX;

	// Token: 0x04000555 RID: 1365
	public int fireRate;

	// Token: 0x04000556 RID: 1366
	public Transform horizontalPivot;

	// Token: 0x04000557 RID: 1367
	public float horizontalAngleClamp;

	// Token: 0x04000558 RID: 1368
	public Transform verticalPivot;

	// Token: 0x04000559 RID: 1369
	public float verticalDownAngleClamp;

	// Token: 0x0400055A RID: 1370
	public float verticalUpAngleClamp;

	// Token: 0x0400055B RID: 1371
	public GameObject harpoonPrefab;

	// Token: 0x0400055C RID: 1372
	public float harpoonVelocity;

	// Token: 0x0400055D RID: 1373
	public float harpoonDuration;

	// Token: 0x0400055E RID: 1374
	public int itemID;

	// Token: 0x0400055F RID: 1375
	private HarpoonMachineController controller;

	// Token: 0x04000560 RID: 1376
	private Transform spellFXTransform;

	// Token: 0x04000561 RID: 1377
	private bool syncHorizontalRot;

	// Token: 0x04000562 RID: 1378
	private bool syncVerticalRot;

	// Token: 0x04000563 RID: 1379
	private Vector3 currentHorizontalEuler;

	// Token: 0x04000564 RID: 1380
	private Vector3 currentVerticalEuler;

	// Token: 0x04000565 RID: 1381
	private float targetHorizontalEulerY;

	// Token: 0x04000566 RID: 1382
	private float targetVerticalEulerX;

	// Token: 0x04000567 RID: 1383
	private float syncHorizontalTime;

	// Token: 0x04000568 RID: 1384
	private float syncVerticalTime;
}
