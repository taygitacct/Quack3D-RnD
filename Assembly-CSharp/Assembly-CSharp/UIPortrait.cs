using System;
using System.Collections.Generic;
using Assets.Scripts.Housing;
using StatCurves;
using UnityEngine;

// Token: 0x020006BE RID: 1726
public class UIPortrait : MonoBehaviour, IiconsContext
{
	// Token: 0x170004E5 RID: 1253
	// (get) Token: 0x060031BF RID: 12735 RVA: 0x0015DE5C File Offset: 0x0015C05C
	public List<string> ContextOptions
	{
		get
		{
			this.contextOptions.Clear();
			this.iconImages.Clear();
			if (this.target != null)
			{
				this.contextOptions.Add("Inspect");
				this.iconImages.Add(UIContextIconsMenu.IconImg.Inspect);
			}
			if (this.target != null && !(this.target is Player))
			{
				return this.contextOptions;
			}
			if (this.targetID == Entities.Instance.me.ID)
			{
				if (PartyManager.IsInParty && !Game.Instance.AreaData.HasPvp)
				{
					this.contextOptions.Add(InterfaceColors.Chat.Yellow.ToBBCode() + "Leave Party");
					this.iconImages.Add(UIContextIconsMenu.IconImg.LeaveParty);
				}
				return this.contextOptions;
			}
			this.contextOptions.Add("Whisper");
			this.iconImages.Add(UIContextIconsMenu.IconImg.Whisper);
			if (PartyManager.IsInParty)
			{
				if (PartyManager.IsMember(this.targetID))
				{
					this.contextOptions.Add(InterfaceColors.Chat.Yellow.ToBBCode() + "Go To");
					this.iconImages.Add(UIContextIconsMenu.IconImg.Goto);
					if (PartyManager.IsPrivateLeader)
					{
						this.contextOptions.Add(InterfaceColors.Chat.Yellow.ToBBCode() + "Promote to Leader");
						this.contextOptions.Add(InterfaceColors.Chat.Yellow.ToBBCode() + "Remove from Party");
						this.iconImages.Add(UIContextIconsMenu.IconImg.PromoteToLeader);
						this.iconImages.Add(UIContextIconsMenu.IconImg.RemoveFromParty);
					}
				}
				else if (PartyManager.IsPrivateLeader)
				{
					this.contextOptions.Add("Invite to Party");
					this.iconImages.Add(UIContextIconsMenu.IconImg.InviteParty);
				}
			}
			else
			{
				this.contextOptions.Add("Invite to Party");
				this.iconImages.Add(UIContextIconsMenu.IconImg.InviteParty);
			}
			if (Game.Instance.AreaData.isDungeon && !PartyManager.IsPrivate && this.target is Player && this.target.areaID == Entities.Instance.me.areaID)
			{
				this.contextOptions.Add("Vote Kick");
				this.iconImages.Add(UIContextIconsMenu.IconImg.VoteKick);
			}
			if (Session.MyPlayerData.IsInGuild && this.target != null && !((Player)this.target).IsInGuild)
			{
				this.contextOptions.Add("Send Guild Invite");
				this.iconImages.Add(UIContextIconsMenu.IconImg.InviteGuild);
			}
			if (!Session.MyPlayerData.IsFriendsWith(this.targetName))
			{
				this.contextOptions.Add("Add Friend");
				this.iconImages.Add(UIContextIconsMenu.IconImg.AddFriend);
			}
			if (Entities.Instance.me.DuelOpponentID == -1 && !Game.Instance.AreaData.isDungeon)
			{
				this.contextOptions.Add("Request Duel");
				this.iconImages.Add(UIContextIconsMenu.IconImg.Duel);
			}
			this.contextOptions.Add(SettingsManager.IsIgnoring(this.targetName) ? "Unignore" : "Ignore");
			this.iconImages.Add(UIContextIconsMenu.IconImg.Ignore);
			this.contextOptions.Add("Report");
			this.iconImages.Add(UIContextIconsMenu.IconImg.Report);
			if (HousingManager.Instance.houseInstance != null && HousingManager.Instance.houseInstance.IsOwner(Entities.Instance.me))
			{
				if (HousingManager.Instance.houseInstance.IsBuilder(this.target))
				{
					this.contextOptions.Add("Remove Builder");
					this.iconImages.Add(UIContextIconsMenu.IconImg.RemoveFromParty);
				}
				else
				{
					this.contextOptions.Add("Add Builder");
					this.iconImages.Add(UIContextIconsMenu.IconImg.AddFriend);
				}
			}
			return this.contextOptions;
		}
	}

	// Token: 0x060031C0 RID: 12736 RVA: 0x0015E204 File Offset: 0x0015C404
	public void Awake()
	{
		this.effectPrefab.SetActive(false);
		this.effectPool = new ObjectPool<GameObject>(this.effectPrefab, 0);
	}

