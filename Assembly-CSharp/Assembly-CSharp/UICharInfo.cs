using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x02000650 RID: 1616
public class UICharInfo : UIMenuWindow
{
	// Token: 0x06002A0A RID: 10762 RVA: 0x000F678C File Offset: 0x000F498C
	private void OnDestroy()
	{
		this.RemoveEntityListeners(this.thisEntity);
		this.ClearEffects();
	}

	// Token: 0x06002A0B RID: 10763 RVA: 0x000F67A0 File Offset: 0x000F49A0
	protected override void Init()
	{
		base.Init();
		this.tradeSkillDropDown.Init();
	}

	// Token: 0x06002A0C RID: 10764 RVA: 0x000F67B4 File Offset: 0x000F49B4
	public static void Show(Entity entity)
	{
		if (global::UICharInfo.instance == null)
		{
			global::UICharInfo.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/CharInfo"), UIManager.Instance.transform).GetComponent<global::UICharInfo>();
			global::UICharInfo.instance.Init();
		}
		if (global::UICharInfo.instance.TitleButtonObject.GetComponent<UINotificationIcon>() != null)
		{
			global::UICharInfo.instance.TitleButtonObject.GetComponent<UINotificationIcon>().ShouldIBeOn();
		}
		global::UICharInfo.instance.Load(entity);
	}

	// Token: 0x06002A0D RID: 10765 RVA: 0x000F6832 File Offset: 0x000F4A32
	public static void Toggle(Entity entity)
	{
		if (global::UICharInfo.instance == null)
		{
			global::UICharInfo.Show(entity);
			return;
		}
		global::UICharInfo.instance.Close();
	}

	// Token: 0x06002A0E RID: 10766 RVA: 0x000F6854 File Offset: 0x000F4A54
	public void Load(Entity entity)
	{
		if (this.thisEntity == entity)
		{
			return;
		}
		if (this.thisEntity != null)
		{
			this.RemoveEntityListeners(this.thisEntity);
		}
		this.thisEntity = entity;
		this.entityName = entity.name;
		this.container = this.effectPrefab.transform.parent;
		this.effectPrefab.SetActive(false);
		this.effectPool = new ObjectPool<GameObject>(this.effectPrefab, 0);
		this.ClearEffects();
		foreach (Effect effect in entity.effects)
		{
			this.AddEffect(effect);
		}
		this.SortEffects();
		entity.EffectAdded += this.EffectAdded;
		entity.StatUpdateEvent += this.StatsUpdated;
		this.UpdateStats(entity);
		this.btnCharPage.gameObject.SetActive(entity.type == Entity.Type.Player);
		UILabel className = this.ClassName;
		NPC npc = entity as NPC;
		className.text = ((npc != null) ? npc.ElementString : this.GetClassIcon(entity.EquippedClassID));
		this.ClassIcon.spriteName = entity.ClassIcon;
		if (entity.type == Entity.Type.Player)
		{
			this.TotalClassRank.text = entity.TotalClassRank.ToString();
			this.DescriptionObject.SetActive(false);
			this.DescriptionTextObject.SetActive(false);
			this.gearDropDown.gameObject.SetActive(true);
			this.gearDropDown.Load(entity);
			this.tradeSkillDropDown.gameObject.SetActive(true);
			this.tradeSkillDropDown.Load(entity as Player);
			if (((Player)entity).IsInGuild)
			{
				this.guildDropDown.gameObject.SetActive(true);
				this.guildDropDown.Load((Player)entity);
			}
			else
			{
				this.guildDropDown.gameObject.SetActive(false);
			}
			if (entity.isMe)
			{
				this.ClassName.text = this.GetClassIcon(entity.EquippedClassID);
			}
		}
		else
		{
			if (string.IsNullOrEmpty(entity.Description))
			{
				this.DescriptionObject.SetActive(false);
				this.DescriptionTextObject.SetActive(false);
			}
			else
			{
				this.DescriptionObject.SetActive(true);
				this.DescriptionTextObject.SetActive(true);
				this.Description.text = entity.Description;
			}
			this.gearDropDown.Clear();
			this.gearDropDown.gameObject.SetActive(false);
			this.tradeSkillDropDown.Clear();
			this.tradeSkillDropDown.gameObject.SetActive(false);
			this.guildDropDown.gameObject.SetActive(false);
			this.TotalClassRank.transform.parent.gameObject.SetActive(false);
		}
		this.scrollGrid.Reposition();
	}

	// Token: 0x06002A0F RID: 10767 RVA: 0x000F6B38 File Offset: 0x000F4D38
	public void OpenTitleWindow()
	{
		UISettings.Show(UISettings.Tab.Titles, 0.8f);
	}

