using System;
using System.Collections.Generic;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x0200018F RID: 399
[AddComponentMenu("Interactivity/Machines/Click Machine")]
public class ClickMachine : InteractiveMachine, IClickable, IInteractable
{
	// Token: 0x06000669 RID: 1641 RVA: 0x0001D6F8 File Offset: 0x0001B8F8
	public override void OnDestroy()
	{
		if (this.isCasting)
		{
			this.TryCancelCast();
		}
		base.OnDestroy();
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x0001D710 File Offset: 0x0001B910
	private void Update()
	{
		if (this.currentCastTime > 0f)
		{
			this.currentCastTime -= Time.deltaTime;
			if (!this.HideCastBar)
			{
				ProgressBar.Show((this.CastTime - this.currentCastTime) / this.CastTime, this.CastMessage);
			}
			if (this.currentCastTime <= 0f)
			{
				this.Trigger(true);
			}
		}
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x0001D777 File Offset: 0x0001B977
	public string GetCastAnimation()
	{
		if (this.CastAnimations.Count > 1)
		{
			return this.CastAnimations[UnityEngine.Random.Range(0, this.CastAnimations.Count)];
		}
		return this.CastAnimation;
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x0001D7AC File Offset: 0x0001B9AC
	public override void Trigger(bool checkRequirements)
	{
		if (!this.CanInteract() || !this.IsInteractive())
		{
			return;
		}
		base.playSfx();
		if (this.CastTime == 0f || (Session.MyPlayerData.CastMachineID == this.ID && this.isCasting && this.currentCastTime <= 0f))
		{
			AEC.getInstance().sendRequest(new RequestMachineClick(this.ID));
			foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
			{
				clientTriggerAction.Execute();
			}
			if (!string.IsNullOrEmpty(this.SfxTrigger))
			{
				AudioManager.PlaySfx(this.SfxTrigger);
			}
			this.TryCancelCast();
			return;
		}
		if (!Session.MyPlayerData.IsCastingMachine)
		{
			Entities.Instance.me.PlayAnimation(EntityAnimations.Get(this.GetCastAnimation()), 0f, true, 1f, -1f);
			Entities.Instance.me.Target = null;
			Session.MyPlayerData.CastMachineID = this.ID;
			AEC.getInstance().sendRequest(new RequestMachineCast(this.ID));
			Entities.Instance.me.moveController.Moved += this.OnMoved;
			Entities.Instance.me.moveController.Jumped += this.OnMoved;
			Entities.Instance.me.ServerStateChanged += this.OnServerStateChanged;
			Game.Instance.combat.ClearQueuedSpell();
			Game.Instance.combat.CastRequest += this.OnCast;
			this.currentCastTime = this.CastTime;
			this.isCasting = true;
		}
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x0001D984 File Offset: 0x0001BB84
	public virtual void OnClick(Vector3 hitpoint)
	{
		if ((base.transform.position - Entities.Instance.me.wrapper.transform.position).magnitude <= this.Distance)
		{
			this.Trigger(true);
		}
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x0001D9D1 File Offset: 0x0001BBD1
	public void OnDoubleClick()
	{
	}

	// Token: 0x0600066F RID: 1647 RVA: 0x0001D9D3 File Offset: 0x0001BBD3
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x06000670 RID: 1648 RVA: 0x0001D9D5 File Offset: 0x0001BBD5
	public void OnHover()
	{
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x06000671 RID: 1649 RVA: 0x0001D9E2 File Offset: 0x0001BBE2
	protected override void OnActiveUpdated(bool active)
	{
		base.OnActiveUpdated(active);
		if (!active && this.isCasting)
		{
			this.TryCancelCast();
			Notification.ShowText(this.CastMessage + " failed.", 3f);
		}
	}

	// Token: 0x06000672 RID: 1650 RVA: 0x0001DA16 File Offset: 0x0001BC16
	private void OnMoved()
	{
		this.TryCancelCast();
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x0001DA1E File Offset: 0x0001BC1E
	private void OnCast(SpellTemplate template)
	{
		this.TryCancelCast();
	}

	// Token: 0x06000674 RID: 1652 RVA: 0x0001DA26 File Offset: 0x0001BC26
	private void OnServerStateChanged(Entity.State prevState, Entity.State newState)
	{
		if (newState == Entity.State.Dead || newState == Entity.State.InCombat)
		{
			this.TryCancelCast();
		}
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x0001DA38 File Offset: 0x0001BC38
	private void TryCancelCast()
	{
		if (this.CastTime == 0f)
		{
			return;
		}
		ProgressBar.Hide();
		if (Entities.Instance.me != null)
		{
			Entities.Instance.me.entitycontroller.CancelAction();
			Entities.Instance.me.moveController.Moved -= this.OnMoved;
			Entities.Instance.me.moveController.Jumped -= this.OnMoved;
			Entities.Instance.me.ServerStateChanged -= this.OnServerStateChanged;
			Game.Instance.combat.CastRequest -= this.OnCast;
		}
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.CastMachineID = -1;
		}
		AEC.getInstance().sendRequest(new RequestMachineCast(-1));
		this.currentCastTime = 0f;
		this.isCasting = false;
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x0001DB28 File Offset: 0x0001BD28
	public virtual bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return this.IsInteractive() && !raycastResult.IsOccluded && raycastResult.Hit.distance <= Game.Instance.GetMaxClickDistance();
	}

	// Token: 0x06000677 RID: 1655 RVA: 0x0001DB66 File Offset: 0x0001BD66
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x06000678 RID: 1656 RVA: 0x0001DB69 File Offset: 0x0001BD69
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x04000538 RID: 1336
	public List<string> CastAnimations = new List<string>();

	// Token: 0x04000539 RID: 1337
	public string CastAnimation;

	// Token: 0x0400053A RID: 1338
	public string CastMessage = "Interacting...";

	// Token: 0x0400053B RID: 1339
	public float CastTime;

	// Token: 0x0400053C RID: 1340
	public bool HideCastBar;

	// Token: 0x0400053D RID: 1341
	private float currentCastTime;

	// Token: 0x0400053E RID: 1342
	private bool isCasting;
}
