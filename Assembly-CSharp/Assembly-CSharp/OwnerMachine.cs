using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200019B RID: 411
[AddComponentMenu("Interactivity/Machines/Owner Machine")]
public class OwnerMachine : SwitchMachine
{
	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060006AE RID: 1710 RVA: 0x00021030 File Offset: 0x0001F230
	protected Vector3 ownPosition
	{
		get
		{
			if (this.OwnPosition == null)
			{
				return base.transform.position;
			}
			return this.OwnPosition.position;
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060006AF RID: 1711 RVA: 0x00021057 File Offset: 0x0001F257
	protected Quaternion ownRotation
	{
		get
		{
			if (this.OwnPosition == null)
			{
				return base.transform.rotation;
			}
			return this.OwnPosition.rotation;
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0002107E File Offset: 0x0001F27E
	public Entity Owner
	{
		get
		{
			return this.owner;
		}
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x00021086 File Offset: 0x0001F286
	public virtual void Start()
	{
		this.SetDismount();
		this.SetOwner();
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x00021094 File Offset: 0x0001F294
	public override void OnDestroy()
	{
		base.OnDestroy();
		if (this.owner != null && this.owner.wrapper != null)
		{
			this.owner.assetController.AssetUpdated -= this.OnAssetUpdated;
			this.owner.entitycontroller.CharacterController.enabled = true;
			this.owner.entitycontroller.CancelAction();
			this.owner.OwnedMachine = null;
		}
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x00021110 File Offset: 0x0001F310
	public override void Init(ComMachine comMachine)
	{
		this.ownerID = comMachine.OwnerID;
		base.Init(comMachine);
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x00021125 File Offset: 0x0001F325
	public override void SetState(byte state, int entityID = 0)
	{
		if (state == 1)
		{
			this.Disown();
		}
		else
		{
			this.Own(Entities.Instance.GetEntity(Entity.Type.Player, entityID));
		}
		base.SetState(state, entityID);
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x0002114D File Offset: 0x0001F34D
	public void ShowExitConfirmation()
	{
		Confirmation.Show(this.ExitConfirmationTitle, this.ExitConfirmationMessage, delegate(bool answer)
		{
			if (answer)
			{
				this.SetState(1, 0);
			}
		}, false, true, false);
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x00021170 File Offset: 0x0001F370
	protected void OnAssetUpdated(GameObject obj)
	{
		this.owner.assetController.AssetUpdated -= this.OnAssetUpdated;
		this.owner.PlayAnimation(EntityAnimations.Get(this.Animation), 0f, false, 1f, -1f);
		this.owner.wrapper.transform.position = this.ownPosition;
		this.owner.wrapper.transform.rotation = this.ownRotation;
		this.owner.OwnedMachine = this;
		if (this.owner.isMe)
		{
			Action ownLocally = this.OwnLocally;
			if (ownLocally == null)
			{
				return;
			}
			ownLocally();
		}
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x0002121F File Offset: 0x0001F41F
	protected override bool IsInteractive()
	{
		return this.owner == null && !this.isOnCooldown && this.IsRequirementMet() && this.State == 1;
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x00021244 File Offset: 0x0001F444
	protected override bool CanInteract()
	{
		if (Entities.Instance.me.IsInTransform)
		{
			Notification.ShowWarning("Cannot interact with this while transformed.", 3f);
			return false;
		}
		return base.CanInteract();
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x00021270 File Offset: 0x0001F470
	private void Disown()
	{
		base.StopAllCoroutines();
		if (this.owner != null && this.owner.wrapper != null)
		{
			this.owner.assetController.AssetUpdated -= this.OnAssetUpdated;
			this.owner.entitycontroller.IsMovementEnabled = true;
			this.owner.entitycontroller.CancelAction();
			this.owner.entitycontroller.StopDash();
			this.owner.wrapperTransform.SetParent(this.owner.entitycontroller.originalParent, true);
			this.owner.wrapper.transform.position = this.disownPosition;
			this.owner.wrapper.transform.rotation = this.disownRotation;
			this.owner.OwnedMachine = null;
			if (this.owner.isMe)
			{
				Action disownLocally = this.DisownLocally;
				if (disownLocally != null)
				{
					disownLocally();
				}
			}
		}
		this.owner = null;
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x00021379 File Offset: 0x0001F579
	private IEnumerator ReparentOwner()
	{
		yield return null;
		if (this.owner != null && this.owner.wrapper != null)
		{
			this.owner.assetController.AssetUpdated += this.OnAssetUpdated;
			this.owner.PlayAnimation(EntityAnimations.Get(this.Animation), 0f, false, 1f, -1f);
			this.owner.entitycontroller.StopDash();
			this.owner.entitycontroller.IsMovementEnabled = false;
			this.owner.wrapperTransform.SetParent(base.transform, true);
			this.owner.wrapper.transform.position = this.ownPosition;
			this.owner.wrapper.transform.rotation = this.ownRotation;
			this.owner.OwnedMachine = this;
			if (this.owner.isMe)
			{
				Action ownLocally = this.OwnLocally;
				if (ownLocally != null)
				{
					ownLocally();
				}
			}
		}
		yield break;
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x00021388 File Offset: 0x0001F588
	private void Own(Entity entity)
	{
		this.owner = entity;
		Action<Entity> onOwn = this.OnOwn;
		if (onOwn != null)
		{
			onOwn(this.owner);
		}
		base.StartCoroutine(this.ReparentOwner());
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x000213B8 File Offset: 0x0001F5B8
	private void SetDismount()
	{
		if (this.DisownPosition == null)
		{
			this.disownPosition = OwnerMachine.defaultPosition;
			this.disownRotation = Quaternion.Euler(0f, base.transform.rotation.eulerAngles.y, 0f);
			return;
		}
		this.disownPosition = this.DisownPosition.position;
		this.disownRotation = Quaternion.Euler(0f, this.DisownPosition.rotation.eulerAngles.y, 0f);
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x0002144C File Offset: 0x0001F64C
	private void SetOwner()
	{
		if (this.ownerID > 0)
		{
			this.owner = Entities.Instance.GetEntity(Entity.Type.Player, this.ownerID);
			if (this.owner != null)
			{
				this.owner.assetController.AssetUpdated += this.OnAssetUpdated;
			}
		}
	}

	// Token: 0x0400057B RID: 1403
	public Action<Entity> OnOwn;

	// Token: 0x0400057C RID: 1404
	protected static Vector3 defaultPosition = new Vector3(-0.039f, 0.281f, 1.385f);

	// Token: 0x0400057D RID: 1405
	public Transform DisownPosition;

	// Token: 0x0400057E RID: 1406
	public Transform OwnPosition;

	// Token: 0x0400057F RID: 1407
	public bool ConfirmToExit;

	// Token: 0x04000580 RID: 1408
	public string ExitConfirmationTitle;

	// Token: 0x04000581 RID: 1409
	public string ExitConfirmationMessage;

	// Token: 0x04000582 RID: 1410
	protected Vector3 disownPosition;

	// Token: 0x04000583 RID: 1411
	protected Quaternion disownRotation;

	// Token: 0x04000584 RID: 1412
	private int ownerID;

	// Token: 0x04000585 RID: 1413
	private Entity owner;

	// Token: 0x04000586 RID: 1414
	protected Action OwnLocally;

	// Token: 0x04000587 RID: 1415
	protected Action DisownLocally;
}
