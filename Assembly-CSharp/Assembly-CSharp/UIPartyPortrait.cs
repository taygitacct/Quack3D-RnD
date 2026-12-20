using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x02000762 RID: 1890
public class UIPartyPortrait : MonoBehaviour
{
	// Token: 0x1700051C RID: 1308
	// (get) Token: 0x060036C7 RID: 14023 RVA: 0x0017F9BF File Offset: 0x0017DBBF
	// (set) Token: 0x060036C8 RID: 14024 RVA: 0x0017F9C8 File Offset: 0x0017DBC8
	public Entity Entity
	{
		get
		{
			return this.entity;
		}
		private set
		{
			if (this.entity == value)
			{
				return;
			}
			if (this.entity != null)
			{
				this.entity.StatUpdateEvent -= this.UpdateStats;
				this.entity.ClassUpdated -= this.EntityClassUpdated;
			}
			this.entity = value;
			if (this.entity != null)
			{
				this.entity.StatUpdateEvent += this.UpdateStats;
				this.entity.ClassUpdated += this.EntityClassUpdated;
				this.lblName.text = this.entity.name;
				this.OnMyTargetUpdated(Entities.Instance.me.Target);
				this.UpdateStats();
			}
		}
	}

	// Token: 0x060036C9 RID: 14025 RVA: 0x0017FA83 File Offset: 0x0017DC83
	private void OnEnable()
	{
		Entities.Instance.EntityListUpdated += this.OnEntityListUpdated;
		Entities.Instance.me.TargetUpdateEvent += this.OnMyTargetUpdated;
	}

	// Token: 0x060036CA RID: 14026 RVA: 0x0017FAB6 File Offset: 0x0017DCB6
	private void OnDisable()
	{
		Entities.Instance.EntityListUpdated -= this.OnEntityListUpdated;
		Entities.Instance.me.TargetUpdateEvent -= this.OnMyTargetUpdated;
	}

	// Token: 0x060036CB RID: 14027 RVA: 0x0017FAE9 File Offset: 0x0017DCE9
	public void Hide()
	{
		NGUITools.SetActive(base.gameObject, false);
	}

	// Token: 0x060036CC RID: 14028 RVA: 0x0017FAF8 File Offset: 0x0017DCF8
	private void EntityClassUpdated()
	{
		this.ClassIcon.spriteName = this.entity.ClassIcon;
		this.mpSlider.foregroundWidget.color = InterfaceColors.Resource.GetColor(this.entity);
		if (this.entity.resource == Entity.Resource.None)
		{
			this.mpSlider.value = 1f;
		}
	}

	// Token: 0x060036CD RID: 14029 RVA: 0x0017FB58 File Offset: 0x0017DD58
	private void OnEntityListUpdated()
	{
		this.Init(this.memberID, this.member);
	}

	// Token: 0x060036CE RID: 14030 RVA: 0x0017FB6C File Offset: 0x0017DD6C
	public void Init(int ID, PlayerPartyData data)
	{
		this.memberID = ID;
		this.member = data;
		this.Entity = Entities.Instance.GetPlayerByName(data.name);
		if (this.spellPool == null)
		{
			this.spellPool = new ObjectPool<GameObject>(this.spellPrefab, 0);
		}
		this.spellPrefab.SetActive(false);
		bool isInRange = this.Entity != null;
		this.UpdateRangeDisplay(isInRange);
		if (this.Entity != null)
		{
			this.ClassIcon.spriteName = this.Entity.ClassIcon;
		}
		this.leader.enabled = (PartyManager.IsPrivate && ID == PartyManager.LeaderID);
		if (data.isDisconnected)
		{
			this.ShowDisconnect();
			return;
		}
		this.HideDisconnect();
	}

	// Token: 0x060036CF RID: 14031 RVA: 0x0017FC24 File Offset: 0x0017DE24
	private void UpdateStats()
	{
		this.UpdateHP((float)this.entity.CalculateDisplayStat(Stat.Health), (float)this.entity.CalculateDisplayStat(Stat.MaxHealth));
		this.UpdateRP((float)this.entity.CalculateDisplayStat(Stat.Resource), (float)this.entity.CalculateDisplayStat(Stat.MaxResource));
	}

