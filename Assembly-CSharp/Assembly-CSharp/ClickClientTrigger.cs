using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020000E8 RID: 232
[AddComponentMenu("Interactivity/Client Triggers/Click Client Trigger")]
public class ClickClientTrigger : ClientTrigger, IClickable, IInteractable
{
	// Token: 0x060003C7 RID: 967 RVA: 0x00013FF8 File Offset: 0x000121F8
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
				this.doneCasting = true;
				this.Trigger(true);
			}
		}
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x00014068 File Offset: 0x00012268
	public override void Trigger(bool checkRequirements)
	{
		if (!this.CanInteract() || !this.IsInteractive())
		{
			return;
		}
		if (this.CastTime == 0f || (Session.MyPlayerData.CastMachineID == this.ID && this.doneCasting))
		{
			if (this.ChangeState)
			{
				this.SetState((this.State == 1) ? 0 : 1, this.ID);
			}
			foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
			{
				clientTriggerAction.Execute();
			}
			if (this.TriggerAudioSource != null)
			{
				this.TriggerAudioSource.Play();
			}
			else if (!string.IsNullOrEmpty(this.SfxTrigger))
			{
				AudioManager.PlaySfx(this.SfxTrigger);
			}
			if (!string.IsNullOrEmpty(this.Animation))
			{
				Entities.Instance.me.PlayAnimation(EntityAnimations.Get(this.Animation), 0f, true, 1f, -1f);
			}
			this.TryCancelCast();
			return;
		}
		if (!Session.MyPlayerData.IsCastingMachine)
		{
			Entities.Instance.me.PlayAnimation(EntityAnimations.Get(this.CastAnimation), 0f, true, 1f, -1f);
			Session.MyPlayerData.CastMachineID = this.ID;
			Entities.Instance.me.moveController.Moved += this.OnMoved;
			Entities.Instance.me.moveController.Jumped += this.OnMoved;
			Entities.Instance.me.ServerStateChanged += this.OnServerStateChanged;
			this.currentCastTime = this.CastTime;
		}
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x0001423C File Offset: 0x0001243C
	public void OnClick(Vector3 hitpoint)
	{
		if ((base.transform.position - Entities.Instance.me.wrapper.transform.position).magnitude <= this.Distance)
		{
			this.Trigger(true);
		}
	}

	// Token: 0x060003CA RID: 970 RVA: 0x00014289 File Offset: 0x00012489
	public void OnDoubleClick()
	{
	}

	// Token: 0x060003CB RID: 971 RVA: 0x0001428B File Offset: 0x0001248B
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x060003CC RID: 972 RVA: 0x0001428D File Offset: 0x0001248D
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x060003CD RID: 973 RVA: 0x0001428F File Offset: 0x0001248F
	public void OnHover()
	{
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x060003CE RID: 974 RVA: 0x0001429C File Offset: 0x0001249C
	private void OnMoved()
	{
		this.TryCancelCast();
	}

	// Token: 0x060003CF RID: 975 RVA: 0x000142A4 File Offset: 0x000124A4
	private void OnServerStateChanged(Entity.State prevState, Entity.State newState)
	{
		if (newState == Entity.State.Dead || newState == Entity.State.InCombat)
		{
			this.TryCancelCast();
		}
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x000142B4 File Offset: 0x000124B4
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
		}
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.CastMachineID = -1;
		}
		AEC.getInstance().sendRequest(new RequestMachineCast(-1));
		this.currentCastTime = 0f;
		this.doneCasting = false;
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x00014384 File Offset: 0x00012584
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return this.IsInteractive() && !raycastResult.IsOccluded && raycastResult.Hit.distance <= Game.Instance.GetMaxClickDistance();
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x000143C2 File Offset: 0x000125C2
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x0400031D RID: 797
	public string CastAnimation;

	// Token: 0x0400031E RID: 798
	public string CastMessage = "Interacting...";

	// Token: 0x0400031F RID: 799
	public float CastTime;

	// Token: 0x04000320 RID: 800
	public bool HideCastBar;

	// Token: 0x04000321 RID: 801
	private float currentCastTime;

	// Token: 0x04000322 RID: 802
	private bool doneCasting;
}