	// Token: 0x06002A10 RID: 10768 RVA: 0x000F6B48 File Offset: 0x000F4D48
	public void UpdateRankIcon()
	{
		int num = Session.MyPlayerData.TotalClassRank / 500;
		if (Session.MyPlayerData.TotalClassRank % 500 < 101)
		{
			num--;
		}
		int num2 = (Session.MyPlayerData.TotalClassRank - 100) / 100 % 5 + 1;
		if (Session.MyPlayerData.TotalClassRank <= 100)
		{
			num2 = 0;
		}
		if ((Session.MyPlayerData.TotalClassRank - 100) / 100 % 5 == 0 && (Session.MyPlayerData.TotalClassRank - 100) % 500 == 0)
		{
			num2 = 5;
		}
		for (int i = 0; i < 5; i++)
		{
			if (i < num2)
			{
				this.levelStars[i].SetActive(true);
				this.levelStars[i].GetComponent<UISprite>().color = this.totalRankColors[num];
			}
			else
			{
				this.levelStars[i].SetActive(false);
			}
		}
	}

	// Token: 0x06002A11 RID: 10769 RVA: 0x000F6C1A File Offset: 0x000F4E1A
	public void ViewPage()
	{
		Confirmation.OpenUrl(Main.WebAccountURL + "/Character?id=" + this.entityName);
	}

	// Token: 0x06002A12 RID: 10770 RVA: 0x000F6C38 File Offset: 0x000F4E38
	private string GetClassIcon(int classID)
	{
		CombatClass classByID = CombatClass.GetClassByID(classID);
		if (classByID != null)
		{
			return classByID.Name;
		}
		return "Ico_Warrior_64";
	}

	// Token: 0x06002A13 RID: 10771 RVA: 0x000F6C5C File Offset: 0x000F4E5C
	private void UpdateStats(Entity entity)
	{
		this.statsDropDown.Load(entity);
		if (entity.IsInPvp && entity.CanAttack(Entities.Instance.me))
		{
			this.NameLabel.text = entity.CombatClass.Name;
		}
		else
		{
			this.NameLabel.text = entity.name;
		}
		this.LevelLabel.text = entity.DisplayLevel.ToString();
		if (entity.type == Entity.Type.NPC)
		{
			NPC npc = entity as NPC;
			string text = "";
			for (int i = 0; i < npc.elements.Count; i++)
			{
				text += npc.elements[i].ToString();
				if (i < npc.elements.Count - 1)
				{
					text += ", ";
				}
			}
			this.TotalClassRank.transform.parent.gameObject.SetActive(false);
			this.TitleButtonObject.SetActive(false);
			this.TitleLabel.text = text;
		}
		else
		{
			this.TotalClassRank.text = entity.TotalClassRank.ToString();
			this.TitleLabel.text = (string.IsNullOrEmpty(entity.TitleName) ? "[i]No Title" : entity.TitleName);
			this.TitleButtonObject.SetActive(true);
		}
		this.Pencil.SetActive(entity.isMe);
		this.MpStatLabel.text = entity.statsCurrent[Stat.MaxResource].ToString();
		this.ResourceLabel.text = ((entity.resource == Entity.Resource.None) ? "Max Mana" : ("Max " + entity.CombatClass.GetResourceString(0)));
		this.HpStatLabel.text = entity.CalculateDisplayStat(Stat.MaxHealth).ToString();
		this.AttackStatLabel.text = entity.CalculateDisplayStat(Stat.Attack).ToString();
		this.ArmorStatLabel.text = entity.CalculateDisplayStat(Stat.Armor).ToString();
		this.EvasionStatLabel.text = entity.CalculateDisplayStat(Stat.Evasion).ToString();
		this.CritStatLabel.text = entity.CalculateDisplayStat(Stat.Crit).ToString();
		this.HasteStatLabel.text = entity.CalculateDisplayStat(Stat.Haste).ToString();
	}

	// Token: 0x06002A14 RID: 10772 RVA: 0x000F6EB8 File Offset: 0x000F50B8
	private void SortEffects()
	{
		this.uiEffects = (from p in this.uiEffects
		orderby p.effect.template.isHarmful, p.effect.timestampApplied
		select p).ToList<UIEffectItem>();
		int num = 0;
		foreach (UIEffectItem uieffectItem in this.uiEffects)
		{
			uieffectItem.gameObject.transform.SetSiblingIndex(num++);
			this.buffDropDown.Add(uieffectItem.gameObject);
		}
		this.buffDropDown.Refresh();
		this.container.GetComponent<UIGrid>().Reposition();
	}

	// Token: 0x06002A15 RID: 10773 RVA: 0x000F6FA0 File Offset: 0x000F51A0
	private void AddEffect(Effect effect)
	{
		if (effect.template.hideInList)
		{
			return;
		}
		GameObject gameObject = this.effectPool.Get();
		gameObject.transform.SetParent(this.container, false);
		gameObject.SetActive(true);
		UICharInfoEffectItem component = gameObject.GetComponent<UICharInfoEffectItem>();
		component.Destroyed += this.OnUIEffectDestroyed;
		component.SetItem(effect, true);
		this.uiEffects.Add(component);
	}

