using System;
using UnityEngine;

// Token: 0x02000671 RID: 1649
public class UIGrantedAction : MonoBehaviour
{
	// Token: 0x170004B0 RID: 1200
	// (get) Token: 0x06002C5A RID: 11354 RVA: 0x00119902 File Offset: 0x00117B02
	// (set) Token: 0x06002C5B RID: 11355 RVA: 0x00119909 File Offset: 0x00117B09
	public static UIGrantedAction Instance { get; private set; }

	// Token: 0x06002C5C RID: 11356 RVA: 0x00119914 File Offset: 0x00117B14
	public static void Init(UIGame uigame)
	{
		if (UIGrantedAction.Instance != null || uigame == null)
		{
			return;
		}
		UIActionButton uiactionButton = uigame.ActionBar.spellButtons[0];
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(uigame.gameObject);
		if (uiactionButton == null || uiroot == null)
		{
			return;
		}
		GameObject gameObject = NGUITools.AddChild(uiroot.gameObject);
		gameObject.name = "UIGrantedAction";
		UIPanel uipanel = gameObject.AddComponent<UIPanel>();
		UIPanel uipanel2 = NGUITools.FindInParents<UIPanel>(uiactionButton.gameObject);
		uipanel.depth = ((uipanel2 != null) ? (uipanel2.depth + 1) : 12);
		UIAnchor uianchor = gameObject.AddComponent<UIAnchor>();
		uianchor.side = UIAnchor.Side.Center;
		uianchor.relativeOffset = new Vector2(0f, -0.2f);
		UIGrantedAction.Instance = gameObject.AddComponent<UIGrantedAction>();
		UIGrantedAction.Instance.Build(uiactionButton);
	}

