using System;
using System.Collections.Generic;
using Assets.Scripts.Game;
using StatCurves;
using UnityEngine;

// Token: 0x02000290 RID: 656
public class PetTrigger : MonoBehaviour, IClickable, IInteractable
{
	// Token: 0x06001260 RID: 4704 RVA: 0x0006B724 File Offset: 0x00069924
	public void Init(Entity owner, List<string> animations)
	{
		this.owner = owner;
		this.animations = animations;
		Entity me = Entities.Instance.me;
		if (owner == me)
		{
			this.clickDelay = 0.5f;
			return;
		}
		this.clickDelay = 5f;
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x0006B765 File Offset: 0x00069965
	private void Start()
	{
		base.gameObject.layer = Layers.CLICKIES;
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x0006B778 File Offset: 0x00069978
	private void Update()
	{
		if (this.hasClicked)
		{
			this.elapsed += Time.deltaTime;
			if (this.elapsed >= this.clickDelay)
			{
				this.hasClicked = false;
				this.elapsed = 0f;
			}
		}
		if (this.receivedCombatNotification)
		{
			this.warningElapsed += Time.deltaTime;
			if (this.warningElapsed >= 30f)
			{
				this.receivedCombatNotification = false;
				this.warningElapsed = 0f;
			}
		}
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x0006B7F8 File Offset: 0x000699F8
	public void OnClick(Vector3 hitpoint)
	{
		if (this.hasClicked)
		{
			return;
		}
		Entity me = Entities.Instance.me;
		if (Vector3.Distance(me.wrapperTransform.position, base.transform.position) > 7f)
		{
			return;
		}
		if (me.serverState == Entity.State.InCombat && this.itemAction != null && !this.receivedCombatNotification)
		{
			Notification.ShowText("Cannot interact with pets during combat", 3f);
			this.receivedCombatNotification = true;
			return;
		}
		if (me == this.owner)
		{
			InventoryItem equippedItem = Session.MyPlayerData.GetEquippedItem(EquipItemSlot.Pet);
			if (equippedItem != null)
			{
				this.itemAction = equippedItem.Action;
				this.Trigger();
			}
			this.SendPetInteractMessage();
			return;
		}
		this.SendPetInteractMessage();
		this.hasClicked = true;
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x0006B8AB File Offset: 0x00069AAB
	public void OnDoubleClick()
	{
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x0006B8AD File Offset: 0x00069AAD
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x0006B8AF File Offset: 0x00069AAF
	public void OnHover()
	{
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x0006B8BC File Offset: 0x00069ABC
	private void Trigger()
	{
		if (this.itemAction != null)
		{
			switch (this.itemAction.Type)
			{
			case ItemActionType.Spell:
			case ItemActionType.TravelForm:
			case ItemActionType.Badge:
			case ItemActionType.Transfer:
				break;
			case ItemActionType.Apop:
				if (this.itemActionApop == null)
				{
					ApopDownloader.GetApops(new List<int>
					{
						(this.itemAction as ItemActionApop).apopID
					}, new Action<List<NPCIA>>(this.OnLoadEndHandler));
					return;
				}
				if (this.isFinishedLoading)
				{
					this.LoadApop();
				}
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x0006B93C File Offset: 0x00069B3C
	private void SendPetInteractMessage()
	{
		if (this.animations != null && this.animations.Count > 0)
		{
			AEC.getInstance().sendRequest(new RequestPetInteract(this.owner.ID, this.animations[UnityEngine.Random.Range(0, this.animations.Count)]));
		}
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x0006B998 File Offset: 0x00069B98
	private void OnLoadEndHandler(List<NPCIA> loadedApops)
	{
		if (loadedApops == null || loadedApops.Count == 0)
		{
			Debug.LogError("Fix in admin. Apop not found: " + (this.itemAction as ItemActionApop).apopID.ToString() + " on item ID " + Session.MyPlayerData.GetEquippedItem(EquipItemSlot.Pet).ID.ToString());
			return;
		}
		NPCIA apop = ApopMap.GetApop((this.itemAction as ItemActionApop).apopID);
		if (apop != null)
		{
			this.itemActionApop = apop;
			this.isFinishedLoading = true;
			this.LoadApop();
		}
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x0006BA20 File Offset: 0x00069C20
	private void LoadApop()
	{
		UINPCDialog.Load(new List<NPCIA>
		{
			this.itemActionApop
		}, this.itemActionApop.Title, null, null, true);
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x0006BA48 File Offset: 0x00069C48
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return !raycastResult.IsOccluded && raycastResult.Hit.distance <= Game.Instance.GetMaxClickDistance();
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x0006BA7C File Offset: 0x00069C7C
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x0006BA7F File Offset: 0x00069C7F
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x04000D9F RID: 3487
	private const float range = 7f;

	// Token: 0x04000DA0 RID: 3488
	private const float warningDelay = 30f;

	// Token: 0x04000DA1 RID: 3489
	private float clickDelay;

	// Token: 0x04000DA2 RID: 3490
	private Entity owner;

	// Token: 0x04000DA3 RID: 3491
	private List<string> animations;

	// Token: 0x04000DA4 RID: 3492
	private bool hasClicked;

	// Token: 0x04000DA5 RID: 3493
	private float elapsed;

	// Token: 0x04000DA6 RID: 3494
	private float warningElapsed;

	// Token: 0x04000DA7 RID: 3495
	private NPCIA itemActionApop;

	// Token: 0x04000DA8 RID: 3496
	private ItemAction itemAction;

	// Token: 0x04000DA9 RID: 3497
	private bool isFinishedLoading;

	// Token: 0x04000DAA RID: 3498
	private bool receivedCombatNotification;
}