	// Token: 0x060031C1 RID: 12737 RVA: 0x0015E224 File Offset: 0x0015C424
	private void OnEnable()
	{
		PartyManager.PartyUpdated += this.OnPartyUpdated;
	}

	// Token: 0x060031C2 RID: 12738 RVA: 0x0015E237 File Offset: 0x0015C437
	private void OnDisable()
	{
		PartyManager.PartyUpdated -= this.OnPartyUpdated;
	}

	// Token: 0x060031C3 RID: 12739 RVA: 0x0015E24A File Offset: 0x0015C44A
	public void ClassEquipped(int _)
	{
		this.UpdateClassRank(Session.MyPlayerData.EquippedClassRank);
	}

	// Token: 0x060031C4 RID: 12740 RVA: 0x0015E25C File Offset: 0x0015C45C
	private void OnDestroy()
	{
		this.ClearTarget();
		UIContextIconsMenu.Close();
	}

	// Token: 0x060031C5 RID: 12741 RVA: 0x0015E269 File Offset: 0x0015C469
	private void OnPartyUpdated()
	{
		this.PartyLeader.enabled = (PartyManager.IsPrivate && PartyManager.LeaderID == this.targetID);
	}

	// Token: 0x170004E6 RID: 1254
	// (get) Token: 0x060031C6 RID: 12742 RVA: 0x0015E28D File Offset: 0x0015C48D
	// (set) Token: 0x060031C7 RID: 12743 RVA: 0x0015E295 File Offset: 0x0015C495
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				NGUITools.SetActive(base.gameObject, this.visible);
				Action<bool> visibleUpdated = this.VisibleUpdated;
				if (visibleUpdated == null)
				{
					return;
				}
				visibleUpdated(this.visible);
			}
		}
	}

	// Token: 0x060031C8 RID: 12744 RVA: 0x0015E2D0 File Offset: 0x0015C4D0
	public void LateUpdate()
	{
		if (this.didTargetChangeThisFrame)
		{
			this.HpSlider.value = this.newHp;
			this.MpSlider.value = this.newRp;
			this.HpBotSlider.value = this.HpSlider.value;
			this.MpBotSlider.value = this.MpSlider.value;
			this.didTargetChangeThisFrame = false;
			return;
		}
		this.UpdateSlider(this.HpSlider, this.HpBotSlider, this.newHp, ref this.hpBotSliderDelay, ref this.hpBotSliderTotalDelay);
		this.UpdateSlider(this.MpSlider, this.MpBotSlider, this.newRp, ref this.rpBotSliderDelay, ref this.rpBotSliderTotalDelay);
	}

	// Token: 0x060031C9 RID: 12745 RVA: 0x0015E384 File Offset: 0x0015C584
	private void UpdateSlider(UISlider topSlider, UISlider botSlider, float newValue, ref float botSliderDelay, ref float botSliderTotalDelay)
	{
		if (topSlider.value > newValue)
		{
			topSlider.value += this.GetSliderDelta(this.Top_Slider_Percent_Rate, newValue, topSlider.value);
			botSliderDelay = this.Bot_Slider_Delay;
		}
		else
		{
			topSlider.value += this.GetSliderDelta(this.Top_Slider_Increase_Rate, newValue, topSlider.value);
		}
		if (botSliderDelay > 0f)
		{
			botSliderDelay -= Time.deltaTime;
			botSliderTotalDelay += Time.deltaTime;
		}
		if ((botSliderDelay <= 0f || botSliderTotalDelay >= this.Bot_Slider_Max_Delay) && botSlider.value > topSlider.value)
		{
			botSlider.value += this.GetSliderDelta(this.Bot_Slider_Percent_Rate, topSlider.value, botSlider.value);
			if (botSlider.value <= topSlider.value)
			{
				botSliderTotalDelay = 0f;
			}
		}
		if (botSlider.value < topSlider.value)
		{
			botSlider.value = topSlider.value;
		}
	}

	// Token: 0x060031CA RID: 12746 RVA: 0x0015E480 File Offset: 0x0015C680
	private float GetSliderDelta(float rate, float newValue, float oldValue)
	{
		float num = Time.deltaTime * rate;
		num = Mathf.Clamp(num, 0f, Mathf.Abs(newValue - oldValue));
		return (newValue - oldValue > 0f) ? num : (-num);
	}

	// Token: 0x170004E7 RID: 1255
	// (get) Token: 0x060031CB RID: 12747 RVA: 0x0015E4BA File Offset: 0x0015C6BA
	// (set) Token: 0x060031CC RID: 12748 RVA: 0x0015E4C2 File Offset: 0x0015C6C2
	public Entity Target
	{
		get
		{
			return this.target;
		}
		set
		{
			if (this.target != value)
			{
				this.CleanUp();
				this.target = value;
				if (this.target != null)
				{
					this.Init(this.target);
				}
				else
				{
					this.Close();
				}
				this.didTargetChangeThisFrame = true;
			}
		}
	}

	// Token: 0x060031CD RID: 12749 RVA: 0x0015E500 File Offset: 0x0015C700
	public void Show(int targetId, string targetName)
	{
		Entity playerByName = Entities.Instance.GetPlayerByName(targetName);
		if (playerByName != null)
		{
			this.Target = playerByName;
			return;
		}
		this.ClearTarget();
		this.Init(targetId, targetName);
	}

	// Token: 0x060031CE RID: 12750 RVA: 0x0015E534 File Offset: 0x0015C734
	private void ClearTarget()
	{
		if (this.target != null)
		{
			this.target.StatUpdateEvent -= this.UpdateStats;
			this.target.EffectAdded -= this.EffectAdded;
			this.target.LevelUpdated -= this.UpdateLevel;
			this.target.ClassUpdated -= this.TargetClassUpdated;
			this.target.PortraitUpdated -= this.UpdateNamePlate;
			this.target.ClassRankUpdated -= this.UpdateClassRank;
			SettingsManager.HpRpBarUpdated -= this.UpdateStats;
			this.target = null;
		}
		this.CastBar.Hide();
	}

	// Token: 0x060031CF RID: 12751 RVA: 0x0015E5F9 File Offset: 0x0015C7F9
	public void Close()
	{
		this.CleanUp();
		this.Visible = false;
	}

	// Token: 0x060031D0 RID: 12752 RVA: 0x0015E608 File Offset: 0x0015C808
	private void CleanUp()
	{
		this.ClearTarget();
		UIContextIconsMenu.Close();
	}

	// Token: 0x060031D1 RID: 12753 RVA: 0x0015E618 File Offset: 0x0015C818
	private void UpdateLevel()
	{
		this.levelContainer.SetActive(true);
		this.level.text = this.target.Level.ToString();
		this.arrow.text = "";
		AreaData areaData = Game.Instance.AreaData;
		Player me = Entities.Instance.me;
		if (this.target != me && areaData.isScaling)
		{
			if (me.Level > areaData.MaxScalingLevel)
			{
				this.level.text = this.target.DisplayLevel.ToString();
				this.arrow.text = "";
			}
			else if (areaData.MinScalingLevel <= me.Level && me.Level <= areaData.MaxScalingLevel)
			{
				this.level.text = "[4BDD2A]" + this.target.DisplayLevel.ToString() + "[-]";
				this.arrow.text = "[4BDD2A][b]" + ArtixString.UpArrow + "[-][-]";
			}
		}
		this.UpdateLevelSprite();
	}

	// Token: 0x060031D2 RID: 12754 RVA: 0x0015E738 File Offset: 0x0015C938
	private void UpdateStats()
	{
		this.UpdateHP((float)this.target.CalculateDisplayStat(Stat.Health), (float)this.target.CalculateDisplayStat(Stat.MaxHealth));
		this.UpdateRP((float)this.target.CalculateDisplayStat(Stat.Resource), (float)this.target.CalculateDisplayStat(Stat.MaxResource));
	}

	// Token: 0x060031D3 RID: 12755 RVA: 0x0015E785 File Offset: 0x0015C985
	private void EffectAdded(Effect effect)
	{
		this.AddEffect(effect);
		this.SortEffects();
	}

	// Token: 0x060031D4 RID: 12756 RVA: 0x0015E794 File Offset: 0x0015C994
	private void OnUIEffectDestroyed(UIEffectItem uiEffect)
	{
		this.DestroyUIEffect(uiEffect);
		this.SortEffects();
	}

	// Token: 0x060031D5 RID: 12757 RVA: 0x0015E7A4 File Offset: 0x0015C9A4
	private void AddEffect(Effect effect)
	{
		if (effect.template.type == EffectTemplate.EffectType.Passive || effect.template.hideIcon)
		{
			return;
		}
		if (effect.duration > 0f && effect.timestampApplied + effect.duration < GameTime.realtimeSinceServerStartup)
		{
			return;
		}
		if (Entities.Instance.me.CanAttack(this.Target) && effect.template.isHarmful && effect.casterID != Entities.Instance.me.ID && effect.template.status == Entity.StatusType.None && effect.template.onlyAffectsHealth && SettingsManager.CondenseEffects)
		{
			return;
		}
		GameObject gameObject = this.effectPool.Get();
		gameObject.transform.SetParent(this.container, false);
		gameObject.SetActive(true);
		UIEffectItem component = gameObject.GetComponent<UIEffectItem>();
		component.Destroyed += this.OnUIEffectDestroyed;
		component.SetItem(effect, false);
		this.uiEffects.Add(component);
	}

	// Token: 0x060031D6 RID: 12758 RVA: 0x0015E8A4 File Offset: 0x0015CAA4
	public void UpdateNamePlate(int plateNumber)
	{
		if (this.isMobPortrait)
		{
			return;
		}
		switch (plateNumber)
		{
		case 1:
			this.Dragon.spriteName = "SilverWings";
			this.Dragon.color = (this.Flare.color = InterfaceColors.Portrait.White);
			return;
		case 2:
			this.Dragon.spriteName = "SilverDragon";
			this.Dragon.color = (this.Flare.color = InterfaceColors.Portrait.White);
			return;
		case 3:
			this.Dragon.spriteName = "SilverDragon";
			this.Dragon.color = (this.Flare.color = InterfaceColors.Portrait.Gold);
			return;
		case 4:
			this.Dragon.spriteName = "SilverKickstarter";
			this.Dragon.color = (this.Flare.color = InterfaceColors.Portrait.Gold);
			return;
		case 5:
			this.Dragon.spriteName = "GoldLegendaryKS";
			this.Flare.color = InterfaceColors.Portrait.Gold;
			this.Dragon.color = new Color32(191, 172, 132, byte.MaxValue);
			return;
		default:
			return;
		}
	}

	// Token: 0x060031D7 RID: 12759 RVA: 0x0015E9F8 File Offset: 0x0015CBF8
	private void Init(Entity targetEntity)
	{
		this.targetID = targetEntity.ID;
		this.targetName = targetEntity.name;
		targetEntity.EffectAdded += this.EffectAdded;
		targetEntity.LevelUpdated += this.UpdateLevel;
		targetEntity.ClassRankUpdated += this.UpdateClassRank;
		targetEntity.StatUpdateEvent += this.UpdateStats;
		targetEntity.ClassUpdated += this.TargetClassUpdated;
		targetEntity.PortraitUpdated += this.UpdateNamePlate;
		SettingsManager.HpRpBarUpdated += this.UpdateStats;
		bool flag = targetEntity.IsInPvp && targetEntity.CanAttack(Entities.Instance.me);
		this.lblName.text = (flag ? targetEntity.CombatClass.Name : this.targetName);
		this.PartyLeader.enabled = (PartyManager.IsPrivate && PartyManager.LeaderID == this.targetID);
		this.ClassIcon.spriteName = this.target.ClassIcon;
		this.MpSlider.foregroundWidget.color = InterfaceColors.Resource.GetColor(this.target);
		this.hp.text = "";
		this.mp.text = "";
		this.newHp = (this.newRp = 1f);
		this.UpdateLevel();
		this.UpdateStats();
		this.CastBar.Init(targetEntity);
		this.ClearEffects();
		foreach (Effect effect in targetEntity.effects)
		{
			this.AddEffect(effect);
		}
		this.SortEffects();
		this.UpdateNamePlate(targetEntity.Portrait);
		if (this.target.AccessLevel >= 50)
		{
			this.Flare.gameObject.SetActive(true);
			this.FLareLabel.gameObject.SetActive(true);
			this.Kickstarter.gameObject.SetActive(false);
			if (this.target.AccessLevel >= 100)
			{
				this.Flare.color = InterfaceColors.Names.Staff;
				this.FLareLabel.text = "S";
			}
			else if (this.target.AccessLevel >= 60)
			{
				this.Flare.color = InterfaceColors.Names.Mod;
				this.FLareLabel.text = "M";
			}
			else if (this.target.AccessLevel >= 55)
			{
				this.Flare.color = InterfaceColors.Names.WhiteHat;
				this.FLareLabel.text = "W";
			}
			else if (this.target.AccessLevel >= 50)
			{
				this.Flare.color = InterfaceColors.Names.Tester;
				this.FLareLabel.text = "T";
			}
		}
		else
		{
			this.Flare.gameObject.SetActive(false);
		}
		this.Visible = true;
		if (this.target.type == Entity.Type.Player)
		{
			this.UpdateLevelSprite();
			this.UpdateClassRank(this.target.EquippedClassRank);
			return;
		}
		this.classRank.transform.parent.gameObject.SetActive(false);
	}

	// Token: 0x060031D8 RID: 12760 RVA: 0x0015ED54 File Offset: 0x0015CF54
	private void SortEffects()
	{
		this.uiEffects.Sort();
		int num = 0;
		foreach (UIEffectItem uieffectItem in this.uiEffects)
		{
			uieffectItem.gameObject.transform.SetSiblingIndex(num++);
		}
		this.container.GetComponent<UIGrid>().Reposition();
	}

	// Token: 0x060031D9 RID: 12761 RVA: 0x0015EDD0 File Offset: 0x0015CFD0
	private void TargetClassUpdated()
	{
		this.ClassIcon.spriteName = this.target.ClassIcon;
		this.MpSlider.foregroundWidget.color = InterfaceColors.Resource.GetColor(this.target);
		if (this.target.resource == Entity.Resource.None)
		{
			this.mp.text = "";
			this.newRp = 1f;
			this.didTargetChangeThisFrame = true;
		}
	}

	// Token: 0x060031DA RID: 12762 RVA: 0x0015EE44 File Offset: 0x0015D044
	private void Init(int entityId, string entityName)
	{
		this.targetID = entityId;
		this.targetName = entityName;
		this.lblName.text = this.targetName;
		this.PartyLeader.enabled = (PartyManager.IsPrivate && PartyManager.LeaderID == this.targetID);
		this.levelContainer.SetActive(false);
		this.MpSlider.foregroundWidget.color = InterfaceColors.Resource.None;
		this.hp.text = "";
		this.mp.text = "";
		this.newHp = (this.newRp = 1f);
		this.CastBar.Hide();
		this.ClearEffects();
		this.UpdateNamePlate(1);
		this.Visible = true;
	}

	// Token: 0x060031DB RID: 12763 RVA: 0x0015EF0C File Offset: 0x0015D10C
	private void UpdateClassRank(int classRank)
	{
		if (this.target.TotalClassRank % 100 == 0)
		{
			this.classRank.text = "100";
		}
		else
		{
			this.classRank.text = (this.target.TotalClassRank % 100).ToString();
		}
		int num = this.target.TotalClassRank / 500;
		if (this.target.TotalClassRank % 500 < 101)
		{
			num--;
		}
		if (num >= this.totalRankColors.Length)
		{
			num = this.totalRankColors.Length - 1;
		}
		int num2 = (this.target.TotalClassRank - 100) / 100 % 5 + 1;
		if ((this.target.TotalClassRank - 100) / 100 % 5 == 0 && (this.target.TotalClassRank - 100) % 500 == 0)
		{
			num2 = 5;
		}
		if (this.target.TotalClassRank <= 100)
		{
			num2 = 0;
		}
		switch (num2)
		{
		case 1:
			this.levelStars[0].SetActive(true);
			this.levelStars[1].SetActive(false);
			this.levelStars[2].SetActive(false);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		case 2:
			this.levelStars[0].SetActive(false);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		case 3:
			this.levelStars[0].SetActive(true);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		case 4:
			this.levelStars[0].SetActive(false);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(true);
			this.levelStars[4].SetActive(true);
			break;
		case 5:
			this.levelStars[0].SetActive(true);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(true);
			this.levelStars[4].SetActive(true);
			break;
		default:
			this.levelStars[0].SetActive(false);
			this.levelStars[1].SetActive(false);
			this.levelStars[2].SetActive(false);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		}
		for (int i = 0; i < 5; i++)
		{
			if (this.levelStars[i].activeSelf)
			{
				this.levelStars[i].GetComponent<UISprite>().color = this.totalRankColors[num];
			}
		}
		this.UpdateRankSprite();
	}

	// Token: 0x060031DC RID: 12764 RVA: 0x0015F20B File Offset: 0x0015D40B
	private void UpdateRankSprite()
	{
		this.RankSprite.spriteName = "Icon-TotalRank";
		this.classRank.color = Color.black;
	}

	// Token: 0x060031DD RID: 12765 RVA: 0x0015F22D File Offset: 0x0015D42D
	private void UpdateLevelSprite()
	{
		this.LevelSprite.spriteName = ((this.target.Level < Session.MyPlayerData.LevelCap) ? "Icon-CircleGray" : "Icon-CircleGold");
	}

	// Token: 0x060031DE RID: 12766 RVA: 0x0015F260 File Offset: 0x0015D460
	private void ClearEffects()
	{
		for (int i = this.uiEffects.Count - 1; i >= 0; i--)
		{
			this.DestroyUIEffect(this.uiEffects[i]);
		}
		this.uiEffects.Clear();
	}

	// Token: 0x060031DF RID: 12767 RVA: 0x0015F2A2 File Offset: 0x0015D4A2
	private void DestroyUIEffect(UIEffectItem uiEffect)
	{
		uiEffect.Destroyed -= this.OnUIEffectDestroyed;
		this.effectPool.Release(uiEffect.gameObject);
		this.uiEffects.Remove(uiEffect);
	}

	// Token: 0x060031E0 RID: 12768 RVA: 0x0015F2D4 File Offset: 0x0015D4D4
	private void UpdateHP(float hpCurrent, float hpMax)
	{
		if (hpMax > 0f && hpCurrent >= 0f)
		{
			float num = hpCurrent / hpMax;
			this.newHp = num;
			this.hp.text = "";
			if (SettingsManager.ShowCurrentHp)
			{
				UILabel uilabel = this.hp;
				uilabel.text += hpCurrent.ToString();
				if (SettingsManager.ShowMaxHp)
				{
					UILabel uilabel2 = this.hp;
					uilabel2.text += "/";
				}
			}
			if (SettingsManager.ShowMaxHp)
			{
				UILabel uilabel3 = this.hp;
				uilabel3.text += hpMax.ToString();
			}
			if (SettingsManager.ShowPercentHp)
			{
				string text = ((double)num < 0.01) ? (string.Format("{0:F1}", num * 100f) + "%") : (Mathf.FloorToInt(num * 100f).ToString() + "%");
				if (SettingsManager.ShowCurrentHp || SettingsManager.ShowMaxHp)
				{
					UILabel uilabel4 = this.hp;
					uilabel4.text = uilabel4.text + "  (" + text + ")";
				}
				else
				{
					UILabel uilabel5 = this.hp;
					uilabel5.text += text;
				}
			}
			if (this.SamuraiExecuteMarkerGO != null && this.HpBarColor != null && this.target != Entities.Instance.me)
			{
				if (Session.MyPlayerData.EquippedClassID == 24 || Session.MyPlayerData.EquippedClassID == 25)
				{
					this.SamuraiExecuteMarkerGO.SetActive(true);
					if ((double)num <= 0.4)
					{
						this.HpBarColor.color = Color.yellow;
						return;
					}
					this.HpBarColor.color = Color.red;
					return;
				}
				else
				{
					this.SamuraiExecuteMarkerGO.SetActive(false);
					this.HpBarColor.color = Color.red;
				}
			}
		}
	}

	// Token: 0x060031E1 RID: 12769 RVA: 0x0015F4E4 File Offset: 0x0015D6E4
	private void UpdateRP(float rpCurrent, float rpMax)
	{
		if (rpMax <= 0f || rpCurrent < 0f)
		{
			return;
		}
		float num = rpCurrent / rpMax;
		this.newRp = num;
		this.MpSlider.foregroundWidget.color = InterfaceColors.Resource.GetColor(this.target);
		this.mp.text = "";
		if (SettingsManager.ShowCurrentRp)
		{
			UILabel uilabel = this.mp;
			uilabel.text += rpCurrent.ToString();
			if (SettingsManager.ShowMaxRp)
			{
				UILabel uilabel2 = this.mp;
				uilabel2.text += "/";
			}
		}
		if (SettingsManager.ShowMaxRp)
		{
			UILabel uilabel3 = this.mp;
			uilabel3.text += rpMax.ToString();
		}
		if (SettingsManager.ShowPercentRp)
		{
			string text = Mathf.CeilToInt(num * 100f).ToString() + "%";
			if (SettingsManager.ShowCurrentRp || SettingsManager.ShowMaxRp)
			{
				UILabel uilabel4 = this.mp;
				uilabel4.text = uilabel4.text + "  (" + text + ")";
				return;
			}
			UILabel uilabel5 = this.mp;
			uilabel5.text += text;
		}
	}

	// Token: 0x060031E2 RID: 12770 RVA: 0x0015F632 File Offset: 0x0015D832
	public void OnClick()
	{
		if (UIContextIconsMenu.instance != null)
		{
			UIContextIconsMenu.Close();
			return;
		}
		this.ShowContextMenu(this, this.ContextOptions, this.iconImages);
	}

	// Token: 0x060031E3 RID: 12771 RVA: 0x0015F65C File Offset: 0x0015D85C
	private void OnFriendSelect()
	{
		if (Session.MyPlayerData.IsFriendsWith(this.targetName))
		{
			UIFriendsList.Show();
			return;
		}
		Confirmation.Show("Add Friend", "Would you like to send a friend request to " + this.targetName + "?", delegate(bool b)
		{
			if (b)
			{
				if (Session.MyPlayerData.CanAddMoreFriends)
				{
					Game.Instance.SendFriendRequest(this.targetID);
					return;
				}
				Chat.Notify("You can only have have up to " + Session.MyPlayerData.FriendsListCap.ToString() + " friends.", InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.Notification);
			}
		}, false, true, false);
	}

	// Token: 0x060031E4 RID: 12772 RVA: 0x0015F6B0 File Offset: 0x0015D8B0
	private void OnDuelSelect()
	{
		string name = Entities.Instance.GetPlayerById(this.targetID).name;
		Game.Instance.SendPvPDuelChallengeRequest(name);
	}

	// Token: 0x060031E5 RID: 12773 RVA: 0x0015F6E0 File Offset: 0x0015D8E0
	private void OnPartyPromote()
	{
		if (PartyManager.IsMember(this.targetID) && PartyManager.IsPrivateLeader)
		{
			Confirmation.Show("Promote Leader", "Are you sure you want to promote " + this.targetName + " to party leader?  You will no longer be able to manage the party.", delegate(bool b)
			{
				if (b)
				{
					Game.Instance.SendPartyPromoteRequest(this.targetID);
				}
			}, false, true, false);
		}
	}

	// Token: 0x060031E6 RID: 12774 RVA: 0x0015F72F File Offset: 0x0015D92F
	private void OnVoteKick()
	{
		Game.Instance.SendVoteKickCommand(this.targetName.ToLower());
	}

	// Token: 0x060031E7 RID: 12775 RVA: 0x0015F748 File Offset: 0x0015D948
	private void OnPartyInvite()
	{
		if (PartyManager.IsPartyFull())
		{
			Notification.ShowText("Party is full", 3f);
			return;
		}
		if (!PartyManager.IsMember(this.targetID))
		{
			Notification.ShowText("Invite sent!", 3f);
			Game.Instance.SendPartyInviteRequest(this.targetName);
			return;
		}
		Chat.Notify("You are already in a party with " + this.targetName, "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x060031E8 RID: 12776 RVA: 0x0015F7B4 File Offset: 0x0015D9B4
	private void OnGuildInvite()
	{
		if (Session.MyPlayerData.Guild.guildMembers[Session.MyPlayerData.ID].GuildRole == GuildRole.Member)
		{
			Chat.Notify("Must be an Officer or above to send invites.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		if (Session.MyPlayerData.Guild.MemberLimitHasNotReached)
		{
			Game.Instance.SendGuildInviteRequest(this.targetName);
			return;
		}
		Chat.Notify("Guild member limit has been reached.", "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x060031E9 RID: 12777 RVA: 0x0015F82C File Offset: 0x0015DA2C
	public void kickClick(GameObject go)
	{
		if (PartyManager.IsPrivateLeader)
		{
			string text = "Kick " + this.targetName + " out of the ";
			text += (Game.Instance.AreaData.isDungeon ? "dungeon?" : "party?");
			Confirmation.Show("Kick", text, delegate(bool b)
			{
				if (b)
				{
					Game.Instance.SendPartyRemoveRequest(this.targetID);
				}
			}, false, true, false);
		}
	}

	// Token: 0x060031EA RID: 12778 RVA: 0x0015F894 File Offset: 0x0015DA94
	private void OnWhisper()
	{
		Chat.Notify("Send a private message to " + this.targetName, "[FFB71C]", Chat.FilterType.Notification);
		Chat.Instance.SetWhisper(this.targetName);
	}

	// Token: 0x060031EB RID: 12779 RVA: 0x0015F8C4 File Offset: 0x0015DAC4
	private void OnAddBuilder()
	{
		int houseID = HousingManager.Instance.houseInstance.houseData.HouseID;
		int id = this.target.ID;
		HouseRole role = HousingManager.Instance.houseInstance.GetRole(id);
		if (role == null)
		{
			return;
		}
		role.SetRole(HouseRoleType.Builder);
	}

	// Token: 0x060031EC RID: 12780 RVA: 0x0015F910 File Offset: 0x0015DB10
	private void OnRemoveBuilder()
	{
		int houseID = HousingManager.Instance.houseInstance.houseData.HouseID;
		int id = this.target.ID;
		HouseRole role = HousingManager.Instance.houseInstance.GetRole(id);
		if (role == null)
		{
			return;
		}
		role.UnsetRole(HouseRoleType.Builder);
	}

	// Token: 0x060031ED RID: 12781 RVA: 0x0015F95C File Offset: 0x0015DB5C
	public void ContextSelect(int i)
	{
		try
		{
			string a = this.ContextOptions[i];
			if (a == InterfaceColors.Chat.Yellow.ToBBCode() + "Go To")
			{
				this.gotoClick(this.targetID);
			}
			else if (a == "Inspect")
			{
				global::UICharInfo.Show(this.target);
			}
			else if (a == "Unignore")
			{
				Game.Instance.UnIgnore(this.targetName);
			}
			else if (a == "Ignore")
			{
				Game.Instance.Ignore(this.targetName);
			}
			else if (a == "Report")
			{
				UICharReport.Show(this.targetName, null, 1, 0);
			}
			else if (a == InterfaceColors.Chat.Yellow.ToBBCode() + "Leave Party")
			{
				Game.Instance.SendPartyRemoveRequest(Entities.Instance.me.ID);
			}
			else if (a == InterfaceColors.Chat.Yellow.ToBBCode() + "Remove from Party")
			{
				this.kickClick(base.gameObject);
			}
			else if (a == InterfaceColors.Chat.Yellow.ToBBCode() + "Promote to Leader")
			{
				this.OnPartyPromote();
			}
			else if (a == "Invite to Party")
			{
				this.OnPartyInvite();
			}
			else if (a == "Send Guild Invite")
			{
				this.OnGuildInvite();
			}
			else if (a == "Whisper")
			{
				this.OnWhisper();
			}
			else if (a == "Add Friend")
			{
				this.OnFriendSelect();
			}
			else if (a == "Request Duel")
			{
				this.OnDuelSelect();
			}
			else if (a == "Vote Kick")
			{
				this.OnVoteKick();
			}
			else if (a == "Add Builder")
			{
				this.OnAddBuilder();
			}
			else if (a == "Remove Builder")
			{
				this.OnRemoveBuilder();
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	// Token: 0x060031EE RID: 12782 RVA: 0x0015FB80 File Offset: 0x0015DD80
	public void ShowContextMenu(IiconsContext parent, List<string> args, List<UIContextIconsMenu.IconImg> iconImgs)
	{
		if (this.contextOptions.Count > 0)
		{
			if (this.contextOptions.Count == 1)
			{
				this.ContextSelect(0);
				return;
			}
			UIContextIconsMenu.Show(this, this.contextMenuLocation, this.contextOptions, this.iconImages);
		}
	}

	// Token: 0x060031EF RID: 12783 RVA: 0x0015FBBE File Offset: 0x0015DDBE
	private void gotoClick(int id)
	{
		Game.Instance.SendPartyGotoRequest(id);
	}

	// Token: 0x04002FB3 RID: 12211
	private int targetID;

	// Token: 0x04002FB4 RID: 12212
	private string targetName;

	// Token: 0x04002FB5 RID: 12213
	private Entity target;

	// Token: 0x04002FB6 RID: 12214
	public UILabel lblName;

	// Token: 0x04002FB7 RID: 12215
	public UILabel level;

	// Token: 0x04002FB8 RID: 12216
	public UILabel arrow;

	// Token: 0x04002FB9 RID: 12217
	public UILabel classRank;

	// Token: 0x04002FBA RID: 12218
	public UISprite LevelSprite;

	// Token: 0x04002FBB RID: 12219
	public UISprite RankSprite;

	// Token: 0x04002FBC RID: 12220
	public UISlider HpSlider;

	// Token: 0x04002FBD RID: 12221
	public UISlider HpBotSlider;

	// Token: 0x04002FBE RID: 12222
	public UISlider MpBotSlider;

	// Token: 0x04002FBF RID: 12223
	public UILabel hp;

	// Token: 0x04002FC0 RID: 12224
	public UILabel FLareLabel;

	// Token: 0x04002FC1 RID: 12225
	public UISlider MpSlider;

	// Token: 0x04002FC2 RID: 12226
	public UILabel mp;

	// Token: 0x04002FC3 RID: 12227
	public GameObject levelContainer;

	// Token: 0x04002FC4 RID: 12228
	public UISprite HpBarColor;

	// Token: 0x04002FC5 RID: 12229
	public GameObject SamuraiExecuteMarkerGO;

	// Token: 0x04002FC6 RID: 12230
	public float Bot_Slider_Delay = 0.5f;

	// Token: 0x04002FC7 RID: 12231
	public float Bot_Slider_Max_Delay = 2.5f;

	// Token: 0x04002FC8 RID: 12232
	public float Top_Slider_Percent_Rate = 3.5f;

	// Token: 0x04002FC9 RID: 12233
	public float Top_Slider_Increase_Rate = 1.75f;

	// Token: 0x04002FCA RID: 12234
	public float Bot_Slider_Percent_Rate = 1f;

	// Token: 0x04002FCB RID: 12235
	public GameObject effectPrefab;

	// Token: 0x04002FCC RID: 12236
	public Transform container;

	// Token: 0x04002FCD RID: 12237
	private List<UIEffectItem> uiEffects = new List<UIEffectItem>();

	// Token: 0x04002FCE RID: 12238
	private ObjectPool<GameObject> effectPool;

	// Token: 0x04002FCF RID: 12239
	private bool didTargetChangeThisFrame;

	// Token: 0x04002FD0 RID: 12240
	private float newHp;

	// Token: 0x04002FD1 RID: 12241
	public float newRp;

	// Token: 0x04002FD2 RID: 12242
	private float hpBotSliderDelay;

	// Token: 0x04002FD3 RID: 12243
	private float hpBotSliderTotalDelay;

	// Token: 0x04002FD4 RID: 12244
	private float rpBotSliderDelay;

	// Token: 0x04002FD5 RID: 12245
	private float rpBotSliderTotalDelay;

	// Token: 0x04002FD6 RID: 12246
	public UICastBar CastBar;

	// Token: 0x04002FD7 RID: 12247
	public UISprite PartyLeader;

	// Token: 0x04002FD8 RID: 12248
	public UISprite Dragon;

	// Token: 0x04002FD9 RID: 12249
	public UISprite Flare;

	// Token: 0x04002FDA RID: 12250
	public UISprite ClassIcon;

	// Token: 0x04002FDB RID: 12251
	public UISprite Kickstarter;

	// Token: 0x04002FDC RID: 12252
	public bool isMobPortrait;

	// Token: 0x04002FDD RID: 12253
	public Transform contextMenuLocation;

	// Token: 0x04002FDE RID: 12254
	public List<UIContextIconsMenu.IconImg> iconImages = new List<UIContextIconsMenu.IconImg>();

	// Token: 0x04002FDF RID: 12255
	private List<string> contextOptions = new List<string>();

	// Token: 0x04002FE0 RID: 12256
	public GameObject[] levelStars;

	// Token: 0x04002FE1 RID: 12257
	public Color[] totalRankColors;

	// Token: 0x04002FE2 RID: 12258
	private bool visible = true;

	// Token: 0x04002FE3 RID: 12259
	public Action<bool> VisibleUpdated;
}