	// Token: 0x06002A16 RID: 10774 RVA: 0x000F700C File Offset: 0x000F520C
	private void ClearEffects()
	{
		for (int i = this.uiEffects.Count - 1; i >= 0; i--)
		{
			this.DestroyUIEffect(this.uiEffects[i]);
		}
		this.uiEffects.Clear();
		this.buffDropDown.Clear();
	}

	// Token: 0x06002A17 RID: 10775 RVA: 0x000F7059 File Offset: 0x000F5259
	private void DestroyUIEffect(UIEffectItem uiEffect)
	{
		uiEffect.Destroyed -= this.OnUIEffectDestroyed;
		uiEffect.Clear();
		this.effectPool.Release(uiEffect.gameObject);
		this.uiEffects.Remove(uiEffect);
	}

	// Token: 0x06002A18 RID: 10776 RVA: 0x000F7091 File Offset: 0x000F5291
	private void OnUIEffectDestroyed(UIEffectItem uiEffect)
	{
		this.DestroyUIEffect(uiEffect);
		this.SortEffects();
	}

	// Token: 0x06002A19 RID: 10777 RVA: 0x000F70A0 File Offset: 0x000F52A0
	private void EffectAdded(Effect effect)
	{
		this.AddEffect(effect);
		this.SortEffects();
	}

	// Token: 0x06002A1A RID: 10778 RVA: 0x000F70AF File Offset: 0x000F52AF
	private void StatsUpdated()
	{
		this.UpdateStats(this.thisEntity);
	}

	// Token: 0x06002A1B RID: 10779 RVA: 0x000F70BD File Offset: 0x000F52BD
	private void RemoveEntityListeners(Entity entity)
	{
		entity.EffectAdded -= this.EffectAdded;
		entity.StatUpdateEvent -= this.StatsUpdated;
	}

	// Token: 0x040027BC RID: 10172
	public UILabel NameLabel;

	// Token: 0x040027BD RID: 10173
	public UILabel LevelLabel;

	// Token: 0x040027BE RID: 10174
	public UILabel XPLabel;

	// Token: 0x040027BF RID: 10175
	public UILabel ResourceLabel;

	// Token: 0x040027C0 RID: 10176
	public UILabel HpStatLabel;

	// Token: 0x040027C1 RID: 10177
	public UILabel MpStatLabel;

	// Token: 0x040027C2 RID: 10178
	public UILabel AttackStatLabel;

	// Token: 0x040027C3 RID: 10179
	public UILabel ArmorStatLabel;

	// Token: 0x040027C4 RID: 10180
	public UILabel EvasionStatLabel;

	// Token: 0x040027C5 RID: 10181
	public UILabel CritStatLabel;

	// Token: 0x040027C6 RID: 10182
	public UILabel HasteStatLabel;

	// Token: 0x040027C7 RID: 10183
	public UILabel TotalClassRank;

	// Token: 0x040027C8 RID: 10184
	public UILabel TitleLabel;

	// Token: 0x040027C9 RID: 10185
	public UIButton btnCharPage;

	// Token: 0x040027CA RID: 10186
	public UIGrid scrollGrid;

	// Token: 0x040027CB RID: 10187
	public GameObject effectPrefab;

	// Token: 0x040027CC RID: 10188
	public GameObject TitleButtonObject;

	// Token: 0x040027CD RID: 10189
	public GameObject Pencil;

	// Token: 0x040027CE RID: 10190
	private Transform container;

	// Token: 0x040027CF RID: 10191
	private List<UIEffectItem> uiEffects = new List<UIEffectItem>();

	// Token: 0x040027D0 RID: 10192
	private Entity thisEntity;

	// Token: 0x040027D1 RID: 10193
	private string entityName;

	// Token: 0x040027D2 RID: 10194
	private ObjectPool<GameObject> effectPool;

	// Token: 0x040027D3 RID: 10195
	private static global::UICharInfo instance;

	// Token: 0x040027D4 RID: 10196
	public UILabel ClassName;

	// Token: 0x040027D5 RID: 10197
	public GameObject DescriptionObject;

	// Token: 0x040027D6 RID: 10198
	public GameObject DescriptionTextObject;

	// Token: 0x040027D7 RID: 10199
	public UILabel Description;

	// Token: 0x040027D8 RID: 10200
	public UISprite ClassIcon;

	// Token: 0x040027D9 RID: 10201
	public BuffDropDown buffDropDown;

	// Token: 0x040027DA RID: 10202
	public GearDropDown gearDropDown;

	// Token: 0x040027DB RID: 10203
	public GuildDropDown guildDropDown;

	// Token: 0x040027DC RID: 10204
	public StatsDropDown statsDropDown;

	// Token: 0x040027DD RID: 10205
	public TradeSkillDropDown tradeSkillDropDown;

	// Token: 0x040027DE RID: 10206
	public GameObject[] levelStars;

	// Token: 0x040027DF RID: 10207
	public Color[] totalRankColors;
}
