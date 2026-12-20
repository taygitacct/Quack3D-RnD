using System;
using UnityEngine;

// Token: 0x02000644 RID: 1604
public abstract class UIActionButton : MonoBehaviour
{
	// Token: 0x17000495 RID: 1173
	// (get) Token: 0x0600296C RID: 10604 RVA: 0x000F2741 File Offset: 0x000F0941
	// (set) Token: 0x0600296D RID: 10605 RVA: 0x000F2749 File Offset: 0x000F0949
	public SpellTemplate spellT { get; protected set; }

	// Token: 0x17000496 RID: 1174
	// (get) Token: 0x0600296E RID: 10606 RVA: 0x000F2752 File Offset: 0x000F0952
	// (set) Token: 0x0600296F RID: 10607 RVA: 0x000F275A File Offset: 0x000F095A
	public IUIItem item { get; protected set; }

	// Token: 0x140000D1 RID: 209
	// (add) Token: 0x06002970 RID: 10608 RVA: 0x000F2764 File Offset: 0x000F0964
	// (remove) Token: 0x06002971 RID: 10609 RVA: 0x000F279C File Offset: 0x000F099C
	public event Action<InputAction> Clicked;

	// Token: 0x140000D2 RID: 210
	// (add) Token: 0x06002972 RID: 10610 RVA: 0x000F27D4 File Offset: 0x000F09D4
	// (remove) Token: 0x06002973 RID: 10611 RVA: 0x000F280C File Offset: 0x000F0A0C
	public event Action<InputAction, bool> Hovered;

	// Token: 0x06002974 RID: 10612
	protected abstract bool IsLocked();

