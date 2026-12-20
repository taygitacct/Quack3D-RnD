using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000643 RID: 1603
public class UIActionBar : MonoBehaviour
{
	// Token: 0x17000494 RID: 1172
	// (get) Token: 0x06002950 RID: 10576 RVA: 0x000F1DC5 File Offset: 0x000EFFC5
	// (set) Token: 0x06002951 RID: 10577 RVA: 0x000F1DCD File Offset: 0x000EFFCD
	public bool IsSwapActive { get; private set; }

	// Token: 0x140000D0 RID: 208
	// (add) Token: 0x06002952 RID: 10578 RVA: 0x000F1DD8 File Offset: 0x000EFFD8
	// (remove) Token: 0x06002953 RID: 10579 RVA: 0x000F1E10 File Offset: 0x000F0010
	public event Action<InputAction, bool> ActionHovered;

	// Token: 0x06002954 RID: 10580 RVA: 0x000F1E48 File Offset: 0x000F0048
	public void Init(CombatSolver combat, Entity player)
	{
		this.combat = combat;
		this.player = player;
		combat.SpellsUpdated += this.OnSpellUpdated;
		combat.AAStateChanged += this.OnAAStateChanged;
		player.StatUpdateEvent += this.OnPlayerStatUpdate;
		player.EffectAdded += this.OnPlayerEffectAdded;
		player.EffectRemoved += this.OnPlayerEffectRemoved;
		player.ServerStateChanged += this.OnPlayerStateChanged;
		SpellTemplates.SpellsLoaded += this.OnSpellsLoaded;
		UIEventListener uieventListener = UIEventListener.Get(this.SwapButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSwapClicked));
		if (this.TargetButton != null)
		{
			UIEventListener uieventListener2 = UIEventListener.Get(this.TargetButton.gameObject);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnTargetButtonClicked));
		}
		this.allButtons.Clear();
		this.allButtons.AddRange(this.spellButtons);
		this.allButtons.AddRange(this.customButtons);
		foreach (UIActionButton uiactionButton in this.allButtons)
		{
			uiactionButton.Clicked += this.OnActionClicked;
			uiactionButton.Hovered += this.OnActionHovered;
		}
		if (UICamera.currentScheme != UICamera.ControlScheme.Mouse)
		{
			UIJumpButton jumpButton = this.JumpButton;
			jumpButton.Pressed = (Action)Delegate.Combine(jumpButton.Pressed, new Action(this.OnJumpAction));
		}
		this.OnSpellUpdated(combat.spellIDs);
		this.UpdateCustomActions();
		this.OnPlayerStatUpdate();
		this.RefreshButtons();
	}

	// Token: 0x06002955 RID: 10581 RVA: 0x000F202C File Offset: 0x000F022C
	public void OnDestroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.SwapButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSwapClicked));
		if (this.TargetButton != null)
		{
			UIEventListener uieventListener2 = UIEventListener.Get(this.TargetButton.gameObject);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnTargetButtonClicked));
		}
		foreach (UIActionButton uiactionButton in this.allButtons)
		{
			uiactionButton.Clicked -= this.OnActionClicked;
			uiactionButton.Hovered -= this.OnActionHovered;
		}
		if (this.combat != null)
		{
			this.combat.SpellsUpdated -= this.OnSpellUpdated;
			this.combat.AAStateChanged -= this.OnAAStateChanged;
		}
		if (this.player != null)
		{
			this.player.StatUpdateEvent -= this.OnPlayerStatUpdate;
			this.player.EffectAdded -= this.OnPlayerEffectAdded;
			this.player.EffectRemoved -= this.OnPlayerEffectRemoved;
			this.player.ServerStateChanged -= this.OnPlayerStateChanged;
		}
		SpellTemplates.SpellsLoaded -= this.OnSpellsLoaded;
	}

	// Token: 0x06002956 RID: 10582 RVA: 0x000F21BC File Offset: 0x000F03BC
	public void OnSwapClicked(GameObject go)
	{
		this.ToggleSwap();
	}

	// Token: 0x06002957 RID: 10583 RVA: 0x000F21C4 File Offset: 0x000F03C4
	public void UpdateCustomActions()
	{
		Action refreshCustomActions = Session.MyPlayerData.RefreshCustomActions;
		if (refreshCustomActions == null)
		{
			return;
		}
		refreshCustomActions();
	}

	// Token: 0x06002958 RID: 10584 RVA: 0x000F21DA File Offset: 0x000F03DA
	public void OnTargetButtonClicked(GameObject go)
	{
		this.OnTargetCycle();
	}

	// Token: 0x06002959 RID: 10585 RVA: 0x000F21E4 File Offset: 0x000F03E4
	public void OnTargetCycle()
	{
		int num = SettingsManager.TargetButtonType;
		if (num == 0)
		{
			this.combat.TargetNextEnemy();
			return;
		}
		if (num != 1)
		{
			return;
		}
		this.combat.TargetClosestEnemy();
	}

	// Token: 0x0600295A RID: 10586 RVA: 0x000F221B File Offset: 0x000F041B
	private void OnPlayerStateChanged(Entity.State oldState, Entity.State newState)
	{
		if (this.IsSwapActive && newState == Entity.State.InCombat)
		{
			this.ToggleSwap();
		}
	}

	// Token: 0x0600295B RID: 10587 RVA: 0x000F2230 File Offset: 0x000F0430
	public void ToggleSwap()
	{
		this.IsSwapActive = !this.IsSwapActive;
		Action swapPressed = this.SwapPressed;
		if (swapPressed != null)
		{
			swapPressed();
		}
		this.SwapButton.defaultColor = (this.IsSwapActive ? Color.white : new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 109));
		if (this.IsSwapActive)
		{
			this.SwapButton.normalSprite = "Icon-Swap-Down";
			this.SwapButton.hoverSprite = "Icon-Swap-Down";
		}
		else
		{
			this.SwapButton.normalSprite = "Icon-Swap-Up";
			this.SwapButton.hoverSprite = "Icon-Swap-Up";
		}
		foreach (UICustomActionItem uicustomActionItem in this.customButtons)
		{
			UICustomActionButton uicustomActionButton = uicustomActionItem as UICustomActionButton;
			if (uicustomActionButton != null)
			{
				uicustomActionButton.ChangeSwapState(this.IsSwapActive, true);
			}
		}
	}

	// Token: 0x0600295C RID: 10588 RVA: 0x000F2330 File Offset: 0x000F0530
	public void OnJumpAction()
	{
		((OmniMovementController)this.player.moveController).Jump();
	}

	// Token: 0x0600295D RID: 10589 RVA: 0x000F2347 File Offset: 0x000F0547
	private void OnAAStateChanged(bool enabled)
	{
		this.AAPulse.gameObject.SetActive(enabled);
	}

	// Token: 0x0600295E RID: 10590 RVA: 0x000F235C File Offset: 0x000F055C
	private void OnSpellUpdated(Dictionary<InputAction, int> spells)
	{
		if (this.player == null)
		{
			return;
		}
		foreach (UIActionSpell uiactionSpell in this.spellButtons)
		{
			uiactionSpell.Init(spells[uiactionSpell.Action]);
		}
	}

	// Token: 0x0600295F RID: 10591 RVA: 0x000F239D File Offset: 0x000F059D
	private void OnActionClicked(InputAction action)
	{
		InputManager.OnActionEvent(action);
	}

	// Token: 0x06002960 RID: 10592 RVA: 0x000F23A5 File Offset: 0x000F05A5
	private void OnActionHovered(InputAction action, bool show)
	{
		Action<InputAction, bool> actionHovered = this.ActionHovered;
		if (actionHovered == null)
		{
			return;
		}
		actionHovered(action, show);
	}

	// Token: 0x06002961 RID: 10593 RVA: 0x000F23BC File Offset: 0x000F05BC
	private void OnPlayerStatUpdate()
	{
		float playerResource = this.player.statsCurrent[Stat.Resource];
		float playerHealth = this.player.statsCurrent[Stat.Health];
		float ultCharge = this.player.statsCurrent[Stat.UltCharge];
		foreach (UIActionButton uiactionButton in this.allButtons)
		{
			if (uiactionButton.spellT != null)
			{
				uiactionButton.StatUpdate(uiactionButton.spellT.GetResourceCost(this.player), playerResource, playerHealth, ultCharge);
			}
		}
	}

	// Token: 0x06002962 RID: 10594 RVA: 0x000F2468 File Offset: 0x000F0668
	private void OnPlayerEffectAdded(Effect effect)
	{
		this.UpdateCastableButtons();
		foreach (UIActionSpell uiactionSpell in this.spellButtons)
		{
			if (uiactionSpell.spellT.ID == effect.template.spellHighlightID)
			{
				uiactionSpell.MakeSpellFlash(true);
			}
		}
	}

	// Token: 0x06002963 RID: 10595 RVA: 0x000F24B4 File Offset: 0x000F06B4
	private void OnPlayerEffectRemoved(Effect effect)
	{
		this.UpdateCastableButtons();
		if (effect.template.spellHighlightID != -1)
		{
			foreach (UIActionSpell uiactionSpell in this.spellButtons)
			{
				if (uiactionSpell.spellT.ID == effect.template.spellHighlightID)
				{
					uiactionSpell.MakeSpellFlash(false);
				}
			}
		}
	}

	// Token: 0x06002964 RID: 10596 RVA: 0x000F2510 File Offset: 0x000F0710
	private void UpdateCastableButtons()
	{
		float playerResource = this.player.statsCurrent[Stat.Resource];
		float playerHealth = this.player.statsCurrent[Stat.Health];
		foreach (UIActionButton uiactionButton in this.allButtons)
		{
			if (uiactionButton.spellT != null)
			{
				uiactionButton.CheckForOverride();
				uiactionButton.CheckCastable(uiactionButton.spellT.GetResourceCost(this.player), playerResource, playerHealth);
			}
		}
	}

	// Token: 0x06002965 RID: 10597 RVA: 0x000F25A8 File Offset: 0x000F07A8
	private void OnSpellsLoaded()
	{
		foreach (UIActionButton uiactionButton in this.allButtons)
		{
			uiactionButton.Refresh();
		}
	}

	// Token: 0x06002966 RID: 10598 RVA: 0x000F25F8 File Offset: 0x000F07F8
	public InventoryItem GetCustomActionItem(InputAction action)
	{
		UICustomActionItem uicustomActionItem = this.customButtons.OfType<UICustomActionItem>().FirstOrDefault((UICustomActionItem btn) => btn.Action == action);
		if (uicustomActionItem == null)
		{
			return null;
		}
		return uicustomActionItem.item as InventoryItem;
	}

	// Token: 0x06002967 RID: 10599 RVA: 0x000F2648 File Offset: 0x000F0848
	public SpellTemplate GetPvpAction(InputAction action)
	{
		UIActionButton uiactionButton = this.customButtons.FirstOrDefault((UICustomActionItem btn) => btn.Action == action);
		if (uiactionButton == null)
		{
			return null;
		}
		return uiactionButton.spellT;
	}

	// Token: 0x06002968 RID: 10600 RVA: 0x000F268C File Offset: 0x000F088C
	private void RefreshButtons()
	{
		foreach (UIActionButton uiactionButton in this.allButtons)
		{
			uiactionButton.Refresh();
		}
	}

	// Token: 0x06002969 RID: 10601 RVA: 0x000F26DC File Offset: 0x000F08DC
	public void DisableJump()
	{
		UIJumpButton jumpButton = this.JumpButton;
		jumpButton.Pressed = (Action)Delegate.Remove(jumpButton.Pressed, new Action(this.OnJumpAction));
	}

	// Token: 0x0600296A RID: 10602 RVA: 0x000F2705 File Offset: 0x000F0905
	public void EnableJump()
	{
		UIJumpButton jumpButton = this.JumpButton;
		jumpButton.Pressed = (Action)Delegate.Combine(jumpButton.Pressed, new Action(this.OnJumpAction));
	}

	// Token: 0x0400272C RID: 10028
	[FormerlySerializedAs("btns")]
	public UIActionSpell[] spellButtons;

	// Token: 0x0400272D RID: 10029
	public List<UICustomActionItem> customButtons;

	// Token: 0x0400272E RID: 10030
	public UIButton SwapButton;

	// Token: 0x0400272F RID: 10031
	public UIButton TargetButton;

	// Token: 0x04002730 RID: 10032
	public PulseColor AAPulse;

	// Token: 0x04002731 RID: 10033
	public UIJumpButton JumpButton;

	// Token: 0x04002732 RID: 10034
	public Action SwapPressed;

	// Token: 0x04002733 RID: 10035
	private CombatSolver combat;

	// Token: 0x04002734 RID: 10036
	private Entity player;

	// Token: 0x04002737 RID: 10039
	private readonly List<UIActionButton> allButtons = new List<UIActionButton>();
}