	// Token: 0x060036D0 RID: 14032 RVA: 0x0017FC74 File Offset: 0x0017DE74
	private void UpdateHP(float hp, float hpMax)
	{
		if (hpMax > 0f && hp >= 0f)
		{
			float to = hp / hpMax;
			this.hpTween.tweenFactor = 0f;
			this.hpTween.from = this.hpSlider.value;
			this.hpTween.to = to;
			this.hpTween.PlayForward();
		}
	}

	// Token: 0x060036D1 RID: 14033 RVA: 0x0017FCD4 File Offset: 0x0017DED4
	private void UpdateRP(float rp, float rpMax)
	{
		if (rpMax > 0f && rp >= 0f)
		{
			float to = rp / rpMax;
			this.mpTween.tweenFactor = 0f;
			this.mpTween.from = this.mpSlider.value;
			this.mpTween.to = to;
			this.mpTween.PlayForward();
		}
	}

	// Token: 0x060036D2 RID: 14034 RVA: 0x0017FD34 File Offset: 0x0017DF34
	public void OnClick()
	{
		if (this.entity != null)
		{
			SpectateController instance = SpectateController.Instance;
			if (instance != null && instance.IsSpectating)
			{
				Player player = this.entity as Player;
				if (player != null)
				{
					instance.Watch(player);
					return;
				}
			}
			Entities.Instance.me.Target = this.entity;
			return;
		}
		UIGame.Instance.PortraitTarget.Show(this.memberID, this.member.name);
	}

	// Token: 0x060036D3 RID: 14035 RVA: 0x0017FDB0 File Offset: 0x0017DFB0
	public void OnHover(bool isHover)
	{
		this.isHover = isHover;
		if (isHover)
		{
			this.invisibleWidget.alpha = 1f;
			return;
		}
		if (this.entity == null || Entities.Instance.me.Target != this.entity)
		{
			this.invisibleWidget.alpha = 0.75f;
		}
	}

	// Token: 0x060036D4 RID: 14036 RVA: 0x0017FE07 File Offset: 0x0017E007
	private void OnMyTargetUpdated(Entity newTarget)
	{
		if (this.entity != null && this.entity == newTarget)
		{
			this.invisibleWidget.alpha = 1f;
			return;
		}
		if (!this.isHover)
		{
			this.invisibleWidget.alpha = 0.75f;
		}
	}

	// Token: 0x060036D5 RID: 14037 RVA: 0x0017FE43 File Offset: 0x0017E043
	public bool IsID(int id)
	{
		return this.memberID == id;
	}

	// Token: 0x060036D6 RID: 14038 RVA: 0x0017FE4E File Offset: 0x0017E04E
	public string GetMemberName()
	{
		return this.member.name;
	}

	// Token: 0x060036D7 RID: 14039 RVA: 0x0017FE5C File Offset: 0x0017E05C
	private void UpdateRangeDisplay(bool isInRange)
	{
		this.hpSlider.gameObject.SetActive(isInRange);
		this.mpSlider.gameObject.SetActive(isInRange);
		this.outOfRange.enabled = !isInRange;
		List<SpellTemplate> castableSpells = isInRange ? Session.MyPlayerData.MySpells.Where(new Func<SpellTemplate, bool>(Game.Instance.combat.IsSpellVisibleOnParty)).ToList<SpellTemplate>() : new List<SpellTemplate>();
		this.UpdateSpells(castableSpells);
	}

	// Token: 0x060036D8 RID: 14040 RVA: 0x0017FED5 File Offset: 0x0017E0D5
	public void ShowDisconnect()
	{
		this.UpdateRangeDisplay(false);
		this.disconnect.SetActive(true);
		this.ClassIcon.enabled = false;
		this.classCircle.enabled = false;
	}

	// Token: 0x060036D9 RID: 14041 RVA: 0x0017FF02 File Offset: 0x0017E102
	public void HideDisconnect()
	{
		this.UpdateRangeDisplay(this.Entity != null);
		this.disconnect.SetActive(false);
		this.ClassIcon.enabled = true;
		this.classCircle.enabled = true;
	}

