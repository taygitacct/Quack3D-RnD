using System;

// Token: 0x02000645 RID: 1605
public class UIActionPartySpell : UIActionButton
{
	// Token: 0x06002993 RID: 10643 RVA: 0x000F2FAD File Offset: 0x000F11AD
	protected override bool IsLocked()
	{
		return false;
	}

	// Token: 0x06002994 RID: 10644 RVA: 0x000F2FB0 File Offset: 0x000F11B0
	protected override void OnEnable()
	{
	}

	// Token: 0x06002995 RID: 10645 RVA: 0x000F2FB2 File Offset: 0x000F11B2
	protected override void OnDisable()
	{
	}

	// Token: 0x06002996 RID: 10646 RVA: 0x000F2FB4 File Offset: 0x000F11B4
	protected override void Update()
	{
	}

	// Token: 0x06002997 RID: 10647 RVA: 0x000F2FB6 File Offset: 0x000F11B6
	public override void OnTooltip(bool show)
	{
	}

	// Token: 0x06002998 RID: 10648 RVA: 0x000F2FB8 File Offset: 0x000F11B8
	protected override void UpdateHotkeyDisplay()
	{
		this.LabelKey.text = "";
	}

	// Token: 0x06002999 RID: 10649 RVA: 0x000F2FCA File Offset: 0x000F11CA
	public void OnHover(bool isHover)
	{
		Action<bool> onHoverAction = this.OnHoverAction;
		if (onHoverAction == null)
		{
			return;
		}
		onHoverAction(isHover);
	}

	// Token: 0x0600299A RID: 10650 RVA: 0x000F2FDD File Offset: 0x000F11DD
	public void Init(SpellTemplate spellT, Entity entity)
	{
		this.entity = entity;
		this.UpdateSpell(spellT);
		this.UpdateHotkeyDisplay();
	}

	// Token: 0x0600299B RID: 10651 RVA: 0x000F2FF3 File Offset: 0x000F11F3
	public void UpdateSpell(SpellTemplate spellT)
	{
		if (spellT == null)
		{
			this.ShowEmpty();
			return;
		}
		base.spellT = spellT;
		this.Icon.spriteName = spellT.icon;
	}

	// Token: 0x0600299C RID: 10652 RVA: 0x000F3018 File Offset: 0x000F1218
	public override void OnClick()
	{
		int id = 0;
		Entity.Type type = Entity.Type.Undefined;
		if (Entities.Instance.me.Target != null)
		{
			id = Entities.Instance.me.Target.ID;
			type = Entities.Instance.me.Target.type;
		}
		Entities.Instance.me.Target = this.entity;
		Game.Instance.combat.TryCastSpell(base.spellT, true);
		ClientMovementController clientMovementController = Entities.Instance.me.moveController as ClientMovementController;
		if (clientMovementController == null || !clientMovementController.isAutoRunEnabled || clientMovementController.State.IsMoving())
		{
			Entity entity = Entities.Instance.GetEntity(type, id);
			if (entity != null)
			{
				Entities.Instance.me.Target = entity;
			}
		}
	}

	// Token: 0x04002749 RID: 10057
	private Entity entity;

	// Token: 0x0400274A RID: 10058
	public Action<bool> OnHoverAction;
}
