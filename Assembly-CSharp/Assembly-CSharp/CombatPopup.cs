using System;
using System.Collections.Generic;
using StatCurves;
using UnityEngine;

// Token: 0x020002AE RID: 686
public class CombatPopup : MonoBehaviour
{
	// Token: 0x060014F4 RID: 5364 RVA: 0x0007ED8C File Offset: 0x0007CF8C
	public static CombatPopup CreateDefaultPopup()
	{
		CombatPopup.InitPopupPool();
		GameObject gameObject = CombatPopup.PopupPool.Get();
		gameObject.SetActive(true);
		gameObject.transform.SetParent(CombatPopup.parent, false);
		gameObject.transform.localScale = Vector3.one;
		CombatPopup component = gameObject.GetComponent<CombatPopup>();
		component.label.fontSize = 45;
		component.label.gradientTop = InterfaceColors.Popups.Default_Top;
		component.label.gradientBottom = InterfaceColors.Popups.Default_Bot;
		component.label.effectStyle = UILabel.Effect.None;
		component.label.fontStyle = FontStyle.Bold;
		component.label.effectStyle = UILabel.Effect.Shadow;
		component.delayTime = 0f;
		component.animator.SetFloat("HorizontalBlend", 0.5f);
		component.animator.ResetTrigger("TriggerMoveUp");
		component.keepWorldPosition = true;
		return component;
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x0007EE67 File Offset: 0x0007D067
	public static void Init()
	{
		CombatPopup.parent = GameObject.Find("PanelCombatPopup").transform;
		CombatPopup.uiCamera = GameObject.Find("UICamera").GetComponent<Camera>();
		CombatPopup.mainCamera = Game.Instance.cam;
		CombatPopup.InitPopupPool();
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x0007EEA5 File Offset: 0x0007D0A5
	private static void InitPopupPool()
	{
		if (CombatPopup.PopupObject == null)
		{
			CombatPopup.PopupObject = (GameObject)Resources.Load("CombatPopup");
		}
		if (CombatPopup.PopupPool == null)
		{
			CombatPopup.PopupPool = new ObjectPool<GameObject>(CombatPopup.PopupObject, 5);
		}
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x0007EEDF File Offset: 0x0007D0DF
	private void Awake()
	{
		this.animator = this.label.GetComponent<Animator>();
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x0007EEF4 File Offset: 0x0007D0F4
	private void LateUpdate()
	{
		if (this.delayTime > 0f)
		{
			this.delayTime -= Time.deltaTime;
			if (this.delayTime <= 0f)
			{
				this.StartPopup();
			}
		}
		if (Time.time - this.startTime > 1.5f)
		{
			this.DestroyPopup();
			return;
		}
		if (this.keepWorldPosition)
		{
			this.UpdateUIPosition();
		}
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x0007EF5C File Offset: 0x0007D15C
	private void Begin(Vector3 targetPosition, Vector3 localOffset, CombatPopup.EffectType popupEffect)
	{
		this.popupEffect = popupEffect;
		this.PlaceOnUI(targetPosition, localOffset);
		this.startTime = Time.time;
		float num;
		if (CombatPopup.lastStartTime.TryGetValue(popupEffect, out num))
		{
			float num2 = Time.time - num;
			if (num2 < this.GetMinimumDelay(popupEffect))
			{
				this.label.gradientTop = new Color(this.label.gradientTop.r, this.label.gradientTop.g, this.label.gradientTop.b, 0f);
				this.label.gradientBottom = new Color(this.label.gradientBottom.r, this.label.gradientBottom.g, this.label.gradientBottom.b, 0f);
				float num3 = Mathf.Clamp(this.GetMinimumDelay(popupEffect) - num2, 0f, this.GetMaximumDelay(popupEffect));
				this.startTime += num3;
				this.delayTime = num3;
				CombatPopup.lastStartTime[popupEffect] = this.startTime;
				return;
			}
		}
		CombatPopup.lastStartTime[popupEffect] = this.startTime;
		this.StartPopup();
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x0007F090 File Offset: 0x0007D290
	private void StartPopup()
	{
		this.label.gradientTop = new Color(this.label.gradientTop.r, this.label.gradientTop.g, this.label.gradientTop.b, 1f);
		this.label.gradientBottom = new Color(this.label.gradientBottom.r, this.label.gradientBottom.g, this.label.gradientBottom.b, 1f);
		this.PlayAnimationByEffectType(this.popupEffect);
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x0007F133 File Offset: 0x0007D333
	public void DestroyPopup()
	{
		CombatPopup.PopupPool.Release(base.gameObject);
		base.gameObject.SetActive(false);
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x0007F154 File Offset: 0x0007D354
	public static void PlayBattleHitPopup(Vector3 position, Stat stat, int statDelta, bool isMe, bool isAA, bool isProc)
	{
		if (statDelta == 0 && stat != Stat.Health)
		{
			return;
		}
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		combatPopup.label.fontStyle = FontStyle.BoldAndItalic;
		combatPopup.label.text = Mathf.Abs(statDelta).ToString("G");
		combatPopup.keepWorldPosition = !isMe;
		if (statDelta > 0)
		{
			combatPopup.label.gradientTop = ((stat == Stat.Health) ? InterfaceColors.Popups.HP_Gain_Top : InterfaceColors.Popups.MP_Gain_Top);
			combatPopup.label.gradientBottom = ((stat == Stat.Health) ? InterfaceColors.Popups.HP_Gain_Bot : InterfaceColors.Popups.MP_Gain_Bot);
			combatPopup.label.fontSize = (isMe ? 45 : 25);
		}
		else
		{
			combatPopup.label.fontSize = (isAA ? 35 : 45);
			if (isMe)
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.My_HP_Loss_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.My_HP_Loss_Bot;
			}
			else if (isProc)
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.Other_HP_Loss_Proc_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.Other_HP_Loss_Proc_Bot;
			}
			else if (isAA)
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.Other_HP_Loss_AA_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.Other_HP_Loss_AA_Bot;
			}
			else
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.Other_HP_Loss_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.Other_HP_Loss_Bot;
			}
		}
		Vector3 localOffset = isMe ? CombatPopup.My_Damage_Offset : Vector3.zero;
		CombatPopup.EffectType effectType = CombatPopup.EffectType.Arc;
		if (statDelta > 0 && !isMe)
		{
			effectType = CombatPopup.EffectType.MoveUp;
		}
		else if (isMe)
		{
			effectType = CombatPopup.EffectType.MoveDown;
		}
		combatPopup.Begin(position, localOffset, effectType);
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x0007F2FC File Offset: 0x0007D4FC
	public static void PlayBattleCritPopup(Vector3 position, Stat stat, int statDelta, bool isMe, bool isAA, bool isProc)
	{
		if (statDelta == 0 && stat != Stat.Health)
		{
			return;
		}
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		combatPopup.label.fontStyle = FontStyle.BoldAndItalic;
		combatPopup.label.text = Mathf.Abs(statDelta).ToString("G");
		combatPopup.label.fontSize = 55;
		combatPopup.keepWorldPosition = !isMe;
		if (statDelta > 0)
		{
			combatPopup.label.gradientTop = ((stat == Stat.Health) ? InterfaceColors.Popups.HP_Gain_Crit_Top : InterfaceColors.Popups.MP_Gain_Crit_Top);
			combatPopup.label.gradientBottom = ((stat == Stat.Health) ? InterfaceColors.Popups.HP_Gain_Crit_Bot : InterfaceColors.Popups.MP_Gain_Crit_Bot);
			combatPopup.label.fontSize = (isMe ? 55 : 25);
		}
		else
		{
			combatPopup.transform.localScale *= (isAA ? 0.66f : 1f);
			if (isMe)
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.My_HP_Loss_Crit_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.My_HP_Loss_Crit_Bot;
			}
			else if (isProc)
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.Other_HP_Loss_Proc_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.Other_HP_Loss_Proc_Bot;
			}
			else if (isAA)
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.Other_HP_Loss_AA_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.Other_HP_Loss_AA_Bot;
			}
			else
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.Other_HP_Loss_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.Other_HP_Loss_Bot;
			}
		}
		CombatPopup.EffectType effectType = isMe ? CombatPopup.EffectType.MoveDown : CombatPopup.EffectType.Crit;
		Vector3 localOffset = CombatPopup.My_Damage_Offset;
		if (!isMe)
		{
			localOffset = Vector3.up + new Vector3(ArtixRandom.Range(-0.4f, 0.4f), ArtixRandom.Range(-0.5f, 0f));
		}
		combatPopup.Begin(position, localOffset, effectType);
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x0007F4DC File Offset: 0x0007D6DC
	public static void PlayBattleDotPopup(Vector3 position, Stat stat, int statDelta, bool isMe)
	{
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		combatPopup.label.fontStyle = FontStyle.BoldAndItalic;
		combatPopup.label.text = Mathf.Abs(statDelta).ToString("G");
		combatPopup.keepWorldPosition = !isMe;
		if (statDelta > 0)
		{
			combatPopup.label.gradientTop = ((stat == Stat.Health) ? InterfaceColors.Popups.HP_Gain_Top : InterfaceColors.Popups.MP_Gain_Top);
			combatPopup.label.gradientBottom = ((stat == Stat.Health) ? InterfaceColors.Popups.HP_Gain_Bot : InterfaceColors.Popups.MP_Gain_Bot);
		}
		else
		{
			combatPopup.label.fontSize = 25;
			if (isMe)
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.My_HP_Loss_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.My_HP_Loss_Bot;
			}
			else
			{
				combatPopup.label.gradientTop = InterfaceColors.Popups.Other_HP_Loss_Top;
				combatPopup.label.gradientBottom = InterfaceColors.Popups.Other_HP_Loss_Bot;
			}
		}
		CombatPopup.EffectType effectType = isMe ? CombatPopup.EffectType.MoveDown : CombatPopup.EffectType.Arc;
		Vector3 localOffset = isMe ? CombatPopup.My_Damage_Offset : Vector3.zero;
		combatPopup.Begin(position, localOffset, effectType);
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x0007F5F0 File Offset: 0x0007D7F0
	public static void PlayBattleMessagePopup(Vector3 position, string message, bool isMe)
	{
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		combatPopup.label.text = message;
		combatPopup.label.fontSize = 30;
		combatPopup.keepWorldPosition = !isMe;
		combatPopup.label.gradientTop = (isMe ? InterfaceColors.Popups.My_Normal_Text_Top : InterfaceColors.Popups.Other_Normal_Text_Top);
		combatPopup.label.gradientBottom = (isMe ? InterfaceColors.Popups.My_Normal_Text_Bot : InterfaceColors.Popups.Other_Normal_Text_Bot);
		CombatPopup.EffectType effectType = isMe ? CombatPopup.EffectType.MoveDown : CombatPopup.EffectType.Arc;
		Vector3 localOffset = isMe ? CombatPopup.My_Damage_Offset : Vector3.zero;
		combatPopup.Begin(position, localOffset, effectType);
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x0007F684 File Offset: 0x0007D884
	public static void PlayMessagePopup(Vector3 position, string message, bool isMe, bool isEffectFading = false)
	{
		if (string.IsNullOrEmpty(message))
		{
			return;
		}
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		combatPopup.label.text = message;
		combatPopup.label.fontSize = 30;
		combatPopup.keepWorldPosition = !isMe;
		if (isEffectFading)
		{
			combatPopup.label.fontStyle = FontStyle.BoldAndItalic;
			combatPopup.label.gradientTop = InterfaceColors.Popups.Effect_Fades_Top;
			combatPopup.label.gradientBottom = InterfaceColors.Popups.Effect_Fades_Bot;
		}
		else
		{
			combatPopup.label.gradientTop = InterfaceColors.Popups.Message_Top;
			combatPopup.label.gradientBottom = InterfaceColors.Popups.Message_Bot;
		}
		Vector3 localOffset = isMe ? Vector3.zero : (Vector3.up * 0.75f);
		CombatPopup.EffectType effectType = isMe ? CombatPopup.EffectType.MoveDown : CombatPopup.EffectType.MoveUp;
		combatPopup.Begin(position, localOffset, effectType);
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x0007F753 File Offset: 0x0007D953
	public static void PlayGoldXPPopups(Vector3 position, int gold, int xp, int classXP)
	{
		CombatPopup.PlayXPPopup(position, xp);
		if (classXP > 0)
		{
			CombatPopup.PlayClassXPPopup(position, classXP);
		}
		if (gold > 0)
		{
			CombatPopup.PlayGoldPopup(position, gold);
		}
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x0007F774 File Offset: 0x0007D974
	public static void PlayGoldPopup(Vector3 position, int gold)
	{
		if (gold == 0)
		{
			return;
		}
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		if (Session.MyPlayerData.GoldMultiplier == 1f)
		{
			combatPopup.label.text = gold.ToString() + "g";
		}
		else
		{
			combatPopup.label.text = gold.ToString() + " + " + (Session.MyPlayerData.GoldMultiplier * (float)gold - (float)gold).ToString() + "g";
		}
		combatPopup.label.fontSize = 45;
		combatPopup.label.gradientTop = InterfaceColors.Popups.Gold_Top;
		combatPopup.label.gradientBottom = InterfaceColors.Popups.Gold_Bot;
		combatPopup.label.effectStyle = UILabel.Effect.Outline;
		combatPopup.keepWorldPosition = false;
		combatPopup.Begin(position, CombatPopup.Gold_Offset, CombatPopup.EffectType.SmallMoveUp);
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x0007F84C File Offset: 0x0007DA4C
	public static void PlayXPPopup(Vector3 position, int xp)
	{
		if (xp == 0)
		{
			return;
		}
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		if (Session.MyPlayerData.XPMultiplier == 1f)
		{
			combatPopup.label.text = xp.ToString() + "xp";
		}
		else
		{
			combatPopup.label.text = xp.ToString() + " + " + (Session.MyPlayerData.XPMultiplier * (float)xp - (float)xp).ToString() + "xp";
		}
		combatPopup.label.fontSize = 45;
		combatPopup.label.gradientTop = InterfaceColors.Popups.XP_Top;
		combatPopup.label.gradientBottom = InterfaceColors.Popups.XP_Bot;
		combatPopup.label.effectStyle = UILabel.Effect.Outline;
		combatPopup.keepWorldPosition = false;
		combatPopup.Begin(position, CombatPopup.XP_Offset, CombatPopup.EffectType.SmallMoveUp);
	}

	// Token: 0x06001504 RID: 5380 RVA: 0x0007F924 File Offset: 0x0007DB24
	public static void PlayClassXPPopup(Vector3 position, int xp)
	{
		if (xp == 0)
		{
			return;
		}
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		if (Session.MyPlayerData.CXPMultiplier == 1f)
		{
			combatPopup.label.text = xp.ToString() + "xp";
		}
		else
		{
			combatPopup.label.text = xp.ToString() + " + " + (Session.MyPlayerData.CXPMultiplier * (float)xp - (float)xp).ToString() + "xp";
		}
		combatPopup.label.fontSize = 45;
		combatPopup.label.gradientTop = InterfaceColors.Popups.Class_XP_Top;
		combatPopup.label.gradientBottom = InterfaceColors.Popups.Class_XP_Bot;
		combatPopup.label.effectStyle = UILabel.Effect.Outline;
		combatPopup.keepWorldPosition = false;
		combatPopup.Begin(position, CombatPopup.Class_XP_Offset, CombatPopup.EffectType.SmallMoveUp);
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x0007F9FC File Offset: 0x0007DBFC
	public static void PlayTradeSkillXPPopup(TradeSkillType type, Vector3 position, int xp)
	{
		if (xp == 0)
		{
			return;
		}
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		combatPopup.label.text = xp.ToString() + " " + Enum.GetName(typeof(TradeSkillType), type).ToLower() + " xp";
		combatPopup.label.fontSize = 35;
		combatPopup.label.gradientTop = InterfaceColors.Popups.Trade_Skill_XP_Top;
		combatPopup.label.gradientBottom = InterfaceColors.Popups.Trade_Skill_XP_Bot;
		combatPopup.label.effectStyle = UILabel.Effect.Outline;
		combatPopup.keepWorldPosition = false;
		combatPopup.Begin(position, CombatPopup.TradeSkillXP_Offset, CombatPopup.EffectType.SmallMoveUp);
	}

	// Token: 0x06001506 RID: 5382 RVA: 0x0007FAA4 File Offset: 0x0007DCA4
	public static CombatPopup CreateMultihitPopup(Vector3 position, int statDelta)
	{
		CombatPopup combatPopup = CombatPopup.CreateDefaultPopup();
		if (statDelta == 0)
		{
			combatPopup.label.text = "";
			return combatPopup;
		}
		combatPopup.label.gradientTop = InterfaceColors.Popups.Multihit_Top;
		combatPopup.label.gradientBottom = InterfaceColors.Popups.Multihit_Bot;
		combatPopup.label.text = Mathf.Abs(statDelta).ToString("G");
		combatPopup.label.effectStyle = UILabel.Effect.Outline;
		combatPopup.label.fontSize = 55;
		combatPopup.Begin(position, Vector3.up * 1.75f, CombatPopup.EffectType.MultihitMoveUp);
		return combatPopup;
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x0007FB48 File Offset: 0x0007DD48
	private void PlaceOnUI(Vector3 targetPosition, Vector3 localOffset)
	{
		Vector3 b = CombatPopup.mainCamera.transform.TransformDirection(localOffset);
		this.worldPosition = targetPosition + Vector3.up * 1.5f + b;
		this.UpdateUIPosition();
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x0007FB90 File Offset: 0x0007DD90
	private void UpdateUIPosition()
	{
		Vector3 position = CombatPopup.mainCamera.WorldToViewportPoint(this.worldPosition);
		Vector3 position2 = CombatPopup.uiCamera.ViewportToWorldPoint(position);
		position2.z = 0f;
		base.gameObject.transform.position = position2;
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x0007FBD8 File Offset: 0x0007DDD8
	private void PlayAnimationByEffectType(CombatPopup.EffectType popupEffect)
	{
		string stateName;
		switch (popupEffect)
		{
		case CombatPopup.EffectType.None:
			return;
		case CombatPopup.EffectType.SmallMoveUp:
			stateName = "SmallMoveUp";
			break;
		case CombatPopup.EffectType.MoveUp:
			stateName = "MoveUp";
			break;
		case CombatPopup.EffectType.Crit:
			stateName = "Crit";
			break;
		case CombatPopup.EffectType.MoveDown:
			stateName = "MoveDown";
			break;
		case CombatPopup.EffectType.Arc:
		{
			float num = ArtixRandom.Range(0f, 0.125f);
			num = (ArtixRandom.RandomBool() ? num : (1f - num));
			this.animator.SetFloat("HorizontalBlend", num);
			this.animator.SetTrigger("TriggerMoveUp");
			return;
		}
		case CombatPopup.EffectType.MultihitMoveUp:
			stateName = "MultihitMoveUp";
			break;
		default:
			return;
		}
		this.animator.Play(stateName);
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x0007FC81 File Offset: 0x0007DE81
	private float GetMaximumDelay(CombatPopup.EffectType effectType)
	{
		return this.GetMinimumDelay(effectType) * 3f;
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x0007FC90 File Offset: 0x0007DE90
	private float GetMinimumDelay(CombatPopup.EffectType effectType)
	{
		switch (effectType)
		{
		default:
			return 0.2f;
		case CombatPopup.EffectType.SmallMoveUp:
			return 0.05f;
		case CombatPopup.EffectType.Arc:
			return 0.05f;
		case CombatPopup.EffectType.MultihitMoveUp:
			return 0f;
		}
	}

	// Token: 0x04000F35 RID: 3893
	private const int Default_Font_Size = 45;

	// Token: 0x04000F36 RID: 3894
	private const int Crit_Effect_Font_Size = 55;

	// Token: 0x04000F37 RID: 3895
	private const int DoT_Font_Size = 25;

	// Token: 0x04000F38 RID: 3896
	private const int Other_Heal_Font_Size = 25;

	// Token: 0x04000F39 RID: 3897
	private const int Gold_XP_Font_Size = 45;

	// Token: 0x04000F3A RID: 3898
	private const int Trade_Skill_XP_Font_Size = 35;

	// Token: 0x04000F3B RID: 3899
	private const int Message_Font_Size = 30;

	// Token: 0x04000F3C RID: 3900
	private const int AA_Hit_Font_Size = 35;

	// Token: 0x04000F3D RID: 3901
	private static readonly Vector3 Gold_Offset = new Vector3(-2.5f, -0.7f, 0f);

	// Token: 0x04000F3E RID: 3902
	private static readonly Vector3 XP_Offset = new Vector3(-2.5f, 0.7f, 0f);

	// Token: 0x04000F3F RID: 3903
	private static readonly Vector3 TradeSkillXP_Offset = new Vector3(-2.5f, 0f, 0f);

	// Token: 0x04000F40 RID: 3904
	private static readonly Vector3 Class_XP_Offset = new Vector3(-2.5f, 0f, 0f);

	// Token: 0x04000F41 RID: 3905
	private static readonly Vector3 My_Damage_Offset = new Vector3(1.7f, -0.25f, 0f);

	// Token: 0x04000F42 RID: 3906
	private const float Duration = 1.5f;

	// Token: 0x04000F43 RID: 3907
	private static GameObject PopupObject;

	// Token: 0x04000F44 RID: 3908
	private static ObjectPool<GameObject> PopupPool;

	// Token: 0x04000F45 RID: 3909
	private CombatPopup.EffectType popupEffect;

	// Token: 0x04000F46 RID: 3910
	public UILabel label;

	// Token: 0x04000F47 RID: 3911
	private float startTime;

	// Token: 0x04000F48 RID: 3912
	private float delayTime;

	// Token: 0x04000F49 RID: 3913
	private static Dictionary<CombatPopup.EffectType, float> lastStartTime = new Dictionary<CombatPopup.EffectType, float>();

	// Token: 0x04000F4A RID: 3914
	private static Transform parent;

	// Token: 0x04000F4B RID: 3915
	private static Camera mainCamera;

	// Token: 0x04000F4C RID: 3916
	private static Camera uiCamera;

	// Token: 0x04000F4D RID: 3917
	private Animator animator;

	// Token: 0x04000F4E RID: 3918
	private Vector3 worldPosition;

	// Token: 0x04000F4F RID: 3919
	public bool keepWorldPosition;

	// Token: 0x02000A72 RID: 2674
	public enum EffectType
	{
		// Token: 0x040041E0 RID: 16864
		None,
		// Token: 0x040041E1 RID: 16865
		SmallMoveUp,
		// Token: 0x040041E2 RID: 16866
		MoveUp,
		// Token: 0x040041E3 RID: 16867
		Crit,
		// Token: 0x040041E4 RID: 16868
		MoveDown,
		// Token: 0x040041E5 RID: 16869
		Arc,
		// Token: 0x040041E6 RID: 16870
		MultihitMoveUp
	}

	// Token: 0x02000A73 RID: 2675
	public enum PopupType
	{
		// Token: 0x040041E8 RID: 16872
		None,
		// Token: 0x040041E9 RID: 16873
		Battle,
		// Token: 0x040041EA RID: 16874
		Message,
		// Token: 0x040041EB RID: 16875
		Gold,
		// Token: 0x040041EC RID: 16876
		XP,
		// Token: 0x040041ED RID: 16877
		ClassXP,
		// Token: 0x040041EE RID: 16878
		MultiHit
	}
}