	// Token: 0x060036DA RID: 14042 RVA: 0x0017FF38 File Offset: 0x0017E138
	public void UpdateSpells(List<SpellTemplate> castableSpells)
	{
		if (this.entity == null || this.entity.visualState == Entity.State.Dead || this.entity.areaID != Entities.Instance.me.areaID || this.entity.cellID != Entities.Instance.me.cellID || castableSpells.Count == 0)
		{
			this.RemoveSpellButtons(this.partySpellBtns);
			return;
		}
		IEnumerable<int> castableSpellIDs = from spell in castableSpells
		select spell.ID;
		List<UIActionPartySpell> spellBtns = (from btn in this.partySpellBtns
		where !castableSpellIDs.Contains(btn.spellT.ID)
		select btn).ToList<UIActionPartySpell>();
		this.RemoveSpellButtons(spellBtns);
		this.UpdateSpellButtons(castableSpells);
		this.spellGrid.Reposition();
	}

	// Token: 0x060036DB RID: 14043 RVA: 0x00180010 File Offset: 0x0017E210
	private void UpdateSpellButtons(List<SpellTemplate> castableSpells)
	{
		using (List<SpellTemplate>.Enumerator enumerator = castableSpells.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SpellTemplate spellT = enumerator.Current;
				UIActionPartySpell uiactionPartySpell = this.partySpellBtns.FirstOrDefault((UIActionPartySpell btn) => btn.spellT.ID == spellT.ID);
				if (uiactionPartySpell != null)
				{
					uiactionPartySpell.Refresh();
				}
				else
				{
					this.AddSpellButton(spellT);
				}
			}
		}
	}

	// Token: 0x060036DC RID: 14044 RVA: 0x00180098 File Offset: 0x0017E298
	private void AddSpellButton(SpellTemplate spellT)
	{
		GameObject gameObject = this.spellPool.Get();
		gameObject.transform.SetParent(this.spellGrid.transform, false);
		gameObject.SetActive(true);
		UIActionPartySpell component = gameObject.GetComponent<UIActionPartySpell>();
		component.Init(spellT, this.entity);
		UIActionPartySpell uiactionPartySpell = component;
		uiactionPartySpell.OnHoverAction = (Action<bool>)Delegate.Combine(uiactionPartySpell.OnHoverAction, new Action<bool>(this.OnHover));
		this.partySpellBtns.Add(component);
	}

	// Token: 0x060036DD RID: 14045 RVA: 0x00180110 File Offset: 0x0017E310
	private void RemoveSpellButtons(List<UIActionPartySpell> spellBtns)
	{
		if (spellBtns == null || spellBtns.Count == 0)
		{
			return;
		}
		for (int i = spellBtns.Count - 1; i >= 0; i--)
		{
			UIActionPartySpell uiactionPartySpell = spellBtns[i];
			uiactionPartySpell.OnHoverAction = (Action<bool>)Delegate.Remove(uiactionPartySpell.OnHoverAction, new Action<bool>(this.OnHover));
			this.spellPool.Release(spellBtns[i].gameObject);
			this.partySpellBtns.Remove(spellBtns[i]);
		}
	}

	// Token: 0x0400349B RID: 13467
	public const float Fade_Alpha = 0.75f;

	// Token: 0x0400349C RID: 13468
	public UILabel lblName;

	// Token: 0x0400349D RID: 13469
	public UILabel outOfRange;

	// Token: 0x0400349E RID: 13470
	public UISlider hpSlider;

	// Token: 0x0400349F RID: 13471
	public UISlider mpSlider;

	// Token: 0x040034A0 RID: 13472
	public TweenSlider hpTween;

	// Token: 0x040034A1 RID: 13473
	public TweenSlider mpTween;

	// Token: 0x040034A2 RID: 13474
	public UISprite classCircle;

	// Token: 0x040034A3 RID: 13475
	public UISprite leader;

	// Token: 0x040034A4 RID: 13476
	public UISprite ClassIcon;

	// Token: 0x040034A5 RID: 13477
	public GameObject disconnect;

	// Token: 0x040034A6 RID: 13478
	public UIWidget invisibleWidget;

	// Token: 0x040034A7 RID: 13479
	public UIGrid spellGrid;

	// Token: 0x040034A8 RID: 13480
	public GameObject spellPrefab;

	// Token: 0x040034A9 RID: 13481
	private Entity entity;

	// Token: 0x040034AA RID: 13482
	private int memberID;

	// Token: 0x040034AB RID: 13483
	private PlayerPartyData member;

	// Token: 0x040034AC RID: 13484
	private ObjectPool<GameObject> spellPool;

	// Token: 0x040034AD RID: 13485
	private List<UIActionPartySpell> partySpellBtns = new List<UIActionPartySpell>();

	// Token: 0x040034AE RID: 13486
	private bool isHover;
}