	// Token: 0x06002975 RID: 10613 RVA: 0x000F2841 File Offset: 0x000F0A41
	protected virtual void Awake()
	{
		if (Platform.IsMobile && this.LabelKey != null)
		{
			this.LabelKey.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002976 RID: 10614 RVA: 0x000F2869 File Offset: 0x000F0A69
	protected virtual void Start()
	{
		if (SettingsManager.Keybinds.ContainsKey(this.Action))
		{
			this.UpdateHotkeyDisplay();
		}
	}

	// Token: 0x06002977 RID: 10615 RVA: 0x000F2884 File Offset: 0x000F0A84
	protected virtual void OnEnable()
	{
		SettingsManager.KeyMappingUpdated += this.UpdateHotkeyDisplay;
		Game.Instance.combat.QueuedSpellChange += this.OnQueuedSpellChange;
		Game.Instance.combat.CDTrigger += this.OnSpellCast;
		Game.Instance.combat.ResetSpellCD += this.OnResetSpellCooldown;
		Entities.Instance.me.PvpStateCheck += this.CheckForUnlock;
	}

	// Token: 0x06002978 RID: 10616 RVA: 0x000F2910 File Offset: 0x000F0B10
	protected virtual void OnDisable()
	{
		SettingsManager.KeyMappingUpdated -= this.UpdateHotkeyDisplay;
		if (Game.Instance.combat != null)
		{
			Game.Instance.combat.QueuedSpellChange -= this.OnQueuedSpellChange;
			Game.Instance.combat.CDTrigger -= this.OnSpellCast;
			Game.Instance.combat.ResetSpellCD -= this.OnResetSpellCooldown;
		}
		Entities instance = Entities.Instance;
		if (((instance != null) ? instance.me : null) != null)
		{
			Entities.Instance.me.PvpStateCheck -= this.CheckForUnlock;
		}
	}

	// Token: 0x06002979 RID: 10617 RVA: 0x000F29C1 File Offset: 0x000F0BC1
	protected virtual void OnDestroy()
	{
	}

	// Token: 0x0600297A RID: 10618 RVA: 0x000F29C4 File Offset: 0x000F0BC4
	protected virtual void Update()
	{
		this.IsPressed = InputManager.GetActionKey(this.Action);
		if (this.remainingCooldown > 0f && this.spellT != null && !this.spellT.isUlt)
		{
			this.remainingCooldown = Game.Instance.combat.GetRemainingCooldown(this.spellT);
			if (this.remainingCooldown <= 0f)
			{
				this.FinishCooldown();
				return;
			}
			this.SprCooldown.fillAmount = this.remainingCooldown / this.totalCooldown;
		}
	}

	// Token: 0x0600297B RID: 10619 RVA: 0x000F2A4B File Offset: 0x000F0C4B
	public virtual void Refresh()
	{
		if (this.spellT == null)
		{
			return;
		}
		this.UpdateSpell(this.spellT.ID, true);
	}

	// Token: 0x0600297C RID: 10620 RVA: 0x000F2A68 File Offset: 0x000F0C68
	protected void UpdateSpell(int spellID, bool updatesIconAndTooltip = true)
	{
		Player me = Entities.Instance.me;
		if (me == null)
		{
			return;
		}
		SpellTemplate spellTemplate = SpellTemplates.Get(spellID, me.effects, me.ScaledClassRank, me.EquippedClassID, 0);
		if (spellTemplate == null)
		{
			this.ShowEmpty();
			return;
		}
		if (this.spellT == spellTemplate)
		{
			return;
		}
		this.spellT = spellTemplate;
		if (updatesIconAndTooltip)
		{
			this.item = spellTemplate;
		}
		if (!this.spellT.isAA)
		{
			this.Icon.spriteName = this.spellT.icon;
		}
		if (this.spellT.isUlt || this.spellT.isAA)
		{
			return;
		}
		this.totalCooldown = Game.Instance.combat.GetSpellCooldown(this.spellT);
		this.remainingCooldown = Game.Instance.combat.GetRemainingCooldown(this.spellT);
		this.SprCooldown.gameObject.SetActive(this.remainingCooldown > 0f);
	}

	// Token: 0x17000497 RID: 1175
	// (get) Token: 0x0600297D RID: 10621 RVA: 0x000F2B54 File Offset: 0x000F0D54
	public virtual bool IsAssigned
	{
		get
		{
			return this.spellT != null;
		}
	}

	// Token: 0x0600297E RID: 10622 RVA: 0x000F2B5F File Offset: 0x000F0D5F
	protected virtual void ShowEmpty()
	{
		this.Icon.spriteName = "aq3dui-goldbordercircle";
	}

	// Token: 0x0600297F RID: 10623 RVA: 0x000F2B74 File Offset: 0x000F0D74
	private void OnQueuedSpellChange(int spellID)
	{
		if (this.spellT == null || this.spellT.isAA)
		{
			return;
		}
		if (this.spellT.ID == spellID && !this.SprRing.gameObject.activeSelf)
		{
			this.SprRing.gameObject.SetActive(true);
			return;
		}
		if (this.SprRing.gameObject.activeSelf)
		{
			this.SprRing.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002980 RID: 10624 RVA: 0x000F2BEC File Offset: 0x000F0DEC
	private void OnSpellCast(int spellID, float cooldown)
	{
		if (this.spellT == null || this.spellT.isAA || this.spellT.ID != spellID || this.IsLocked())
		{
			return;
		}
		this.CoolDown(cooldown);
	}

	// Token: 0x06002981 RID: 10625 RVA: 0x000F2C21 File Offset: 0x000F0E21
	private void OnResetSpellCooldown(int spellID, float cooldown)
	{
		if (this.spellT == null || this.spellT.isAA || this.spellT.ID != spellID || this.IsLocked())
		{
			return;
		}
		this.FinishCooldown();
	}

	// Token: 0x06002982 RID: 10626 RVA: 0x000F2C55 File Offset: 0x000F0E55
	public virtual void OnClick()
	{
		Action<InputAction> clicked = this.Clicked;
		if (clicked == null)
		{
			return;
		}
		clicked(this.Action);
	}

	// Token: 0x17000498 RID: 1176
	// (set) Token: 0x06002983 RID: 10627 RVA: 0x000F2C6D File Offset: 0x000F0E6D
	private bool IsPressed
	{
		set
		{
			if (this.isPressed != value)
			{
				this.isPressed = value;
				base.gameObject.SendMessage("OnPress", this.isPressed, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	// Token: 0x06002984 RID: 10628 RVA: 0x000F2C9B File Offset: 0x000F0E9B
	public virtual void OnTooltip(bool show)
	{
		if (show)
		{
			Tooltip.ShowAtPosition(this.GetTooltip(), UIGame.Instance.FixedToolTipPosition, UIWidget.Pivot.BottomRight);
		}
		else
		{
			Tooltip.Hide();
		}
		Action<InputAction, bool> hovered = this.Hovered;
		if (hovered == null)
		{
			return;
		}
		hovered(this.Action, show);
	}

	// Token: 0x06002985 RID: 10629 RVA: 0x000F2CD9 File Offset: 0x000F0ED9
	protected virtual string GetTooltip()
	{
		if (this.spellT == null)
		{
			return "";
		}
		return this.spellT.ToolTipText;
	}

	// Token: 0x06002986 RID: 10630 RVA: 0x000F2CF4 File Offset: 0x000F0EF4
	protected virtual void UpdateLock()
	{
		this.isLocked = this.IsLocked();
		this.Lock.SetActive(this.isLocked);
		this.LabelKey.gameObject.SetActive(!this.isLocked && UIGame.ControlScheme == ControlScheme.PC);
		this.Icon.color = (this.isLocked ? InterfaceColors.ActionButton.Unable_To_Cast : InterfaceColors.ActionButton.Default_Color);
	}

	// Token: 0x06002987 RID: 10631 RVA: 0x000F2D60 File Offset: 0x000F0F60
	protected virtual void CheckForUnlock()
	{
		bool flag = this.IsLocked();
		if (this.isLocked && !flag)
		{
			this.PlayUnlock();
		}
		this.UpdateLock();
	}

	// Token: 0x06002988 RID: 10632 RVA: 0x000F2D8B File Offset: 0x000F0F8B
	private void PlayUnlock()
	{
	}

	// Token: 0x06002989 RID: 10633 RVA: 0x000F2D8D File Offset: 0x000F0F8D
	protected virtual void UpdateHotkeyDisplay()
	{
		this.LabelKey.text = SettingsManager.GetHotkeyByAction(this.Action);
	}

	// Token: 0x0600298A RID: 10634 RVA: 0x000F2DA8 File Offset: 0x000F0FA8
	private void CoolDown(float cooldown)
	{
		if (this.spellT.isUlt || this.spellT.isAA)
		{
			return;
		}
		if (cooldown > 0f)
		{
			this.totalCooldown = cooldown;
			this.remainingCooldown = cooldown;
			this.SprCooldown.gameObject.SetActive(true);
		}
	}

	// Token: 0x0600298B RID: 10635 RVA: 0x000F2DF8 File Offset: 0x000F0FF8
	private void FinishCooldown()
	{
		this.remainingCooldown = 0f;
		this.SprCooldown.fillAmount = 0f;
		this.SprCooldown.gameObject.SetActive(false);
		this.SprFlash.gameObject.SetActive(true);
		this.FlashTween.tweenFactor = 0f;
		this.FlashTween.PlayForward();
	}

	// Token: 0x0600298C RID: 10636 RVA: 0x000F2E5D File Offset: 0x000F105D
	public void FlashEnd()
	{
		this.SprFlash.gameObject.SetActive(false);
	}

	// Token: 0x0600298D RID: 10637 RVA: 0x000F2E70 File Offset: 0x000F1070
	public void CheckForOverride()
	{
		if (this.spellT == null || this.spellT.isAA)
		{
			return;
		}
		this.UpdateSpell(this.spellT.ID, true);
	}

	// Token: 0x0600298E RID: 10638 RVA: 0x000F2E9A File Offset: 0x000F109A
	public virtual void StatUpdate(int resourceCost, float playerResource, float playerHealth, float ultCharge)
	{
		if (this.IsLocked())
		{
			return;
		}
		this.CheckCastable(resourceCost, playerResource, playerHealth);
	}

	// Token: 0x0600298F RID: 10639 RVA: 0x000F2EB0 File Offset: 0x000F10B0
	public void CheckCastable(int resourceCost, float playerResource, float playerHealth)
	{
		if (this.spellT == null || this.IsLocked())
		{
			return;
		}
		bool flag = this.CanCastSpell(resourceCost, playerResource, playerHealth);
		if (flag == this.isCastable)
		{
			return;
		}
		this.isCastable = flag;
		this.UpdateCastableView();
	}

	// Token: 0x06002990 RID: 10640 RVA: 0x000F2EF0 File Offset: 0x000F10F0
	protected bool CanCastSpell(int resourceCost, float playerResource, float playerHealth)
	{
		bool flag = (float)resourceCost <= playerResource;
		bool flag2 = playerHealth > 0f;
		bool flag3 = !Entities.Instance.me.HasStatus(Entity.StatusType.NoSpells) || this.spellT.isAA || this.spellT.canUseDuringCC;
		bool flag4 = !Entities.Instance.me.HasStatus(Entity.StatusType.NoAA) || !this.spellT.isAA || this.spellT.canUseDuringCC;
		return flag && flag2 && flag3 && flag4;
	}

	// Token: 0x06002991 RID: 10641 RVA: 0x000F2F7A File Offset: 0x000F117A
	protected virtual void UpdateCastableView()
	{
		if (!this.isCastable)
		{
			this.Icon.color = InterfaceColors.ActionButton.Unable_To_Cast;
			return;
		}
		this.Icon.color = InterfaceColors.ActionButton.Default_Color;
	}

	// Token: 0x04002738 RID: 10040
	public InputAction Action;

	// Token: 0x04002739 RID: 10041
	public UISprite Icon;

	// Token: 0x0400273A RID: 10042
	public UISprite SprCooldown;

	// Token: 0x0400273B RID: 10043
	public UISprite SprFlash;

	// Token: 0x0400273C RID: 10044
	public UISprite SprRing;

	// Token: 0x0400273D RID: 10045
	public UILabel LabelKey;

	// Token: 0x0400273E RID: 10046
	public UITweener FlashTween;

	// Token: 0x0400273F RID: 10047
	public GameObject Lock;

	// Token: 0x04002742 RID: 10050
	protected bool isCastable;

	// Token: 0x04002743 RID: 10051
	protected bool isLocked;

	// Token: 0x04002744 RID: 10052
	private float totalCooldown;

	// Token: 0x04002745 RID: 10053
	private float remainingCooldown;

	// Token: 0x04002748 RID: 10056
	private bool isPressed;
}