	// Token: 0x06002C5D RID: 11357 RVA: 0x001199E0 File Offset: 0x00117BE0
	private void Build(UIActionButton styleSource)
	{
		this.me = Entities.Instance.me;
		INGUIAtlas atlas = styleSource.Icon.atlas;
		this.icon = base.gameObject.AddSprite(atlas, "", 1);
		this.icon.width = 92;
		this.icon.height = 92;
		UISprite sprCooldown = styleSource.SprCooldown;
		this.cooldown = base.gameObject.AddSprite(sprCooldown.atlas, sprCooldown.spriteName, 2);
		this.cooldown.type = sprCooldown.type;
		this.cooldown.fillDirection = sprCooldown.fillDirection;
		this.cooldown.invert = sprCooldown.invert;
		this.cooldown.color = sprCooldown.color;
		this.cooldown.width = 92;
		this.cooldown.height = 92;
		this.cooldown.fillAmount = 0f;
		this.cooldown.gameObject.SetActive(false);
		this.keyLabel = base.gameObject.AddWidget(3);
		this.keyLabel.ambigiousFont = styleSource.LabelKey.ambigiousFont;
		this.keyLabel.fontSize = styleSource.LabelKey.fontSize;
		this.keyLabel.effectStyle = styleSource.LabelKey.effectStyle;
		this.keyLabel.effectColor = styleSource.LabelKey.effectColor;
		this.keyLabel.transform.localPosition = new Vector3(45f, 49f, 0f);
		this.keyLabel.gameObject.SetActive(!Platform.IsMobile);
		this.timeLabel = base.gameObject.AddWidget(3);
		this.timeLabel.ambigiousFont = styleSource.LabelKey.ambigiousFont;
		this.timeLabel.fontSize = styleSource.LabelKey.fontSize + 2;
		this.timeLabel.effectStyle = styleSource.LabelKey.effectStyle;
		this.timeLabel.effectColor = styleSource.LabelKey.effectColor;
		this.timeLabel.transform.localPosition = new Vector3(0f, -71f, 0f);
		UICamera uicamera = UICamera.FindCameraForLayer(base.gameObject.layer);
		if (uicamera == null || uicamera.eventType == UICamera.EventType.UI_2D || uicamera.eventType == UICamera.EventType.World_2D)
		{
			BoxCollider2D boxCollider2D = base.gameObject.AddComponent<BoxCollider2D>();
			boxCollider2D.isTrigger = true;
			boxCollider2D.size = new Vector2(110f, 110f);
		}
		else
		{
			BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.size = new Vector3(110f, 110f, 1f);
		}
		UIEventListener uieventListener = UIEventListener.Get(base.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnButtonClick));
		UIEventListener uieventListener2 = UIEventListener.Get(base.gameObject);
		uieventListener2.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener2.onPress, new UIEventListener.BoolDelegate(this.OnButtonPress));
		this.me.EffectAdded += this.OnEffectAdded;
		this.me.EffectRemoved += this.OnEffectRemoved;
		InputManager.ActionEvent += this.OnActionEvent;
		SettingsManager.KeyMappingUpdated += this.UpdateHotkeyDisplay;
		this.UpdateHotkeyDisplay();
		this.Show(this.FindGrantedEffect(null));
	}

	// Token: 0x06002C5E RID: 11358 RVA: 0x00119D50 File Offset: 0x00117F50
	private void OnDestroy()
	{
		if (this.me != null)
		{
			this.me.EffectAdded -= this.OnEffectAdded;
			this.me.EffectRemoved -= this.OnEffectRemoved;
		}
		InputManager.ActionEvent -= this.OnActionEvent;
		SettingsManager.KeyMappingUpdated -= this.UpdateHotkeyDisplay;
		if (UIGrantedAction.Instance == this)
		{
			UIGrantedAction.Instance = null;
		}
	}

	// Token: 0x06002C5F RID: 11359 RVA: 0x00119DC8 File Offset: 0x00117FC8
	private void Update()
	{
		if (this.grantedEffect == null || this.spellT == null)
		{
			return;
		}
		if (!this.me.effects.Contains(this.grantedEffect))
		{
			this.Show(this.FindGrantedEffect(this.grantedEffect));
			return;
		}
		if (this.viewDuration > 0f)
		{
			float a = this.viewDuration - (GameTime.realtimeSinceServerStartup - this.clientStartTime);
			this.timeLabel.text = Mathf.CeilToInt(Mathf.Max(a, 0f)).ToString() + "s";
		}
		this.UpdateCooldown();
	}

	// Token: 0x06002C60 RID: 11360 RVA: 0x00119E65 File Offset: 0x00118065
	private void OnEffectAdded(Effect effect)
	{
		if (effect.template.grantedSpellID > 0)
		{
			this.Show(effect);
		}
	}

	// Token: 0x06002C61 RID: 11361 RVA: 0x00119E7C File Offset: 0x0011807C
	private void OnEffectRemoved(Effect effect)
	{
		if (effect == this.grantedEffect)
		{
			this.Show(this.FindGrantedEffect(effect));
		}
	}

	// Token: 0x06002C62 RID: 11362 RVA: 0x00119E94 File Offset: 0x00118094
	private void OnActionEvent(InputAction action)
	{
		if (action == InputAction.SituationalAction)
		{
			this.Cast();
		}
	}

	// Token: 0x06002C63 RID: 11363 RVA: 0x00119EA1 File Offset: 0x001180A1
	private void OnButtonClick(GameObject go)
	{
		this.Cast();
	}

	// Token: 0x06002C64 RID: 11364 RVA: 0x00119EA9 File Offset: 0x001180A9
	private void OnButtonPress(GameObject go, bool pressed)
	{
		TweenScale.Begin(base.gameObject, 0.08f, pressed ? new Vector3(0.9f, 0.9f, 1f) : Vector3.one);
	}

	// Token: 0x06002C65 RID: 11365 RVA: 0x00119EDC File Offset: 0x001180DC
	private Effect FindGrantedEffect(Effect exclude)
	{
		for (int i = this.me.effects.Count - 1; i >= 0; i--)
		{
			Effect effect = this.me.effects[i];
			if (effect != exclude && effect.template != null && effect.template.grantedSpellID > 0)
			{
				return effect;
			}
		}
		return null;
	}

	// Token: 0x06002C66 RID: 11366 RVA: 0x00119F38 File Offset: 0x00118138
	private void Show(Effect effect)
	{
		this.grantedEffect = effect;
		if (effect == null)
		{
			this.spellT = null;
			NGUITools.SetActive(base.gameObject, false);
			return;
		}
		int grantedSpellID = effect.template.grantedSpellID;
		this.spellT = SpellTemplates.Get(grantedSpellID, this.me.effects, this.me.ScaledClassRank, this.me.EquippedClassID, this.me.comboState.Get(grantedSpellID));
		if (this.spellT == null)
		{
			this.grantedEffect = null;
			NGUITools.SetActive(base.gameObject, false);
			return;
		}
		this.icon.spriteName = this.spellT.icon;
		this.clientStartTime = effect.clientTimeApplied;
		bool flag = effect.duration > 0f;
		this.viewDuration = (flag ? (effect.duration - (this.clientStartTime - effect.timestampApplied)) : 0f);
		this.timeLabel.gameObject.SetActive(flag);
		bool active = NGUITools.GetActive(base.gameObject);
		NGUITools.SetActive(base.gameObject, true);
		if (!active)
		{
			base.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
			TweenScale.Begin(base.gameObject, 0.15f, Vector3.one);
		}
		this.UpdateCooldown();
	}

	// Token: 0x06002C67 RID: 11367 RVA: 0x0011A082 File Offset: 0x00118282
	private void Cast()
	{
		if (this.spellT == null || !NGUITools.GetActive(base.gameObject))
		{
			return;
		}
		Game.Instance.combat.TryCastSpell(this.spellT, true);
		Game.Instance.camController.panToTarget = true;
	}

	// Token: 0x06002C68 RID: 11368 RVA: 0x0011A0C0 File Offset: 0x001182C0
	private void UpdateCooldown()
	{
		float remainingCooldown = Game.Instance.combat.GetRemainingCooldown(this.spellT);
		if (remainingCooldown > 0f)
		{
			float spellCooldown = Game.Instance.combat.GetSpellCooldown(this.spellT);
			this.cooldown.fillAmount = ((spellCooldown > 0f) ? (remainingCooldown / spellCooldown) : 0f);
			this.cooldown.gameObject.SetActive(true);
			return;
		}
		if (this.cooldown.gameObject.activeSelf)
		{
			this.cooldown.fillAmount = 0f;
			this.cooldown.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002C69 RID: 11369 RVA: 0x0011A163 File Offset: 0x00118363
	private void UpdateHotkeyDisplay()
	{
		this.keyLabel.text = SettingsManager.GetHotkeyByAction(InputAction.SituationalAction);
	}

	// Token: 0x04002A53 RID: 10835
	private const float Frame_Size = 110f;

	// Token: 0x04002A54 RID: 10836
	private const float Icon_Size = 92f;

	// Token: 0x04002A55 RID: 10837
	private const float Center_Offset_Y = -0.2f;

	// Token: 0x04002A57 RID: 10839
	private UISprite icon;

	// Token: 0x04002A58 RID: 10840
	private UISprite cooldown;

	// Token: 0x04002A59 RID: 10841
	private UILabel keyLabel;

	// Token: 0x04002A5A RID: 10842
	private UILabel timeLabel;

	// Token: 0x04002A5B RID: 10843
	private Player me;

	// Token: 0x04002A5C RID: 10844
	private Effect grantedEffect;

	// Token: 0x04002A5D RID: 10845
	private SpellTemplate spellT;

	// Token: 0x04002A5E RID: 10846
	private float clientStartTime;

	// Token: 0x04002A5F RID: 10847
	private float viewDuration;
}
