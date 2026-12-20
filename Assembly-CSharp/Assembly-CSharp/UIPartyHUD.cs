using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000761 RID: 1889
public class UIPartyHUD : MonoBehaviour
{
	// Token: 0x060036B6 RID: 14006 RVA: 0x0017F4E8 File Offset: 0x0017D6E8
	private void OnEnable()
	{
		this.InitPortraits();
		PartyManager.PartyUpdated += this.InitPortraits;
		Game.Instance.combat.CDTrigger += this.OnCDTrigger;
		Game.Instance.combat.ResetSpellCD += this.OnResetSpellCooldown;
		Game.Instance.combat.SpellsUpdated += this.OnSpellUpdated;
		Entities.Instance.EntityListUpdated += this.OnEntityListUpdated;
		Entities.Instance.me.StatUpdateEvent += this.OnMyStatsUpdated;
		Entities.Instance.me.EffectAdded += this.OnMyEffectAdded;
		Entities.Instance.me.EffectRemoved += this.OnMyEffectRemoved;
		Entities.Instance.me.ServerStateChanged += this.OnMyStateChanged;
		Session.MyPlayerData.ClassRankUpdated += this.OnMyClassRankUpdated;
		Session.MyPlayerData.ClassEquipped += this.OnMyClassEquipped;
		SpellTemplates.SpellsLoaded += this.OnSpellsLoaded;
	}

	// Token: 0x060036B7 RID: 14007 RVA: 0x0017F61C File Offset: 0x0017D81C
	private void OnDisable()
	{
		PartyManager.PartyUpdated -= this.InitPortraits;
		Game instance = Game.Instance;
		if (((instance != null) ? instance.combat : null) != null)
		{
			Game.Instance.combat.CDTrigger -= this.OnCDTrigger;
			Game.Instance.combat.ResetSpellCD -= this.OnResetSpellCooldown;
			Game.Instance.combat.SpellsUpdated -= this.OnSpellUpdated;
		}
		Entities instance2 = Entities.Instance;
		if (((instance2 != null) ? instance2.me : null) != null)
		{
			Entities.Instance.EntityListUpdated -= this.OnEntityListUpdated;
			Entities.Instance.me.StatUpdateEvent -= this.OnMyStatsUpdated;
			Entities.Instance.me.EffectAdded -= this.OnMyEffectAdded;
			Entities.Instance.me.EffectRemoved -= this.OnMyEffectRemoved;
			Entities.Instance.me.ServerStateChanged -= this.OnMyStateChanged;
		}
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.ClassRankUpdated -= this.OnMyClassRankUpdated;
			Session.MyPlayerData.ClassEquipped -= this.OnMyClassEquipped;
		}
		SpellTemplates.SpellsLoaded -= this.OnSpellsLoaded;
	}

	// Token: 0x060036B8 RID: 14008 RVA: 0x0017F780 File Offset: 0x0017D980
	private void InitPortraits()
	{
		if (!PartyManager.IsInParty)
		{
			foreach (UIPartyPortrait uipartyPortrait in this.portraits)
			{
				uipartyPortrait.UpdateSpells(new List<SpellTemplate>());
			}
			this.grid.gameObject.SetActive(false);
			return;
		}
		this.grid.gameObject.SetActive(true);
		List<KeyValuePair<int, PlayerPartyData>> list = (from p in PartyManager.MemberData
		where p.Key != Entities.Instance.me.ID
		select p).ToList<KeyValuePair<int, PlayerPartyData>>();
		for (int i = 0; i < this.portraits.Count; i++)
		{
			if (i >= list.Count)
			{
				this.portraits[i].gameObject.SetActive(false);
			}
			else
			{
				this.portraits[i].gameObject.SetActive(true);
				this.portraits[i].Init(list[i].Key, list[i].Value);
			}
		}
	}

	// Token: 0x060036B9 RID: 14009 RVA: 0x0017F8AC File Offset: 0x0017DAAC
	private void UpdatePartySpells()
	{
		if (!PartyManager.IsInParty)
		{
			return;
		}
		List<SpellTemplate> castableSpells = Session.MyPlayerData.MySpells.Where(new Func<SpellTemplate, bool>(Game.Instance.combat.IsSpellVisibleOnParty)).ToList<SpellTemplate>();
		foreach (UIPartyPortrait uipartyPortrait in this.portraits)
		{
			uipartyPortrait.UpdateSpells(castableSpells);
		}
	}

	// Token: 0x060036BA RID: 14010 RVA: 0x0017F930 File Offset: 0x0017DB30
	private void OnCDTrigger(int spellID, float cooldown)
	{
		this.UpdatePartySpells();
		base.StopCoroutine("CooldownRoutine");
		base.StartCoroutine(this.CooldownRoutine(cooldown));
	}

	// Token: 0x060036BB RID: 14011 RVA: 0x0017F951 File Offset: 0x0017DB51
	private IEnumerator CooldownRoutine(float cooldown)
	{
		yield return new WaitForSecondsRealtime(cooldown);
		this.UpdatePartySpells();
		yield break;
	}

	// Token: 0x060036BC RID: 14012 RVA: 0x0017F967 File Offset: 0x0017DB67
	private void OnResetSpellCooldown(int _, float __)
	{
		this.UpdatePartySpells();
	}

	// Token: 0x060036BD RID: 14013 RVA: 0x0017F96F File Offset: 0x0017DB6F
	private void OnSpellUpdated(Dictionary<InputAction, int> _)
	{
		this.UpdatePartySpells();
	}

	// Token: 0x060036BE RID: 14014 RVA: 0x0017F977 File Offset: 0x0017DB77
	private void OnEntityListUpdated()
	{
		this.UpdatePartySpells();
	}

	// Token: 0x060036BF RID: 14015 RVA: 0x0017F97F File Offset: 0x0017DB7F
	private void OnMyStatsUpdated()
	{
		this.UpdatePartySpells();
	}

	// Token: 0x060036C0 RID: 14016 RVA: 0x0017F987 File Offset: 0x0017DB87
	private void OnMyEffectAdded(Effect _)
	{
		this.UpdatePartySpells();
	}

	// Token: 0x060036C1 RID: 14017 RVA: 0x0017F98F File Offset: 0x0017DB8F
	private void OnMyEffectRemoved(Effect _)
	{
		this.UpdatePartySpells();
	}

	// Token: 0x060036C2 RID: 14018 RVA: 0x0017F997 File Offset: 0x0017DB97
	private void OnMyStateChanged(Entity.State oldState, Entity.State newState)
	{
		this.UpdatePartySpells();
	}

	// Token: 0x060036C3 RID: 14019 RVA: 0x0017F99F File Offset: 0x0017DB9F
	private void OnMyClassRankUpdated(int _, int __)
	{
		this.UpdatePartySpells();
	}

	// Token: 0x060036C4 RID: 14020 RVA: 0x0017F9A7 File Offset: 0x0017DBA7
	private void OnMyClassEquipped(int _)
	{
		this.UpdatePartySpells();
	}

	// Token: 0x060036C5 RID: 14021 RVA: 0x0017F9AF File Offset: 0x0017DBAF
	private void OnSpellsLoaded()
	{
		this.UpdatePartySpells();
	}

	// Token: 0x04003499 RID: 13465
	public UIGrid grid;

	// Token: 0x0400349A RID: 13466
	public List<UIPartyPortrait> portraits;
}
