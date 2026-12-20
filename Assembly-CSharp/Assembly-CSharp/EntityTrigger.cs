using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x0200027D RID: 637
public class EntityTrigger : MonoBehaviour, IClickable, IInteractable
{
	// Token: 0x17000259 RID: 601
	// (get) Token: 0x060011C4 RID: 4548 RVA: 0x00067C69 File Offset: 0x00065E69
	public Entity Entity
	{
		get
		{
			if (this.entity == null)
			{
				this.RetrieveEntity();
			}
			return this.entity;
		}
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x00067C7F File Offset: 0x00065E7F
	public void Awake()
	{
		base.gameObject.layer = Layers.CLICKIES;
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x00067C91 File Offset: 0x00065E91
	public void Start()
	{
		this.RetrieveEntity();
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x00067C99 File Offset: 0x00065E99
	public void OnDestroy()
	{
		if (this.entity != null)
		{
			this.entity.ServerStateChanged -= this.OnEntityDeath;
		}
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x00067CBA File Offset: 0x00065EBA
	public void OnClick(Vector3 hitpoint)
	{
		if (this.entity == null)
		{
			this.Start();
		}
		Entity entity = this.entity;
		if (entity == null)
		{
			return;
		}
		entity.Interact();
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x00067CDC File Offset: 0x00065EDC
	public void OnDoubleClick()
	{
		if (this.entity == null)
		{
			this.Start();
		}
		if (this.entity != null)
		{
			this.entity.Interact();
			if (Entities.Instance.me.CanAttack(this.entity))
			{
				Game.Instance.ApplyAction(InputAction.Spell_1, false);
			}
		}
	}

	// Token: 0x060011CA RID: 4554 RVA: 0x00067D2D File Offset: 0x00065F2D
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x060011CB RID: 4555 RVA: 0x00067D30 File Offset: 0x00065F30
	public void OnHover()
	{
		if (Entities.Instance.me.CanAttack(this.entity))
		{
			CursorManager.Instance.SetCursor(CursorManager.Icon.Combat);
			return;
		}
		NPC npc = this.entity as NPC;
		if (npc != null)
		{
			NPCIATrigger npciatrigger = npc.npciatrigger;
			if (((npciatrigger != null) ? npciatrigger.CurrentApop : null) != null || npc.HasTalkObjective)
			{
				CursorManager.Instance.SetCursor(CursorManager.Icon.Talk);
				return;
			}
		}
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x00067DA4 File Offset: 0x00065FA4
	public void RetrieveEntity()
	{
		EntityController componentInParent = base.GetComponentInParent<EntityController>();
		if (componentInParent != null)
		{
			this.entity = componentInParent.Entity;
			if (this.entity.isMe)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			this.entity.ServerStateChanged += this.OnEntityDeath;
		}
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x00067DFD File Offset: 0x00065FFD
	private void OnEntityDeath(Entity.State previousState, Entity.State newState)
	{
		if (this != null && base.GetComponent<Collider>() != null)
		{
			base.GetComponent<Collider>().enabled = (newState != Entity.State.Dead);
		}
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x00067E28 File Offset: 0x00066028
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return !raycastResult.IsOccluded && raycastResult.Hit.distance <= Game.Instance.GetMaxClickDistance();
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x00067E5C File Offset: 0x0006605C
	public IInteractable.Priority GetPriority()
	{
		if (this.entity is Player)
		{
			return IInteractable.Priority.Player;
		}
		return IInteractable.Priority.NPC;
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x00067E6E File Offset: 0x0006606E
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x04000D25 RID: 3365
	private Entity entity;
}
